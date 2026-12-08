namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] tenthNames = ["kettlewhistle", "bottleroll", "clockchime", "manholelid", "vanecreak", "tarpflap", "barrelflare", "lampbuzz", "jarpop", "snapbite", "cordialsip", "boxrip", "wellbucket", "latchclack", "lockerclang"];

    /// <summary>Gets the names of the sounds of the tenth content wave: a kettle, rolling bottles, a clock, a manhole lid, a weathervane, a tarp, a barrel fire and a street lamp as world cues, then a jar, a biscuit, a cordial, boxes, a well bucket, a latch and a locker as the sounds of using things.</summary>
    public static IReadOnlyList<string> Tenth => tenthNames;

    /// <summary>Builds one of the tenth wave sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildTenth(string name, SeededRandom random)
    {
        switch (name)
        {
            case "kettlewhistle":
                return Finish(0.4f, Tone(1.6f, 1500f, 2050f, 1, 0.5f, 0.15f, 1.4f, 20f), Tone(1.6f, 3000f, 4100f, 1, 0.12f, 0.15f, 1.4f, 20f), Noise(random, 1.6f, 0.08f, 0.1f, 1.5f, 9000f, 6000f));
            case "bottleroll":
                {
                    List<float[]> clinks = [];
                    float at = 0f;
                    for (int i = 0; i < 7; i++)
                    {
                        clinks.Add(Place(Tone(0.12f, 2400f - (i * 140f), 1700f, 1, 0.3f, 0.0005f, 0.1f, 6f), at));
                        clinks.Add(Place(Noise(random, 0.25f, 0.18f, 0.001f, 0.2f, 4500f, 1500f), at));
                        at += 0.12f + (i * 0.04f);
                    }

                    return Finish(0.5f, [.. clinks]);
                }

            case "clockchime":
                return Finish(0.6f, Tone(1.6f, 659f, 656f, 1, 0.4f, 0.002f, 1.5f, 2f), Place(Tone(1.6f, 523f, 520f, 1, 0.4f, 0.002f, 1.5f, 2f), 0.7f), Place(Tone(1.8f, 587f, 584f, 1, 0.4f, 0.002f, 1.7f, 2f), 1.4f), Place(Tone(2.4f, 392f, 390f, 1, 0.5f, 0.002f, 2.3f, 2f), 2.1f));
            case "manholelid":
                return Finish(0.7f, Tone(0.18f, 220f, 150f, 2, 0.6f, 0.001f, 0.15f), Place(Tone(0.14f, 330f, 200f, 2, 0.4f, 0.001f, 0.12f), 0.16f), Place(Tone(0.1f, 400f, 260f, 2, 0.3f, 0.001f, 0.09f), 0.28f), Place(Noise(random, 1.1f, 0.3f, 0.1f, 1f, 8000f, 4000f), 0.2f));
            case "vanecreak":
                return Finish(0.35f, Tone(0.5f, 900f, 1250f, 2, 0.3f, 0.02f, 0.45f, 18f), Place(Tone(0.45f, 1150f, 800f, 2, 0.28f, 0.02f, 0.4f, 18f), 0.55f), Place(Tone(0.5f, 850f, 1200f, 2, 0.25f, 0.02f, 0.45f, 18f), 1.1f));
            case "tarpflap":
                {
                    List<float[]> flaps = [];
                    for (int i = 0; i < 6; i++)
                    {
                        flaps.Add(Place(Noise(random, 0.12f, 0.6f - (i * 0.07f), 0.002f, 0.1f, 2500f, 700f), i * 0.19f));
                    }

                    return Finish(0.5f, [.. flaps]);
                }

            case "barrelflare":
                return Finish(0.6f, Tone(0.35f, 90f, 50f, 0, 0.8f, 0.01f, 0.3f), Noise(random, 1.4f, 0.5f, 0.02f, 1.3f, 3000f, 800f), Place(Noise(random, 0.03f, 0.6f, 0.0005f, 0.02f, 7000f, 3000f), 0.5f), Place(Noise(random, 0.03f, 0.6f, 0.0005f, 0.02f, 7000f, 3000f), 0.9f));
            case "lampbuzz":
                return Finish(0.3f, Tone(2f, 118f, 122f, 2, 0.5f, 0.1f, 1.8f, 40f), Tone(2f, 236f, 244f, 2, 0.25f, 0.1f, 1.8f, 40f), Noise(random, 2f, 0.06f, 0.1f, 1.8f, 7000f, 5000f));
            case "jarpop":
                return Finish(0.5f, Tone(0.09f, 260f, 520f, 1, 0.7f, 0.0005f, 0.08f), Place(Noise(random, 0.12f, 0.3f, 0.001f, 0.1f, 5000f, 1500f), 0.03f));
            case "snapbite":
                return Finish(0.5f, Noise(random, 0.05f, 0.7f, 0.0005f, 0.04f, 7000f, 2500f), Place(Noise(random, 0.06f, 0.6f, 0.0005f, 0.05f, 6500f, 2000f), 0.14f));
            case "cordialsip":
                return Finish(0.4f, Tone(0.12f, 250f, 190f, 1, 0.5f, 0.01f, 0.1f), Place(Tone(0.14f, 230f, 170f, 1, 0.5f, 0.01f, 0.12f), 0.2f), Place(Tone(0.5f, 1800f, 1900f, 1, 0.12f, 0.02f, 0.45f, 6f), 0.4f));
            case "boxrip":
                return Finish(0.5f, Noise(random, 0.45f, 0.6f, 0.005f, 0.4f, 6000f, 2200f), Place(Tone(0.1f, 160f, 90f, 0, 0.5f, 0.001f, 0.09f), 0.4f));
            case "wellbucket":
                return Finish(0.5f, Tone(0.12f, 140f, 90f, 0, 0.7f, 0.001f, 0.1f), Place(Noise(random, 0.8f, 0.3f, 0.05f, 0.7f, 5000f, 1800f), 0.2f), Place(Tone(0.08f, 700f, 400f, 1, 0.3f, 0.001f, 0.07f), 0.9f));
            case "latchclack":
                return Finish(0.5f, Tone(0.05f, 1400f, 700f, 2, 0.6f, 0.0005f, 0.045f), Place(Tone(0.08f, 900f, 450f, 2, 0.6f, 0.0005f, 0.07f), 0.12f), Place(Noise(random, 0.08f, 0.3f, 0.002f, 0.06f, 4000f, 1500f), 0.3f));
            case "lockerclang":
                return Finish(0.7f, Tone(0.7f, 330f, 300f, 2, 0.5f, 0.001f, 0.65f, 8f), Tone(0.5f, 880f, 800f, 2, 0.3f, 0.001f, 0.45f), Noise(random, 0.08f, 0.6f, 0.0005f, 0.06f, 6000f, 2000f));
            default:
                return null;
        }
    }
}
