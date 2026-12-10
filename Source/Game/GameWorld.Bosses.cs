namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<(int Zone, Vector2 Spot, float Left, float Damage)> bricks = [];

    /// <summary>Gets how many thrown bricks are still in the air (host only).</summary>
    public int BricksInFlight => bricks.Count;

    /// <summary>Lets a pitcher throw a brick at a spot: every machine sees it fly, and a player standing on the spot when it lands is hurt, so one who runs on in time is not (host only).</summary>
    public void HostThrowBrick(ZombieActor pitcher, Vector2 target, float damage)
    {
        Vector2 spot = ZombieTellRules.BrickLanding(pitcher.Position, target, pitcher.Stats.Standoff);
        int seed = spawnRandom.Int(1, 1000000);
        ShowDebris(pitcher.Zone, pitcher.Position, spot, ZombieTellRules.BrickFlight, seed);
        if (HasPeers)
        {
            Rpc(nameof(RpcDebris), pitcher.Zone, pitcher.Position, spot, ZombieTellRules.BrickFlight, seed);
        }

        bricks.Add((pitcher.Zone, spot, ZombieTellRules.BrickFlight, damage));
        BroadcastSound("brickthrow", pitcher.Zone, pitcher.Position);
    }

    private void ShowDebris(int zone, Vector2 from, Vector2 to, float seconds, int seed)
    {
        if (zone == Local.Zone)
        {
            EntityParent(zone).AddChild(new ThrownDebris(from, to, seconds, seed));
        }
    }

    private void TickBricks(float dt)
    {
        for (int i = bricks.Count - 1; i >= 0; i--)
        {
            (int zone, Vector2 spot, float left, float damage) = bricks[i];
            left -= dt;
            if (left > 0f)
            {
                bricks[i] = (zone, spot, left, damage);
                continue;
            }

            bricks.RemoveAt(i);
            BroadcastSound("brickland", zone, spot);
            BroadcastFx(zone, spot + new Vector2(0f, -4f), FxKind.Dust);
            BroadcastFx(zone, spot + new Vector2(0f, -2f), FxKind.Wood);
            foreach (PlayerActor player in PlayersInZone(zone).Where(p => !p.Dead).ToList())
            {
                Vector2 delta = player.Position - spot;
                float distance = MathF.Sqrt((delta.X * delta.X) + (delta.Y * delta.Y * 4f));
                float hurt = ZombieTellRules.BrickDamage(damage, distance);
                if (hurt > 0f)
                {
                    HurtPlayer(player, hurt, delta.X >= 0f ? 1f : -1f);
                }
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDebris(int zone, Vector2 from, Vector2 to, float seconds, int seed)
    {
        if (built && zone >= 0 && zone < City.Zones.Count)
        {
            ShowDebris(zone, from, to, seconds, seed);
        }
    }

    /// <summary>Rings the hand bell of a bellringer: the sound goes out and the idle dead within the reach of the ring turn and walk to the bell (host only).</summary>
    public void RingBell(ZombieActor ringer)
    {
        BroadcastSound("bellring", ringer.Zone, ringer.Position);
        LureZombies(ringer.Zone, ringer.Position, ZombieTellRules.RingRadius * WeatherRules.NoiseFactor(eventKind), ringer.Position, ZombieTellRules.RingLureSeconds);
    }

    /// <summary>Plays the crackle of a shroud's plastic sheeting for the players near it (host only).</summary>
    public void Rustle(ZombieActor shroud)
    {
        if (PlayersInZone(shroud.Zone).Any(p => !p.Dead && p.Position.DistanceTo(shroud.Position) < 420f))
        {
            BroadcastSound("plasticrustle", shroud.Zone, shroud.Position);
        }
    }

    /// <summary>Plays a sound that goes with a zombie as it walks (the welder's torch, the drip of an orderly's stand) for the players near it (host only).</summary>
    public void WalkNoise(ZombieActor zombie, string sound, float range)
    {
        if (PlayersInZone(zombie.Zone).Any(p => !p.Dead && p.Position.DistanceTo(zombie.Position) < range))
        {
            BroadcastSound(sound, zombie.Zone, zombie.Position);
        }
    }

    /// <summary>Plays the scraping of a gnawer buried in rubble when a player is near enough to hear it, and shakes a little dust off the heap (host only).</summary>
    public void Scrape(ZombieActor gnawer)
    {
        if (!PlayersInZone(gnawer.Zone).Any(p => !p.Dead && p.Position.DistanceTo(gnawer.Position) < ZombieTellRules.ScrapeRange))
        {
            return;
        }

        BroadcastSound("gnawscrape", gnawer.Zone, gnawer.Position);
        BroadcastFx(gnawer.Zone, gnawer.Position + new Vector2(0f, -6f), FxKind.Dust);
    }

    /// <summary>A gnawer bursts out of its rubble: a cloud of dust and the crack of falling stone.</summary>
    public void GnawerBurst(ZombieActor gnawer)
    {
        BroadcastSound("gnawburst", gnawer.Zone, gnawer.Position);
        BroadcastFx(gnawer.Zone, gnawer.Position + new Vector2(-8f, -6f), FxKind.Dust);
        BroadcastFx(gnawer.Zone, gnawer.Position + new Vector2(8f, -6f), FxKind.Dust);
        BroadcastFx(gnawer.Zone, gnawer.Position + new Vector2(0f, -10f), FxKind.Wood);
    }

    /// <summary>Plays the sound that goes with the gathering of a heavy blow, for the kinds that have one (host only).</summary>
    public void WindupSound(ZombieKind kind, int zone, Vector2 position)
    {
        string? name = ZombieTellRules.WindupSound(kind);
        if (name != null)
        {
            BroadcastSound(name, zone, position);
        }
    }

    /// <summary>Returns whether a spot of a zone is in flames: inside a burning molotov patch or a patch of fire a burned zombie left (host only).</summary>
    public bool OnFire(int zone, Vector2 position)
    {
        if (patches.Count > 0 && patches.Any(p => p.Zone == zone && p.Kind == GadgetRules.ThrowMolotov && p.Left > 0f && p.Position.DistanceTo(position) < GadgetRules.FireRadius))
        {
            return true;
        }

        if (HazardPlan.Spills.Any(s => s.Zone == zone && StreetHazards.Burning.ContainsKey(s.Id) && StreetHazardRules.InSpill(s.Position, s.Radius, position, 5f)))
        {
            return true;
        }

        return hazards.Count > 0 && hazards.Any(h => IsInstanceValid(h) && h.Kind == HazardKind.Fire && h.Zone == zone && h.Contains(position));
    }

    private double crowdCheckedAt = -10.0;

    private int crowdCount;

    /// <summary>Returns how many of the dead stand awake within <see cref="AmbiencePlan.CrowdRadius"/> of the local player, counted twice a second, for the murmur of a crowd.</summary>
    private int CrowdNear()
    {
        double now = Time.GetTicksMsec() / 1000.0;
        if (now - crowdCheckedAt < 0.5)
        {
            return crowdCount;
        }

        crowdCheckedAt = now;
        crowdCount = Local.Dead ? 0 : Zombies.Values.Count(z => z.Zone == Local.Zone && z.Targetable && z.State != ZombieState.Rising && z.Position.DistanceTo(Local.Position) < AmbiencePlan.CrowdRadius);
        return crowdCount;
    }
}
