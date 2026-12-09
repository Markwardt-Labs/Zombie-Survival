namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] polishNames = ["cicadas", "hailpatter", "icecreak", "dustwhisper", "coins", "step_snow", "step_wet"];

    /// <summary>Gets the sounds of the weather and surface polish: cicadas in a heatwave, hail on tin, creaking ice, blowing dust, coins of a deal, the crunch of snow and a wet step.</summary>
    public static IReadOnlyList<string> Polish => polishNames;

    /// <summary>Builds one of the polish sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none is harsh.</summary>
    private static float[]? BuildPolish(string name, SeededRandom random)
    {
        switch (name)
        {
            case "cicadas":
                return Finish(0.3f, Tone(2.4f, 3300f, 3350f, 2, 0.25f, 0.4f, 2f, 160f), Tone(2.4f, 4100f, 4050f, 2, 0.18f, 0.4f, 2f, 110f), HighPass(Noise(random, 2.4f, 0.25f, 0.4f, 2f, 7000f, 5000f), 0.3f));
            case "hailpatter":
                float[] pellets = [];
                for (int i = 0; i < 26; i++)
                {
                    float pitch = 1800f + (random.Float() * 2600f);
                    float[] tick = Mix(Tone(0.04f, pitch, pitch * 0.8f, 0, 0.35f, 0.0005f, 0.035f), Noise(random, 0.025f, 0.35f, 0.0005f, 0.02f, 6500f, 2500f));
                    pellets = pellets.Length == 0 ? tick : Sum(pellets, Place(tick, random.Float() * 1.4f));
                }

                return Finish(0.4f, pellets);
            case "icecreak":
                return Finish(0.4f, Tone(0.9f, 640f, 210f, 1, 0.35f, 0.04f, 0.8f, 34f), Tone(0.9f, 1280f, 380f, 1, 0.12f, 0.04f, 0.8f, 40f), Place(Noise(random, 0.05f, 0.7f, 0.0005f, 0.04f, 5000f, 1800f), 0.5f));
            case "dustwhisper":
                return Finish(0.3f, HighPass(Noise(random, 2.2f, 0.7f, 0.7f, 1.6f, 4500f, 1500f), 0.04f), Tone(2.2f, 150f, 120f, 0, 0.12f, 0.8f, 1.4f, 3f));
            case "coins":
                return Finish(0.45f, Chime(0f, 2400f, 0.16f, 0.5f), Chime(0.055f, 3100f, 0.2f, 0.45f), Chime(0.12f, 2700f, 0.24f, 0.4f), Place(Noise(random, 0.05f, 0.25f, 0.0005f, 0.04f, 6000f, 3000f), 0.01f));
            case "step_snow":
                return Finish(0.3f, HighPass(Noise(random, 0.16f, 0.8f, 0.015f, 0.13f, 3200f, 1400f), 0.12f), Tone(0.06f, 80f, 55f, 0, 0.3f, 0.003f, 0.05f));
            case "step_wet":
                return Finish(0.35f, Noise(random, 0.12f, 0.7f, 0.006f, 0.1f, 2600f, 700f), Tone(0.07f, 160f, 90f, 0, 0.45f, 0.001f, 0.06f), Place(Noise(random, 0.05f, 0.25f, 0.002f, 0.04f, 5000f, 2000f), 0.07f));
            default:
                return null;
        }
    }
}
