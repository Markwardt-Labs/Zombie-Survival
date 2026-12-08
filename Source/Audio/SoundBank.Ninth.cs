namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] ninthNames = ["buoybell", "gateclang", "fiddletune", "towercreak", "chimneycrumble", "wingclap", "schoolbell", "hornstuck", "canrattle", "owlhoot", "sizzle", "toast", "funeralbell", "scuffle", "weddingchime"];

    /// <summary>Gets the names of the sounds of the ninth content wave: a bell buoy, an iron gate, a fiddle, a water tower, a falling chimney, startled pigeons, a school bell, a stuck horn, a rolling can and an owl out in the city, then frying food, a toast, a slow funeral bell, a scuffle and a wedding chime at the base.</summary>
    public static IReadOnlyList<string> Ninth => ninthNames;

    /// <summary>Builds one of the ninth wave sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildNinth(string name, SeededRandom random)
    {
        switch (name)
        {
            case "buoybell":
                return Finish(0.6f, Tone(1.6f, 392f, 388f, 1, 0.5f, 0.002f, 1.5f, 3f), Place(Tone(1.4f, 588f, 584f, 1, 0.25f, 0.002f, 1.3f, 3f), 0.01f), Place(Tone(1.6f, 392f, 380f, 1, 0.4f, 0.002f, 1.5f, 3f), 1.2f));
            case "gateclang":
                return Finish(0.7f, Tone(0.1f, 1800f, 700f, 2, 0.5f, 0.0005f, 0.08f), Tone(0.5f, 240f, 200f, 2, 0.4f, 0.001f, 0.45f), Noise(random, 0.15f, 0.5f, 0.0005f, 0.12f, 6000f, 1500f));
            case "fiddletune":
                {
                    List<float[]> notes = [];
                    float[] tune = [330f, 392f, 440f, 392f, 330f, 294f, 330f, 392f];
                    for (int i = 0; i < tune.Length; i++)
                    {
                        notes.Add(Place(Tone(0.28f, tune[i], tune[i] * 1.01f, 2, 0.3f, 0.03f, 0.22f, 6f), i * 0.26f));
                    }

                    return Finish(0.4f, [.. notes]);
                }

            case "towercreak":
                return Finish(0.5f, Tone(1.3f, 90f, 130f, 2, 0.4f, 0.2f, 1f, 12f), Noise(random, 1.3f, 0.2f, 0.2f, 1f, 1800f, 500f), Place(Tone(0.4f, 1400f, 600f, 2, 0.15f, 0.01f, 0.35f), 0.6f));
            case "chimneycrumble":
                return Finish(0.8f, Tone(0.4f, 110f, 40f, 0, 0.9f, 0.002f, 0.35f), Noise(random, 1.1f, 0.6f, 0.003f, 1f, 5000f, 600f), Place(Noise(random, 0.5f, 0.4f, 0.01f, 0.45f, 6500f, 1200f), 0.35f));
            case "wingclap":
                {
                    List<float[]> claps = [];
                    for (int i = 0; i < 9; i++)
                    {
                        claps.Add(Place(Noise(random, 0.07f, 0.5f, 0.001f, 0.06f, 5500f, 1800f), i * 0.05f));
                    }

                    return Finish(0.5f, [.. claps]);
                }

            case "schoolbell":
                return Finish(0.6f, Tone(1.2f, 1760f, 1740f, 1, 0.4f, 0.001f, 1f, 30f), Tone(1.2f, 2350f, 2330f, 1, 0.25f, 0.001f, 1f, 30f), Noise(random, 0.05f, 0.3f, 0.0005f, 0.04f, 8000f, 4000f));
            case "hornstuck":
                return Finish(0.6f, Tone(2f, 410f, 405f, 2, 0.45f, 0.02f, 1.9f, 2f), Tone(2f, 520f, 515f, 2, 0.3f, 0.02f, 1.9f, 2f));
            case "canrattle":
                {
                    List<float[]> clinks = [];
                    float at = 0f;
                    for (int i = 0; i < 10; i++)
                    {
                        clinks.Add(Place(Tone(0.07f, 1100f - (i * 60f), 600f, 2, 0.35f, 0.0005f, 0.06f), at));
                        clinks.Add(Place(Noise(random, 0.04f, 0.3f, 0.0005f, 0.03f, 7000f, 3000f), at));
                        at += 0.05f + (i * 0.02f);
                    }

                    return Finish(0.5f, [.. clinks]);
                }

            case "owlhoot":
                return Finish(0.4f, Tone(0.4f, 420f, 380f, 1, 0.5f, 0.05f, 0.3f, 3f), Place(Tone(0.5f, 400f, 340f, 1, 0.5f, 0.05f, 0.4f, 3f), 0.55f), Place(Tone(0.6f, 410f, 330f, 1, 0.45f, 0.05f, 0.5f, 3f), 1.2f));
            case "sizzle":
                return Finish(0.4f, Noise(random, 1.2f, 0.5f, 0.05f, 1.1f, 9000f, 5000f), Place(Noise(random, 0.03f, 0.7f, 0.0005f, 0.02f, 8000f, 3000f), 0.3f), Place(Noise(random, 0.03f, 0.7f, 0.0005f, 0.02f, 8000f, 3000f), 0.7f));
            case "toast":
                return Finish(0.5f, Tone(0.5f, 2600f, 2500f, 1, 0.4f, 0.0005f, 0.45f, 8f), Place(Tone(0.5f, 3100f, 3000f, 1, 0.3f, 0.0005f, 0.45f, 8f), 0.12f), Place(Tone(0.4f, 2800f, 2700f, 1, 0.25f, 0.0005f, 0.35f, 8f), 0.5f));
            case "funeralbell":
                return Finish(0.6f, Tone(2.2f, 196f, 194f, 1, 0.6f, 0.002f, 2.1f, 2f), Place(Tone(2.2f, 196f, 194f, 1, 0.5f, 0.002f, 2.1f, 2f), 1.4f), Place(Tone(1.8f, 392f, 388f, 1, 0.15f, 0.002f, 1.7f, 2f), 0.02f));
            case "scuffle":
                return Finish(0.6f, Noise(random, 0.2f, 0.5f, 0.005f, 0.18f, 3500f, 800f), Place(Tone(0.1f, 150f, 70f, 0, 0.8f, 0.001f, 0.09f), 0.18f), Place(Noise(random, 0.25f, 0.4f, 0.005f, 0.2f, 3000f, 700f), 0.3f), Place(Tone(0.12f, 130f, 60f, 0, 0.7f, 0.001f, 0.1f), 0.55f));
            case "weddingchime":
                return Finish(0.5f, Tone(1.4f, 1046f, 1040f, 1, 0.4f, 0.001f, 1.3f, 5f), Place(Tone(1.4f, 1318f, 1310f, 1, 0.35f, 0.001f, 1.3f, 5f), 0.18f), Place(Tone(1.6f, 1568f, 1560f, 1, 0.3f, 0.001f, 1.5f, 5f), 0.36f));
            default:
                return null;
        }
    }
}
