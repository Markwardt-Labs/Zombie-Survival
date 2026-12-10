namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    private readonly Dictionary<int, IndoorHazard> indoorById = [];

    private readonly Dictionary<int, List<IndoorHazard>> indoorByZone = [];

    // Who stands on which hazard now, so walking into a hole counts once, and how long a player has dawdled on cracked boards.
    private readonly HashSet<(bool Zombie, int Who, int Hazard)> indoorOn = [];

    private readonly Dictionary<(int Peer, int Hazard), float> indoorDwell = [];

    private float indoorClock;

    private static readonly float indoorStep = 0.1f;

    /// <summary>Gets the rotten floors and sagging ceilings of the city, the same on every machine.</summary>
    public IReadOnlyList<IndoorHazard> IndoorHazardList { get; private set; } = [];

    /// <summary>Gets which of them have cracked, are falling or are gone.</summary>
    public IndoorHazardState IndoorHazards { get; } = new();

    /// <summary>Returns the indoor hazards of a floor.</summary>
    public IReadOnlyList<IndoorHazard> IndoorHazardsOf(int zone)
        => indoorByZone.TryGetValue(zone, out List<IndoorHazard>? here) ? here : [];

    /// <summary>Returns whether the hazards of a building are still there: the base and its outposts have been repaired.</summary>
    public bool IndoorHazardIn(int building)
        => building != Campaign.Base && !Campaign.Outposts.Contains(building);

    /// <summary>Returns whether a spot is on rotten boards or the hole they left, which party members, dogs and pets will not step onto.</summary>
    public bool OnSoftFloor(int zone, Vector2 position)
        => SoftFloorOf(zone) is { } boards && IndoorHazardRules.Covers(boards, position);

    /// <summary>Returns where a follower heads for to reach a point of a zone without treading on rotten boards.</summary>
    public Vector2 RoundSoftFloor(int zone, Vector2 from, Vector2 goal)
        => SoftFloorOf(zone) is { } boards ? IndoorHazardRules.Round(boards, from, goal) : goal;

    // A floor has at most one stretch of rotten boards.
    private IndoorHazard? SoftFloorOf(int zone)
    {
        foreach (IndoorHazard hazard in IndoorHazardsOf(zone))
        {
            if (hazard.Kind == IndoorHazardKind.Floor && IndoorHazardIn(hazard.Building))
            {
                return hazard;
            }
        }

        return null;
    }

    // Runs after the room scenes, so nothing is planned under a piece that stands on the floor.
    private void InitIndoorHazards()
    {
        HashSet<int> excluded = [.. Encounters.Select(e => e.Id), .. SpecialistEncounters.Select(e => e.Building), .. Safehouses.Select(p => p.Building), .. Secrets.Select(s => s.Building), .. Places.Select(p => p.Building)];
        IndoorHazardList = IndoorHazardPlanner.Plan(City, excluded);
        indoorById.Clear();
        indoorByZone.Clear();
        foreach (IndoorHazard hazard in IndoorHazardList)
        {
            indoorById[hazard.Id] = hazard;
            if (!indoorByZone.TryGetValue(hazard.Zone, out List<IndoorHazard>? here))
            {
                indoorByZone[hazard.Zone] = here = [];
            }

            here.Add(hazard);
        }
    }

    private void UpdateIndoorHazards(float dt)
    {
        IReadOnlyList<int> landed = IndoorHazards.Advance(dt);
        if (IsHost)
        {
            foreach (int id in landed)
            {
                if (indoorById.TryGetValue(id, out IndoorHazard? ceiling))
                {
                    LandCeiling(ceiling);
                }
            }

            indoorClock -= dt;
            if (indoorClock <= 0f)
            {
                indoorClock = indoorStep;
                TickIndoorTouches(indoorStep);
            }
        }

        NoticeIndoorHazards();
    }

    /// <summary>A loud noise (host only): it frightens the wild dogs of a street and shakes loose any sagging ceiling near it indoors.</summary>
    public void LoudNoise(int zone, Vector2 at, float noise)
    {
        ScareFerals(zone, at, noise);
        JarCeilings(zone, at, noise);
    }

    private void JarCeilings(int zone, Vector2 at, float noise)
    {
        if (!IsHost)
        {
            return;
        }

        foreach (IndoorHazard ceiling in IndoorHazardsOf(zone))
        {
            if (ceiling.Kind == IndoorHazardKind.Ceiling && IndoorHazards.Stage(ceiling.Id) == IndoorHazardStage.Whole && IndoorHazardIn(ceiling.Building) && IndoorHazardRules.Jars(ceiling.Position, at, noise))
            {
                SetIndoorStage(ceiling, IndoorHazardStage.Falling, IndoorHazardRules.FallSeconds);
                BroadcastSound("plastercreak", zone, ceiling.Position);
                BroadcastFx(zone, ceiling.Position + new Vector2(0f, -4f), FxKind.Dust);
            }
        }
    }

    private void SetIndoorStage(IndoorHazard hazard, IndoorHazardStage stage, float seconds = 0f)
    {
        IndoorHazards.Set(hazard.Id, stage, seconds);
        if (HasPeers)
        {
            Rpc(nameof(RpcIndoorHazard), hazard.Id, (int)stage, seconds);
        }
    }

    private void TickIndoorTouches(float dt)
    {
        foreach (int zone in Players.Values.Select(p => p.Zone).Distinct().ToList())
        {
            foreach (IndoorHazard hazard in IndoorHazardsOf(zone))
            {
                if (hazard.Kind != IndoorHazardKind.Floor || !IndoorHazardIn(hazard.Building))
                {
                    continue;
                }

                foreach (PlayerActor player in PlayersInZone(zone).ToList())
                {
                    PlayerOnBoards(hazard, player, dt);
                }

                foreach (ZombieActor zombie in ZombiesInZone(zone).ToList())
                {
                    ZombieOnBoards(hazard, zombie);
                }
            }
        }
    }

    private void PlayerOnBoards(IndoorHazard hazard, PlayerActor player, float dt)
    {
        (bool, int, int) key = (false, player.PeerId, hazard.Id);
        if (player.Dead || player.IsHiding || !IndoorHazardRules.Covers(hazard, player.Position))
        {
            indoorOn.Remove(key);
            indoorDwell.Remove((player.PeerId, hazard.Id));
            return;
        }

        bool entered = indoorOn.Add(key);
        bool running = player.Clip == AnimClip.Run;
        IndoorHazardStage stage = IndoorHazards.Stage(hazard.Id);
        if (player.Crouched)
        {
            indoorDwell.Remove((player.PeerId, hazard.Id));
            return;
        }

        if (stage == IndoorHazardStage.Sprung)
        {
            if (entered)
            {
                SlowPlayer(player, IndoorHazardRules.StumbleSeconds);
                BroadcastSound("floorcreak", hazard.Zone, hazard.Position);
            }

            return;
        }

        bool cracked = stage == IndoorHazardStage.Cracked;
        float dwell = indoorDwell.GetValueOrDefault((player.PeerId, hazard.Id)) + (cracked ? dt : 0f);
        indoorDwell[(player.PeerId, hazard.Id)] = dwell;
        if (IndoorHazardRules.Breaks(cracked, dwell, false, running))
        {
            BreakBoards(hazard);
            HurtPlayer(player, IndoorHazardRules.FloorDamage, 0f);
            SlowPlayer(player, IndoorHazardRules.SprainSeconds);
        }
        else if (!cracked)
        {
            SetIndoorStage(hazard, IndoorHazardStage.Cracked);
            BroadcastSound("floorcreak", hazard.Zone, hazard.Position);
            BroadcastFx(hazard.Zone, hazard.Position, FxKind.Dust);
            LureZombies(hazard.Zone, hazard.Position, IndoorHazardRules.CreakRadius, hazard.Position, 4f);
        }
        else if (entered)
        {
            BroadcastSound("floorcreak", hazard.Zone, hazard.Position);
        }
    }

    // Only the dead that are after somebody (or after a noise) come down hard enough to go through: the idle ones shuffle round the soft spot.
    private void ZombieOnBoards(IndoorHazard hazard, ZombieActor zombie)
    {
        (bool, int, int) key = (true, zombie.Id, hazard.Id);
        if (zombie.State is ZombieState.Dead or ZombieState.Dormant or ZombieState.Rising || zombie.Kind == ZombieKind.HiveMother || !IndoorHazardRules.Covers(hazard, zombie.Position))
        {
            indoorOn.Remove(key);
            return;
        }

        if ((zombie.State != ZombieState.Chase && !zombie.Lured) || !indoorOn.Add(key))
        {
            return;
        }

        bool whole = IndoorHazards.Stage(hazard.Id) != IndoorHazardStage.Sprung;
        if (whole)
        {
            BreakBoards(hazard);
        }
        else
        {
            BroadcastSound("floorcreak", hazard.Zone, hazard.Position);
        }

        zombie.Position = hazard.Position;
        zombie.Sink(whole ? IndoorHazardRules.FloorHoldSeconds : IndoorHazardRules.HoleHoldSeconds);
        if (whole && zombie.TakeHit(IndoorHazardRules.FloorZombieDamage, Vector2.Zero, -1))
        {
            OnZombieKilled(zombie);
        }
    }

    private void BreakBoards(IndoorHazard hazard)
    {
        SetIndoorStage(hazard, IndoorHazardStage.Sprung);
        BroadcastSound("floorcrash", hazard.Zone, hazard.Position);
        BroadcastFx(hazard.Zone, hazard.Position + new Vector2(-8f, -4f), FxKind.Wood);
        BroadcastFx(hazard.Zone, hazard.Position + new Vector2(10f, -2f), FxKind.Wood);
        BroadcastFx(hazard.Zone, hazard.Position, FxKind.Dust);
        LureZombies(hazard.Zone, hazard.Position, IndoorHazardRules.CrashRadius, hazard.Position, 8f);
        JarCeilings(hazard.Zone, hazard.Position, IndoorHazardRules.CrashRadius);
    }

    private void LandCeiling(IndoorHazard ceiling)
    {
        SetIndoorStage(ceiling, IndoorHazardStage.Sprung);
        BroadcastSound("plasterfall", ceiling.Zone, ceiling.Position);
        for (int i = -1; i <= 1; i++)
        {
            BroadcastFx(ceiling.Zone, ceiling.Position + new Vector2(i * 22f, -3f), FxKind.Dust);
        }

        BroadcastFx(ceiling.Zone, ceiling.Position + new Vector2(0f, -10f), FxKind.Wood);
        LureZombies(ceiling.Zone, ceiling.Position, IndoorHazardRules.FallRadius, ceiling.Position, 8f);
        foreach (PlayerActor player in PlayersInZone(ceiling.Zone).ToList())
        {
            if (!player.Dead && IndoorHazardRules.Covers(ceiling, player.Position, 4f))
            {
                HurtPlayer(player, IndoorHazardRules.CeilingDamage, 0f);
                SlowPlayer(player, IndoorHazardRules.BuriedSeconds);
            }
        }

        // Whoever came along is under it too; one who lies downed is spared, or the fall would lose them for good.
        foreach (PartyActor member in PartyInZone(ceiling.Zone).ToList())
        {
            if (!member.Down && !member.Dead && IndoorHazardRules.Covers(ceiling, member.Position, 4f))
            {
                HurtParty(member, IndoorHazardRules.CeilingDamage, 0f);
            }
        }

        HarmLiving(ceiling.Zone, position => IndoorHazardRules.Covers(ceiling, position, 4f), IndoorHazardRules.CeilingDamage, -1);
        foreach (ZombieActor zombie in ZombiesInZone(ceiling.Zone).ToList())
        {
            if (zombie.State is ZombieState.Dead or ZombieState.Dormant || !IndoorHazardRules.Covers(ceiling, zombie.Position, 4f))
            {
                continue;
            }

            zombie.Sink(IndoorHazardRules.BuriedSeconds);
            if (zombie.TakeHit(IndoorHazardRules.CeilingZombieDamage, Vector2.Zero, -1))
            {
                OnZombieKilled(zombie);
            }
        }
    }

    // The first good look at each kind is spoken aloud, and unlocks its hint.
    private void NoticeIndoorHazards()
    {
        if (Local.Dead || Local.IsHiding || !load.IsDone || (Discoveries.Has(DiscoveryFlag.RottenFloor) && Discoveries.Has(DiscoveryFlag.SaggingCeiling)))
        {
            return;
        }

        foreach (IndoorHazard hazard in IndoorHazardsOf(Local.Zone))
        {
            bool floor = hazard.Kind == IndoorHazardKind.Floor;
            DiscoveryFlag flag = floor ? DiscoveryFlag.RottenFloor : DiscoveryFlag.SaggingCeiling;
            if (!Discoveries.Has(flag) && IndoorHazardIn(hazard.Building) && IndoorHazards.Stage(hazard.Id) == IndoorHazardStage.Whole && hazard.Position.DistanceTo(Local.Position) < IndoorHazardRules.SightRange
                && (!views.TryGetValue(hazard.Zone, out ZoneView? view) || view.Sees(hazard.Position)))
            {
                Remark(flag, floor ? "Those boards are soft. Creep over, or go round." : "That ceiling's about to come down. Quiet, now.");
                return;
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcIndoorHazard(int id, int stage, float seconds)
    {
        if (built && Enum.IsDefined((IndoorHazardStage)(byte)stage))
        {
            IndoorHazards.Set(id, (IndoorHazardStage)(byte)stage, seconds);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcIndoorHazards(string json)
    {
        if (built && JsonSerializer.Deserialize<IndoorHazardData>(json) is { } data)
        {
            IndoorHazards.Load(data);
        }
    }
}
