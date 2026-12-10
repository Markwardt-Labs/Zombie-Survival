namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly float[] ambienceLevels = new float[AmbiencePlan.LayerCount];

    private readonly float[] ambiencePitches = new float[AmbiencePlan.LayerCount];

    private readonly Dictionary<int, float> noticeSounds = [];

    private readonly SeededRandom ambienceRandom = new(System.Environment.TickCount);

    private AmbienceChannel[]? ambience;

    private Vector2 ambienceLast;

    private int ambienceLastZone = -1;

    private float ambienceMoveClock;

    private float thunderTimer = -1f;

    private float accentTimer = -1f;

    private int skyHeard = -1;

    /// <summary>Plays a sound for the local player alone at the same loudness wherever it came from, such as the chime of an achievement.</summary>
    public void PlayCue(string name, float volume = 1f)
    {
        if (Local != null)
        {
            OnCueHeard(name);
            PlaySound(name, Local.Position, Local.Zone, volume, true);
        }
    }

    /// <summary>Plays a sound where something happened on every machine, quieter with distance and silent in other zones. Host only.</summary>
    public void EmitSound(string name, int zone, Vector2 position)
        => BroadcastSound(name, zone, position);

    /// <summary>Plays a cue at the same loudness on every machine (host only).</summary>
    private void BroadcastCue(string name, float volume = 1f)
    {
        PlayCue(name, volume);
        if (HasPeers)
        {
            Rpc(nameof(RpcCue), name, volume);
        }
    }

    /// <summary>Plays a cue on the machine of one player (host only).</summary>
    private void CueTo(int peer, string name, float volume = 1f)
    {
        if (peer == Local.PeerId)
        {
            PlayCue(name, volume);
        }
        else
        {
            RpcId(peer, nameof(RpcCue), name, volume);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcCue(string name, float volume)
    {
        if (built && SoundBank.Has(name))
        {
            PlayCue(name, Math.Clamp(volume, 0f, 1f));
        }
    }

    /// <summary>Plays the growl, hiss or scream a zombie gives when it notices a player: elites growl deep, stalkers hiss. A zombie does not repeat itself for a few seconds.</summary>
    public void OnZombieNotice(ZombieActor zombie)
    {
        string? sound = zombie.Kind == ZombieKind.Stalker ? "hiss" : zombie.Elite ? "growl" : null;
        if (sound == null || (noticeSounds.TryGetValue(zombie.Id, out float last) && playTime - last < 6f))
        {
            return;
        }

        noticeSounds[zombie.Id] = (float)playTime;
        BroadcastSound(sound, zombie.Zone, zombie.Position);
    }

    private void UpdateAmbience(float dt)
    {
        if (Local == null)
        {
            return;
        }

        if (ambience == null)
        {
            ambience = new AmbienceChannel[AmbiencePlan.LayerCount];
            for (int i = 0; i < ambience.Length; i++)
            {
                ambience[i] = new AmbienceChannel((AmbienceLayer)i, this);
            }
        }

        bool moved = ambienceLastZone == Local.Zone && Local.Position.DistanceTo(ambienceLast) > 0.05f;
        ambienceLast = Local.Position;
        ambienceLastZone = Local.Zone;
        ambienceMoveClock = moved ? 0.3f : Math.Max(0f, ambienceMoveClock - dt);
        ZoneInfo zone = City.Zones[Local.Zone];
        bool storm = WorldEventPlan.Rains(eventKind);
        AmbienceScene scene = new(zone.Kind, zone.Access, zone.District, storm, Local.Dead ? RideKind.None : Local.Ride, ambienceMoveClock > 0f, WorldEventPlan.IsWeather(eventKind) ? eventKind : WorldEventKind.None, CrowdNear(), BuildingOf(zone), lighting.Cycle.Hour);
        AmbiencePlan.Fill(scene, ambienceLevels, ambiencePitches);
        float master = GameSettings.Current.MusicVolume;
        foreach (AmbienceChannel channel in ambience)
        {
            channel.Update(dt, ambienceLevels[(int)channel.Layer], ambiencePitches[(int)channel.Layer], master);
        }

        groundWet = WeatherRules.Ease(groundWet, storm ? 1f : 0f, dt);
        groundSnow = WeatherRules.Ease(groundSnow, WeatherRules.SnowCover(eventKind), dt);
        for (int i = 0; i < groundMarks.Length; i++)
        {
            groundMarks[i] = WeatherMarkRules.Ease((WeatherMark)i, groundMarks[i], WeatherMarkRules.Target((WeatherMark)i, eventKind), dt);
        }
        TickThunder(dt, zone.Kind, storm);
        TickSteps(dt, zone, Local, localStride, moved, Local.Sprinting, SkillNoise);
        TickBreath(dt, zone, Local, localStride, Local.Sprinting);
        TickPeerStrides(dt, zone);
        TickAccents(dt, zone, storm);
        TickSky(zone, storm);
    }

    private readonly Dictionary<int, FootprintTrail> trails = [];

    private float groundSnow;

    private readonly float[] groundMarks = new float[WeatherMarkRules.Count];

    /// <summary>Gets how much of a weather's mark lies on the streets now, from zero to one.</summary>
    public float GroundMark(WeatherMark mark)
        => groundMarks[(int)mark];

    /// <summary>Gets how much snow lies on the streets now, from zero to one: a cold snap dusts them and the dusting melts away afterwards.</summary>
    public float GroundSnow => groundSnow;

    private readonly Stride localStride = new();

    private readonly Dictionary<int, Stride> strides = [];

    /// <summary>Gets the footprint trail of the zone the local player is in, or none before the first print.</summary>
    public FootprintTrail? Trail => trails.GetValueOrDefault(Local.Zone) is { } trail && GodotObject.IsInstanceValid(trail) ? trail : null;

    // A step leaves a flat print of what is under the foot: blood from a stain stepped in, snow, mud, wet paving or dust by weather.
    private void LeavePrint(ZoneInfo zone, PlayerActor walker, Stride stride)
    {
        Node2D holder = HoldParent(zone.Id);
        stride.BloodOnBoots = FootprintRules.Carry(stride.BloodOnBoots, BurstEffect.StainNear(holder, walker.Position));
        PrintSurface surface = FootprintRules.Choose(zone.Kind == ZoneKind.Street, eventKind, zone.District, stride.BloodOnBoots, groundSnow);
        if (surface == PrintSurface.None)
        {
            return;
        }

        if (!trails.TryGetValue(zone.Id, out FootprintTrail? trail) || !GodotObject.IsInstanceValid(trail))
        {
            trail = new FootprintTrail();
            holder.AddChild(trail);
            trails[zone.Id] = trail;
        }

        stride.LeftFoot = !stride.LeftFoot;
        trail.Add(walker.Position, stride.LeftFoot, walker.FacingRight, surface, stride.BloodOnBoots);
    }

    // In a cold snap a player's breath shows in the air outdoors: a few tiny grains ahead of the mouth, never a glow. Every player in the zone shows it, from their own sprint or walk.
    private void TickBreath(float dt, ZoneInfo zone, PlayerActor who, Stride stride, bool sprinting)
    {
        float every = WeatherRules.BreathSeconds(eventKind, zone.Kind == ZoneKind.Street, sprinting);
        if (every <= 0f || who.Dead || who.IsHiding)
        {
            stride.BreathTimer = 0f;
            return;
        }

        stride.BreathTimer -= dt;
        if (stride.BreathTimer > 0f)
        {
            return;
        }

        stride.BreathTimer = every;
        Vector2 mouth = who.Position + new Vector2(who.FacingRight ? 6f : -6f, -31f);
        SpawnFxLocal(who.Zone, mouth, FxKind.Breath, who.FacingRight);
    }

    // A car rolling over mud, wet paving, snow or dust draws its twin tracks behind it, a length every tenth of a second; dry asphalt keeps none.
    private void LeaveTires(ZoneInfo zone, PlayerActor driver, Stride stride, float dt)
    {
        stride.TireTimer -= dt;
        if (stride.TireTimer > 0f)
        {
            return;
        }

        stride.TireTimer = 0.1f;
        PrintSurface surface = FootprintRules.Choose(zone.Kind == ZoneKind.Street, eventKind, zone.District, 0, groundSnow);
        if (surface == PrintSurface.None)
        {
            return;
        }

        Node2D holder = HoldParent(zone.Id);
        if (!trails.TryGetValue(zone.Id, out FootprintTrail? trail) || !GodotObject.IsInstanceValid(trail))
        {
            trail = new FootprintTrail();
            holder.AddChild(trail);
            trails[zone.Id] = trail;
        }

        trail.AddTire(driver.Position + new Vector2(driver.FacingRight ? -14f : 14f, 0f), driver.FacingRight, surface);
    }

    private void TickSteps(float dt, ZoneInfo zone, PlayerActor who, Stride stride, bool moved, bool running, float noise)
    {
        if (moved && who.Ride is RideKind.Car or RideKind.UpgradedCar && !who.Dead)
        {
            LeaveTires(zone, who, stride, dt);
        }

        if (!moved || who.Dead || who.IsHiding || who.Ride != RideKind.None)
        {
            stride.StepTimer = 0f;
            return;
        }

        stride.StepTimer -= dt;
        if (stride.StepTimer > 0f)
        {
            return;
        }

        stride.StepTimer = running ? AccentPlan.RunStep : AccentPlan.WalkStep;
        string step = AccentPlan.Step(zone.Kind, zone.Access, zone.District, zone.IsRoom ? zone.RoomType : null, eventKind);
        PlaySound(step, who.Position, who.Zone, AccentPlan.StepVolume(running, noise));
        LeavePrint(zone, who, stride);
        if (AccentPlan.StepDust(running, step, WorldEventPlan.Rains(eventKind)))
        {
            SpawnFxLocal(who.Zone, who.Position + new Vector2(who.FacingRight ? -4f : 4f, -1f), FxKind.Puff);
        }

        stride.Steps++;
        if (AccentPlan.StepKick(step, running, who.Crouched, stride.Steps) is { } kick)
        {
            SpawnFxLocal(who.Zone, who.Position + new Vector2(who.FacingRight ? -3f : 3f, -1f), kick);
        }
    }

    // The other players in the zone of the local player walk, leave prints, kick up dust and breathe in the cold exactly as the local player does; their stride is read from the position and clip their machine sent.
    private void TickPeerStrides(float dt, ZoneInfo zone)
    {
        foreach (PlayerActor peer in Players.Values)
        {
            if (peer.IsLocal)
            {
                continue;
            }

            if (!strides.TryGetValue(peer.PeerId, out Stride? stride))
            {
                stride = new Stride { Last = peer.Position, Zone = peer.Zone };
                strides[peer.PeerId] = stride;
            }

            bool moved = stride.Zone == peer.Zone && peer.Position.DistanceTo(stride.Last) > 0.05f;
            stride.Last = peer.Position;
            stride.Zone = peer.Zone;
            // A client only draws what it watches; the host also lays the marks of floors it is not on, which its save keeps.
            if (peer.Zone != Local.Zone && !IsHost)
            {
                stride.StepTimer = 0f;
                continue;
            }

            bool running = peer.Clip == AnimClip.Run;
            TickSteps(dt, City.Zones[peer.Zone], peer, stride, moved && peer.Clip is AnimClip.Walk or AnimClip.Run, running, 1f);
            TickBreath(dt, zone, peer, stride, running);
        }
    }

    private sealed class Stride
    {
        public Vector2 Last { get; set; }

        public int Zone { get; set; } = -1;

        public float StepTimer { get; set; }

        public float BreathTimer { get; set; }

        public float TireTimer { get; set; }

        public int BloodOnBoots { get; set; }

        public bool LeftFoot { get; set; }

        public int Steps { get; set; }
    }

    // A thing that crosses the sky is heard once as it comes, by whoever stands under the open sky.
    private void TickSky(ZoneInfo zone, bool storm)
    {
        if (storm || Local.Dead || zone.Kind is not (ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof))
        {
            return;
        }

        if (SkyHappenings.At(Seed, DayNumber, lighting.Cycle.Hour, zone.District) is not { } passing || passing.Key == skyHeard || passing.Elapsed > 6f)
        {
            return;
        }

        skyHeard = passing.Key;
        if (SkyHappenings.SoundOf(passing.Kind) is { } sound)
        {
            PlayCue(sound, 0.4f);
        }
    }

    private void TickAccents(float dt, ZoneInfo zone, bool storm)
    {
        if (Local.Dead)
        {
            return;
        }

        if (accentTimer < 0f)
        {
            accentTimer = AccentPlan.NextAccent(ambienceRandom.Range(0f, 1f));
        }

        accentTimer -= dt;
        if (accentTimer > 0f)
        {
            return;
        }

        accentTimer = AccentPlan.NextAccent(ambienceRandom.Range(0f, 1f));
        float accentRoll = ambienceRandom.Range(0f, 1f);
        string? weather = AccentPlan.WeatherAccent(eventKind, zone.Kind, zone.District, lighting.Cycle.Hour, accentRoll);
        if (weather == null && PlayThing(zone))
        {
            return;
        }

        string? accent = weather ?? PlaceAccent(zone, storm) ?? AccentPlan.Accent(zone.Kind, zone.Access, zone.District, lighting.Cycle.Hour, storm, ambienceRandom.Range(0f, 1f));
        if (accent != null)
        {
            PlaySound(accent, Local.Position, Local.Zone, AccentPlan.AccentVolume(zone.Kind), true);
        }
    }

    private BuildingType BuildingOf(ZoneInfo zone)
        => zone.IsRoom && zone.BuildingId >= 0 && zone.BuildingId < City.Buildings.Count ? City.Buildings[zone.BuildingId].Type : BuildingType.House;

    // A clock, a tap, a vent on a roof: the accent comes from the thing itself and fades with the way to it.
    private bool PlayThing(ZoneInfo zone)
    {
        if ((!zone.IsRoom && !zone.IsRoof) || ambienceRandom.Range(0f, 1f) >= PlaceSounds.FromThings)
        {
            return false;
        }

        if (PlaceSounds.Near(PlaceSounds.Sources(zone, EnsureView(zone.Id).Fittings, prop => PropSpot(zone.Id, prop) == null), Local.Position, ambienceRandom.Range(0f, 1f)) is not { } thing)
        {
            return false;
        }

        PlaySound(thing.Name, thing.At, zone.Id, AccentPlan.ThingVolume);
        return true;
    }

    // A building or a tunnel with nothing near that sounds has a voice of its own; in a storm rooms keep to the gusts.
    private string? PlaceAccent(ZoneInfo zone, bool storm)
        => zone.Kind switch
        {
            ZoneKind.Room when !storm => PlaceSounds.Of(BuildingOf(zone), ambienceRandom.Range(0f, 1f)),
            ZoneKind.Tunnel => PlaceSounds.Tunnel(zone.Access, ambienceRandom.Range(0f, 1f)),
            _ => null,
        };

    private void TickThunder(float dt, ZoneKind kind, bool storm)
    {
        if (!storm || Local.Dead)
        {
            thunderTimer = -1f;
            return;
        }

        if (thunderTimer < 0f)
        {
            thunderTimer = ambienceRandom.Range(4f, 10f);
        }

        thunderTimer -= dt;
        if (thunderTimer <= 0f)
        {
            bool thunderstorm = eventKind == WorldEventKind.Thunderstorm;
            thunderTimer = thunderstorm ? ambienceRandom.Range(5f, 16f) : ambienceRandom.Range(12f, 35f);
            if (thunderstorm && kind is ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof)
            {
                lightningFlash = 0.2f;
                lightningCount++;
                boltVariant = (int)(FigureMath.Hash(Seed, lightningCount, 5) * SkyBoltArt.Variants);
                boltPlace = FigureMath.Hash(Seed, lightningCount, 6);
            }
            float volume = kind switch { ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof => 0.8f, ZoneKind.Room => 0.4f, _ => 0.15f };
            PlayCue(ambienceRandom.Int(0, 3) switch { 0 => "thunder", 1 => "thunder_b", _ => "thunder_c" }, volume);
        }
    }

    /// <summary>Returns the weather over a figure in a zone: none under a roof or underground.</summary>
    public WorldEventKind SkyOver(int zone)
        => City.Zones[zone].IsOutdoors ? ActiveEvent : WorldEventKind.None;
}
