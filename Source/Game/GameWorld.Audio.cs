namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<AudioStreamPlayer> soundPool = [];

    private int soundIndex;

    private readonly Dictionary<string, int> lastTakes = [];

    private ulong sniffedAt;

    /// <summary>Plays the sniffing of a zombie that smells blood on this machine, one at a time for a whole crowd.</summary>
    public void Sniff(int zone, Vector2 position)
    {
        ulong now = Time.GetTicksMsec();
        if (now - sniffedAt < (ulong)(ZombieTellRules.SniffGap * 1000f) || Local == null || zone != Local.Zone)
        {
            return;
        }

        sniffedAt = now;
        PlaySound("sniff", position, zone);
    }

    /// <summary>Plays a sound effect, quieter the farther it is from the local player and silent from another zone.</summary>
    public void PlaySound(string name, Vector2 position, int zone, float volume = 1f, bool global = false)
    {
        if (Local == null || (!global && zone != Local.Zone))
        {
            return;
        }

        // A bang too far to hear well still frightens what is near it.
        NoteNoise(name, position);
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
        player.Stream = SoundBank.Get(NextTake(name));
        player.VolumeDb = Mathf.LinearToDb(final * 0.9f);
        player.PitchScale = 0.92f + (spawnRandom.Float() * 0.18f);
        player.Play();
    }

    private readonly List<LoudSound> loudSounds = [];

    /// <summary>Gets a number that goes up with every bang heard in the zone of the local player.</summary>
    public int LoudSoundStamp { get; private set; }

    /// <summary>Returns the bangs heard since a stamp, oldest first.</summary>
    public IReadOnlyList<LoudSound> LoudSoundsSince(int stamp)
        => stamp == LoudSoundStamp ? [] : [.. loudSounds.Where(s => s.Stamp > stamp)];

    private void NoteNoise(string sound, Vector2 at)
    {
        float reach = LoudSounds.Reach(sound);
        if (reach <= 0f)
        {
            return;
        }

        loudSounds.Add(new LoudSound(++LoudSoundStamp, at, reach));
        if (loudSounds.Count > 8)
        {
            loudSounds.RemoveAt(0);
        }
    }

    /// <summary>The sounds the first minutes of a game play, which are synthesized in the background while the city is built so playing them costs no frame.</summary>
    private static readonly string[] startSounds = ["bed_wind", "bed_hum", "bed_rain", "bed_hall", "bed_works", "bed_ward", "swing", "hit", "hurt", "pickup", "door", "click", "groan", "die", "bash", "equip", "search", "step_concrete", "step_grass", "step_wood", "menu_open", "menu_close",
        // The first crowd brings these all at once, in the middle of the fight.
        "groan_deep", "groan_high", "groan_wet", "groan_wheeze", "die_deep", "die_high", "die_wet", "swing_fist", "swing_blade", "swing_heavy", "swing_long", "slice", "clank", "thud", "siren_far", "bed_murmur"];

    private static void PrepareSounds()
        => SoundBank.Prepare(startSounds.SelectMany(SoundTakes.All));

    // Picked on each machine on its own, and never from the streams of the world.
    private string NextTake(string name)
    {
        if (SoundTakes.Count(name) <= 1)
        {
            return name;
        }

        int take = SoundTakes.Next(name, lastTakes.GetValueOrDefault(name, -1), Random.Shared.NextSingle());
        lastTakes[name] = take;
        return SoundTakes.Name(name, take);
    }
}
