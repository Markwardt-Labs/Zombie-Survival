namespace Markwardt.ZombieSurvival;

/// <summary>Synthesizes every sound effect and the music loops at run time, so the game ships no audio files.</summary>
public static partial class SoundBank
{
    private static readonly int rate = 22050;

    private static readonly Dictionary<string, AudioStreamWav> cache = [];

    private static readonly Dictionary<string, Task<byte[]>> jobs = [];

    /// <summary>Returns the sound of a name, building it the first time; a sound that <see cref="Prepare"/> synthesized in the background only needs its stream made. Call it on the main thread.</summary>
    public static AudioStreamWav Get(string name)
    {
        if (!cache.TryGetValue(name, out AudioStreamWav? stream))
        {
            Task<byte[]>? job;
            lock (jobs)
            {
                jobs.Remove(name, out job);
            }

            using (StartupTrace.Begin($"sound {name}"))
            {
                stream = Wav(job?.GetAwaiter().GetResult() ?? Synthesize(name), IsLoop(name));
            }

            cache[name] = stream;
        }

        return stream;
    }

    /// <summary>Frees the cached streams when the game exits, so the engine does not report them as leaked. Stop every player that uses them first; call it on the main thread.</summary>
    public static void Release()
    {
        foreach (AudioStreamWav stream in cache.Values)
        {
            stream.Dispose();
        }

        cache.Clear();
    }

    /// <summary>Starts synthesizing sounds on worker threads, so the first time one is played it only has to be wrapped in a stream instead of costing a frame of synthesis. Call it on the main thread.</summary>
    public static void Prepare(IEnumerable<string> names)
    {
        foreach (string name in names)
        {
            lock (jobs)
            {
                if (!cache.ContainsKey(name) && !jobs.ContainsKey(name))
                {
                    jobs[name] = Task.Run(() => Synthesize(name));
                }
            }
        }
    }

    /// <summary>Returns the samples of a sound as they are before they are made into a stream, for checks and tools.</summary>
    public static short[] Samples(string name)
    {
        byte[] data = Get(name).Data;
        short[] samples = new short[data.Length / 2];
        Buffer.BlockCopy(data, 0, samples, 0, data.Length);
        return samples;
    }

    /// <summary>Gets the sample rate of every sound.</summary>
    public static int SampleRate => rate;

