namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] eleventhNames = ["heli_far", "door_shut", "barricade_creak", "vent_hiss", "rope_creak", "chain_rattle", "gull_cry", "banner_flap", "gunburst_far"];

    /// <summary>Gets the names of the round eleven sounds: a far helicopter, a door being shut, a barricade taking weight, steam from a vent, a mooring rope, a rattling chain fence, a gull, a banner flapping and a far burst of gunfire. The harbour loop is <c>bed_harbor</c>.</summary>
    public static IReadOnlyList<string> Eleventh => eleventhNames;

    /// <summary>Builds one of the round eleven sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildEleventh(string name, SeededRandom random)
    {
        switch (name)
        {
            case "heli_far":
                return Helicopter(random);
            case "door_shut":
                return Finish(0.6f, Tone(0.18f, 130f, 55f, 0, 0.9f, 0.001f, 0.16f), Noise(random, 0.12f, 0.5f, 0.001f, 0.1f, 1600f, 300f), Place(Tone(0.05f, 900f, 500f, 2, 0.3f, 0.0005f, 0.045f), 0.13f), Place(Noise(random, 0.06f, 0.25f, 0.001f, 0.05f, 3500f, 1200f), 0.13f));
            case "barricade_creak":
                return Finish(0.45f, Tone(0.9f, 110f, 150f, 1, 0.5f, 0.05f, 0.8f, 14f), Tone(0.9f, 220f, 300f, 1, 0.2f, 0.05f, 0.8f, 18f), Noise(random, 0.7f, 0.2f, 0.05f, 0.6f, 1800f, 600f), Place(Tone(0.08f, 200f, 120f, 0, 0.5f, 0.001f, 0.07f), 0.6f));
            case "vent_hiss":
                return Finish(0.35f, HighPass(Noise(random, 1.6f, 0.8f, 0.15f, 1.4f, 9000f, 5000f), 0.1f), Noise(random, 1.6f, 0.3f, 0.15f, 1.4f, 3000f, 1800f));
            case "rope_creak":
                return Finish(0.4f, Tone(1.4f, 430f, 520f, 1, 0.4f, 0.15f, 1.2f, 11f), Place(Tone(1f, 520f, 400f, 1, 0.3f, 0.1f, 0.9f, 13f), 0.7f), Noise(random, 1.4f, 0.1f, 0.1f, 1.2f, 1800f, 800f));
            case "chain_rattle":
                {
                    float[] links = [];
                    float at = 0f;
                    for (int i = 0; i < 16; i++)
                    {
                        float pitch = 2000f + (random.Float() * 2400f);
                        float[] tick = Mix(Tone(0.045f, pitch, pitch * 0.6f, 2, 0.3f * (1f - (i / 22f)), 0.0005f, 0.04f), Noise(random, 0.04f, 0.35f, 0.0005f, 0.03f, 7000f, 3000f));
                        links = links.Length == 0 ? tick : Sum(links, Place(tick, at));
                        at += 0.03f + (random.Float() * 0.06f);
                    }

                    return Finish(0.45f, links);
                }

            case "gull_cry":
                return Finish(0.45f, Tone(0.5f, 1500f, 2100f, 1, 0.5f, 0.02f, 0.45f, 12f), Place(Tone(0.4f, 1900f, 1300f, 1, 0.4f, 0.02f, 0.35f, 14f), 0.5f), Place(Tone(0.3f, 1700f, 1250f, 1, 0.3f, 0.02f, 0.25f, 14f), 0.95f));
            case "banner_flap":
                {
                    List<float[]> flaps = [];
                    for (int i = 0; i < 4; i++)
                    {
                        flaps.Add(Place(Noise(random, 0.16f, 0.5f - (i * 0.08f), 0.004f, 0.14f, 1800f, 500f), i * 0.27f));
                    }

                    return Finish(0.35f, [.. flaps]);
                }

            case "gunburst_far":
                return Finish(0.3f, Smooth(Crack(random, 0.07f, 1f), 0.35f), Place(Smooth(Crack(random, 0.07f, 0.8f), 0.35f), 0.11f), Place(Smooth(Crack(random, 0.07f, 0.7f), 0.4f), 0.22f), Place(Smooth(Crack(random, 0.07f, 0.5f), 0.45f), 0.34f), Place(Noise(random, 1.3f, 0.3f, 0.03f, 1.2f, 600f, 150f), 0.05f));
            default:
                return null;
        }
    }

    // A helicopter far off over the roofs: a low engine tone under a rotor chop of about eleven beats a second, swelling in and fading out over six seconds.
    private static float[] Helicopter(SeededRandom random)
    {
        float seconds = 6f;
        float[] data = new float[(int)(rate * seconds)];
        float low = 0f;
        float mid = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)rate;
            float swell = MathF.Pow(MathF.Sin(MathF.PI * t / seconds), 2f);
            float beat = MathF.Pow(0.5f + (0.5f * MathF.Sin(t * Mathf.Tau * 11f)), 3f);
            float input = White(random);
            float chop = Lowpass(ref low, input, 380f) * (0.25f + (0.75f * beat));
            float hiss = Lowpass(ref mid, input, 2200f) * 0.2f * (0.4f + (0.6f * beat));
            float engine = MathF.Sin(t * Mathf.Tau * 74f) * 0.18f;
            data[i] = (chop + hiss + engine) * swell;
        }

        return Finish(0.3f, data);
    }

    private static float[] Harbor(SeededRandom random)
    {
        float low = 0f;
        float mid = 0f;
        float[] water = Looped(12f, t =>
        {
            float input = White(random);
            float lap = 0.55f + (0.45f * MathF.Sin(t * Mathf.Tau * 4f / 12f));
            float ripple = 0.7f + (0.3f * MathF.Sin((t * Mathf.Tau * 7f / 12f) + 1.3f));
            return (Lowpass(ref low, input, 420f) + (0.4f * Lowpass(ref mid, input, 1500f))) * lap * ripple;
        });
        float[] extras = new float[water.Length];
        Wrap(extras, Tone(0.12f, 140f, 90f, 0, 0.5f, 0.001f, 0.1f), 2.2f, 0.7f);
        Wrap(extras, Tone(0.1f, 160f, 100f, 0, 0.4f, 0.001f, 0.09f), 7.4f, 0.5f);
        Wrap(extras, Tone(0.9f, 640f, 560f, 1, 0.25f, 0.1f, 0.8f, 9f), 4.6f, 0.4f);
        return Bed(0.5f, water, extras);
    }
}
