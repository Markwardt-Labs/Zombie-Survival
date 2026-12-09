namespace Markwardt.ZombieSurvival;

/// <summary>Synthesizes the loops of the adaptive score on worker threads and keeps a few of them: short, sparse and seamless loops of eight to twenty four seconds. The district and the seed of the world pick the key, the mode and the notes of the drone and the plucks, so each district sounds a little different. Nothing is built on the main thread but the stream around the samples.</summary>
public static class MusicBank
{
    private static readonly int rate = 22050;

    private static readonly int mostCached = 12;

    private static readonly Dictionary<(MusicLayer Layer, District District), Entry> entries = [];

    private static long tick;

    private sealed class Entry
    {
        public Task<byte[]>? Job;

        public AudioStreamWav? Stream;

        public long Used;
    }

    /// <summary>Returns the length in seconds of the loop of a layer.</summary>
    public static float Seconds(MusicLayer layer)
        => layer switch
        {
            MusicLayer.Drone => 16f,
            MusicLayer.Pluck => 24f,
            MusicLayer.Pulse => 8f,
            MusicLayer.Heart => 8.5f,
            MusicLayer.Warm => 16f,
            MusicLayer.Dread => 16f,
            _ => 20f,
        };

    /// <summary>Returns whether the loop of a layer follows the district; the others are the same everywhere.</summary>
    public static bool Themed(MusicLayer layer)
        => layer is MusicLayer.Drone or MusicLayer.Pluck;

    /// <summary>Gets how many loops are kept.</summary>
    public static int Cached => entries.Count;

    /// <summary>Returns the stream of a loop when its synthesis has finished, or null while a worker still builds it (the first call starts the work). Call it on the main thread.</summary>
    public static AudioStreamWav? TryGet(MusicLayer layer, District district, int seed)
    {
        District key = Themed(layer) ? district : District.Suburbs;
        if (!entries.TryGetValue((layer, key), out Entry? entry))
        {
            entry = new Entry();
            entries[(layer, key)] = entry;
            entry.Job = WorkerPool.Art.Run(() => Bytes(Render(layer, key, seed)));
        }

        entry.Used = ++tick;
        if (entry.Stream == null && entry.Job is { IsCompletedSuccessfully: true } job)
        {
            entry.Stream = Wav(job.Result);
            entry.Job = null;
        }

        return entry.Stream;
    }

    /// <summary>Drops the least recently used loops beyond the limit, except those of the streams in use. Call it now and then on the main thread.</summary>
    public static void Trim(ICollection<AudioStream> inUse)
    {
        while (entries.Count > mostCached)
        {
            (MusicLayer Layer, District District)? oldest = null;
            long used = long.MaxValue;
            foreach (KeyValuePair<(MusicLayer Layer, District District), Entry> pair in entries)
            {
                bool busy = pair.Value.Stream != null && inUse.Contains(pair.Value.Stream);
                if (!busy && pair.Value.Job == null && pair.Value.Used < used)
                {
                    used = pair.Value.Used;
                    oldest = pair.Key;
                }
            }

            if (oldest == null)
            {
                return;
            }

            entries[oldest.Value].Stream?.Dispose();
            entries.Remove(oldest.Value);
        }
    }

    /// <summary>Frees the cached streams when the game exits; stop every player that uses them first.</summary>
    public static void Release()
    {
        foreach (Entry entry in entries.Values)
        {
            entry.Stream?.Dispose();
        }

        entries.Clear();
    }

    /// <summary>Synthesizes one loop as samples from minus one to one, the same for the same arguments. It starts and ends on the same wave, so a loop has no click, and it holds long stretches of silence in its plucks.</summary>
    public static float[] Render(MusicLayer layer, District district, int seed)
    {
        SeededRandom random = new(Hash($"{layer}{district}{seed}"));
        float seconds = Seconds(layer);
        float[] data = new float[(int)(seconds * rate)];
        (int root, int mode) = MusicPlan.Key(district);
        switch (layer)
        {
            case MusicLayer.Drone:
                Drone(data, seconds, MusicPlan.Pitch(root), MusicPlan.Scale(mode)[2]);
                break;
            case MusicLayer.Pluck:
                Plucks(data, random, seconds, root, MusicPlan.Scale(mode), false);
                break;
            case MusicLayer.Pulse:
                Pulse(data);
                break;
            case MusicLayer.Heart:
                Heart(data);
                break;
            case MusicLayer.Warm:
                Warm(data, seconds);
                break;
            case MusicLayer.Dread:
                Dread(data, random, seconds);
                break;
            default:
                Ending(data, random, seconds);
                break;
        }

        Fit(data, layer == MusicLayer.Heart ? 0.5f : 0.8f);
        return data;
    }

