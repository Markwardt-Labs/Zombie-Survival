namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] animalNames = ["bark", "whine", "bite", "splash", "rustle", "yip", "growl"];

    /// <summary>Gets the names of the sounds of the dogs and of foraging: a bark, a whine, a bite, a splash of a cast or a catch, the rustle of a bush, a short yip and a low growl.</summary>
    public static IReadOnlyList<string> Animals => animalNames;

    /// <summary>Builds one of the animal and foraging sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildAnimal(string name, SeededRandom random)
    {
        switch (name)
        {
            case "bark":
                return Mix(Tone(0.13f, 420f, 250f, 1, 0.7f, 0.002f, 0.11f, 22f), Noise(random, 0.12f, 0.3f, 0.002f, 0.1f, 2400f, 500f), Delay(Tone(0.14f, 440f, 260f, 1, 0.65f, 0.002f, 0.12f, 22f), 0.2f), Delay(Noise(random, 0.12f, 0.28f, 0.002f, 0.1f, 2400f, 500f), 0.2f));
            case "whine":
                return Mix(Tone(0.45f, 780f, 420f, 0, 0.4f, 0.04f, 0.38f, 14f), Tone(0.45f, 1170f, 630f, 0, 0.14f, 0.04f, 0.38f, 14f));
            case "bite":
                return Mix(Noise(random, 0.1f, 0.5f, 0.002f, 0.08f, 3500f, 800f), Tone(0.1f, 240f, 120f, 1, 0.5f, 0.002f, 0.09f));
            case "splash":
                return Mix(Noise(random, 0.4f, 0.45f, 0.01f, 0.36f, 2800f, 500f), Delay(Tone(0.12f, 320f, 760f, 0, 0.25f, 0.005f, 0.1f), 0.06f), Delay(Tone(0.1f, 380f, 840f, 0, 0.18f, 0.005f, 0.08f), 0.16f));
            case "rustle":
                return Mix(Noise(random, 0.35f, 0.3f, 0.06f, 0.28f, 4200f, 1600f), Delay(Noise(random, 0.2f, 0.22f, 0.04f, 0.15f, 3800f, 1400f), 0.18f));
            case "yip":
                return Mix(Tone(0.08f, 640f, 520f, 1, 0.5f, 0.002f, 0.07f, 18f), Delay(Tone(0.07f, 700f, 560f, 1, 0.42f, 0.002f, 0.06f, 18f), 0.11f));
            case "growl":
                return Mix(Tone(0.4f, 95f, 70f, 1, 0.55f, 0.03f, 0.34f, 30f), Noise(random, 0.4f, 0.2f, 0.03f, 0.34f, 900f, 300f));
            default:
                return null;
        }
    }
}
