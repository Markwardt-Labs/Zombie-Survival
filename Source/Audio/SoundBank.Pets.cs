namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] petNames = ["pet_meow", "pet_mew", "pet_purr", "pet_coo", "pet_chirp", "pet_trill", "pet_caw", "pet_squeak", "pet_cluck", "pet_rustle"];

    /// <summary>Gets the names of the soft sounds of the pets: a meow and a kitten's mew, a purr, a coo, a chirp, a canary trill, a caw, a squeak, a cluck and the rustle of small feet. They are quiet by design and are only ever played for the player to hear: pets make no noise zombies can notice.</summary>
    public static IReadOnlyList<string> Pets => petNames;

    /// <summary>Builds one of the pet sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildPet(string name, SeededRandom random)
    {
        switch (name)
        {
            case "pet_meow":
                return Finish(0.4f, Tone(0.2f, 480f, 780f, 0, 0.5f, 0.03f, 0.18f, 8f), Place(Tone(0.34f, 780f, 430f, 0, 0.5f, 0.01f, 0.32f, 8f), 0.18f), Place(Tone(0.3f, 1560f, 860f, 0, 0.12f, 0.01f, 0.28f), 0.18f));
            case "pet_mew":
                return Finish(0.35f, Tone(0.12f, 1000f, 1350f, 0, 0.5f, 0.015f, 0.1f), Place(Tone(0.2f, 1350f, 900f, 0, 0.45f, 0.01f, 0.18f, 10f), 0.1f));
            case "pet_purr":
                return Purr();
            case "pet_coo":
                return Finish(0.35f, Tone(0.3f, 380f, 320f, 0, 0.5f, 0.06f, 0.24f, 12f), Place(Tone(0.4f, 350f, 280f, 0, 0.5f, 0.05f, 0.34f, 12f), 0.3f), Place(Tone(0.22f, 330f, 300f, 0, 0.4f, 0.04f, 0.2f, 12f), 0.75f));
            case "pet_chirp":
                return Finish(0.3f, Tone(0.07f, 3000f, 3700f, 0, 0.5f, 0.004f, 0.065f), Place(Tone(0.06f, 3400f, 4100f, 0, 0.45f, 0.004f, 0.055f), 0.1f), Place(Tone(0.09f, 3500f, 2900f, 0, 0.4f, 0.004f, 0.08f), 0.2f));
            case "pet_trill":
                {
                    List<float[]> notes = [];
                    for (int i = 0; i < 9; i++)
                    {
                        float high = i % 2 == 0 ? 4300f : 3500f;
                        notes.Add(Place(Tone(0.05f, high, high * 0.92f, 0, 0.45f, 0.004f, 0.045f), i * 0.055f));
                    }

                    notes.Add(Place(Tone(0.18f, 3400f, 4400f, 0, 0.4f, 0.01f, 0.16f, 14f), 0.52f));
                    return Finish(0.28f, [.. notes]);
                }

            case "pet_caw":
                return Finish(0.35f, Tone(0.24f, 720f, 520f, 1, 0.5f, 0.01f, 0.22f, 14f), Noise(random, 0.2f, 0.12f, 0.01f, 0.18f, 2400f, 900f), Place(Tone(0.2f, 700f, 480f, 1, 0.4f, 0.01f, 0.18f, 14f), 0.3f));
            case "pet_squeak":
                return Finish(0.28f, Tone(0.07f, 2300f, 2900f, 0, 0.5f, 0.004f, 0.065f), Place(Tone(0.06f, 2600f, 3200f, 0, 0.45f, 0.004f, 0.055f), 0.09f));
            case "pet_cluck":
                return Finish(0.3f, Tone(0.06f, 560f, 400f, 0, 0.5f, 0.004f, 0.05f, 30f), Place(Tone(0.06f, 580f, 420f, 0, 0.45f, 0.004f, 0.05f, 30f), 0.1f), Place(Tone(0.09f, 520f, 360f, 0, 0.4f, 0.004f, 0.08f, 30f), 0.21f));
            case "pet_rustle":
                return Finish(0.22f, Noise(random, 0.28f, 0.5f, 0.05f, 0.22f, 3800f, 1800f), Place(Noise(random, 0.16f, 0.35f, 0.03f, 0.12f, 3400f, 1500f), 0.2f));
            default:
                return null;
        }
    }

    // A purr is a low hum pulsing about twenty times a second, rising in and fading out.
    private static float[] Purr()
    {
        float[] data = new float[(int)(rate * 1.1f)];
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            float envelope = Math.Min(1f, t / 0.25f) * Math.Clamp((1.1f - t) / 0.4f, 0f, 1f);
            float pulse = 0.55f + (0.45f * MathF.Sin(t * Mathf.Tau * 22f));
            float tone = (MathF.Sin(t * Mathf.Tau * 118f) * 0.6f) + (MathF.Sin(t * Mathf.Tau * 236f) * 0.25f);
            data[i] = tone * pulse * envelope * 0.5f;
        }

        return data;
    }
}
