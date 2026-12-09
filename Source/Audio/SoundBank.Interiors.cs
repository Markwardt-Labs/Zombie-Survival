namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] interiorNames =
    [
        "swing_fist", "swing_blade", "swing_heavy", "swing_long",
        "open_wood", "open_metal", "open_crate", "open_cloth", "open_cold", "open_shelf",
        "pickup_ammo", "pickup_food", "pickup_med", "pickup_steel", "pickup_junk", "pickup_tool",
        "door_glass", "door_metal", "door_plank",
        "groan_deep", "groan_high", "groan_wet", "groan_wheeze",
        "gunshot_echo", "gunshot_water",
    ];

    /// <summary>Gets the names of the sounds that follow what is there: swings by weapon, containers by kind, pickups by item, doors by make, zombie voices by build and far gunfire by district.</summary>
    public static IReadOnlyList<string> Interiors => interiorNames;

    /// <summary>Builds one of the interior sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildInteriors(string name, SeededRandom random)
    {
        switch (name)
        {
            case "swing_fist":
                return Finish(0.28f, Noise(random, 0.1f, 0.5f, 0.02f, 0.08f, 1400f, 300f));
            case "swing_blade":
                return Finish(0.4f, HighPass(Noise(random, 0.13f, 0.6f, 0.02f, 0.11f, 7000f, 2500f), 0.25f), Tone(0.1f, 2400f, 1700f, 0, 0.06f, 0.02f, 0.08f));
            case "swing_heavy":
                return Finish(0.45f, Noise(random, 0.24f, 0.7f, 0.07f, 0.17f, 1500f, 220f), Tone(0.22f, 110f, 62f, 0, 0.25f, 0.06f, 0.16f));
            case "swing_long":
                return Finish(0.4f, Noise(random, 0.2f, 0.6f, 0.05f, 0.15f, 2600f, 500f), Tone(0.18f, 300f, 180f, 0, 0.12f, 0.05f, 0.13f));
            case "open_wood":
                return Finish(0.4f, Noise(random, 0.28f, 0.35f, 0.05f, 0.22f, 1300f, 500f), Place(Tone(0.08f, 170f, 120f, 0, 0.7f, 0.002f, 0.07f), 0.26f), Place(Noise(random, 0.2f, 0.2f, 0.03f, 0.17f, 2400f, 800f), 0.36f));
            case "open_metal":
                return Finish(0.4f, Chime(0f, 520f, 0.28f, 0.35f), Chime(0f, 1370f, 0.18f, 0.2f), Place(Noise(random, 0.25f, 0.3f, 0.04f, 0.2f, 4000f, 1500f), 0.08f), Place(Chime(0f, 790f, 0.2f, 0.25f), 0.3f));
            case "open_crate":
                return Finish(0.42f, Tone(0.22f, 210f, 330f, 1, 0.25f, 0.03f, 0.18f, 30f), Place(Noise(random, 0.1f, 0.6f, 0.002f, 0.08f, 2600f, 600f), 0.2f), Place(Tone(0.1f, 140f, 80f, 0, 0.6f, 0.002f, 0.09f), 0.22f), Place(Noise(random, 0.16f, 0.25f, 0.02f, 0.13f, 3000f, 900f), 0.36f));
            case "open_cloth":
                {
                    List<float[]> rustle = [];
                    for (int i = 0; i < 4; i++)
                    {
                        rustle.Add(Place(Noise(random, 0.12f, 0.4f, 0.04f, 0.09f, 2800f, 900f), i * 0.11f));
                    }

                    rustle.Add(Place(HighPass(Noise(random, 0.12f, 0.35f, 0.005f, 0.1f, 6000f, 3500f), 0.2f), 0.46f));
                    return Finish(0.32f, [.. rustle]);
                }

            case "open_cold":
                return Finish(0.38f, Tone(0.09f, 130f, 80f, 0, 0.55f, 0.003f, 0.08f), Place(Chime(0f, 2100f, 0.09f, 0.3f), 0.12f), Place(Chime(0f, 2600f, 0.1f, 0.25f), 0.2f), Place(Noise(random, 0.35f, 0.12f, 0.1f, 0.25f, 1800f, 900f), 0.1f));
            case "open_shelf":
                return Finish(0.36f, Place(Noise(random, 0.06f, 0.55f, 0.002f, 0.05f, 2200f, 800f), 0.02f), Place(Tone(0.05f, 260f, 190f, 0, 0.4f, 0.002f, 0.045f), 0.02f), Place(Noise(random, 0.06f, 0.45f, 0.002f, 0.05f, 2600f, 900f), 0.17f), Place(Noise(random, 0.22f, 0.25f, 0.05f, 0.16f, 3600f, 1200f), 0.24f), Place(Tone(0.07f, 190f, 130f, 0, 0.45f, 0.002f, 0.06f), 0.44f));
            case "pickup_ammo":
                return Finish(0.4f, Chime(0f, 3300f, 0.07f, 0.4f), Chime(0.045f, 2700f, 0.07f, 0.4f), Chime(0.09f, 3700f, 0.09f, 0.35f), Place(Noise(random, 0.03f, 0.3f, 0.0005f, 0.025f, 5000f, 2500f), 0.12f));
            case "pickup_food":
                return Finish(0.4f, Tone(0.07f, 420f, 300f, 0, 0.5f, 0.002f, 0.06f), Chime(0.01f, 1250f, 0.09f, 0.18f), Place(Noise(random, 0.1f, 0.2f, 0.01f, 0.08f, 3500f, 1500f), 0.08f));
            case "pickup_med":
                {
                    List<float[]> pills = [];
                    for (int i = 0; i < 6; i++)
                    {
                        pills.Add(Place(Noise(random, 0.02f, 0.45f, 0.0005f, 0.017f, 6000f, 3000f), (i * 0.025f) + (random.Float() * 0.01f)));
                    }

                    pills.Add(Place(Tone(0.08f, 880f, 880f, 0, 0.2f, 0.002f, 0.07f), 0.17f));
                    return Finish(0.38f, [.. pills]);
                }

            case "pickup_steel":
                return Finish(0.4f, Chime(0f, 940f, 0.22f, 0.4f), Chime(0f, 2230f, 0.14f, 0.22f), HighPass(Noise(random, 0.14f, 0.35f, 0.03f, 0.11f, 7000f, 4000f), 0.2f));
            case "pickup_junk":
                return Finish(0.35f, Noise(random, 0.07f, 0.5f, 0.001f, 0.06f, 2400f, 700f), Place(Noise(random, 0.06f, 0.4f, 0.001f, 0.05f, 3200f, 900f), 0.07f), Place(Tone(0.08f, 240f, 160f, 0, 0.4f, 0.002f, 0.07f), 0.1f));
            case "pickup_tool":
                return Finish(0.38f, Tone(0.05f, 700f, 620f, 2, 0.2f, 0.001f, 0.045f), Place(Chime(0f, 1500f, 0.12f, 0.35f), 0.06f), Place(Noise(random, 0.05f, 0.25f, 0.001f, 0.04f, 4000f, 1500f), 0.02f));
            case "door_glass":
                return Finish(0.45f, Tone(0.2f, 190f, 130f, 0, 0.35f, 0.004f, 0.17f), Noise(random, 0.18f, 0.25f, 0.002f, 0.14f, 2200f, 600f), Chime(0.08f, 1760f, 0.5f, 0.28f), Chime(0.16f, 2350f, 0.45f, 0.22f), Place(Noise(random, 0.06f, 0.2f, 0.001f, 0.05f, 6000f, 3000f), 0.05f));
            case "door_metal":
                return Finish(0.45f, Tone(0.3f, 95f, 70f, 0, 0.6f, 0.002f, 0.27f), Chime(0.01f, 440f, 0.55f, 0.28f), Chime(0.01f, 1170f, 0.35f, 0.15f), Noise(random, 0.14f, 0.4f, 0.001f, 0.12f, 3000f, 800f));
            case "door_plank":
                return Finish(0.42f, Tone(0.42f, 260f, 380f, 1, 0.22f, 0.08f, 0.34f, 38f), Place(Tone(0.12f, 150f, 90f, 0, 0.6f, 0.002f, 0.1f), 0.38f), Place(Noise(random, 0.1f, 0.35f, 0.002f, 0.08f, 1500f, 400f), 0.38f));
            case "groan_deep":
                return Finish(0.55f, Tone(1.1f, 62f, 40f, 1, 0.55f, 0.14f, 0.92f, 4f), Tone(1.1f, 124f, 82f, 1, 0.2f, 0.14f, 0.92f, 5f), Noise(random, 1.05f, 0.16f, 0.14f, 0.88f, 450f, 90f));
            case "groan_high":
                return Finish(0.45f, Tone(0.6f, 175f, 130f, 1, 0.5f, 0.05f, 0.52f, 11f), Tone(0.6f, 350f, 250f, 1, 0.18f, 0.05f, 0.52f, 13f), Noise(random, 0.55f, 0.14f, 0.05f, 0.48f, 1600f, 400f));
            case "groan_wet":
                {
                    List<float[]> gurgle = [Tone(0.9f, 88f, 58f, 1, 0.4f, 0.1f, 0.78f, 6f)];
                    for (int i = 0; i < 9; i++)
                    {
                        float pitch = 170f + (random.Float() * 190f);
                        gurgle.Add(Place(Tone(0.07f, pitch, pitch * 1.7f, 0, 0.3f, 0.01f, 0.055f), 0.06f + (i * 0.085f)));
                    }

                    gurgle.Add(Noise(random, 0.85f, 0.14f, 0.1f, 0.72f, 800f, 150f));
                    return Finish(0.45f, [.. gurgle]);
                }

            case "groan_wheeze":
                return Finish(0.4f, HighPass(Noise(random, 0.85f, 0.5f, 0.22f, 0.6f, 2600f, 700f), 0.06f), Tone(0.85f, 118f, 90f, 1, 0.2f, 0.15f, 0.68f, 9f), Place(Noise(random, 0.2f, 0.25f, 0.06f, 0.13f, 1500f, 500f), 0.9f));
            case "gunshot_echo":
                {
                    float[] crack = Mix(Noise(random, 0.4f, 0.55f, 0.002f, 0.35f, 1300f, 180f), Tone(0.28f, 90f, 40f, 0, 0.4f, 0.002f, 0.25f));
                    return Finish(0.4f, crack, Place(Scale(crack, 0.5f), 0.31f), Place(Scale(crack, 0.26f), 0.57f), Place(Scale(crack, 0.13f), 0.9f));
                }

            case "gunshot_water":
                return Finish(0.38f, Noise(random, 0.35f, 0.5f, 0.002f, 0.3f, 1000f, 150f), Tone(0.3f, 80f, 38f, 0, 0.4f, 0.002f, 0.26f), Place(Noise(random, 1.5f, 0.2f, 0.25f, 1.2f, 600f, 90f), 0.2f));
            default:
                return null;
        }
    }

    private static float[] Scale(float[] data, float factor)
    {
        float[] scaled = new float[data.Length];
        for (int i = 0; i < data.Length; i++)
        {
            scaled[i] = data[i] * factor;
        }

        return scaled;
    }
}
