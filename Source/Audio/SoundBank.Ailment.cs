namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] ailmentNames = ["retch", "bellygrowl", "wince"];

    /// <summary>Gets the names of the sounds of a person who ails: being sick, an empty stomach and a wince.</summary>
    public static IReadOnlyList<string> Ailments => ailmentNames;

    /// <summary>Builds one of the sounds of a person who ails, or returns null when the name is not one of them.</summary>
    private static float[]? BuildAilment(string name, SeededRandom random)
        => name switch
        {
            "retch" => Finish(0.38f, Tone(0.28f, 210f, 120f, 1, 0.5f, 0.03f, 0.22f, 26f), Noise(random, 0.3f, 0.3f, 0.02f, 0.24f, 1100f, 500f), Place(Tone(0.4f, 180f, 90f, 1, 0.55f, 0.02f, 0.34f, 31f), 0.42f), Place(Noise(random, 0.35f, 0.5f, 0.005f, 0.3f, 2400f, 600f), 0.6f)),
            "bellygrowl" => Finish(0.22f, Tone(0.55f, 92f, 64f, 1, 0.5f, 0.12f, 0.4f, 17f), Tone(0.55f, 140f, 105f, 0, 0.25f, 0.15f, 0.35f, 23f), Place(Tone(0.18f, 76f, 108f, 1, 0.4f, 0.03f, 0.13f, 19f), 0.62f)),
            "wince" => Finish(0.22f, Noise(random, 0.18f, 0.35f, 0.04f, 0.13f, 3600f, 2000f), Place(Tone(0.22f, 250f, 175f, 1, 0.4f, 0.02f, 0.18f), 0.14f)),
            _ => null,
        };
}
