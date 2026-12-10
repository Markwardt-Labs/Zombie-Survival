namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    // A house settling: a soft draught in the flue and now and then a board or a beam taking the weight.
    private static float[] Hearth(SeededRandom random)
    {
        float low = 0f;
        float[] draught = Looped(12f, t => Lowpass(ref low, White(random), 190f) * (0.7f + (0.25f * MathF.Sin(t * Mathf.Tau * 2f / 12f))));
        float[] boards = new float[draught.Length];
        foreach (float at in new[] { 1.7f, 4.9f, 6.2f, 9.8f })
        {
            Wrap(boards, Groan(random, random.Range(95f, 150f), random.Range(0.35f, 0.8f)), at, random.Range(0.16f, 0.3f));
        }

        return Bed(0.35f, draught, boards);
    }

    // A food room gone off: flies coming and going, a slow drip and the thin air of a dead cold room.
    private static float[] Larder(SeededRandom random)
    {
        float low = 0f;
        float[] air = Looped(10f, t => Lowpass(ref low, White(random), 420f) * 0.5f);
        float[] events = new float[air.Length];
        foreach (float at in new[] { 0.8f, 4.1f, 7.0f })
        {
            Wrap(events, Fly(random, random.Range(1.2f, 2.2f)), at, random.Range(0.5f, 0.8f));
        }

        foreach (float at in new[] { 2.6f, 6.3f, 9.1f })
        {
            Wrap(events, Drip(random.Range(900f, 1400f)), at, 0.22f);
        }

        return Bed(0.35f, air, events);
    }

    // Crickets in the dark, heard through a wall and a window.
    private static float[] NightPane(SeededRandom random)
    {
        float low = 0f;
        float[] air = Looped(8f, t => Lowpass(ref low, White(random), 300f) * 0.35f);
        float[] crickets = new float[air.Length];
        for (float at = 0.15f; at < 8f; at += 0.62f)
        {
            Wrap(crickets, Cricket(3900f), at + random.Range(0f, 0.05f), 0.15f);
        }

        for (float at = 0.5f; at < 8f; at += 1.13f)
        {
            Wrap(crickets, Cricket(3400f), at + random.Range(0f, 0.08f), 0.09f);
        }

        return Bed(0.3f, air, crickets);
    }

    // The first birds, muffled by the glass.
    private static float[] DawnPane(SeededRandom random)
    {
        float low = 0f;
        float[] air = Looped(12f, t => Lowpass(ref low, White(random), 340f) * 0.45f);
        float[] birds = new float[air.Length];
        foreach (float at in new[] { 0.6f, 2.1f, 2.5f, 4.7f, 6.0f, 8.4f, 8.7f, 10.9f })
        {
            float pitch = random.Range(2100f, 3300f);
            int notes = random.Int(2, 5);
            for (int note = 0; note < notes; note++)
            {
                Wrap(birds, Peep(pitch * (1f + (0.07f * note))), at + (note * 0.11f), random.Range(0.1f, 0.18f));
            }
        }

        return Bed(0.3f, air, birds);
    }

    // One chirp of a cricket: three short pulses.
    private static float[] Cricket(float pitch)
    {
        float[] data = new float[(int)(rate * 0.13f)];
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            float pulse = t % 0.045f;
            data[i] = pulse < 0.022f ? MathF.Sin(t * Mathf.Tau * pitch) * MathF.Sin(MathF.PI * pulse / 0.022f) : 0f;
        }

        return data;
    }

    private static float[] Peep(float pitch)
    {
        float[] data = new float[(int)(rate * 0.09f)];
        for (int i = 0; i < data.Length; i++)
        {
            float progress = i / (float)data.Length;
            float t = i / (float)rate;
            data[i] = MathF.Sin(t * Mathf.Tau * pitch * (1f + (0.18f * progress))) * MathF.Sin(MathF.PI * progress);
        }

        return data;
    }

    // A fly passing: a rough buzz that swells as it comes by and wanders in pitch.
    private static float[] Fly(SeededRandom random, float length)
    {
        float[] data = new float[(int)(rate * length)];
        float phase = 0f;
        float wander = random.Range(0f, 6f);
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            phase += (178f + (26f * MathF.Sin((t * 9f) + wander)) + (12f * MathF.Sin(t * 23f))) / rate;
            float saw = (((phase % 1f) * 2f) - 1f) * 0.35f;
            data[i] = saw * MathF.Pow(MathF.Sin(MathF.PI * i / data.Length), 2f);
        }

        return data;
    }
}
