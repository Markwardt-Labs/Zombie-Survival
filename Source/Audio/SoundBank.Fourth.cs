namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] fourthNames = ["knifethrow", "axethrow", "javelinthrow", "bolasthrow", "shot_bow", "thunk", "shatter", "whoomp", "howl", "slice", "thud", "gulp", "pills", "strap", "taperip"];

    /// <summary>Gets the names of the sounds of the fourth content wave: the throws of a knife, an axe, a javelin and bolas, the bow, the thunk of a thrown blade landing, glass breaking under a zombie, a fuel jar bursting into flame, a howler's cry, a cut, a stagger, a gulp, pills, a strap pulled tight and tape torn off the roll.</summary>
    public static IReadOnlyList<string> Fourth => fourthNames;

    /// <summary>Builds one of the fourth wave sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildFourth(string name, SeededRandom random)
    {
        switch (name)
        {
            case "knifethrow":
                return Finish(0.4f, HighPass(Noise(random, 0.2f, 0.5f, 0.01f, 0.17f, 6500f, 2500f), 0.2f), Place(Tone(0.06f, 2000f, 900f, 2, 0.2f, 0.001f, 0.05f), 0.05f));
            case "axethrow":
                return Finish(0.5f, Noise(random, 0.3f, 0.6f, 0.03f, 0.26f, 3000f, 500f), Place(Tone(0.12f, 160f, 110f, 0, 0.3f, 0.01f, 0.1f), 0.08f));
            case "javelinthrow":
                return Finish(0.4f, Noise(random, 0.35f, 0.45f, 0.08f, 0.28f, 4500f, 1200f), Tone(0.3f, 520f, 300f, 2, 0.12f, 0.02f, 0.26f));
            case "bolasthrow":
                float[] whirr = new float[(int)(rate * 0.5f)];
                for (int i = 0; i < whirr.Length; i++)
                {
                    float t = i / (float)rate;
                    whirr[i] = MathF.Sin(t * Mathf.Tau * (9f + (t * 18f))) * 0.4f * MathF.Min(1f, t * 8f) * MathF.Max(0f, 1f - (t * 1.9f));
                }

                return Finish(0.4f, whirr, HighPass(Noise(random, 0.45f, 0.3f, 0.05f, 0.4f, 3500f, 900f), 0.1f));
            case "shot_bow":
                return Finish(0.5f, Tone(0.12f, 190f, 90f, 1, 0.5f, 0.001f, 0.1f), Place(Noise(random, 0.2f, 0.45f, 0.002f, 0.17f, 5000f, 1200f), 0.01f), Place(Tone(0.25f, 620f, 380f, 2, 0.2f, 0.002f, 0.22f, 12f), 0.02f));
            case "thunk":
                return Finish(0.6f, Tone(0.14f, 150f, 70f, 0, 0.9f, 0.001f, 0.12f), Noise(random, 0.08f, 0.5f, 0.001f, 0.06f, 2400f, 600f), Place(Tone(0.18f, 420f, 380f, 2, 0.2f, 0.001f, 0.16f, 20f), 0.01f));
            case "shatter":
                float[] bits = [];
                for (int i = 0; i < 8; i++)
                {
                    float[] bit = Tone(0.06f, 2400f + (random.Float() * 2200f), 1600f, 2, 0.3f, 0.0005f, 0.05f);
                    bits = bits.Length == 0 ? bit : Sum(bits, Place(bit, random.Float() * 0.3f));
                }

                return Finish(0.55f, HighPass(Noise(random, 0.45f, 0.7f, 0.001f, 0.4f, 8000f, 3500f), 0.25f), bits);
            case "whoomp":
                return Finish(0.7f, Tone(0.4f, 90f, 45f, 0, 0.8f, 0.004f, 0.36f), Noise(random, 0.6f, 0.7f, 0.01f, 0.55f, 1800f, 300f), Place(Noise(random, 0.9f, 0.35f, 0.1f, 0.8f, 2500f, 700f), 0.1f));
            case "howl":
                return Finish(0.7f, Vocal(random, 1.8f, t => (150f + (140f * MathF.Sin(MathF.Min(1f, t * 1.6f) * MathF.PI * 0.5f))) * (1f - (0.4f * MathF.Max(0f, t - 0.6f) / 0.4f)), t => 420f + (380f * t), t => 1000f, 0.25f, 0f, 0f, 0.3f), Place(Vocal(random, 1.4f, t => 160f + (110f * MathF.Sin(MathF.Min(1f, t * 1.8f) * MathF.PI * 0.5f)), t => 460f, t => 1050f, 0.25f, 0f, 0f, 0.25f), 0.35f));
            case "slice":
                return Finish(0.45f, HighPass(Noise(random, 0.14f, 0.7f, 0.002f, 0.12f, 7000f, 3000f), 0.2f), Place(Tone(0.1f, 1200f, 500f, 2, 0.2f, 0.001f, 0.09f), 0.02f), Place(Tone(0.1f, 120f, 70f, 0, 0.3f, 0.002f, 0.09f), 0.04f));
            case "thud":
                return Finish(0.6f, Tone(0.2f, 100f, 45f, 0, 0.9f, 0.002f, 0.18f), Noise(random, 0.1f, 0.4f, 0.002f, 0.08f, 1500f, 300f));
            case "gulp":
                float[] swallow = [];
                for (int i = 0; i < 3; i++)
                {
                    float[] gulp = Tone(0.1f, 280f - (i * 20f), 130f, 1, 0.5f, 0.01f, 0.08f, 6f);
                    swallow = swallow.Length == 0 ? gulp : Sum(swallow, Place(gulp, i * 0.2f));
                }

                return Finish(0.35f, swallow, Noise(random, 0.6f, 0.08f, 0.02f, 0.5f, 1800f, 700f));
            case "pills":
                float[] rattle = [];
                for (int i = 0; i < 7; i++)
                {
                    float[] tick = Tone(0.02f, 2800f + (random.Float() * 900f), 2200f, 0, 0.35f, 0.0005f, 0.018f);
                    rattle = rattle.Length == 0 ? tick : Sum(rattle, Place(tick, random.Float() * 0.4f));
                }

                return Finish(0.3f, rattle, Place(Tone(0.1f, 240f, 150f, 1, 0.3f, 0.01f, 0.08f, 5f), 0.45f));
            case "strap":
                return Finish(0.4f, HighPass(Noise(random, 0.5f, 0.4f, 0.05f, 0.4f, 4000f, 1800f), 0.15f), Place(Tone(0.05f, 900f, 700f, 2, 0.3f, 0.001f, 0.04f), 0.4f), Place(Tone(0.05f, 700f, 500f, 2, 0.25f, 0.001f, 0.04f), 0.48f));
            case "taperip":
                return Finish(0.4f, HighPass(Noise(random, 0.4f, 0.8f, 0.02f, 0.37f, 6500f, 2200f), 0.3f), Place(Tone(0.03f, 1800f, 1300f, 0, 0.25f, 0.0005f, 0.025f), 0.37f));
            default:
                return null;
        }
    }
}
