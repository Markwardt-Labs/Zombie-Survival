namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] dailyNames = ["hencluck", "hensquawk", "gullscream", "dronebeep", "phonering", "phoneclick", "paperflutter", "arcsnap", "potsimmer", "potclank", "kiteflap", "cathiss"];

    /// <summary>Gets the names of the sounds of the happenings of the days.</summary>
    public static IReadOnlyList<string> Daily => dailyNames;

    /// <summary>Builds one of the happening sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildDaily(string name, SeededRandom random)
    {
        switch (name)
        {
            case "hencluck":
                {
                    List<float[]> clucks = [];
                    float[] times = [0f, 0.17f, 0.3f, 0.62f];
                    for (int i = 0; i < times.Length; i++)
                    {
                        float pitch = i == 3 ? 520f : 390f + (random.Float() * 60f);
                        clucks.Add(Place(Tone(i == 3 ? 0.16f : 0.07f, pitch, pitch * (i == 3 ? 0.7f : 0.82f), 1, 0.45f, 0.006f, i == 3 ? 0.14f : 0.055f, 9f), times[i]));
                    }

                    return Finish(0.24f, [.. clucks]);
                }

            case "hensquawk":
                {
                    List<float[]> cries = [];
                    for (int i = 0; i < 5; i++)
                    {
                        float pitch = 620f + (random.Float() * 260f);
                        cries.Add(Place(Tone(0.12f, pitch, pitch * 0.68f, 1, 0.5f, 0.008f, 0.1f, 18f), i * 0.13f));
                        cries.Add(Place(Noise(random, 0.09f, 0.35f, 0.02f, 0.07f, 3200f, 1200f), (i * 0.13f) + 0.05f));
                    }

                    return Finish(0.42f, [.. cries]);
                }

            case "gullscream":
                return Finish(0.3f, Tone(0.34f, 1250f, 880f, 1, 0.4f, 0.04f, 0.29f, 10f), Place(Tone(0.28f, 1180f, 800f, 1, 0.34f, 0.03f, 0.24f, 12f), 0.4f), Place(Tone(0.22f, 1100f, 760f, 1, 0.26f, 0.03f, 0.19f, 12f), 0.74f));
            case "dronebeep":
                return Finish(0.22f, Tone(0.08f, 1760f, 1760f, 0, 0.5f, 0.003f, 0.075f), Place(Tone(0.11f, 1320f, 1320f, 0, 0.5f, 0.003f, 0.1f), 0.13f));
            case "phonering":
                {
                    List<float[]> strikes = [];
                    for (int burst = 0; burst < 2; burst++)
                    {
                        for (int i = 0; i < 13; i++)
                        {
                            strikes.Add(Chime((burst * 0.75f) + (i * 0.042f), i % 2 == 0 ? 1480f : 1720f, 0.12f, 0.3f));
                        }
                    }

                    return Finish(0.34f, [.. strikes]);
                }

            case "phoneclick":
                return Finish(0.35f, Noise(random, 0.03f, 0.5f, 0.001f, 0.025f, 2600f, 900f), Place(Noise(random, 0.05f, 0.4f, 0.001f, 0.04f, 1500f, 500f), 0.09f), Place(Noise(random, 0.6f, 0.12f, 0.08f, 0.5f, 1900f, 1700f), 0.16f));
            case "paperflutter":
                {
                    List<float[]> flaps = [];
                    for (int i = 0; i < 6; i++)
                    {
                        flaps.Add(Place(HighPass(Noise(random, 0.05f, 0.45f, 0.004f, 0.04f, 7000f, 3000f), 0.2f), (i * 0.07f) + (random.Float() * 0.025f)));
                    }

                    return Finish(0.22f, [.. flaps]);
                }

            case "arcsnap":
                {
                    List<float[]> snaps = [Tone(0.9f, 100f, 100f, 1, 0.12f, 0.05f, 0.8f)];
                    for (int i = 0; i < 7; i++)
                    {
                        snaps.Add(Place(Noise(random, 0.02f, 0.7f, 0.0004f, 0.018f, 8000f, 3000f), random.Float() * 0.85f));
                    }

                    return Finish(0.3f, [.. snaps]);
                }

            case "potsimmer":
                {
                    List<float[]> bubbles = [Noise(random, 1.4f, 0.06f, 0.2f, 1.15f, 2400f, 1800f)];
                    for (int i = 0; i < 11; i++)
                    {
                        float pitch = 190f + (random.Float() * 220f);
                        bubbles.Add(Place(Tone(0.05f, pitch, pitch * 1.8f, 0, 0.35f, 0.008f, 0.04f), random.Float() * 1.3f));
                    }

                    return Finish(0.2f, [.. bubbles]);
                }

            case "potclank":
                return Finish(0.4f, Chime(0f, 430f, 0.3f, 0.5f), Chime(0.01f, 1030f, 0.18f, 0.2f), Noise(random, 0.05f, 0.35f, 0.001f, 0.04f, 3000f, 900f), Place(Chime(0f, 520f, 0.2f, 0.3f), 0.19f), Place(Noise(random, 0.3f, 0.25f, 0.04f, 0.25f, 1500f, 500f), 0.25f));
            case "kiteflap":
                {
                    List<float[]> cracks = [];
                    for (int i = 0; i < 4; i++)
                    {
                        cracks.Add(Place(Noise(random, 0.09f, 0.5f, 0.012f, 0.07f, 1700f, 500f), (i * 0.15f) + (random.Float() * 0.04f)));
                    }

                    return Finish(0.24f, [.. cracks]);
                }

            case "cathiss":
                return Finish(0.3f, HighPass(Noise(random, 0.42f, 0.8f, 0.03f, 0.38f, 8500f, 4000f), 0.25f), Tone(0.18f, 640f, 420f, 1, 0.16f, 0.02f, 0.15f, 30f));
            default:
                return null;
        }
    }
}
