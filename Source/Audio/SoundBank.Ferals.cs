namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] feralNames = ["feralgrowl", "feralsnarl", "feralbark", "feralyelp", "feralchew", "feralhowl"];

    /// <summary>Gets the names of the sounds of the wild dogs: a long warning growl, the snarl of a snap, a rough bark, the yelp of a hurt or fleeing dog, chewing and a howl by night.</summary>
    public static IReadOnlyList<string> Ferals => feralNames;

    /// <summary>Builds one of the wild dog sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildFeral(string name, SeededRandom random)
    {
        switch (name)
        {
            case "feralgrowl":
                // Two throats a few hertz apart, so the growl rolls instead of humming.
                return Mix(Tone(0.9f, 88f, 104f, 1, 0.42f, 0.12f, 0.75f, 26f), Tone(0.9f, 95f, 112f, 1, 0.34f, 0.12f, 0.75f, 31f), Noise(random, 0.9f, 0.2f, 0.15f, 0.7f, 1100f, 300f));
            case "feralsnarl":
                return Mix(Noise(random, 0.28f, 0.5f, 0.004f, 0.24f, 2600f, 500f), Tone(0.26f, 150f, 260f, 1, 0.55f, 0.004f, 0.22f, 40f));
            case "feralbark":
                return Mix(Tone(0.12f, 300f, 170f, 1, 0.75f, 0.002f, 0.1f, 28f), Noise(random, 0.12f, 0.4f, 0.002f, 0.1f, 1900f, 400f), Delay(Tone(0.14f, 330f, 160f, 1, 0.7f, 0.002f, 0.12f, 28f), 0.17f), Delay(Noise(random, 0.13f, 0.36f, 0.002f, 0.11f, 1900f, 400f), 0.17f));
            case "feralyelp":
                return Mix(Tone(0.12f, 620f, 1050f, 1, 0.45f, 0.003f, 0.1f, 18f), Delay(Tone(0.2f, 980f, 480f, 0, 0.4f, 0.004f, 0.18f, 16f), 0.11f));
            case "feralchew":
                return Mix(Noise(random, 0.08f, 0.35f, 0.004f, 0.06f, 1800f, 500f), Delay(Noise(random, 0.07f, 0.3f, 0.004f, 0.05f, 2200f, 700f), 0.17f), Delay(Noise(random, 0.09f, 0.34f, 0.004f, 0.07f, 1500f, 400f), 0.36f), Delay(Tone(0.18f, 90f, 80f, 1, 0.18f, 0.02f, 0.15f, 22f), 0.5f));
            case "feralhowl":
                return Mix(Tone(1.5f, 340f, 520f, 0, 0.34f, 0.35f, 1.1f, 5f), Tone(1.5f, 682f, 1040f, 0, 0.1f, 0.4f, 1f, 5f), Delay(Tone(1.1f, 400f, 300f, 0, 0.2f, 0.25f, 0.8f, 6f), 0.5f));
            default:
                return null;
        }
    }
}
