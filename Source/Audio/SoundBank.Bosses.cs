namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] bossNames = ["brickthrow", "brickland", "bellring", "plasticrustle", "gnawscrape", "gnawburst", "wardenclank", "grinderheave", "platecreak", "bosscollapse", "torchhiss", "hookswish", "ivdrip"];

    /// <summary>Gets the names of the sounds of the elites and bosses: a brick thrown and landing, a hand bell rung, plastic sheeting rustling, a gnawer scraping and bursting out of rubble, the clank of a warden's lantern chain, the heave of a grinder, the creak of heavy plate and the fall of a big zombie.</summary>
    public static IReadOnlyList<string> Bosses => bossNames;

    /// <summary>Builds one of the boss sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildBosses(string name, SeededRandom random)
    {
        switch (name)
        {
            case "brickthrow":
                return Finish(0.45f, Noise(random, 0.4f, 0.6f, 0.05f, 0.35f, 600f, 3200f), Place(Tone(0.08f, 180f, 90f, 0, 0.5f, 0.001f, 0.07f), 0.04f));
            case "brickland":
                float[] chips = [];
                for (int i = 0; i < 6; i++)
                {
                    float[] chip = Tone(0.05f, 900f + (random.Float() * 1800f), 500f, 2, 0.3f, 0.0005f, 0.04f);
                    chips = chips.Length == 0 ? Place(chip, 0.05f) : Sum(chips, Place(chip, 0.05f + (random.Float() * 0.3f)));
                }

                return Finish(0.7f, Tone(0.18f, 110f, 48f, 0, 0.9f, 0.001f, 0.16f), Noise(random, 0.35f, 0.6f, 0.002f, 0.3f, 3000f, 500f), chips);
            case "bellring":
                float[] ring = Bell(0f, 1180f, 1.5f, 1f);
                for (int i = 1; i < 7; i++)
                {
                    ring = Sum(ring, Place(Bell(0f, 1180f + (random.Float() * 40f), 1.2f, 0.7f), i * 0.2f));
                }

                return Finish(0.5f, ring);
            case "plasticrustle":
                float[] crinkle = [];
                for (int i = 0; i < 9; i++)
                {
                    float[] bit = HighPass(Noise(random, 0.03f + (random.Float() * 0.04f), 0.6f, 0.002f, 0.03f, 8000f, 4500f), 0.3f);
                    crinkle = crinkle.Length == 0 ? Place(bit, 0.01f) : Sum(crinkle, Place(bit, random.Float() * 0.55f));
                }

                return Finish(0.3f, crinkle, HighPass(Noise(random, 0.6f, 0.15f, 0.1f, 0.5f, 7000f, 5000f), 0.25f));
            case "gnawscrape":
                float[] scrapes = [];
                for (int i = 0; i < 5; i++)
                {
                    float[] scratch = Noise(random, 0.1f, 0.6f, 0.01f, 0.09f, 1800f, 600f);
                    scrapes = scrapes.Length == 0 ? Place(scratch, 0.02f) : Sum(scrapes, Place(scratch, i * 0.14f));
                }

                return Finish(0.35f, scrapes, Place(Tone(0.05f, 140f, 90f, 0, 0.4f, 0.001f, 0.045f), 0.3f));
            case "gnawburst":
                return Finish(0.8f, Tone(0.3f, 90f, 36f, 0, 1f, 0.001f, 0.28f), Noise(random, 0.7f, 0.8f, 0.002f, 0.65f, 3500f, 400f), Place(Noise(random, 0.4f, 0.5f, 0.01f, 0.35f, 2500f, 600f), 0.12f), Place(Tone(0.35f, 150f, 80f, 1, 0.3f, 0.01f, 0.3f, 12f), 0.15f));
            case "wardenclank":
                return Finish(0.45f, Place(Tone(0.12f, 1900f, 1500f, 2, 0.4f, 0.0005f, 0.1f), 0f), Place(Tone(0.1f, 2300f, 1700f, 2, 0.35f, 0.0005f, 0.09f), 0.09f), Place(Tone(0.14f, 1700f, 1300f, 2, 0.4f, 0.0005f, 0.12f), 0.19f), Noise(random, 0.3f, 0.15f, 0.01f, 0.25f, 5000f, 2500f));
            case "grinderheave":
                return Finish(0.55f, Tone(0.7f, 70f, 52f, 1, 0.8f, 0.2f, 0.45f, 3f), Noise(random, 0.65f, 0.35f, 0.25f, 0.4f, 700f, 200f), Place(Tone(0.35f, 110f, 80f, 1, 0.3f, 0.1f, 0.3f, 4f), 0.1f));
            case "platecreak":
                return Finish(0.4f, Tone(0.5f, 380f, 520f, 1, 0.3f, 0.05f, 0.4f, 28f), Tone(0.5f, 760f, 1000f, 2, 0.12f, 0.05f, 0.4f, 33f), Place(Noise(random, 0.08f, 0.5f, 0.001f, 0.06f, 4000f, 1500f), 0.3f));
            case "torchhiss":
                return Finish(0.32f, HighPass(Noise(random, 0.7f, 0.5f, 0.03f, 0.6f, 6500f, 3500f), 0.2f), Place(Noise(random, 0.05f, 0.7f, 0.001f, 0.04f, 5000f, 2000f), 0.18f), Place(Noise(random, 0.04f, 0.6f, 0.001f, 0.03f, 5200f, 2200f), 0.46f));
            case "hookswish":
                return Finish(0.4f, Noise(random, 0.35f, 0.5f, 0.1f, 0.25f, 500f, 3800f), Place(Tone(0.12f, 260f, 150f, 0, 0.3f, 0.002f, 0.1f), 0.22f));
            case "ivdrip":
                return Finish(0.3f, Tone(0.06f, 1650f, 1100f, 0, 0.6f, 0.001f, 0.05f), Place(Tone(0.05f, 1900f, 1300f, 0, 0.4f, 0.001f, 0.04f), 0.5f), Place(Noise(random, 0.03f, 0.2f, 0.001f, 0.02f, 3000f, 1500f), 0.01f));
            case "bosscollapse":
                return Finish(0.85f, Tone(0.4f, 80f, 30f, 0, 1f, 0.001f, 0.38f), Noise(random, 0.5f, 0.7f, 0.001f, 0.45f, 2500f, 250f), Place(Tone(0.25f, 60f, 28f, 0, 0.7f, 0.001f, 0.22f), 0.25f), Place(Noise(random, 0.3f, 0.4f, 0.01f, 0.28f, 1800f, 300f), 0.28f));
            default:
                return null;
        }
    }

    // The groaning of a crowd of the dead from a way off: breath, and a few low voices that swell and fade at their own pace, all periodic over the loop.
    private static float[] Murmur(SeededRandom random)
    {
        float low = 0f;
        float[] noise = Looped(8f, t => Lowpass(ref low, White(random), 360f) * (0.7f + (0.3f * MathF.Sin(t * Mathf.Tau / 8f))));
        float[] voices = new float[noise.Length];
        for (int i = 0; i < voices.Length; i++)
        {
            float t = i / (float)rate;
            float sum = 0f;
            for (int v = 0; v < 5; v++)
            {
                float swell = MathF.Max(0f, MathF.Sin((t * Mathf.Tau * (v + 1) / 8f) + (v * 1.7f)));
                swell *= swell;
                float freq = 80f + (v * 13f);
                sum += ((MathF.Sin(t * Mathf.Tau * freq) * 0.7f) + (MathF.Sin(t * Mathf.Tau * freq * 2f) * 0.25f)) * swell;
            }

            voices[i] = sum * 0.3f;
        }

        return Bed(0.45f, noise, voices);
    }
}
