namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] cueNames = ["siren", "wavehorn", "raidhorn", "repelled", "overrun", "objective", "levelup", "ping", "rustle", "claimed", "lost", "drum", "unblock", "rubble", "flare", "thunder", "hostilegrunt", "hostilehit", "call", "recruit", "cough", "growl", "pulse", "hiss", "boom", "scream", "research"];

    /// <summary>Gets the names of the cue sounds of the campaign systems.</summary>
    public static IReadOnlyList<string> Cues => cueNames;

    /// <summary>Returns whether a name is a sound the bank makes.</summary>
    public static bool Has(string name)
        => cueNames.Contains(name) || bedNames.Contains(name) || gadgetNames.Contains(name) || combatNames.Contains(name) || varietyNames.Contains(name) || fieldNames.Contains(name) || lifeNames.Contains(name) || fourthNames.Contains(name) || fifthNames.Contains(name) || sixthNames.Contains(name) || seventhNames.Contains(name) || ninthNames.Contains(name) || tenthNames.Contains(name) || eleventhNames.Contains(name) || name is "swing" or "hit" or "die" or "bash" or "crash" or "door" or "hurt" or "scare" or "roar" or "groan" or "pickup" or "search" or "hammer" or "equip" or "break" or "click" or "calm" or "danger";

    /// <summary>Builds one of the cue sounds of the campaign systems, or returns null when the name is not one of them. Every cue is scaled to its own peak so none clips.</summary>
    private static float[]? BuildCue(string name, SeededRandom random)
    {
        switch (name)
        {
            case "siren":
                return Siren();
            case "wavehorn":
                return Finish(0.6f, Brass(0f, 1.5f, 116.5f, 110f, 1f));
            case "raidhorn":
                return Finish(0.65f, Brass(0f, 0.9f, 98f, 98f, 1f), Brass(1.1f, 1.3f, 98f, 82f, 1f));
            case "repelled":
                return Finish(0.5f, Chime(0f, 523.3f, 0.9f, 1f), Chime(0.09f, 659.3f, 0.9f, 1f), Chime(0.18f, 784f, 0.9f, 1f), Chime(0.27f, 1046.5f, 1.3f, 1.1f));
            case "overrun":
                return Finish(0.7f, Tone(1.5f, 220f, 80f, 1, 0.6f, 0.01f, 1.4f, 7f), Tone(1.5f, 55f, 38f, 0, 0.8f, 0.01f, 1.4f), Noise(random, 1.1f, 0.5f, 0.002f, 1.0f, 3000f, 200f));
            case "objective":
                return Finish(0.45f, Chime(0f, 784f, 0.8f, 1f), Chime(0.13f, 1174.7f, 1.1f, 1f));
            case "levelup":
                return Finish(0.4f, Delay(Tone(0.12f, 523.3f, 523.3f, 2, 0.5f, 0.002f, 0.1f), 0f), Delay(Tone(0.12f, 659.3f, 659.3f, 2, 0.5f, 0.002f, 0.1f), 0.07f), Delay(Tone(0.12f, 784f, 784f, 2, 0.5f, 0.002f, 0.1f), 0.14f), Delay(Tone(0.5f, 1046.5f, 1046.5f, 2, 0.5f, 0.002f, 0.45f), 0.21f), Chime(0.21f, 2093f, 0.5f, 0.3f));
            case "ping":
                return Finish(0.4f, Chime(0f, 880f, 0.3f, 1f), Chime(0.1f, 1320f, 0.3f, 0.8f));
            case "rustle":
                return Rustle(random);
            case "claimed":
                return Finish(0.6f, Tone(0.12f, 420f, 210f, 0, 0.8f, 0.001f, 0.1f), Noise(random, 0.08f, 0.4f, 0.001f, 0.06f, 4000f, 1500f), Bell(0.16f, 660f, 1.3f, 0.7f));
            case "lost":
                return Finish(0.6f, Bell(0f, 196f, 2.2f, 1f), Bell(1.05f, 185f, 2.2f, 0.9f));
            case "drum":
                return Drum(random);
            case "unblock":
                return Finish(0.55f, Tone(0.25f, 120f, 50f, 0, 0.9f, 0.002f, 0.22f), Noise(random, 0.35f, 0.5f, 0.002f, 0.3f, 2400f, 500f), Delay(Noise(random, 0.2f, 0.35f, 0.002f, 0.15f, 3000f, 800f), 0.18f));
            case "rubble":
                return Finish(0.8f, Tone(1.0f, 80f, 28f, 0, 0.9f, 0.004f, 0.9f), Noise(random, 1.3f, 0.8f, 0.002f, 1.2f, 2600f, 250f), Delay(Noise(random, 0.5f, 0.5f, 0.002f, 0.45f, 4500f, 1200f), 0.25f), Delay(Noise(random, 0.3f, 0.4f, 0.002f, 0.25f, 4000f, 900f), 0.6f));
            case "flare":
                return Flare(random);
            case "thunder":
                return Thunder(random);
            case "hostilegrunt":
                return Finish(0.5f, Vocal(random, 0.32f, t => Mathf.Lerp(135f, 88f, t), t => 520f, t => 1050f, 0.25f, 0f, 0f, 0.1f));
            case "hostilehit":
                return Finish(0.6f, Tone(0.14f, 95f, 55f, 0, 0.9f, 0.001f, 0.12f), Noise(random, 0.12f, 0.6f, 0.001f, 0.09f, 1600f, 400f), Noise(random, 0.04f, 0.5f, 0.001f, 0.03f, 6000f, 3000f));
            case "call":
                return Finish(0.45f, Vocal(random, 0.55f, t => 190f + (80f * MathF.Sin(t * MathF.PI)), t => Mathf.Lerp(750f, 450f, t), t => Mathf.Lerp(1250f, 2000f, t), 0.15f, 0f, 0f, 0.12f));
            case "recruit":
                return Finish(0.5f, Pluck(0f, 392f, 0.5f), Pluck(0.12f, 523.3f, 0.5f), Pluck(0.24f, 659.3f, 0.5f), Pluck(0.36f, 784f, 0.9f), Chime(0.36f, 1568f, 0.8f, 0.4f));
            case "cough":
                return Cough(random);
            case "growl":
                return Finish(0.75f, Vocal(random, 1.7f, t => Mathf.Lerp(48f, 38f, t) * (1f + (0.25f * MathF.Sin(t * MathF.PI))), t => 280f, t => 640f, 0.5f, 26f, 0.7f, 0.6f));
            case "pulse":
                return Pulse(random);
            case "hiss":
                return Finish(0.4f, Noise(random, 0.95f, 1f, 0.12f, 0.9f, 9000f, 5500f), Noise(random, 0.9f, 0.5f, 0.2f, 0.8f, 4500f, 3500f));
            case "boom":
                return Finish(0.8f, Tone(1.4f, 62f, 24f, 0, 1f, 0.002f, 1.3f), Noise(random, 1.0f, 0.7f, 0.001f, 0.9f, 900f, 90f), Noise(random, 0.12f, 0.6f, 0.001f, 0.1f, 5000f, 1500f));
            case "scream":
                return Finish(0.6f, Vocal(random, 1.3f, t => (Mathf.Lerp(620f, 1150f, MathF.Min(1f, t * 2.2f)) * (1f + (0.04f * MathF.Sin(t * 40f)))) - (80f * t), t => 950f, t => 2500f, 0.35f, 0f, 0f, 1.5f));
            case "research":
                return Finish(0.4f, Chime(0f, 659.3f, 1.0f, 1f), Chime(0.18f, 987.8f, 1.1f, 1f), Chime(0.36f, 1318.5f, 1.4f, 1f), Chime(0.36f, 1320.5f, 1.4f, 0.6f));
            default:
                return null;
        }
    }

    /// <summary>Scales mixed layers to a peak so no cue clips and each one has a known loudness, then fades the last few milliseconds so nothing clicks at the end.</summary>
    private static float[] Finish(float peak, params float[][] layers)
    {
        int length = layers.Max(l => l.Length);
        float[] data = new float[length];
        foreach (float[] layer in layers)
        {
            for (int i = 0; i < layer.Length; i++)
            {
                data[i] += layer[i];
            }
        }

        float max = 0.0001f;
        foreach (float sample in data)
        {
            max = Math.Max(max, Math.Abs(sample));
        }

        int fade = Math.Min(length, rate / 125);
        for (int i = 0; i < length; i++)
        {
            float tail = i >= length - fade ? (length - i) / (float)fade : 1f;
            data[i] = data[i] / max * peak * tail;
        }

        return data;
    }

    private static float[] Sum(params float[][] layers)
    {
        float[] data = new float[layers.Max(l => l.Length)];
        foreach (float[] layer in layers)
        {
            for (int i = 0; i < layer.Length; i++)
            {
                data[i] += layer[i];
            }
        }

        return data;
    }

    private static float[] Place(float[] sound, float start)
        => start <= 0f ? sound : Delay(sound, start);

    /// <summary>A long wail that climbs and falls twice, like an alarm siren.</summary>
    private static float[] Siren()
    {
        float[] data = new float[rate * 6];
        float phase = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            float sweep = 0.5f - (0.5f * MathF.Cos(t * Mathf.Tau / 3f));
            phase += (480f + (620f * sweep)) / rate;
            float tone = MathF.Sin(phase * Mathf.Tau) + (0.35f * MathF.Sin(phase * Mathf.Tau * 2f)) + (0.15f * MathF.Sin(phase * Mathf.Tau * 3f));
            float envelope = Math.Min(1f, t / 0.25f) * Math.Min(1f, (6f - t) / 0.5f);
            data[i] = tone * envelope;
        }

        return Finish(0.5f, data);
    }

    /// <summary>A brass blast: harmonics that brighten as the note swells, with a slow vibrato and a glide from one pitch to another.</summary>
    private static float[] Brass(float start, float length, float from, float to, float strength)
    {
        int count = (int)(length * rate);
        float[] data = new float[count];
        float phase = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float progress = t / length;
            float frequency = Mathf.Lerp(from, to, progress * progress) * (1f + (0.006f * MathF.Sin(t * 33f)));
            phase += frequency / rate;
            float bright = Math.Min(1f, t / 0.18f);
            float sum = 0f;
            for (int h = 1; h <= 9; h++)
            {
                sum += MathF.Sin(phase * Mathf.Tau * h) / MathF.Pow(h, 1.1f) * (h == 1 ? 1f : bright);
            }

            float envelope = Math.Min(1f, t / 0.07f) * Math.Min(1f, (length - t) / 0.25f);
            data[i] = sum * envelope * strength;
        }

        return Place(data, start);
    }

    /// <summary>A soft bell note: a sine with an octave and a fifth above it, ringing out.</summary>
    private static float[] Chime(float start, float frequency, float length, float strength)
    {
        int count = (int)(length * rate);
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float tone = MathF.Sin(t * Mathf.Tau * frequency) + (0.3f * MathF.Sin(t * Mathf.Tau * frequency * 2f)) + (0.12f * MathF.Sin(t * Mathf.Tau * frequency * 3f));
            data[i] = tone * MathF.Min(1f, t / 0.003f) * MathF.Exp(-t * 4.2f / length) * strength;
        }

        return Place(data, start);
    }

    /// <summary>A struck bell with inharmonic partials that each die at their own rate.</summary>
    private static float[] Bell(float start, float frequency, float length, float strength)
    {
        (float Ratio, float Level, float Decay)[] partials = [(0.5f, 0.5f, 2.2f), (1f, 1f, 2.8f), (1.19f, 0.6f, 3.4f), (1.56f, 0.4f, 4.2f), (2f, 0.45f, 5f), (2.74f, 0.25f, 6.5f), (3f, 0.2f, 7f)];
        int count = (int)(length * rate);
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float sum = 0f;
            foreach ((float ratio, float level, float decay) in partials)
            {
                sum += MathF.Sin(t * Mathf.Tau * frequency * ratio) * level * MathF.Exp(-t * decay * 1.3f / length * 2f);
            }

            data[i] = sum * MathF.Min(1f, t / 0.0015f) * strength;
        }

        return Place(data, start);
    }

    /// <summary>A plucked note: a softened sawtooth that dies away quickly.</summary>
    private static float[] Pluck(float start, float frequency, float length)
    {
        float[] note = Tone(length, frequency, frequency, 1, 0.8f, 0.003f, length * 0.9f);
        return Place(Smooth(note, 0.5f), start);
    }

    private static float[] Rustle(SeededRandom random)
    {
        float[] data = new float[(int)(rate * 0.55f)];
        float at = 0.02f;
        while (at < 0.45f)
        {
            float length = random.Range(0.035f, 0.09f);
            float[] burst = HighPass(Noise(random, length, random.Range(0.3f, 0.6f), 0.004f, length, random.Range(5000f, 9000f), 4500f), 0.12f);
            int first = (int)(at * rate);
            for (int i = 0; i < burst.Length && first + i < data.Length; i++)
            {
                data[first + i] += burst[i];
            }

            at += length + random.Range(0.02f, 0.07f);
        }

        return Finish(0.3f, data);
    }

    private static float[] Drum(SeededRandom random)
    {
        float[][] hits = new float[5][];
        float[] times = [0f, 0.3f, 0.6f, 0.9f, 1.05f];
        float[] levels = [0.7f, 0.7f, 0.8f, 1f, 1f];
        for (int i = 0; i < hits.Length; i++)
        {
            float pitch = i == 4 ? 70f : 110f;
            hits[i] = Delay(Sum(Tone(0.35f, pitch * 1.6f, pitch * 0.55f, 0, levels[i], 0.002f, 0.3f), Noise(random, 0.06f, 0.35f * levels[i], 0.001f, 0.05f, 1800f, 400f)), times[i]);
        }

        return Finish(0.7f, hits);
    }

    private static float[] Flare(SeededRandom random)
    {
        float[] launch = Noise(random, 0.9f, 1f, 0.25f, 0.65f, 600f, 6000f);
        float[] sizzle = HighPass(Noise(random, 1.7f, 0.5f, 0.05f, 1.6f, 7000f, 5000f), 0.2f);
        float[] data = new float[(int)(rate * 1.8f)];
        for (int i = 0; i < sizzle.Length; i++)
        {
            float crackle = random.Float() > 0.985f ? 2.5f : 1f;
            data[i] = sizzle[i] * crackle;
        }

        return Finish(0.4f, launch, data);
    }

    private static float[] Thunder(SeededRandom random)
    {
        float[] crack = HighPass(Noise(random, 0.3f, 0.25f, 0.002f, 0.25f, 4000f, 800f), 0.1f);
        float[] data = new float[rate * 4];
        float low = 0f;
        float second = 0f;
        float[] swells = new float[6];
        for (int s = 0; s < swells.Length; s++)
        {
            swells[s] = random.Range(0.2f, 3.4f);
        }

        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            low += 0.03f * (((random.Float() * 2f) - 1f) - low);
            second += 0.012f * (((random.Float() * 2f) - 1f) - second);
            float rumble = 0.6f;
            foreach (float at in swells)
            {
                float d = (t - at) / 0.35f;
                rumble += 0.5f * MathF.Exp(-d * d);
            }

            float envelope = Math.Min(1f, t / 0.05f) * MathF.Exp(-t * 0.7f);
            data[i] = ((low * 3f) + (second * 5f)) * rumble * envelope;
        }

        return Finish(0.6f, data, crack);
    }

    private static float[] Cough(SeededRandom random)
    {
        float[] first = Cough(random, 1f);
        float[] second = Cough(random, 0.75f);
        return Finish(0.4f, first, Delay(second, 0.26f));
    }

    private static float[] Cough(SeededRandom random, float strength)
    {
        float[] voiced = Vocal(random, 0.14f, t => Mathf.Lerp(190f, 130f, t), t => 650f, t => 1400f, 0.5f, 0f, 0f, 0.1f);
        float[] breath = Noise(random, 0.16f, 0.5f, 0.003f, 0.12f, 2500f, 700f);
        float[] data = Sum(voiced, breath);
        for (int i = 0; i < data.Length; i++)
        {
            data[i] *= strength;
        }

        return data;
    }

    private static float[] Pulse(SeededRandom random)
    {
        float[] data = new float[(int)(rate * 1.2f)];
        float[] squelch = Noise(random, 1.1f, 0.3f, 0.2f, 0.9f, 500f, 120f);
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            float beat = MathF.Exp(-((t % 0.5f) * 7f)) * (t < 1f ? 1f : 0.3f);
            float tone = MathF.Sin(t * Mathf.Tau * 41f) + (0.4f * MathF.Sin(t * Mathf.Tau * 82f + (MathF.Sin(t * 14f) * 1.5f)));
            data[i] = tone * beat * 0.8f;
        }

        return Finish(0.6f, data, squelch);
    }

    /// <summary>A voice: a buzzing glottal source shaped by two moving mouth resonances. Rasp adds amplitude flutter and drive turns it into a snarl.</summary>
    private static float[] Vocal(SeededRandom random, float length, Func<float, float> pitch, Func<float, float> first, Func<float, float> second, float breath, float flutter, float flutterDepth, float drive)
    {
        int count = (int)(length * rate);
        float[] data = new float[count];
        float phase = 0f;
        float flutterPhase = random.Float();
        float[] low = new float[2];
        float[] band = new float[2];
        for (int i = 0; i < count; i++)
        {
            float progress = i / (float)count;
            phase += pitch(progress) / rate;
            flutterPhase += flutter / rate;
            float gain = 1f - (flutterDepth * (0.5f + (0.5f * MathF.Sin(flutterPhase * Mathf.Tau))));
            float source = (((phase % 1f) * 2f) - 1f) * gain;
            source += ((random.Float() * 2f) - 1f) * breath;
            float voiced = 0f;
            for (int f = 0; f < 2; f++)
            {
                float center = f == 0 ? first(progress) : second(progress);
                float coefficient = 2f * MathF.Sin(MathF.PI * center / rate);
                float high = source - low[f] - (0.3f * band[f]);
                band[f] += coefficient * high;
                low[f] += coefficient * band[f];
                voiced += band[f] * (f == 0 ? 1f : 0.6f);
            }

            float envelope = Math.Min(1f, progress / 0.12f) * MathF.Pow(Math.Clamp((1f - progress) / 0.4f, 0f, 1f), 0.7f);
            data[i] = MathF.Tanh(voiced * (0.8f + (drive * 4f))) * envelope;
        }

        return data;
    }

    private static float[] HighPass(float[] data, float amount)
    {
        float low = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            low += amount * (data[i] - low);
            data[i] -= low;
        }

        return data;
    }
}
