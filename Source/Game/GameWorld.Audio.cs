namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<AudioStreamPlayer> soundPool = [];

    private AudioStreamPlayer? calmMusic;

    private AudioStreamPlayer? dangerMusic;

    private int soundIndex;

    private float dangerLevel;

    /// <summary>Plays a sound effect, quieter the farther it is from the local player and silent from another zone.</summary>
    public void PlaySound(string name, Vector2 position, int zone, float volume = 1f, bool global = false)
    {
        if (Local == null || (!global && zone != Local.Zone))
        {
            return;
        }

        float distance = global ? 0f : Local.Position.DistanceTo(position);
        float level = Math.Clamp(1f - (distance / 520f), 0f, 1f);
        level *= level;
        float final = volume * (global ? 1f : level);
        if (final < 0.02f)
        {
            return;
        }

        if (soundPool.Count < 18)
        {
            AudioStreamPlayer created = new() { Bus = AudioBuses.Effects };
            AddChild(created);
            soundPool.Add(created);
        }

        AudioStreamPlayer player = soundPool[soundIndex++ % soundPool.Count];
        player.Stream = SoundBank.Get(name);
        player.VolumeDb = Mathf.LinearToDb(final * 0.9f);
        player.PitchScale = 0.92f + (spawnRandom.Float() * 0.18f);
        player.Play();
    }

    private void StartMusic()
    {
        calmMusic = new AudioStreamPlayer { Stream = SoundBank.Get("calm"), VolumeDb = -80f };
        dangerMusic = new AudioStreamPlayer { Stream = SoundBank.Get("danger"), VolumeDb = -80f };
        AddChild(calmMusic);
        AddChild(dangerMusic);
        calmMusic.Play();
        dangerMusic.Play();
    }

    /// <summary>The sounds the first minutes of a game play, which are synthesized in the background while the city is built so playing them costs no frame.</summary>
    private static readonly string[] startSounds = ["calm", "danger", "bed_wind", "bed_hum", "bed_rain", "swing", "hit", "hurt", "pickup", "door", "click", "groan", "die", "bash", "equip", "search", "step_concrete", "step_grass", "step_wood", "menu_open", "menu_close"];

    private static void PrepareSounds()
        => SoundBank.Prepare(startSounds);

    private void UpdateMusic(float dt)
    {
        if (calmMusic == null || dangerMusic == null)
        {
            StartMusic();
            return;
        }

        float target = Phase is DirectorPhase.Warning or DirectorPhase.Horde ? 1f : 0f;
        dangerLevel = Mathf.MoveToward(dangerLevel, target, dt * 0.35f);
        float volume = GameSettings.Current.MusicVolume;
        calmMusic.VolumeDb = Mathf.LinearToDb(Math.Max(0.0001f, volume * 0.5f * (1f - dangerLevel)));
        dangerMusic.VolumeDb = Mathf.LinearToDb(Math.Max(0.0001f, volume * 0.6f * dangerLevel));
        UpdateAmbience(dt);
    }
}
