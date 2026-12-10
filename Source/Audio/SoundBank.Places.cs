namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] placeNames =
    [
        "clocktick", "tapdrip", "pipeknock", "pianostring", "vendsettle", "drumsettle", "pewcreak", "floorcreak", "ventwhistle", "sheetgroan", "shelfsettle",
        "turbinecreak", "wirewhine", "tankgroan", "ratsqueak", "railtick", "sluiceslap", "bonesettle",
    ];

    /// <summary>Gets the names of the sounds of particular places: what ticks, drips, knocks and creaks in rooms, on roofs and under the ground.</summary>
    public static IReadOnlyList<string> Places => placeNames;

    /// <summary>Builds one of the place sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildPlace(string name, SeededRandom random)
    {
        switch (name)
        {
            case "clocktick":
                {
                    List<float[]> ticks = [];
                    for (int i = 0; i < 6; i++)
                    {
                        float pitch = i % 2 == 0 ? 2300f : 1700f;
                        ticks.Add(Place(Tone(0.03f, pitch, pitch * 0.8f, 0, 0.5f, 0.001f, 0.025f), i * 0.5f));
                        ticks.Add(Place(Noise(random, 0.015f, 0.35f, 0.0005f, 0.012f, 5000f, 2500f), i * 0.5f));
                    }

                    return Finish(0.22f, [.. ticks]);
                }

            case "tapdrip":
                {
                    List<float[]> drops = [];
                    float at = 0f;
                    for (int i = 0; i < 4; i++)
                    {
                        drops.Add(Place(Tone(0.06f, 900f, 1650f, 0, 0.5f, 0.002f, 0.055f), at));
                        drops.Add(Place(Chime(0f, 3100f, 0.07f, 0.12f), at + 0.01f));
                        at += 0.42f + (random.Float() * 0.12f);
                    }

                    return Finish(0.28f, [.. drops]);
                }

            case "pipeknock":
                return Finish(0.36f, Chime(0f, 310f, 0.35f, 0.5f), Chime(0f, 842f, 0.18f, 0.2f), Place(Chime(0f, 296f, 0.3f, 0.4f), 0.27f), Place(Chime(0f, 330f, 0.5f, 0.3f), 0.72f), Noise(random, 0.05f, 0.3f, 0.001f, 0.045f, 1800f, 600f));
            case "pianostring":
                return Finish(0.24f, Chime(0f, 196f, 2.2f, 0.4f), Chime(0.03f, 207.6f, 1.9f, 0.25f), Chime(0.05f, 392.8f, 1.2f, 0.1f), Noise(random, 0.04f, 0.15f, 0.001f, 0.035f, 2400f, 800f));
            case "vendsettle":
                return Finish(0.36f, Tone(0.12f, 120f, 70f, 0, 0.6f, 0.002f, 0.11f), Noise(random, 0.1f, 0.3f, 0.001f, 0.09f, 1600f, 400f), Place(Chime(0f, 640f, 0.18f, 0.2f), 0.18f), Place(Tone(0.09f, 170f, 110f, 0, 0.35f, 0.002f, 0.08f), 0.34f), Place(Chime(0f, 1480f, 0.12f, 0.1f), 0.38f));
            case "drumsettle":
                return Finish(0.34f, Tone(0.55f, 92f, 70f, 0, 0.5f, 0.02f, 0.5f), Chime(0.02f, 233f, 0.6f, 0.2f), Place(Tone(0.35f, 80f, 62f, 0, 0.35f, 0.02f, 0.3f), 0.5f), Noise(random, 0.4f, 0.1f, 0.05f, 0.3f, 700f, 200f));
            case "pewcreak":
                return Finish(0.3f, Tone(0.7f, 190f, 148f, 1, 0.4f, 0.12f, 0.55f, 34f), Noise(random, 0.65f, 0.12f, 0.1f, 0.5f, 1100f, 400f), Place(Tone(0.18f, 130f, 100f, 1, 0.25f, 0.02f, 0.15f, 26f), 0.85f));
            case "floorcreak":
                return Finish(0.28f, Tone(0.28f, 330f, 410f, 1, 0.35f, 0.07f, 0.2f, 46f), Place(Tone(0.4f, 390f, 270f, 1, 0.3f, 0.05f, 0.33f, 52f), 0.34f), Noise(random, 0.7f, 0.08f, 0.1f, 0.55f, 1700f, 600f));
            case "ventwhistle":
                return Finish(0.2f, HighPass(Noise(random, 1.6f, 0.4f, 0.5f, 1.05f, 2400f, 1500f), 0.12f), Tone(1.6f, 640f, 590f, 0, 0.1f, 0.6f, 0.9f, 9f), Tone(1.6f, 963f, 900f, 0, 0.05f, 0.7f, 0.8f, 11f));
            case "sheetgroan":
                return Finish(0.32f, Tone(1.1f, 84f, 66f, 1, 0.35f, 0.3f, 0.75f, 18f), Chime(0.2f, 417f, 0.9f, 0.18f), Chime(0.55f, 553f, 0.7f, 0.12f), Noise(random, 1.1f, 0.1f, 0.3f, 0.75f, 900f, 300f));
            case "shelfsettle":
                return Finish(0.28f, Chime(0f, 1730f, 0.12f, 0.3f), Chime(0.09f, 2210f, 0.1f, 0.22f), Chime(0.2f, 1310f, 0.16f, 0.2f), Place(Tone(0.08f, 190f, 120f, 0, 0.4f, 0.002f, 0.07f), 0.03f), Place(Noise(random, 0.12f, 0.15f, 0.01f, 0.1f, 2600f, 900f), 0.22f));
            case "turbinecreak":
                {
                    List<float[]> turns = [];
                    for (int i = 0; i < 3; i++)
                    {
                        float at = i * 0.52f;
                        turns.Add(Place(Tone(0.26f, 560f - (i * 30f), 440f, 1, 0.25f, 0.06f, 0.18f, 40f), at));
                        turns.Add(Place(Noise(random, 0.3f, 0.3f, 0.1f, 0.18f, 900f, 300f), at + 0.2f));
                    }

                    return Finish(0.3f, [.. turns]);
                }

            case "wirewhine":
                return Finish(0.18f, Tone(1.7f, 880f, 940f, 0, 0.4f, 0.6f, 1.05f, 14f), Tone(1.7f, 1318f, 1402f, 0, 0.18f, 0.8f, 0.85f, 17f), HighPass(Noise(random, 1.7f, 0.12f, 0.5f, 1.1f, 4000f, 2000f), 0.2f));
            case "tankgroan":
                {
                    List<float[]> tank = [Tone(1.2f, 58f, 46f, 0, 0.6f, 0.25f, 0.9f, 7f), Chime(0.1f, 164f, 1f, 0.25f)];
                    for (int i = 0; i < 3; i++)
                    {
                        float pitch = 380f + (random.Float() * 260f);
                        tank.Add(Place(Tone(0.08f, pitch, pitch * 1.6f, 0, 0.18f, 0.005f, 0.07f), 0.7f + (i * 0.23f)));
                    }

                    return Finish(0.38f, [.. tank]);
                }

            case "ratsqueak":
                {
                    List<float[]> squeaks = [];
                    float at = 0f;
                    for (int i = 0; i < 4; i++)
                    {
                        float pitch = 3200f + (random.Float() * 900f);
                        squeaks.Add(Place(Tone(0.06f, pitch, pitch * 1.18f, 0, 0.4f, 0.006f, 0.05f), at));
                        squeaks.Add(Place(Noise(random, 0.02f, 0.25f, 0.001f, 0.015f, 7000f, 3500f), at + 0.07f));
                        at += 0.1f + (random.Float() * 0.12f);
                    }

                    return Finish(0.18f, [.. squeaks]);
                }

            case "railtick":
                return Finish(0.3f, Chime(0f, 1240f, 0.3f, 0.3f), Chime(0.16f, 1236f, 0.28f, 0.2f), Place(Chime(0f, 1240f, 0.3f, 0.14f), 0.62f), Place(Chime(0f, 1236f, 0.26f, 0.09f), 0.78f), Noise(random, 0.9f, 0.08f, 0.35f, 0.5f, 260f, 120f));
            case "sluiceslap":
                return Finish(0.36f, Noise(random, 0.7f, 0.5f, 0.09f, 0.55f, 900f, 200f), Tone(0.3f, 96f, 52f, 0, 0.45f, 0.01f, 0.27f), Place(Noise(random, 0.5f, 0.25f, 0.12f, 0.36f, 1900f, 500f), 0.5f), Place(Tone(0.1f, 420f, 760f, 0, 0.15f, 0.01f, 0.08f), 1.05f));
            case "bonesettle":
                {
                    List<float[]> clicks = [Noise(random, 0.8f, 0.07f, 0.2f, 0.55f, 600f, 200f)];
                    float at = 0.05f;
                    for (int i = 0; i < 5; i++)
                    {
                        float pitch = 520f + (random.Float() * 480f);
                        clicks.Add(Place(Tone(0.04f, pitch, pitch * 0.7f, 0, 0.45f * MathF.Pow(0.82f, i), 0.001f, 0.035f), at));
                        clicks.Add(Place(Noise(random, 0.02f, 0.2f, 0.0005f, 0.016f, 3000f, 1200f), at));
                        at += 0.07f + (random.Float() * 0.14f);
                    }

                    return Finish(0.26f, [.. clicks]);
                }

            default:
                return null;
        }
    }

    // A big still room: a low breath of air that rises and falls and two deep tones the walls hold.
    private static float[] HallAir(SeededRandom random)
    {
        float low = 0f;
        float mid = 0f;
        float[] air = Looped(11f, t =>
        {
            float input = White(random);
            float swell = 0.7f + (0.3f * MathF.Sin(t * Mathf.Tau * 2f / 11f));
            return (Lowpass(ref low, input, 130f) + (0.22f * Lowpass(ref mid, input, 520f))) * swell;
        });
        float[] tone = new float[air.Length];
        for (int i = 0; i < tone.Length; i++)
        {
            float t = i / (float)rate;
            tone[i] = (MathF.Sin(t * Mathf.Tau * 64f) * 0.06f * (0.5f + (0.5f * MathF.Sin(t * Mathf.Tau / 11f)))) + (MathF.Sin(t * Mathf.Tau * 96f) * 0.035f * (0.5f + (0.5f * MathF.Cos(t * Mathf.Tau * 2f / 11f))));
        }

        return Bed(0.34f, air, tone);
    }

    // A shed of tin and block: wind finding the gaps in short whistles over a hollow draught, and now and then a sheet that ticks.
    private static float[] Works(SeededRandom random)
    {
        float low = 0f;
        float high = 0f;
        float floor = 0f;
        float[] draught = Looped(10f, t =>
        {
            float input = White(random);
            float gap = MathF.Max(0f, MathF.Sin(t * Mathf.Tau * 3f / 10f));
            float band = Lowpass(ref high, input, 1500f) - Lowpass(ref low, input, 700f);
            return (Lowpass(ref floor, input, 240f) * 0.8f) + (band * gap * gap * 0.9f);
        });
        float[] ticks = [1.4f, 3.9f, 4.2f, 7.6f];
        foreach (float at in ticks)
        {
            Wrap(draught, Chime(0f, random.Range(500f, 900f), 0.2f, 0.12f), at);
        }

        return Bed(0.4f, draught);
    }

    // A clinic or station: a thin steady draught in the ducts, narrow and even.
    private static float[] Ward(SeededRandom random)
    {
        float a = 0f;
        float b = 0f;
        float c = 0f;
        float[] duct = Looped(8f, t =>
        {
            float input = White(random);
            float band = Lowpass(ref a, input, 2200f) - Lowpass(ref b, input, 1200f);
            return ((band * 0.9f) + (Lowpass(ref c, input, 180f) * 0.7f)) * (0.9f + (0.1f * MathF.Sin(t * Mathf.Tau / 8f)));
        });
        float[] tone = new float[duct.Length];
        for (int i = 0; i < tone.Length; i++)
        {
            float t = i / (float)rate;
            tone[i] = MathF.Sin(t * Mathf.Tau * 410f) * 0.012f * (0.6f + (0.4f * MathF.Sin(t * Mathf.Tau * 3f / 8f)));
        }

        return Bed(0.28f, duct, tone);
    }

    // The great sewers: a wide roar of falling water with deep drops into it.
    private static float[] Cistern(SeededRandom random)
    {
        float low = 0f;
        float mid = 0f;
        float rumble = 0f;
        float[] fall = Looped(12f, t =>
        {
            float input = White(random);
            float swell = 0.8f + (0.2f * MathF.Sin(t * Mathf.Tau * 3f / 12f));
            return ((Lowpass(ref low, input, 900f) * 0.5f) + (Lowpass(ref rumble, input, 90f) * 1.4f) + (Lowpass(ref mid, input, 2600f) * 0.12f)) * swell;
        });
        float[] times = [1.1f, 3.4f, 6.2f, 7.1f, 10.3f];
        foreach (float at in times)
        {
            float[] drop = Drip(random.Range(500f, 900f));
            Wrap(fall, drop, at, 0.5f);
            Wrap(fall, drop, at + 0.34f, 0.2f);
        }

        return Bed(0.5f, fall);
    }
}