    private static float[] Build(string name)
    {
        SeededRandom random = new(StableHash(name));
        switch (name)
        {
            case "swing":
                return Mix(Noise(random, 0.16f, 0.5f, 0.02f, 0.14f, 3000f, 400f));
            case "hit":
                return Mix(Noise(random, 0.14f, 0.7f, 0.002f, 0.1f, 1800f, 300f), Tone(0.16f, 130f, 50f, 0, 0.8f, 0.002f, 0.14f));
            case "die":
                return Mix(Tone(0.5f, 150f, 55f, 1, 0.5f, 0.01f, 0.45f, 9f), Noise(random, 0.4f, 0.25f, 0.01f, 0.35f, 900f, 200f));
            case "bash":
                return Mix(Tone(0.22f, 90f, 40f, 0, 0.9f, 0.002f, 0.2f), Noise(random, 0.2f, 0.6f, 0.002f, 0.15f, 1200f, 250f));
            case "crash":
                return Mix(Tone(0.5f, 110f, 35f, 0, 0.8f, 0.002f, 0.45f), Noise(random, 0.55f, 0.9f, 0.002f, 0.5f, 3200f, 400f), Noise(random, 0.3f, 0.5f, 0.1f, 0.28f, 5000f, 1500f));
            case "door":
                return Mix(Tone(0.25f, 200f, 120f, 0, 0.35f, 0.004f, 0.2f), Noise(random, 0.2f, 0.35f, 0.002f, 0.15f, 1400f, 300f));
            case "hurt":
                return Mix(Tone(0.3f, 260f, 140f, 1, 0.55f, 0.005f, 0.28f, 14f), Noise(random, 0.18f, 0.25f, 0.002f, 0.14f, 2000f, 400f));
            case "scare":
                return Mix(Tone(0.5f, 700f, 1500f, 1, 0.5f, 0.002f, 0.4f, 30f), Noise(random, 0.4f, 0.4f, 0.002f, 0.35f, 4000f, 800f));
            case "roar":
                return Roar(random);
            case "groan":
                return Mix(Tone(0.95f, 95f, 62f, 1, 0.55f, 0.1f, 0.8f, 5f), Tone(0.95f, 190f, 120f, 1, 0.22f, 0.1f, 0.8f, 6f), Noise(random, 0.9f, 0.1f, 0.1f, 0.8f, 700f, 120f));
            case "pickup":
                return Mix(Tone(0.08f, 660f, 660f, 2, 0.35f, 0.002f, 0.07f), Delay(Tone(0.1f, 990f, 990f, 2, 0.3f, 0.002f, 0.09f), 0.07f));
            case "search":
                return Mix(Noise(random, 0.5f, 0.3f, 0.05f, 0.4f, 3500f, 800f));
            case "hammer":
                return Mix(Tone(0.1f, 400f, 200f, 0, 0.6f, 0.001f, 0.09f), Delay(Tone(0.1f, 380f, 190f, 0, 0.55f, 0.001f, 0.09f), 0.2f), Delay(Tone(0.1f, 420f, 210f, 0, 0.6f, 0.001f, 0.09f), 0.4f));
            case "equip":
                return Mix(Tone(0.1f, 300f, 500f, 2, 0.25f, 0.002f, 0.08f), Noise(random, 0.08f, 0.2f, 0.002f, 0.06f, 4000f, 1000f));
            case "break":
                return Mix(Noise(random, 0.3f, 0.6f, 0.002f, 0.25f, 5000f, 1500f), Tone(0.2f, 900f, 300f, 2, 0.3f, 0.002f, 0.18f));
            case "click":
                return Mix(Tone(0.05f, 520f, 480f, 2, 0.3f, 0.001f, 0.045f));
            case "calm":
                return Calm();
            case "danger":
                return Danger();
            default:
                return BuildCue(name, random) ?? BuildBed(name, random) ?? BuildGadget(name, random) ?? BuildCombat(name, random) ?? BuildStory(name, random) ?? BuildAnimal(name, random) ?? BuildPet(name, random) ?? BuildVariety(name, random) ?? BuildField(name, random) ?? BuildLife(name, random) ?? BuildFourth(name, random) ?? BuildFifth(name, random) ?? BuildSixth(name, random) ?? BuildSeventh(name, random) ?? BuildNinth(name, random) ?? BuildTenth(name, random) ?? BuildEleventh(name, random) ?? BuildTwelfth(name, random) ?? BuildPolish(name, random) ?? Mix(Tone(0.1f, 440f, 440f, 2, 0.3f, 0.002f, 0.09f));
        }
    }

    /// <summary>A hash of a name that is the same in every run, so the noise inside a sound is too.</summary>
    private static int StableHash(string name)
    {
        uint hash = 2166136261;
        foreach (char c in name)
        {
            hash = (hash ^ c) * 16777619;
        }

        return (int)hash;
    }

    /// <summary>A chorus of zombie roars: several throats, each a low rasping buzz that swells and falls, shaped by chest and mouth resonances and driven into a snarl, starting one after another so it reads as a pack.</summary>
    private static float[] Roar(SeededRandom random)
    {
        float[] data = new float[(int)(rate * 3.4f)];
        (float Start, float Length, float Pitch)[] voices = [(0f, 2.1f, 92f), (0.3f, 1.9f, 118f), (0.65f, 2.2f, 76f), (1.0f, 1.7f, 104f), (1.35f, 1.8f, 86f)];
        foreach ((float start, float length, float pitch) in voices)
        {
            Voice(data, random, start, length, pitch);
        }

        float peak = Math.Max(0.001f, data.Max(Math.Abs));
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = data[i] / peak * 0.85f;
        }

