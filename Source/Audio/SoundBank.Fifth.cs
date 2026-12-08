namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] fifthNames = ["shot_sling", "dartthrow", "netthrow", "zap", "anvil", "loomclack", "prowlsnarl", "sludgesquelch", "bell", "wallcrash", "genhum", "crowcall", "wind", "packmoan", "wirecut"];

    /// <summary>Gets the names of the sounds of the fifth content wave: a sling, a dart and a net thrown, a stun rod, the anvil of the forge and the loom, a prowler's snarl and a sludge's squelch, a bell, a wall coming down, a generator, crows, wind, a pack moaning and a trap wire cut.</summary>
    public static IReadOnlyList<string> Fifth => fifthNames;

    /// <summary>Builds one of the fifth wave sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildFifth(string name, SeededRandom random)
    {
        switch (name)
        {
            case "shot_sling":
                return Finish(0.4f, Tone(0.2f, 380f, 150f, 1, 0.35f, 0.002f, 0.18f, 8f), Place(Noise(random, 0.15f, 0.4f, 0.002f, 0.12f, 3500f, 900f), 0.02f));
            case "dartthrow":
                return Finish(0.35f, HighPass(Noise(random, 0.14f, 0.4f, 0.005f, 0.12f, 7000f, 3500f), 0.25f), Place(Tone(0.05f, 2600f, 1400f, 2, 0.15f, 0.001f, 0.04f), 0.04f));
            case "netthrow":
                return Finish(0.4f, Noise(random, 0.5f, 0.35f, 0.1f, 0.38f, 2800f, 700f), Tone(0.35f, 200f, 120f, 0, 0.12f, 0.05f, 0.3f));
            case "zap":
                return Finish(0.5f, Tone(0.18f, 1400f, 300f, 2, 0.4f, 0.001f, 0.15f, 60f), Noise(random, 0.15f, 0.5f, 0.001f, 0.12f, 9000f, 3000f));
            case "anvil":
                return Finish(0.7f, Tone(0.4f, 900f, 880f, 2, 0.5f, 0.001f, 0.38f), Tone(0.3f, 1800f, 1790f, 2, 0.2f, 0.001f, 0.28f), Noise(random, 0.04f, 0.6f, 0.0005f, 0.035f, 6000f, 3000f));
            case "loomclack":
                return Finish(0.5f, Tone(0.05f, 520f, 380f, 2, 0.5f, 0.001f, 0.04f), Place(Tone(0.05f, 480f, 340f, 2, 0.5f, 0.001f, 0.04f), 0.12f), Place(Tone(0.08f, 300f, 220f, 0, 0.4f, 0.001f, 0.07f), 0.26f));
            case "prowlsnarl":
                return Finish(0.6f, Vocal(random, 0.7f, t => 95f + (35f * t), t => 380f, t => 820f, 0.3f, 0f, 0f, 0.5f));
            case "sludgesquelch":
                return Finish(0.6f, Noise(random, 0.4f, 0.6f, 0.01f, 0.35f, 1500f, 200f), Tone(0.3f, 140f, 60f, 0, 0.5f, 0.01f, 0.28f, 25f));
            case "bell":
                return Finish(0.8f, Tone(1.4f, 440f, 438f, 2, 0.5f, 0.002f, 1.3f), Tone(1.2f, 880f, 877f, 2, 0.25f, 0.002f, 1.1f), Tone(0.9f, 1320f, 1316f, 2, 0.12f, 0.002f, 0.8f));
            case "wallcrash":
                return Finish(0.8f, Noise(random, 0.9f, 0.8f, 0.005f, 0.8f, 3000f, 200f), Tone(0.5f, 80f, 35f, 0, 0.8f, 0.002f, 0.45f), Place(Noise(random, 0.5f, 0.4f, 0.01f, 0.45f, 2000f, 300f), 0.25f));
            case "genhum":
                return Finish(0.4f, Tone(1f, 58f, 60f, 1, 0.6f, 0.1f, 0.8f, 3f), Tone(1f, 116f, 118f, 1, 0.25f, 0.1f, 0.8f, 3f), Noise(random, 1f, 0.1f, 0.1f, 0.8f, 500f, 400f));
            case "crowcall":
                return Finish(0.5f, Tone(0.18f, 720f, 540f, 1, 0.5f, 0.01f, 0.15f, 35f), Place(Tone(0.16f, 760f, 520f, 1, 0.5f, 0.01f, 0.13f, 35f), 0.22f), Place(Tone(0.14f, 700f, 500f, 1, 0.45f, 0.01f, 0.12f, 35f), 0.42f));
            case "wind":
                return Finish(0.4f, Noise(random, 2f, 0.4f, 0.6f, 1.3f, 700f, 1500f));
            case "packmoan":
                return Finish(0.5f, Vocal(random, 1f, t => 80f + (25f * MathF.Sin(t * 3f)), t => 340f, t => 700f, 0.35f, 0f, 0f, 0.4f), Place(Vocal(random, 0.8f, t => 92f + (20f * t), t => 360f, t => 740f, 0.35f, 0f, 0f, 0.4f), 0.3f));
            case "wirecut":
                return Finish(0.4f, Tone(0.08f, 3000f, 2000f, 2, 0.25f, 0.0005f, 0.06f), Place(Noise(random, 0.05f, 0.4f, 0.001f, 0.04f, 6000f, 3000f), 0.02f));
            default:
                return null;
        }
    }
}
