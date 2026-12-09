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

    private float stepTimer;

    private float accentTimer = -1f;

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
        AmbienceScene scene = new(zone.Kind, zone.Access, zone.District, storm, Local.Dead ? RideKind.None : Local.Ride, ambienceMoveClock > 0f, WorldEventPlan.IsWeather(eventKind) ? eventKind : WorldEventKind.None);
        AmbiencePlan.Fill(scene, ambienceLevels, ambiencePitches);
        float master = GameSettings.Current.MusicVolume;
        foreach (AmbienceChannel channel in ambience)
        {
            channel.Update(dt, ambienceLevels[(int)channel.Layer], ambiencePitches[(int)channel.Layer], master);
        }

        TickThunder(dt, zone.Kind, storm);
        TickSteps(dt, zone, moved);
        TickBreath(dt, zone);
        TickAccents(dt, zone, storm);
    }

    private readonly Dictionary<int, FootprintTrail> trails = [];

    private int bloodOnBoots;

    private bool leftFoot;

    /// <summary>Gets the footprint trail of the local player in the zone they are in, or none before the first print.</summary>
    public FootprintTrail? Trail => trails.GetValueOrDefault(Local.Zone) is { } trail && GodotObject.IsInstanceValid(trail) ? trail : null;

    // A step leaves a flat print of what is under the foot: blood from a stain stepped in, snow, mud, wet paving or dust by weather.
    private void LeavePrint(ZoneInfo zone)
    {
        Node2D holder = EntityParent(zone.Id);
        bloodOnBoots = FootprintRules.Carry(bloodOnBoots, BurstEffect.StainNear(holder, Local.Position));
        PrintSurface surface = FootprintRules.Choose(zone.Kind == ZoneKind.Street, eventKind, zone.District, bloodOnBoots);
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

        leftFoot = !leftFoot;
        trail.Add(Local.Position, leftFoot, Local.FacingRight, surface, bloodOnBoots);
    }

    private float breathTimer;

    // In a cold snap the player's breath shows in the air outdoors: a few tiny grains ahead of the mouth, never a glow.
    private void TickBreath(float dt, ZoneInfo zone)
    {
        float every = WeatherRules.BreathSeconds(eventKind, zone.Kind == ZoneKind.Street, Local.Sprinting);
        if (every <= 0f || Local.Dead || Local.IsHiding)
        {
            breathTimer = 0f;
            return;
        }

        breathTimer -= dt;
        if (breathTimer > 0f)
        {
            return;
        }

        breathTimer = every;
        Vector2 mouth = Local.Position + new Vector2(Local.FacingRight ? 6f : -6f, -31f);
        SpawnFxLocal(Local.Zone, mouth, FxKind.Breath);
    }

    private void TickSteps(float dt, ZoneInfo zone, bool moved)
    {
        if (!moved || Local.Dead || Local.IsHiding || Local.Ride != RideKind.None)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer -= dt;
        if (stepTimer > 0f)
        {
            return;
        }

        bool running = Local.Sprinting;
        stepTimer = running ? AccentPlan.RunStep : AccentPlan.WalkStep;
        string step = AccentPlan.Step(zone.Kind, zone.Access, zone.District, zone.IsRoom ? zone.RoomType : null, eventKind);
        PlaySound(step, Local.Position, Local.Zone, AccentPlan.StepVolume(running, SkillNoise));
        LeavePrint(zone);
        if (AccentPlan.StepDust(running, step, WorldEventPlan.Rains(eventKind)))
        {
            SpawnFxLocal(Local.Zone, Local.Position + new Vector2(Local.FacingRight ? -4f : 4f, -1f), FxKind.Puff);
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
        string? accent = AccentPlan.WeatherAccent(eventKind, zone.Kind, zone.District, lighting.Cycle.Hour, accentRoll) ?? AccentPlan.Accent(zone.Kind, zone.Access, zone.District, lighting.Cycle.Hour, storm, ambienceRandom.Range(0f, 1f));
        if (accent != null)
        {
            PlaySound(accent, Local.Position, Local.Zone, AccentPlan.AccentVolume(zone.Kind), true);
        }
    }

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
}