        return data;
    }

    private static void Voice(float[] data, SeededRandom random, float start, float length, float pitch)
    {
        int first = (int)(start * rate);
        int count = Math.Min((int)(length * rate), data.Length - first);
        float phase = 0f;
        float growlPhase = random.Float();
        float growlRate = random.Range(24f, 38f);
        float[] low = new float[2];
        float[] band = new float[2];
        float[] centers = [520f + (random.Float() * 120f), 1150f + (random.Float() * 250f)];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float progress = t / length;
            float swell = progress < 0.2f ? progress / 0.2f : MathF.Pow(1f - ((progress - 0.2f) / 0.8f), 0.8f);
            float contour = progress < 0.3f ? Mathf.Lerp(0.85f, 1.25f, progress / 0.3f) : Mathf.Lerp(1.25f, 0.6f, (progress - 0.3f) / 0.7f);
            float freq = pitch * contour * (1f + (0.05f * MathF.Sin(t * 9f)) + (0.02f * ((random.Float() * 2f) - 1f)));
            phase += freq / rate;
            growlPhase += growlRate / rate;
            float growl = 0.35f + (0.65f * MathF.Abs(MathF.Sin(growlPhase * MathF.PI)));
            float source = ((((phase % 1f) * 2f) - 1f) + (0.5f * ((((phase * 2f) % 1f) * 2f) - 1f))) * growl;
            source += ((random.Float() * 2f) - 1f) * (0.35f + (0.3f * (1f - progress)));
            float voiced = 0f;
            for (int f = 0; f < 2; f++)
            {
                float coefficient = 2f * MathF.Sin(MathF.PI * centers[f] * (1f + (0.25f * (swell - 0.5f))) / rate);
                float high = source - low[f] - (0.28f * band[f]);
                band[f] += coefficient * high;
                low[f] += coefficient * band[f];
                voiced += band[f] * (f == 0 ? 1f : 0.7f);
            }

            float shaped = MathF.Tanh((voiced * 0.9f) + (source * 0.12f) * 3f);
            data[first + i] += shaped * swell * 0.5f;
        }
    }

    private static float[] Calm()
    {
        int count = rate * 24;
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float lfo = 0.5f + (0.5f * MathF.Sin(t * Mathf.Tau / 12f));
            float drone = MathF.Sin(t * Mathf.Tau * 55f) * 0.5f + (MathF.Sin(t * Mathf.Tau * 55.7f) * 0.4f) + (MathF.Sin(t * Mathf.Tau * 82.4f) * 0.22f * lfo);
            float pad = MathF.Sin(t * Mathf.Tau * 220f) * 0.05f * (0.5f + (0.5f * MathF.Sin(t * Mathf.Tau / 8f)));
            float wind = MathF.Sin(t * Mathf.Tau * 330f + (MathF.Sin(t * 0.7f) * 4f)) * 0.025f * lfo;
            data[i] = (drone + pad + wind) * 0.3f;
        }

        return data;
    }

    private static float[] Danger()
    {
        int count = rate * 16;
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float beat = t % 0.8f;
            float pulse = MathF.Exp(-beat * 12f) * MathF.Sin(beat * Mathf.Tau * 48f) + (MathF.Exp(-Math.Max(0, beat - 0.22f) * 14f) * (beat > 0.22f ? 0.7f : 0f) * MathF.Sin(beat * Mathf.Tau * 44f));
            float drone = MathF.Sin(t * Mathf.Tau * 58f) * 0.4f + (MathF.Sin(t * Mathf.Tau * 61.7f) * 0.4f) + (MathF.Sin(t * Mathf.Tau * 87f) * 0.25f);
            float shriek = MathF.Sin(t * Mathf.Tau * (880f + (40f * MathF.Sin(t * 0.9f)))) * 0.04f * (0.5f + (0.5f * MathF.Sin(t * Mathf.Tau / 4f)));
            data[i] = ((pulse * 0.8f) + (drone * 0.35f) + shriek) * 0.35f;
        }

        return data;
    }

    private static float[] Noise(SeededRandom random, float duration, float amplitude, float attack, float decay, float startCutoff, float endCutoff)
    {
        int count = (int)(rate * duration);
        float[] data = new float[count];
        float low = 0;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float cutoff = Mathf.Lerp(startCutoff, endCutoff, Math.Clamp(t / duration, 0f, 1f));
            float alpha = Math.Clamp(Mathf.Tau * cutoff / rate, 0.001f, 1f);
            low += alpha * (((random.Float() * 2f) - 1f) - low);
            float envelope = Math.Min(1f, t / Math.Max(0.0005f, attack)) * Math.Clamp(1f - ((t - attack) / Math.Max(0.001f, decay)), 0f, 1f);
            data[i] = low * amplitude * envelope * 2f;
        }

        return data;
    }

    private static float[] Tone(float duration, float startFreq, float endFreq, int wave, float amplitude, float attack, float decay, float wobble = 0f)
    {
        int count = (int)(rate * duration);
        float[] data = new float[count];
        float phase = 0;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float freq = Mathf.Lerp(startFreq, endFreq, Math.Clamp(t / duration, 0f, 1f)) * (1f + (wobble > 0f ? 0.03f * MathF.Sin(t * wobble * 4f) : 0f));
            phase += freq / rate;
            float cycle = phase % 1f;
            float sample = wave switch
            {
                0 => MathF.Sin(cycle * Mathf.Tau),
                1 => (cycle * 2f) - 1f,
                _ => cycle < 0.5f ? 1f : -1f,
            };
            float envelope = Math.Min(1f, t / Math.Max(0.0005f, attack)) * Math.Clamp(1f - ((t - attack) / Math.Max(0.001f, decay)), 0f, 1f);
            data[i] = sample * amplitude * envelope;
        }

        return wave == 1 ? Smooth(data, 0.4f) : data;
    }

    private static float[] Delay(float[] data, float seconds)
    {
        int offset = (int)(seconds * rate);
        float[] shifted = new float[data.Length + offset];
        Array.Copy(data, 0, shifted, offset, data.Length);
        return shifted;
    }

    private static float[] Smooth(float[] data, float amount)
    {
        float last = 0;
        for (int i = 0; i < data.Length; i++)
        {
            last += amount * (data[i] - last);
            data[i] = last;
        }

        return data;
    }

    private static float[] Mix(params float[][] layers)
    {
        int length = layers.Max(l => l.Length);
        float[] mixed = new float[length];
        foreach (float[] layer in layers)
        {
            for (int i = 0; i < layer.Length; i++)
            {
                mixed[i] += layer[i];
            }
        }

        for (int i = 0; i < length; i++)
        {
            mixed[i] = Math.Clamp(mixed[i], -1f, 1f);
        }

        return mixed;
    }

    /// <summary>Synthesizes the 16 bit samples of a sound without making a stream, so it can run on a worker thread.</summary>
    internal static byte[] Synthesize(string name)
    {
        using (StartupTrace.Begin($"sound synth {name}"))
        {
            float[] data = Build(name);
            byte[] bytes = new byte[data.Length * 2];
            for (int i = 0; i < data.Length; i++)
            {
                short value = (short)(Math.Clamp(data[i], -1f, 1f) * 32000f);
                bytes[i * 2] = (byte)(value & 0xFF);
                bytes[(i * 2) + 1] = (byte)((value >> 8) & 0xFF);
            }

            return bytes;
        }
    }

    private static AudioStreamWav Wav(byte[] bytes, bool loop)
        => new()
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = rate,
            Stereo = false,
            Data = bytes,
            LoopMode = loop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled,
            LoopBegin = 0,
            LoopEnd = bytes.Length / 2,
        };
}
