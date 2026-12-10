namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] skyNames = ["geesehonk", "burnerroar", "jetfar", "batchitter", "rocketpop", "starlingrush", "farplane", "farrumble", "sondebeep", "vulturecry"];

    /// <summary>Gets the names of the sounds of the things that cross the sky: geese calling, a balloon burner, a jet very far off, a swarm of bats, a signal rocket, a flock of starlings, a drop plane, dry thunder, a weather balloon and vultures.</summary>
    public static IReadOnlyList<string> Sky => skyNames;

    /// <summary>Builds one of the sky sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildSky(string name, SeededRandom random)
    {
        switch (name)
        {
            case "geesehonk":
                {
                    List<float[]> calls = [];
                    float[] times = [0f, 0.22f, 0.62f, 0.8f, 1.3f, 1.75f];
                    for (int i = 0; i < times.Length; i++)
                    {
                        float pitch = 330f + (i % 2 * 55f) + (random.Float() * 30f);
                        calls.Add(Place(Tone(0.17f, pitch, pitch * 0.82f, 1, 0.45f, 0.02f, 0.14f, 12f), times[i]));
                        calls.Add(Place(Tone(0.17f, pitch * 2.02f, pitch * 1.7f, 2, 0.1f, 0.02f, 0.13f), times[i]));
                    }

                    return Finish(0.35f, [.. calls]);
                }

            case "burnerroar":
                return Finish(0.35f, Noise(random, 1.5f, 0.7f, 0.12f, 1.35f, 900f, 650f), Noise(random, 1.5f, 0.25f, 0.08f, 1.3f, 3200f, 2200f), Tone(1.5f, 70f, 64f, 0, 0.2f, 0.1f, 1.3f, 7f));
            case "jetfar":
                return Finish(0.28f, Noise(random, 4.5f, 0.6f, 1.8f, 2.6f, 380f, 140f), Tone(4.5f, 118f, 74f, 0, 0.18f, 1.6f, 2.7f));
            case "batchitter":
                {
                    List<float[]> chirps = [Noise(random, 1.6f, 0.08f, 0.2f, 1.3f, 5000f, 3500f)];
                    for (int i = 0; i < 26; i++)
                    {
                        float pitch = 2600f + (random.Float() * 1800f);
                        chirps.Add(Place(Tone(0.035f, pitch, pitch * 1.25f, 0, 0.25f, 0.004f, 0.028f), random.Float() * 1.45f));
                    }

                    return Finish(0.3f, [.. chirps]);
                }

            case "rocketpop":
                {
                    List<float[]> parts =
                    [
                        Noise(random, 2.9f, 0.16f, 0.3f, 2.5f, 1400f, 4200f),
                        Place(Tone(0.35f, 140f, 50f, 0, 0.9f, 0.002f, 0.32f), 3f),
                        Place(Noise(random, 0.5f, 0.6f, 0.001f, 0.45f, 2600f, 500f), 3f),
                    ];
                    for (int i = 0; i < 18; i++)
                    {
                        parts.Add(Place(Noise(random, 0.03f, 0.25f, 0.0005f, 0.025f, 7000f, 3000f), 3.5f + (random.Float() * 1.7f)));
                    }

                    return Finish(0.4f, [.. parts]);
                }

            case "starlingrush":
                {
                    List<float[]> flock = [Noise(random, 2.4f, 0.4f, 0.8f, 1.5f, 3200f, 1500f)];
                    for (int i = 0; i < 40; i++)
                    {
                        float pitch = 2400f + (random.Float() * 2200f);
                        flock.Add(Place(Tone(0.045f, pitch, pitch * 0.78f, 0, 0.12f, 0.005f, 0.036f), random.Float() * 2.2f));
                    }

                    return Finish(0.24f, [.. flock]);
                }

            case "farplane":
                return Finish(0.22f, Tone(3.8f, 96f, 82f, 1, 0.4f, 1.4f, 2.3f, 21f), Tone(3.8f, 144f, 124f, 0, 0.2f, 1.6f, 2.1f, 21f), Noise(random, 3.8f, 0.2f, 1.5f, 2.2f, 420f, 220f));
            case "farrumble":
                return Finish(0.26f, Place(Noise(random, 2.6f, 0.8f, 0.3f, 2.2f, 240f, 70f), 1.6f), Place(Tone(2.4f, 52f, 38f, 0, 0.4f, 0.4f, 1.9f, 5f), 1.8f));
            case "sondebeep":
                return Finish(0.16f, Tone(0.09f, 1750f, 1750f, 0, 0.5f, 0.005f, 0.08f), Place(Tone(0.09f, 1750f, 1750f, 0, 0.4f, 0.005f, 0.08f), 0.5f), Place(Tone(0.09f, 1750f, 1750f, 0, 0.3f, 0.005f, 0.08f), 1f));
            case "vulturecry":
                return Finish(0.25f, Tone(0.5f, 1050f, 640f, 2, 0.22f, 0.05f, 0.4f, 34f), Noise(random, 0.5f, 0.2f, 0.08f, 0.4f, 2600f, 1500f), Place(Tone(0.4f, 920f, 560f, 2, 0.16f, 0.05f, 0.32f, 31f), 0.9f));
            default:
                return null;
        }
    }
}
