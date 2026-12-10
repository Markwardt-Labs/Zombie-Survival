namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] sixteenthNames = ["wingflap", "flybuzz", "cormorant_croak", "rooster_crow", "skitter", "cartroll", "cartload"];

    /// <summary>Builds one of the round sixteen sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildSixteenth(string name, SeededRandom random)
    {
        switch (name)
        {
            case "wingflap":
                {
                    List<float[]> beats = [];
                    float at = 0f;
                    for (int i = 0; i < 7; i++)
                    {
                        beats.Add(Place(Noise(random, 0.06f, 0.6f - (i * 0.05f), 0.004f, 0.05f, 2200f, 700f), at));
                        beats.Add(Place(Tone(0.05f, 220f - (i * 8f), 150f, 0, 0.25f, 0.003f, 0.045f), at));
                        at += 0.07f + (i * 0.012f);
                    }

                    return Finish(0.45f, [.. beats]);
                }

            case "flybuzz":
                return Finish(0.25f, Tone(1.4f, 190f, 232f, 1, 0.45f, 0.2f, 1.2f, 70f), Tone(1.4f, 380f, 450f, 1, 0.2f, 0.2f, 1.2f, 90f), Noise(random, 1.4f, 0.08f, 0.2f, 1.2f, 3500f, 1500f));
            case "cormorant_croak":
                return Finish(0.4f, Tone(0.32f, 180f, 120f, 1, 0.5f, 0.03f, 0.28f, 22f), Noise(random, 0.3f, 0.2f, 0.03f, 0.26f, 1400f, 400f), Place(Tone(0.26f, 170f, 110f, 1, 0.45f, 0.03f, 0.22f, 22f), 0.4f), Place(Noise(random, 0.24f, 0.16f, 0.03f, 0.2f, 1300f, 400f), 0.4f));
            case "rooster_crow":
                return Finish(0.4f, Tone(0.16f, 480f, 760f, 1, 0.5f, 0.015f, 0.14f, 6f), Place(Tone(0.12f, 780f, 740f, 1, 0.5f, 0.01f, 0.1f), 0.2f), Place(Tone(0.2f, 760f, 700f, 1, 0.5f, 0.01f, 0.18f, 6f), 0.36f), Place(Tone(0.6f, 700f, 480f, 1, 0.5f, 0.03f, 0.55f, 16f), 0.6f), Place(Noise(random, 0.6f, 0.08f, 0.03f, 0.5f, 3000f, 1200f), 0.6f));
            case "cartroll":
                {
                    // Iron tyres over grit, with the axle groaning once.
                    List<float[]> parts = [Noise(random, 0.45f, 0.45f, 0.05f, 0.38f, 900f, 120f), Tone(0.22f, 420f + (random.Float() * 60f), 330f, 1, 0.12f, 0.05f, 0.18f, 18f)];
                    float at = 0.02f;
                    for (int i = 0; i < 5; i++)
                    {
                        parts.Add(Place(Tone(0.04f, 150f + (random.Float() * 80f), 80f, 0, 0.35f, 0.002f, 0.035f), at));
                        parts.Add(Place(Noise(random, 0.02f, 0.35f, 0.001f, 0.018f, 5200f, 1800f), at));
                        at += 0.07f + (random.Float() * 0.04f);
                    }

                    return Finish(0.35f, [.. parts]);
                }

            case "cartload":
                return Finish(0.55f, Tone(0.22f, 110f, 55f, 0, 0.8f, 0.003f, 0.2f), Noise(random, 0.18f, 0.5f, 0.002f, 0.15f, 2200f, 250f), Place(Tone(0.14f, 160f, 90f, 0, 0.5f, 0.003f, 0.12f), 0.17f), Place(Noise(random, 0.12f, 0.35f, 0.002f, 0.1f, 4000f, 900f), 0.2f), Place(Noise(random, 0.05f, 0.25f, 0.001f, 0.045f, 6000f, 2500f), 0.33f));
            case "skitter":
                {
                    List<float[]> ticks = [];
                    float at = 0f;
                    for (int i = 0; i < 9; i++)
                    {
                        ticks.Add(Place(Noise(random, 0.02f, 0.5f, 0.001f, 0.015f, 7000f, 3000f), at));
                        at += 0.03f + (random.Float() * 0.04f);
                    }

                    return Finish(0.3f, [.. ticks]);
                }

            default:
                return null;
        }
    }
}
