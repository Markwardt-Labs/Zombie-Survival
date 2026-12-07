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

    private float coughTimer = -1f;

    private bool wasInfected;

    /// <summary>Plays a sound for the local player alone at the same loudness wherever it came from, such as a chime for a banner.</summary>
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

    /// <summary>Plays the cue of a banner on every machine (host only).</summary>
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
        bool storm = eventKind == WorldEventKind.Storm;
        AmbienceScene scene = new(zone.Kind, zone.Access, zone.District, storm, Local.Dead ? RideKind.None : Local.Ride, ambienceMoveClock > 0f);
        AmbiencePlan.Fill(scene, ambienceLevels, ambiencePitches);
        float master = GameSettings.Current.MusicVolume;
        foreach (AmbienceChannel channel in ambience)
        {
            channel.Update(dt, ambienceLevels[(int)channel.Layer], ambiencePitches[(int)channel.Layer], master);
        }

        TickThunder(dt, zone.Kind, storm);
        TickCough(dt);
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
            thunderTimer = ambienceRandom.Range(12f, 35f);
            float volume = kind switch { ZoneKind.Street or ZoneKind.Yard => 0.8f, ZoneKind.Room => 0.4f, _ => 0.15f };
            PlayCue("thunder", volume);
        }
    }

    private void TickCough(float dt)
    {
        bool infected = Illness.Infected && !Local.Dead;
        if (infected && !wasInfected)
        {
            PlayCue("cough", 0.7f);
            coughTimer = ambienceRandom.Range(20f, 40f);
        }

        wasInfected = infected;
        if (!infected)
        {
            return;
        }

        coughTimer -= dt;
        if (coughTimer <= 0f)
        {
            coughTimer = ambienceRandom.Range(20f, 45f);
            PlayCue("cough", 0.6f);
        }
    }
}
