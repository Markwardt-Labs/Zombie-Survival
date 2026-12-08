namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] lifeStepNames = ["step_gravel", "step_carpet", "step_tile", "step_sand"];

    private static readonly string[] lifeNames = ["howlswell", "warhorn", "sirenwail", "rumble", "hammering", "sewing", "cooking", "drips", "alarmbell", "chopping", "pour", .. lifeStepNames];

    /// <summary>Gets the names of the sounds of the living world: the telegraphs of the raid types (a howl swell, a war horn, a rising siren, a rumble), the sounds of the base at work (hammering, sewing, cooking, chopping, pouring), a cluster of drips, an alarm bell and the footsteps of gravel, carpet, tile and sand.</summary>
    public static IReadOnlyList<string> Life => lifeNames;

    /// <summary>Builds one of the living world sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildLife(string name, SeededRandom random)
    {
        switch (name)
        {
            case "howlswell":
                return Finish(0.6f, Vocal(random, 2.4f, t => (210f + (190f * MathF.Sin(MathF.Min(1f, t * 1.3f) * MathF.PI * 0.5f))) * (1f - (0.35f * MathF.Max(0f, t - 0.7f) / 0.3f)) * (1f + (0.02f * MathF.Sin(t * 38f))), t => 480f + (260f * t), t => 1100f, 0.2f, 0f, 0f, 0.25f), Place(Vocal(random, 2.0f, t => (205f + (150f * MathF.Sin(MathF.Min(1f, t * 1.4f) * MathF.PI * 0.5f))) * (1f - (0.3f * MathF.Max(0f, t - 0.7f) / 0.3f)), t => 500f, t => 1150f, 0.2f, 0f, 0f, 0.2f), 0.45f));
            case "warhorn":
                return Finish(0.7f, Brass(0f, 1.7f, 73.4f, 73.4f, 1f), Brass(0.05f, 1.6f, 110f, 110f, 0.6f), Brass(2.0f, 1.3f, 73.4f, 61.7f, 1f));
            case "sirenwail":
                float[] wail = new float[rate * 5];
                float phase = 0f;
                for (int i = 0; i < wail.Length; i++)
                {
                    float t = i / (float)rate;
                    float rise = t < 3.4f ? t / 3.4f : 1f - ((t - 3.4f) / 1.6f);
                    phase += (360f + (780f * Math.Clamp(rise, 0f, 1f))) / rate;
                    float tone = MathF.Sin(phase * Mathf.Tau) + (0.4f * MathF.Sin(phase * Mathf.Tau * 2f)) + (0.2f * MathF.Sin(phase * Mathf.Tau * 3f));
                    wail[i] = tone * Math.Min(1f, t / 0.3f) * Math.Min(1f, (5f - t) / 0.4f);
                }

                return Finish(0.5f, wail);
            case "rumble":
                float[] knocks = [];
                for (int i = 0; i < 5; i++)
                {
                    float[] knock = Sum(Tone(0.2f, 64f - (i * 3f), 34f, 0, 1f, 0.002f, 0.18f), Noise(random, 0.16f, 0.5f, 0.002f, 0.13f, 900f, 150f));
                    knocks = knocks.Length == 0 ? knock : Sum(knocks, Place(knock, i * (0.42f + (random.Float() * 0.1f))));
                }

                return Finish(0.8f, knocks, Tone(2.4f, 38f, 30f, 0, 0.7f, 0.5f, 1.6f, 4f), Noise(random, 2.2f, 0.35f, 0.4f, 1.6f, 500f, 120f));
            case "hammering":
                return Finish(0.55f, Hammer(random, 0f), Hammer(random, 0.32f), Hammer(random, 0.62f), Hammer(random, 0.84f), Hammer(random, 1.2f), Hammer(random, 1.5f));
            case "sewing":
                float[] pulls = [];
                for (int i = 0; i < 6; i++)
                {
                    float[] pull = HighPass(Noise(random, 0.16f, 0.5f, 0.02f, 0.14f, 6000f, 3000f), 0.2f);
                    float[] pop = Tone(0.02f, 1500f, 1100f, 2, 0.2f, 0.0005f, 0.018f);
                    pulls = pulls.Length == 0 ? Sum(pull, Place(pop, 0.14f)) : Sum(pulls, Place(Sum(pull, Place(pop, 0.14f)), i * 0.3f));
                }

                return Finish(0.28f, pulls);
            case "cooking":
                float[] bubbles = [];
                for (int i = 0; i < 12; i++)
                {
                    float pitch = 260f + (random.Float() * 240f);
                    float[] bubble = Tone(0.07f, pitch, pitch * 1.8f, 0, 0.35f, 0.002f, 0.06f);
                    bubbles = bubbles.Length == 0 ? bubble : Sum(bubbles, Place(bubble, random.Float() * 1.6f));
                }

                return Finish(0.35f, HighPass(Noise(random, 1.8f, 0.45f, 0.1f, 1.5f, 5200f, 3800f), 0.15f), bubbles, Place(Bell(0f, 880f, 0.35f, 0.15f), 0.6f), Place(Tone(0.09f, 520f, 480f, 0, 0.35f, 0.001f, 0.08f), 1.25f));
            case "drips":
                float[] drops = [];
                float[] times = [0f, 0.5f, 0.78f, 1.5f, 1.7f];
                for (int i = 0; i < times.Length; i++)
                {
                    float[] drop = Drip(650f + (random.Float() * 700f));
                    drops = drops.Length == 0 ? drop : Sum(drops, Place(drop, times[i]));
                }

                return Finish(0.3f, drops, Place(Noise(random, 1.5f, 0.05f, 0.2f, 1.2f, 1400f, 700f), 0f));
            case "alarmbell":
                float[] rings = [];
                for (int i = 0; i < 10; i++)
                {
                    float[] ring = Sum(Tone(0.07f, 1500f, 1500f, 0, 0.7f, 0.0005f, 0.06f), Bell(0f, 1800f, 0.15f, 0.5f));
                    rings = rings.Length == 0 ? ring : Sum(rings, Place(ring, i * 0.09f));
                }

                return Finish(0.6f, rings, Place(Tone(0.35f, 1500f, 1500f, 0, 0.18f, 0.01f, 0.3f), 0.9f));
            case "chopping":
                return Finish(0.7f, Tone(0.14f, 150f, 70f, 0, 1f, 0.001f, 0.12f), Noise(random, 0.1f, 0.7f, 0.001f, 0.08f, 2500f, 500f), Place(Tone(0.1f, 700f, 300f, 0, 0.3f, 0.001f, 0.08f), 0.01f), Place(Tone(0.14f, 140f, 65f, 0, 0.9f, 0.001f, 0.12f), 0.55f), Place(Noise(random, 0.1f, 0.6f, 0.001f, 0.08f, 2500f, 500f), 0.55f), Place(Tone(0.18f, 400f, 180f, 0, 0.25f, 0.001f, 0.16f), 0.62f));
            case "pour":
                return Finish(0.4f, HighPass(Noise(random, 1.2f, 0.6f, 0.08f, 1.0f, 3800f, 2000f), 0.1f), Tone(1.1f, 520f, 880f, 1, 0.16f, 0.1f, 0.9f, 28f), Place(Drip(900f), 1.05f));
            case "step_gravel":
                return Finish(0.4f, HighPass(Noise(random, 0.14f, 0.9f, 0.002f, 0.12f, 6200f, 1800f), 0.03f), Place(HighPass(Noise(random, 0.09f, 0.5f, 0.001f, 0.08f, 5200f, 2200f), 0.04f), 0.05f), Tone(0.06f, 100f, 60f, 0, 0.4f, 0.001f, 0.05f));
            case "step_carpet":
                return Finish(0.22f, Noise(random, 0.1f, 0.7f, 0.01f, 0.09f, 900f, 280f), Tone(0.07f, 80f, 55f, 0, 0.35f, 0.002f, 0.06f));
            case "step_tile":
                return Finish(0.45f, Tone(0.05f, 1450f, 900f, 0, 0.5f, 0.0005f, 0.045f), Noise(random, 0.04f, 0.6f, 0.0005f, 0.035f, 5500f, 2000f), Tone(0.07f, 130f, 80f, 0, 0.6f, 0.001f, 0.06f), Place(Chime(0f, 2100f, 0.12f, 0.12f), 0.01f));
            case "step_sand":
                return Finish(0.25f, HighPass(Noise(random, 0.2f, 0.7f, 0.04f, 0.17f, 3200f, 1000f), 0.05f), Tone(0.05f, 85f, 60f, 0, 0.2f, 0.003f, 0.04f));
            default:
                return null;
        }
    }

    private static float[] Hammer(SeededRandom random, float start)
        => Place(Sum(Tone(0.08f, 420f + (random.Float() * 60f), 190f, 0, 0.8f, 0.0005f, 0.07f), Noise(random, 0.05f, 0.6f, 0.0005f, 0.04f, 4200f, 1200f), Chime(0f, 1900f, 0.1f, 0.12f)), start);
}
