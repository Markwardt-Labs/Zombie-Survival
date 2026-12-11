namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] ailmentNames = ["retch", "bellygrowl", "wince", "yawn", "chatter"];

    /// <summary>Gets the names of the sounds of a person who ails: being sick, an empty stomach, a wince, a yawn and chattering teeth.</summary>
    public static IReadOnlyList<string> Ailments => ailmentNames;

    /// <summary>Builds one of the sounds of a person who ails, or returns null when the name is not one of them.</summary>
    private static float[]? BuildAilment(string name, SeededRandom random)
        => name switch
        {
            "retch" => Finish(0.38f, Tone(0.28f, 210f, 120f, 1, 0.5f, 0.03f, 0.22f, 26f), Noise(random, 0.3f, 0.3f, 0.02f, 0.24f, 1100f, 500f), Place(Tone(0.4f, 180f, 90f, 1, 0.55f, 0.02f, 0.34f, 31f), 0.42f), Place(Noise(random, 0.35f, 0.5f, 0.005f, 0.3f, 2400f, 600f), 0.6f)),
            "bellygrowl" => Finish(0.22f, Tone(0.55f, 92f, 64f, 1, 0.5f, 0.12f, 0.4f, 17f), Tone(0.55f, 140f, 105f, 0, 0.25f, 0.15f, 0.35f, 23f), Place(Tone(0.18f, 76f, 108f, 1, 0.4f, 0.03f, 0.13f, 19f), 0.62f)),
            "wince" => Finish(0.22f, Noise(random, 0.18f, 0.35f, 0.04f, 0.13f, 3600f, 2000f), Place(Tone(0.22f, 250f, 175f, 1, 0.4f, 0.02f, 0.18f), 0.14f)),
            "yawn" => Finish(0.2f, Tone(0.7f, 190f, 320f, 0, 0.35f, 0.2f, 0.45f, 3f), Noise(random, 0.7f, 0.16f, 0.25f, 0.4f, 900f, 1600f), Place(Tone(0.35f, 300f, 150f, 0, 0.28f, 0.04f, 0.28f), 0.62f)),
            "chatter" => Finish(0.2f, Noise(random, 0.03f, 0.5f, 0.002f, 0.022f, 4200f, 2600f), Place(Noise(random, 0.03f, 0.4f, 0.002f, 0.022f, 3800f, 2200f), 0.09f), Place(Noise(random, 0.03f, 0.45f, 0.002f, 0.022f, 4400f, 2800f), 0.17f), Place(Noise(random, 0.03f, 0.3f, 0.002f, 0.022f, 3600f, 2000f), 0.27f), Place(Tone(0.3f, 130f, 120f, 1, 0.12f, 0.08f, 0.2f, 40f), 0.04f)),
            _ => null,
        };
}
