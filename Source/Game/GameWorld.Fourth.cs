namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, ZombieBleed> zombieBleeds = [];

    private readonly Dictionary<int, double> lastThrows = [];

    private float throwCooldown;

    private readonly List<FlyingWeapon> flyingWeapons = [];

    /// <summary>Gets the short conditions of the local player: a bleed, a slow mend, rested breath, warmth and steady nerves.</summary>
    public VitalState Vitals { get; } = new();

    /// <summary>Gets the zombies that are bleeding now, for the tests of the host.</summary>
    public int BleedingZombies => zombieBleeds.Count;

    // Uses the thrown weapons of the fourth wave from the bag; returns true when the item is one of them.
    private bool TryUseFourthItem(ItemDef def, int slot)
    {
        if (ThrowRules.Of(def.Id) is not { } spec)
        {
            return false;
        }

        if (Local.Busy || Local.IsHiding || searching || throwCooldown > 0f)
        {
            return true;
        }

        throwCooldown = ThrowRules.Cooldown;
        Local.Bag.TakeOne(slot);
        BagChanged();
        Local.Throw();
        PlayOwn(ThrowRules.SoundOf(spec.Id), 0.6f);
        if (IsHost)
        {
            HostThrowWeapon(Local.PeerId, spec.Id);
        }
        else
        {
            RpcId(1, nameof(RpcThrowWeapon), spec.Id);
        }

        return true;
    }

    /// <summary>Resolves a thrown weapon on the host: it flies along the lane in the direction the thrower faces at the first zombie or hostile survivor ahead (and one more for a javelin or bolas), and hurts, cuts, staggers or knots them when it gets there. A weapon that hit may be picked up again from the body. Returns how many targets it flies at.</summary>
    private int HostThrowWeapon(int peer, string id)
    {
        PlayerActor? player = GetPlayer(peer);
        double now = Time.GetTicksMsec() / 1000.0;
        if (ThrowRules.Of(id) is not { } spec || player == null || player.Dead || player.IsHiding || now - lastThrows.GetValueOrDefault(peer) < ThrowRules.Cooldown * 0.6)
        {
            return 0;
        }

        int marksmanship = SkillsOf(peer).Level(SkillKind.Marksmanship);

        lastThrows[peer] = now;
        CountLiving("throws");
        float facing = player.FacingRight ? 1f : -1f;
        int zone = player.Zone;
        List<ZombieActor> zombies = ZombieList(zone).Where(z => z.Targetable).ToList();
        List<HostileActor> hostiles = HostilesInZone(zone).Where(h => h.Alive && Hostiles.ContainsKey(h.Id)).ToList();
        List<FeralActor> ferals = LivingFerals(zone).ToList();
        List<ShotTarget> targets = [];
        for (int i = 0; i < zombies.Count; i++)
        {
            targets.Add(new ShotTarget(i, (zombies[i].Position.X - player.Position.X) * facing, zombies[i].Position.Y - player.Position.Y));
        }

        for (int i = 0; i < hostiles.Count; i++)
        {
            targets.Add(new ShotTarget(zombies.Count + i, (hostiles[i].Position.X - player.Position.X) * facing, hostiles[i].Position.Y - player.Position.Y));
        }

        for (int i = 0; i < ferals.Count; i++)
        {
            targets.Add(new ShotTarget(zombies.Count + hostiles.Count + i, (ferals[i].Position.X - player.Position.X) * facing, ferals[i].Position.Y - player.Position.Y));
        }

        Vector2 from = player.Position + new Vector2(0f, -18f);
        Vector2 landing = player.Position + new Vector2(facing * spec.Range * 0.6f, 0f);
        List<ShotHit> hits = RangedRules.Resolve(spec.AsRanged(), spec.Range, 1f, targets, spawnRandom);
        List<(Vector2 Spot, FlyingHit Hit)> aimed = [];
        foreach (ShotHit hit in hits)
        {
            if (hit.Id >= zombies.Count + hostiles.Count)
            {
                FeralActor dog = ferals[hit.Id - zombies.Count - hostiles.Count];
                float bite = hit.Damage * spawnRandom.Range(0.9f, 1.1f) * SkillRules.RangedDamage(marksmanship);
                aimed.Add((dog.Position + new Vector2(0f, -10f), new FlyingHit(dog.Dog.Id, false, bite, 0f) { Feral = true }));
                landing = dog.Position + new Vector2(0f, -10f);
                continue;
            }

            bool hostile = hit.Id >= zombies.Count;
            Vector2 spot = (hostile ? hostiles[hit.Id - zombies.Count].Position : zombies[hit.Id].Position) + new Vector2(0f, -18f);
            float dealt = hit.Damage * spawnRandom.Range(0.9f, 1.1f) * SkillRules.RangedDamage(marksmanship);
            aimed.Add((spot, new FlyingHit(hostile ? hostiles[hit.Id - zombies.Count].Id : zombies[hit.Id].Id, hostile, dealt, 0f)));
            landing = spot;
        }

        // A throw at nothing is tracked too, so that it is seen to come down.
        float full = from.DistanceTo(landing);
        flyingWeapons.Add(new FlyingWeapon
        {
            Peer = peer,
            Zone = zone,
            Spec = spec,
            Facing = facing,
            Landing = landing,
            Marksmanship = marksmanship,
            Missed = aimed.Count == 0,
            Arrives = aimed.Count == 0 ? ThrowRules.ArrivalSeconds(full, full) : 0f,
            Waiting = [.. aimed.Select(a => a.Hit with { At = ThrowRules.ArrivalSeconds(from.DistanceTo(a.Spot), full) }).OrderBy(h => h.At)],
        });

        int look = ThrowRules.LookOf(id);
        ShowThrow(zone, from, landing, look);
        if (HasPeers)
        {
            Rpc(nameof(RpcThrown), zone, from, landing, look);
        }

        return hits.Count;
    }

    // The thrown weapons in the air on the host land their blows when they get there.
    private void TickFlyingWeapons(float dt)
    {
        for (int i = flyingWeapons.Count - 1; i >= 0; i--)
        {
            // A kill can save the game, which lands everything at once and empties the list under this loop.
            if (i >= flyingWeapons.Count)
            {
                continue;
            }

            FlyingWeapon thrown = flyingWeapons[i];
            thrown.Age += dt;
            AdvanceFlight(thrown);
        }
    }

    /// <summary>Lands every thrown weapon that is still in the air, so a save never holds a spent weapon that has done nothing (host only).</summary>
    private void LandFlyingWeapons()
    {
        foreach (FlyingWeapon thrown in flyingWeapons.ToList())
        {
            thrown.Age = float.MaxValue;
            AdvanceFlight(thrown);
        }
    }

    private void AdvanceFlight(FlyingWeapon thrown)
    {
        while (thrown.Waiting.Count > 0 && thrown.Waiting[0].At <= thrown.Age)
        {
            FlyingHit hit = thrown.Waiting[0];
            thrown.Waiting.RemoveAt(0);
            LandHit(thrown, hit);
        }

        if (thrown.Waiting.Count == 0 && thrown.Age >= thrown.Arrives && flyingWeapons.Remove(thrown))
        {
            FinishFlight(thrown);
        }
    }

    // A target that died, fell dormant or left the zone while the weapon was in the air is missed.
    private void LandHit(FlyingWeapon thrown, FlyingHit hit)
    {
        ThrowSpec spec = thrown.Spec;
        int zone = thrown.Zone;
        float facing = thrown.Facing;
        // The thrower may have left the game since; their weapon still lands.
        int attacker = Players.ContainsKey(thrown.Peer) ? thrown.Peer : -1;
        if (hit.Feral)
        {
            if (!feralActors.TryGetValue(hit.TargetId, out FeralActor? dog) || !dog.Alive || dog.Zone != zone)
            {
                return;
            }

            thrown.Struck++;
            thrown.Landing = dog.Position + new Vector2(0f, -10f);
            BroadcastFx(zone, thrown.Landing, FxKind.Blood);
            BroadcastSound("thunk", zone, dog.Position);
            StrikeFeral(dog, hit.Damage, facing * 30f, attacker);
            return;
        }

        if (!hit.Hostile)
        {
            if (!Zombies.TryGetValue(hit.TargetId, out ZombieActor? zombie) || !zombie.Targetable || zombie.Zone != zone)
            {
                return;
            }

            bool killed = zombie.TakeHit(hit.Damage, new Vector2(facing * 30f, 0f), attacker, attacker < 0);
            BroadcastFx(zone, zombie.Position + new Vector2(-facing * 4f, -22f), FxKind.Blood);
            BroadcastSound("thunk", zone, zombie.Position);
            thrown.Struck++;
            thrown.Landing = zombie.Position + new Vector2(0f, -18f);
            if (killed)
            {
                OnZombieKilled(zombie);
                return;
            }

            ApplyWeaponEffect(zombie, spec.Effect, attacker);
            if (spec.RootSeconds > 0f)
            {
                zombie.Root(spec.RootSeconds);
            }

            return;
        }

        if (!Hostiles.TryGetValue(hit.TargetId, out HostileActor? hostile) || !hostile.Alive || hostile.Zone != zone)
        {
            return;
        }

        thrown.Struck++;
        thrown.Landing = hostile.Position + new Vector2(0f, -18f);
        BroadcastFx(zone, hostile.Position + new Vector2(-facing * 4f, -22f), FxKind.Blood);
        if (hostile.TakeHit(hit.Damage, new Vector2(facing * 30f, 0f), attacker))
        {
            OnHostileKilled(hostile, attacker);
        }
    }

    // The experience and the chance of getting the weapon back, once it has done all it will.
    private void FinishFlight(FlyingWeapon thrown)
    {
        if (thrown.Struck == 0)
        {
            // Nothing was struck: the piece breaks where it comes down, on the ground under an aimed spot.
            BroadcastFx(thrown.Zone, thrown.Landing + new Vector2(0f, thrown.Missed ? 0f : 14f), StuckAmmo.FxOf(thrown.Spec.Id, false));
            return;
        }

        if (!Players.ContainsKey(thrown.Peer))
        {
            return;
        }

        string id = thrown.Spec.Id;
        HostGrantXp(thrown.Peer, SkillKind.Marksmanship, SkillRules.ThrowXp * thrown.Struck);
        bool kept = ThrowRules.Recovered(id, SkillRules.RecoveryBonus(thrown.Marksmanship), spawnRandom.Float());
        if (kept)
        {
            SendGrant(thrown.Peer, id, 1);
            CountLiving("recovered");
        }

        if (ThrowRules.RecoveryChance(id) > 0f)
        {
            BroadcastFx(thrown.Zone, thrown.Landing + new Vector2(0f, 14f), StuckAmmo.FxOf(id, kept));
        }
    }

    /// <summary>Applies the cut and the stagger of a weapon to a zombie that survived the blow (host only).</summary>
    private void ApplyWeaponEffect(ZombieActor zombie, MeleeEffect effect, int attacker, string staggerSound = "thud")
    {
        if (WeaponEffectRules.Cuts(effect, spawnRandom.Float()))
        {
            AddZombieBleed(zombie, effect.BleedRate, effect.BleedSeconds, attacker);
        }

        float stagger = WeaponEffectRules.Stagger(effect, zombie.Stats.Resist, zombie.Elite, zombie.Kind == ZombieKind.HiveMother, spawnRandom.Float());
        if (stagger > 0f)
        {
            zombie.Stagger(stagger);
            BroadcastSound(staggerSound, zombie.Zone, zombie.Position);
            if (WeaponEffectRules.HeavyFall(stagger))
            {
                BroadcastFx(zombie.Zone, zombie.Position + new Vector2(0f, -2f), FxKind.Dust);
            }
        }
    }

    private void AddZombieBleed(ZombieActor zombie, float rate, float seconds, int attacker)
    {
        zombie.OpenCut = true;
        if (zombieBleeds.TryGetValue(zombie.Id, out ZombieBleed? current))
        {
            (current.Rate, current.Left) = WeaponEffectRules.Merge(current.Rate, current.Left, rate, seconds);
            current.Attacker = attacker;
            return;
        }

        zombieBleeds[zombie.Id] = new ZombieBleed { Rate = rate, Left = seconds, Attacker = attacker, Pulse = 1f };
    }

    // Bleeding zombies lose a little health every second until the cut closes; the host decides.
    private void TickWounds(float dt)
    {
        if (zombieBleeds.Count == 0)
        {
            return;
        }

        foreach (int id in zombieBleeds.Keys.ToList())
        {
            ZombieBleed bleed = zombieBleeds[id];
            if (!Zombies.TryGetValue(id, out ZombieActor? zombie) || !zombie.Alive || zombie.State == ZombieState.Dormant)
            {
                zombieBleeds.Remove(id);
                continue;
            }

            bleed.Left -= dt;
            bleed.Pulse -= dt;
            if (bleed.Pulse <= 0f)
            {
                bleed.Pulse = 1f;
                bool killed = zombie.TakeHit(bleed.Rate, Vector2.Zero, bleed.Attacker, true);
                BroadcastFx(zombie.Zone, zombie.Position + new Vector2(0f, -14f), FxKind.Blood);
                if (killed)
                {
                    CountLiving("bleedkills");
                    OnZombieKilled(zombie);
                    zombieBleeds.Remove(id);
                    continue;
                }
            }

            if (bleed.Left <= 0f)
            {
                zombie.OpenCut = false;
                zombieBleeds.Remove(id);
            }
        }
    }

    /// <summary>Starts a bleed on a player now and then when a zombie that cuts hits them (host only).</summary>
    public void MaybeBleed(PlayerActor player, ZombieKind kind, float roll)
    {
        if (roll < VitalRules.BleedChance(kind) && !player.Dead)
        {
            BleedPlayer(player, VitalRules.BleedRate, VitalRules.BleedSeconds);
        }
    }

    /// <summary>Makes a player bleed for some seconds, wherever their machine is.</summary>
    public void BleedPlayer(PlayerActor player, float rate, float seconds)
    {
        if (player.IsLocal)
        {
            ApplyLocalBleed(rate, seconds);
        }
        else
        {
            RpcId(player.PeerId, nameof(RpcBleed), rate, seconds);
        }
    }

    private void ApplyLocalBleed(float rate, float seconds)
    {
        if (!Local.Dead)
        {
            PlayOwn("slice", 0.6f);
            Vitals.Bleed(rate, VitalRules.BleedFor(seconds, Skills.Level(SkillKind.Medicine)) * ProjectGoods.BleedFactor(Campaign.HasProject(BaseProjects.DressingStation)));
        }
    }

    // Runs on the machine of the local player: the conditions tick, a bleed hurts and a mend heals.
    private void UpdateVitals(float dt)
    {
        throwCooldown = Math.Max(0f, throwCooldown - dt);
        if (Local.Dead)
        {
            Vitals.Clear();
            return;
        }

        Vitals.CrashScale = SpecialistEffects.CrashFactor(HasSpecialist(Specialist.Scientist));
        bool bleeding = Vitals.Bleeding;
        float change = Vitals.Tick(dt);
        if (bleeding && !Vitals.Bleeding)
        {
            WoundLeftOpen();
        }

        if (change < 0f)
        {
            Local.Damage(-change);
        }
        else if (change > 0f)
        {
            Local.Heal(change * Campaign.HealMultiplier);
        }
    }

    /// <summary>Returns the name of the sound of using a food, drink or medicine from the bag.</summary>
    private static string UseSound(ItemDef def)
        => def.Id switch
        {
            "springwater" or "fizzcola" or "gingerale" or "water" or "cleanwater" or "purified" or "treatedwater" or "soda" or "energydrink" or "tea" or "coffee" or "willowtea" or "hotcocoa" or "gingertea" or "moonshine" or "broth" or "bonebroth" or "campcoffee" or "elderberrycordial" or "fishchowder" => "gulp",
            "aspirin" or "painkillers" or "vitamins" or "salttabs" or "puritabs" or "glucose" or "charcoaltabs" or "rehydration" or "peppermint" => "pills",
            "tourniquet" or "pressuredressing" => "strap",
            "caffeinepills" or "ibuprofen" or "smellingsalts" => "pillshake",
            "coughsyrup" => "coughfit",
            "jamjar" or "picklejar" => "jarpop",
            "gingersnaps" => "snapbite",
            "cordial" => "cordialsip",
            "chamomile" or "ginsengtea" or "mulledcider" or "venisonstew" or "farmersoup" => "kettlesteam",
            _ => def.Kind == ItemKind.Medicine ? "bandage" : "pickup",
        };

    // Eating, drinking or binding something starts or stops conditions of the local player.
    private void ApplyVitalUse(string item)
    {
        if (VitalRules.StopsBleeding(item))
        {
            Vitals.Bind();
        }

        if (item == "smellingsalts")
        {
            Vitals.End(VitalKind.Drowsy);
        }

        bool hot = GearRules.IsHot(item);
        float factor = (hot ? ProjectGoods.HearthFactor(Campaign.HasProject(BaseProjects.HearthRoom)) : 1f) * (GearRules.IsRemedy(item) ? SkillRules.Herbwise(Skills.Level(SkillKind.Medicine)) : 1f);
        foreach (VitalEffect effect in VitalRules.Of(item))
        {
            Vitals.Start(effect with { Seconds = effect.Seconds * factor });
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcThrowWeapon(string id)
    {
        if (IsHost && built)
        {
            HostThrowWeapon(Multiplayer.GetRemoteSenderId(), id);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcBleed(float rate, float seconds)
        => ApplyLocalBleed(Math.Clamp(rate, 0f, 6f), Math.Clamp(seconds, 0f, 30f));

    private sealed record FlyingHit(int TargetId, bool Hostile, float Damage, float At)
    {
        public bool Feral { get; init; }
    }

    private sealed class FlyingWeapon
    {
        public required int Peer { get; init; }

        public required int Zone { get; init; }

        public required ThrowSpec Spec { get; init; }

        public required float Facing { get; init; }

        public required Vector2 Landing { get; set; }

        public required int Marksmanship { get; init; }

        public required List<FlyingHit> Waiting { get; init; }

        public float Age { get; set; }

        public int Struck { get; set; }

        public bool Missed { get; init; }

        public float Arrives { get; init; }
    }

    private sealed class ZombieBleed
    {
        public float Rate { get; set; }

        public float Left { get; set; }

        public float Pulse { get; set; }

        public int Attacker { get; set; }
    }
}
