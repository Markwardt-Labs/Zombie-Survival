namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] tellNames = ["sniff", "heavegrunt", "rageyell"];

    /// <summary>Builds the sound of a tell, or returns null when the name is not one of them: a zombie sniffing at the smell of blood, the grunt of effort before a heavy blow and the yell of a raider beside themself.</summary>
    private static float[]? BuildTells(string name, SeededRandom random)
    {
        switch (name)
        {
            case "sniff":
                // Two quick wet draws through the nose and a snort out.
                return Finish(0.35f, Noise(random, 0.14f, 0.5f, 0.09f, 0.04f, 3200f, 4800f), Place(Noise(random, 0.16f, 0.6f, 0.11f, 0.04f, 3400f, 5400f), 0.2f), Place(Noise(random, 0.2f, 0.8f, 0.005f, 0.18f, 1600f, 500f), 0.44f));
            case "heavegrunt":
                return Finish(0.5f, Vocal(random, 0.45f, t => Mathf.Lerp(70f, 105f, t), t => 360f, t => 760f, 0.35f, 28f, 0.4f, 0.4f));
            case "rageyell":
                return Finish(0.6f, Vocal(random, 0.8f, t => Mathf.Lerp(190f, 250f, MathF.Sin(t * MathF.PI)), t => 720f, t => 1300f, 0.3f, 34f, 0.35f, 1.4f));
            default:
                return null;
        }
    }
}