    private static int Hash(string text)
    {
        uint hash = 2166136261;
        foreach (char c in text)
        {
            hash = (hash ^ c) * 16777619;
        }

        return (int)hash;
    }

    // A pitch snapped so that a whole number of its cycles fit the loop, which makes the loop seamless.
    private static float Snap(float frequency, float seconds)
        => MathF.Max(1f, MathF.Round(frequency * seconds)) / seconds;

    private static void Drone(float[] data, float seconds, float root, int third)
    {
        float low = Snap(root, seconds);
        float[] voices = [low, low + (1f / seconds), Snap(root * 1.5f, seconds), Snap(root * 2f, seconds) + (2f / seconds), Snap(root * MathF.Pow(2f, third / 12f) * 2f, seconds)];
        float[] amps = [0.55f, 0.45f, 0.22f, 0.16f, 0.07f];
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            float slow = 0.6f + (0.4f * MathF.Sin(t * Mathf.Tau / seconds * 2f));
            float sum = 0f;
            for (int v = 0; v < voices.Length; v++)
            {
                sum += MathF.Sin(t * Mathf.Tau * voices[v]) * amps[v] * (v >= 3 ? slow : 1f);
            }

            data[i] = sum;
        }
    }

    // Phrases of two or three notes with eight seconds or more of silence between them; the tails of the notes wrap around the end of the loop.
    private static void Plucks(float[] data, SeededRandom random, float seconds, int root, IReadOnlyList<int> scale, bool bright)
    {
        float time = random.Range(1f, 3f);
        int degree = random.Int(0, scale.Count);
        while (time < seconds - 2f)
        {
            int count = random.Int(2, 4);
            for (int n = 0; n < count && time < seconds - 1f; n++)
            {
                degree = Math.Clamp(degree + random.Int(-2, 3), 0, scale.Count - 1);
                int octave = random.Chance(0.3f) ? 24 : 12;
                float frequency = MusicPlan.Pitch(root + scale[degree] + octave + 12);
                Bell(data, time, frequency, random.Range(0.55f, 0.9f), bright ? 3.4f : 2.6f);
                time += random.Range(1.6f, 3.2f);
            }

            time += random.Range(7f, 11f);
        }

        Echo(data, 0.62f, 0.34f);
        Echo(data, 1.17f, 0.2f);
    }

    // A soft struck note: a few partials of a plucked string or a small bell that die away at different speeds, written around the end of the loop.
    private static void Bell(float[] data, float start, float frequency, float amplitude, float decay)
    {
        (float ratio, float amp, float speed)[] partials = [(1f, 1f, 1f), (2.003f, 0.32f, 1.7f), (2.76f, 0.1f, 2.6f), (4.1f, 0.05f, 3.5f)];
        int length = (int)(decay * 1.6f * rate);
        int first = (int)(start * rate);
        for (int i = 0; i < length; i++)
        {
            float t = i / (float)rate;
            float attack = MathF.Min(1f, t / 0.006f);
            float sum = 0f;
            foreach ((float ratio, float amp, float speed) in partials)
            {
                sum += MathF.Sin(t * Mathf.Tau * frequency * ratio) * amp * MathF.Exp(-t * speed * 3.2f / decay);
            }

            data[(first + i) % data.Length] += sum * attack * amplitude * 0.5f;
        }
    }

    private static void Echo(float[] data, float delay, float gain)
    {
        int offset = (int)(delay * rate);
        float[] copy = (float[])data.Clone();
        for (int i = 0; i < data.Length; i++)
        {
            data[i] += copy[((i - offset) % data.Length + data.Length) % data.Length] * gain;
        }
    }

    // A slow, soft thump once a second, the lower half of a heart far away.
    private static void Pulse(float[] data)
    {
        for (int beat = 0; beat < 8; beat++)
        {
            Thump(data, beat, 58f, 38f, 0.34f, 1f);
            Thump(data, beat + 0.5f, 52f, 36f, 0.22f, 0.32f);
        }
    }

    private static void Heart(float[] data)
    {
        for (int beat = 0; beat < 10; beat++)
        {
            float start = beat * 0.85f;
            Thump(data, start, 66f, 42f, 0.16f, 1f);
            Thump(data, start + 0.27f, 58f, 40f, 0.14f, 0.7f);
        }
    }

    private static void Thump(float[] data, float start, float from, float to, float decay, float amplitude)
    {
        int length = (int)(decay * 4f * rate);
        int first = (int)(start * rate);
        float phase = 0f;
        for (int i = 0; i < length; i++)
        {
            float t = i / (float)rate;
            float frequency = to + ((from - to) * MathF.Exp(-t * 18f));
            phase += frequency / rate;
            float envelope = MathF.Min(1f, t / 0.012f) * MathF.Exp(-t / (decay * 0.5f));
            data[(first + i) % data.Length] += MathF.Sin(phase * Mathf.Tau) * envelope * amplitude;
        }
    }

    private static void Warm(float[] data, float seconds)
    {
        float[] pitches = [110f, 165f, 220f, 277.2f, 329.6f, 440f];
        float[] amps = [0.5f, 0.34f, 0.3f, 0.16f, 0.12f, 0.05f];
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            float sum = 0f;
            for (int v = 0; v < pitches.Length; v++)
            {
                float frequency = Snap(pitches[v], seconds) + (v % 2 == 0 ? 0f : 1f / seconds);
                float swell = 0.65f + (0.35f * MathF.Sin((t * Mathf.Tau / seconds * (1 + (v % 3))) + v));
                sum += (MathF.Sin(t * Mathf.Tau * frequency) + (0.18f * MathF.Sin(t * Mathf.Tau * frequency * 2f))) * amps[v] * swell;
            }

            data[i] = sum;
        }
    }

    // A tritone and a semitone under a swell of low rumble: dissonant but dull, never shrill.
    private static void Dread(float[] data, SeededRandom random, float seconds)
    {
        float root = Snap(55f, seconds);
        int overlap = rate;
        float[] rumble = new float[data.Length + overlap];
        float low = 0f;
        for (int i = 0; i < rumble.Length; i++)
        {
            low += 0.012f * (((random.Float() * 2f) - 1f) - low);
            rumble[i] = low * 9f;
        }

        for (int i = 0; i < overlap; i++)
        {
            float w = i / (float)overlap;
            rumble[i] = (rumble[i] * w) + (rumble[data.Length + i] * (1f - w));
        }

        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            float swell = 0.35f + (0.65f * MathF.Pow(MathF.Sin(t * MathF.PI / seconds * 2f), 2f));
            float sum = (MathF.Sin(t * Mathf.Tau * root) * 0.5f) + (MathF.Sin(t * Mathf.Tau * Snap(root * 1.4142f, seconds)) * 0.34f) + (MathF.Sin(t * Mathf.Tau * Snap(root * 1.0595f, seconds)) * 0.3f);
            data[i] = (sum + (rumble[i] * 0.6f)) * swell;
        }
    }

    // A resolved major chord under a few slow bells in a major scale.
    private static void Ending(float[] data, SeededRandom random, float seconds)
    {
        Warm(data, seconds);
        float[] bells = new float[data.Length];
        Plucks(bells, random, seconds, 0, [0, 2, 4, 7, 9], true);
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = (data[i] * 0.6f) + (bells[i] * 0.5f);
        }
    }

    private static void Fit(float[] data, float peak)
    {
        float most = 0.0001f;
        foreach (float sample in data)
        {
            most = MathF.Max(most, MathF.Abs(sample));
        }

        float scale = peak / most;
        for (int i = 0; i < data.Length; i++)
        {
            data[i] *= scale;
        }
    }

    private static byte[] Bytes(float[] data)
    {
        byte[] bytes = new byte[data.Length * 2];
        for (int i = 0; i < data.Length; i++)
        {
            short value = (short)(Math.Clamp(data[i], -1f, 1f) * 30000f);
            bytes[i * 2] = (byte)(value & 0xFF);
            bytes[(i * 2) + 1] = (byte)((value >> 8) & 0xFF);
        }

        return bytes;
    }

    private static AudioStreamWav Wav(byte[] bytes)
        => new()
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = rate,
            Stereo = false,
            Data = bytes,
            LoopMode = AudioStreamWav.LoopModeEnum.Forward,
            LoopBegin = 0,
            LoopEnd = bytes.Length / 2,
        };
}
