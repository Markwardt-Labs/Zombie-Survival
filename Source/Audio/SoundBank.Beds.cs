namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] bedNames = ["bed_wind", "bed_hum", "bed_rain", "bed_subway", "bed_sewer", "bed_catacomb", "bed_engine", "bed_handcar", "bed_boat", "bed_roof", "bed_harbor", "bed_murmur", "bed_hall", "bed_works", "bed_ward", "bed_cistern", "bed_hearth", "bed_larder", "bed_nightpane", "bed_dawnpane"];

    /// <summary>Gets the names of the looping ambience beds.</summary>
    public static IReadOnlyList<string> Beds => bedNames;

    /// <summary>Returns whether a sound is one of the looping music tracks or ambience beds.</summary>
    public static bool IsLoop(string name)
        => name is "calm" || bedNames.Contains(name);

    /// <summary>Builds a looping ambience bed, or returns null when the name is not one.</summary>
    private static float[]? BuildBed(string name, SeededRandom random)
    {
        switch (name)
        {
            case "bed_wind":
                return Wind(random);
            case "bed_hum":
                return Hum(random);
            case "bed_rain":
                return Rain(random);
            case "bed_subway":
                return Subway(random);
            case "bed_sewer":
                return Sewer(random);
            case "bed_catacomb":
                return Catacomb(random);
            case "bed_engine":
                return Engine(random);
            case "bed_handcar":
                return Handcar(random);
            case "bed_boat":
                return Boat(random);
            case "bed_roof":
                return RoofRain(random);
            case "bed_harbor":
                return Harbor(random);
            case "bed_murmur":
                return Murmur(random);
            case "bed_hall":
                return HallAir(random);
            case "bed_works":
                return Works(random);
            case "bed_ward":
                return Ward(random);
            case "bed_cistern":
                return Cistern(random);
            case "bed_hearth":
                return Hearth(random);
            case "bed_larder":
                return Larder(random);
            case "bed_nightpane":
                return NightPane(random);
            case "bed_dawnpane":
                return DawnPane(random);
            default:
                return null;
        }
    }

    /// <summary>Renders filtered noise that joins up with itself: it runs a little past the loop length and the overshoot is faded in over the start, so the last sample flows into the first. The sampler gets the time in seconds and must be periodic in the loop length for anything but noise.</summary>
    private static float[] Looped(float seconds, Func<float, float> sampler)
    {
        int length = (int)(seconds * rate);
        int overlap = rate / 3;
        int warm = rate / 8;
        float[] raw = new float[length + overlap];
        for (int i = -warm; i < length + overlap; i++)
        {
            float value = sampler(i / (float)rate);
            if (i >= 0)
            {
                raw[i] = value;
            }
        }

        float[] data = new float[length];
        for (int i = 0; i < length; i++)
        {
            if (i < overlap)
            {
                float angle = i / (float)overlap * MathF.PI / 2f;
                data[i] = (raw[length + i] * MathF.Cos(angle)) + (raw[i] * MathF.Sin(angle));
            }
            else
            {
                data[i] = raw[i];
            }
        }

        return data;
    }

    /// <summary>Adds a sound into a loop buffer at a position, wrapping round the end so events never leave a seam.</summary>
    private static void Wrap(float[] loop, float[] sound, float at, float gain = 1f)
    {
        int first = (int)(at * rate);
        for (int i = 0; i < sound.Length; i++)
        {
            loop[(first + i) % loop.Length] += sound[i] * gain;
        }
    }

    private static float[] Bed(float peak, params float[][] layers)
    {
        float[] data = Sum(layers);
        float max = 0.0001f;
        foreach (float sample in data)
        {
            max = Math.Max(max, Math.Abs(sample));
        }

        for (int i = 0; i < data.Length; i++)
        {
            data[i] = data[i] / max * peak;
        }

        return data;
    }

    private static float Lowpass(ref float state, float input, float cutoff)
    {
        state += Math.Clamp(Mathf.Tau * cutoff / rate, 0.0005f, 1f) * (input - state);
        return state;
    }

    /// <summary>Smooths a loop so that its end flows into its start: the filter runs round twice and keeps the second pass.</summary>
    private static float[] SmoothLoop(float[] data, float amount)
    {
        float last = 0f;
        for (int pass = 0; pass < 2; pass++)
        {
            for (int i = 0; i < data.Length; i++)
            {
                last += amount * (data[i] - last);
                if (pass == 1)
                {
                    data[i] = last;
                }
            }
        }

        return data;
    }

    private static float White(SeededRandom random)
        => (random.Float() * 2f) - 1f;

    private static float[] Wind(SeededRandom random)
    {
        float low = 0f;
        float mid = 0f;
        float[] noise = Looped(10f, t =>
        {
            float cutoff = 320f + (180f * MathF.Sin(t * Mathf.Tau * 2f / 10f));
            float swell = 0.65f + (0.35f * MathF.Sin(t * Mathf.Tau / 10f + 1f));
            float input = White(random);
            return (Lowpass(ref low, input, cutoff) + (0.5f * Lowpass(ref mid, input, cutoff * 2.6f))) * swell;
        });
        return Bed(0.5f, noise);
    }

    private static float[] Hum(SeededRandom random)
    {
        float low = 0f;
        float[] noise = Looped(8f, t => Lowpass(ref low, White(random), 220f) * 0.5f);
        float[] tone = new float[noise.Length];
        for (int i = 0; i < tone.Length; i++)
        {
            float t = i / (float)rate;
            float swell = 0.8f + (0.2f * MathF.Sin(t * Mathf.Tau / 8f));
            tone[i] = ((MathF.Sin(t * Mathf.Tau * 56f) * 0.7f) + (MathF.Sin(t * Mathf.Tau * 112f) * 0.3f) + (MathF.Sin(t * Mathf.Tau * 168f) * 0.1f)) * swell;
        }

        return Bed(0.4f, noise, tone);
    }

    private static float[] Rain(SeededRandom random)
    {
        float a = 0f;
        float b = 0f;
        float rumble = 0f;
        float[] noise = Looped(6f, t =>
        {
            float input = White(random);
            float band = Lowpass(ref a, input, 7000f) - Lowpass(ref b, input, 1100f);
            float gust = 0.85f + (0.15f * MathF.Sin(t * Mathf.Tau / 6f));
            return ((band * 1.4f) + (Lowpass(ref rumble, input, 160f) * 0.5f)) * gust;
        });
        return Bed(0.55f, noise);
    }

    private static float[] Subway(SeededRandom random)
    {
        float low = 0f;
        float[] air = Looped(12f, t => Lowpass(ref low, White(random), 140f) * 0.8f);
        float[] data = new float[air.Length];
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            data[i] = MathF.Sin(t * Mathf.Tau * 40f) * 0.1f * (0.7f + (0.3f * MathF.Sin(t * Mathf.Tau / 12f)));
        }

        float[] times = [0.7f, 2.9f, 4.4f, 5.6f, 7.9f, 9.3f, 10.6f];
        for (int d = 0; d < times.Length; d++)
        {
            float pitch = random.Range(1500f, 2600f);
            float[] drip = Drip(pitch);
            Wrap(data, drip, times[d], random.Range(0.6f, 1f));
            Wrap(data, drip, times[d] + 0.21f, 0.28f);
            Wrap(data, drip, times[d] + 0.47f, 0.12f);
        }

        Wrap(data, Groan(random, 78f, 2.6f), 3.3f, 0.5f);
        Wrap(data, Groan(random, 63f, 3.2f), 8.4f, 0.6f);
        return Bed(0.5f, air, data);
    }

    private static float[] Drip(float pitch)
    {
        int count = (int)(rate * 0.14f);
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            data[i] = MathF.Sin(t * Mathf.Tau * pitch * (1f + (0.35f * MathF.Exp(-t * 60f)))) * MathF.Exp(-t * 38f) * MathF.Min(1f, t / 0.001f) * 0.7f;
        }

        return data;
    }

    /// <summary>A far-off creak of metal: a low swelling buzz with a wandering pitch, rung by two narrow resonances.</summary>
    private static float[] Groan(SeededRandom random, float pitch, float length)
    {
        int count = (int)(length * rate);
        float[] data = new float[count];
        float phase = 0f;
        float lowA = 0f;
        float bandA = 0f;
        float lowB = 0f;
        float bandB = 0f;
        float wander = random.Range(0f, 6f);
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float progress = t / length;
            phase += pitch * (1f - (0.18f * progress) + (0.02f * MathF.Sin((t * 7f) + wander))) / rate;
            float source = (((phase % 1f) * 2f) - 1f) + (0.3f * White(random));
            float ca = 2f * MathF.Sin(MathF.PI * (330f + (60f * progress)) / rate);
            float cb = 2f * MathF.Sin(MathF.PI * 710f / rate);
            float highA = source - lowA - (0.06f * bandA);
            bandA += ca * highA;
            lowA += ca * bandA;
            float highB = source - lowB - (0.05f * bandB);
            bandB += cb * highB;
            lowB += cb * bandB;
            float envelope = MathF.Pow(MathF.Sin(MathF.PI * progress), 1.6f);
            data[i] = (bandA + (0.5f * bandB)) * envelope * 0.35f;
        }

        return data;
    }

    private static float[] Sewer(SeededRandom random)
    {
        float lowA = 0f;
        float lowB = 0f;
        float lowC = 0f;
        float[] water = Looped(8f, t =>
        {
            float input = White(random);
            float band = Lowpass(ref lowA, input, 4200f) - Lowpass(ref lowB, input, 1400f);
            float babble = 0.35f + (0.3f * MathF.Sin((t * Mathf.Tau * 5f / 8f) + 0.4f)) + (0.25f * MathF.Sin((t * Mathf.Tau * 11f / 8f) + 2f)) + (0.15f * MathF.Sin(t * Mathf.Tau * 17f / 8f));
            return ((band * Math.Max(0.1f, babble)) + (Lowpass(ref lowC, input, 130f) * 0.35f)) * 1.3f;
        });
        float[] events = new float[water.Length];
        float[] times = [0.9f, 2.4f, 3.1f, 5.2f, 6.0f, 7.1f];
        foreach (float at in times)
        {
            Wrap(events, Bubbles(random, random.Int(1, 4)), at, random.Range(0.6f, 1f));
        }

        return Bed(0.5f, water, events);
    }

    /// <summary>A gurgle: a few bubbles, each a sine that climbs in pitch while it fades.</summary>
    private static float[] Bubbles(SeededRandom random, int count)
    {
        float[] data = new float[(int)(rate * (0.2f + (count * 0.14f)))];
        float at = 0f;
        for (int b = 0; b < count; b++)
        {
            float pitch = random.Range(180f, 420f);
            int length = (int)(random.Range(0.08f, 0.16f) * rate);
            int first = (int)(at * rate);
            for (int i = 0; i < length && first + i < data.Length; i++)
            {
                float t = i / (float)rate;
                data[first + i] += MathF.Sin(t * Mathf.Tau * pitch * (1f + (3f * t))) * MathF.Exp(-t * 22f) * MathF.Min(1f, t / 0.004f) * 0.8f;
            }

            at += random.Range(0.06f, 0.13f);
        }

        return data;
    }

    private static float[] Catacomb(SeededRandom random)
    {
        float low = 0f;
        float high = 0f;
        float[] wind = Looped(12f, t =>
        {
            float cutoff = 180f + (110f * MathF.Sin(t * Mathf.Tau * 3f / 12f));
            float swell = 0.55f + (0.3f * MathF.Sin(t * Mathf.Tau * 2f / 12f)) + (0.15f * MathF.Sin((t * Mathf.Tau / 12f) + 1f));
            float input = White(random);
            return (Lowpass(ref low, input, cutoff) + (0.3f * Lowpass(ref high, input, cutoff * 3f))) * swell;
        });
        float[] whispers = new float[wind.Length];
        float[] times = [1.2f, 3.8f, 6.1f, 8.3f, 10.4f];
        foreach (float at in times)
        {
            Wrap(whispers, Whisper(random), at, random.Range(0.12f, 0.2f));
        }

        return Bed(0.45f, wind, whispers);
    }

    /// <summary>A whisper: breath noise squeezed through a narrow band in two or three soft syllables.</summary>
    private static float[] Whisper(SeededRandom random)
    {
        float length = random.Range(0.9f, 1.5f);
        int count = (int)(length * rate);
        float[] data = new float[count];
        int syllables = random.Int(2, 4);
        float[] starts = new float[syllables];
        for (int s = 0; s < syllables; s++)
        {
            starts[s] = (s + random.Range(0f, 0.3f)) / syllables;
        }

        float centerA = random.Range(1500f, 2300f);
        float centerB = random.Range(2800f, 3800f);
        float lowA = 0f;
        float bandA = 0f;
        float lowB = 0f;
        float bandB = 0f;
        for (int i = 0; i < count; i++)
        {
            float progress = i / (float)count;
            float envelope = 0f;
            foreach (float start in starts)
            {
                float d = (progress - start - 0.12f) / 0.1f;
                envelope += MathF.Exp(-d * d);
            }

            float input = White(random);
            float ca = 2f * MathF.Sin(MathF.PI * centerA / rate);
            float cb = 2f * MathF.Sin(MathF.PI * centerB / rate);
            float highA = input - lowA - (0.25f * bandA);
            bandA += ca * highA;
            lowA += ca * bandA;
            float highB = input - lowB - (0.25f * bandB);
            bandB += cb * highB;
            lowB += cb * bandB;
            data[i] = (bandA + (0.6f * bandB)) * Math.Min(1f, envelope) * MathF.Sin(MathF.PI * progress);
        }

        return data;
    }

    /// <summary>The idle rumble of an engine: firing pulses at an exact integer rate so the loop is exact, a rough pulse-to-pulse flutter and a little exhaust noise.</summary>
    private static float[] Engine(SeededRandom random)
    {
        int count = rate * 2;
        float[] tone = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float flutter = 1f + (0.18f * MathF.Sin(t * Mathf.Tau * 3f)) + (0.08f * MathF.Sin(t * Mathf.Tau * 7f + 1f));
            float sum = 0f;
            for (int h = 1; h <= 14; h++)
            {
                sum += MathF.Sin(t * Mathf.Tau * 28f * h + (h * 0.7f)) / MathF.Pow(h, 0.9f);
            }

            tone[i] = sum * flutter;
        }

        float low = 0f;
        float[] noise = Looped(2f, t => Lowpass(ref low, White(random), 260f) * 0.9f);
        return Bed(0.5f, SmoothLoop(tone, 0.5f), noise);
    }

    private static float[] Handcar(SeededRandom random)
    {
        float low = 0f;
        float[] rumble = Looped(2f, t => Lowpass(ref low, White(random), 150f) * 0.6f);
        float[] data = new float[rumble.Length];
        for (int k = 0; k < 8; k++)
        {
            float at = k * 0.25f;
            float[] clack = Sum(HighPass(Noise(random, 0.05f, 0.6f, 0.001f, 0.04f, 6000f, 2500f), 0.1f), Tone(0.07f, 190f, 150f, 0, 0.7f, 0.001f, 0.06f));
            Wrap(data, clack, at, 1f);
            Wrap(data, clack, at + 0.075f, 0.6f);
        }

        float[] squeak = new float[(int)(rate * 0.3f)];
        for (int i = 0; i < squeak.Length; i++)
        {
            float t = i / (float)rate;
            squeak[i] = MathF.Sin(t * Mathf.Tau * (1700f + (260f * MathF.Sin(t * 14f)))) * MathF.Sin(MathF.PI * t / 0.3f) * 0.12f;
        }

        Wrap(data, squeak, 1.1f);
        return Bed(0.5f, rumble, data);
    }

    private static float[] Boat(SeededRandom random)
    {
        float lowA = 0f;
        float lowB = 0f;
        float[] water = Looped(2f, t =>
        {
            float input = White(random);
            float band = Lowpass(ref lowA, input, 1400f) - Lowpass(ref lowB, input, 260f);
            return band * (0.5f + (0.4f * MathF.Sin((t * Mathf.Tau * 5f / 2f) + 1f)));
        });
        float[] data = new float[water.Length];
        for (int k = 0; k < 5; k++)
        {
            Wrap(data, Sum(Tone(0.16f, 75f, 42f, 0, 1f, 0.002f, 0.14f), Noise(random, 0.15f, 0.5f, 0.002f, 0.12f, 600f, 150f)), k * 0.4f, 1f);
        }

        return Bed(0.5f, water, data);
    }
}
