namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] fieldNames = ["spit", "acid", "sledge", "repair", "bandage", "sizzle", "twang", "glassbreak", "gunshot_far", "thunder_b", "thunder_c", "murmur", "binoculars", "caravanbell"];

    /// <summary>Gets the names of the sounds of the second content wave: the spitter's spit and the acid it leaves, the sapper's sledge, repairs, a bandage being wound, frying food, a rope twang, breaking glass, a far gunshot, two more thunder rolls, a crowd murmur, binoculars and the caravan bell. The roof rain loop is <c>bed_roof</c>.</summary>
    public static IReadOnlyList<string> Field => fieldNames;

    /// <summary>Builds one of the second wave sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildField(string name, SeededRandom random)
    {
        switch (name)
        {
            case "spit":
                return Finish(0.6f, Noise(random, 0.35f, 0.7f, 0.01f, 0.3f, 2500f, 600f), Tone(0.28f, 320f, 110f, 1, 0.5f, 0.005f, 0.25f, 38f), Place(Noise(random, 0.18f, 0.5f, 0.002f, 0.15f, 3000f, 900f), 0.14f), Place(Tone(0.05f, 700f, 350f, 0, 0.3f, 0.001f, 0.04f), 0.3f));
            case "acid":
                float[] pops = [];
                for (int i = 0; i < 9; i++)
                {
                    float[] pop = Noise(random, 0.02f, 0.9f, 0.0005f, 0.018f, 6000f, 2500f);
                    pops = pops.Length == 0 ? Place(pop, 0.05f) : Sum(pops, Place(pop, 0.05f + (random.Float() * 0.9f)));
                }

                return Finish(0.4f, HighPass(Noise(random, 1.2f, 0.8f, 0.02f, 1.1f, 7000f, 3500f), 0.2f), pops, Place(Tone(0.15f, 900f, 300f, 0, 0.3f, 0.002f, 0.1f), 0.02f));
            case "sledge":
                return Finish(0.95f, Tone(0.32f, 72f, 34f, 0, 1f, 0.001f, 0.3f), Noise(random, 0.25f, 0.8f, 0.001f, 0.2f, 2000f, 300f), Place(Tone(0.1f, 260f, 120f, 0, 0.5f, 0.001f, 0.09f), 0.01f), Place(Tone(0.45f, 52f, 30f, 0, 0.5f, 0.01f, 0.4f), 0.04f));
            case "repair":
                float[] rasp = [];
                for (int i = 0; i < 4; i++)
                {
                    float[] stroke = HighPass(Noise(random, 0.09f, 0.7f, 0.01f, 0.08f, 5000f, 2500f), 0.1f);
                    rasp = rasp.Length == 0 ? stroke : Sum(rasp, Place(stroke, i * 0.11f));
                }

                return Finish(0.5f, rasp, Place(Tone(0.08f, 1500f, 1100f, 2, 0.4f, 0.001f, 0.07f), 0.5f), Place(Chime(0f, 2200f, 0.25f, 0.3f), 0.52f));
            case "bandage":
                return Finish(0.3f, Noise(random, 0.35f, 0.6f, 0.05f, 0.3f, 3000f, 1500f), Place(Noise(random, 0.25f, 0.5f, 0.02f, 0.22f, 2500f, 1200f), 0.25f), Place(Tone(0.04f, 1800f, 1600f, 0, 0.15f, 0.001f, 0.03f), 0.44f));
            case "sizzle":
                float[] spatter = [];
                for (int i = 0; i < 14; i++)
                {
                    float[] spit = Noise(random, 0.025f, 0.8f, 0.0005f, 0.02f, 7000f, 2000f);
                    spatter = spatter.Length == 0 ? Place(spit, 0.03f) : Sum(spatter, Place(spit, 0.03f + (random.Float() * 1.1f)));
                }

                return Finish(0.4f, HighPass(Noise(random, 1.3f, 0.7f, 0.1f, 1.1f, 6500f, 4200f), 0.15f), spatter);
            case "twang":
                return Finish(0.5f, Tone(0.6f, 480f, 340f, 0, 0.6f, 0.001f, 0.55f, 26f), Tone(0.5f, 960f, 680f, 0, 0.25f, 0.001f, 0.45f, 30f), Noise(random, 0.03f, 0.5f, 0.0005f, 0.025f, 4500f, 1500f));
            case "glassbreak":
                float[] shards = [];
                for (int i = 0; i < 11; i++)
                {
                    float pitch = 2400f + (random.Float() * 3800f);
                    float[] shard = Tone(0.09f, pitch, pitch * 0.8f, 2, 0.3f, 0.0005f, 0.08f);
                    shards = shards.Length == 0 ? Place(shard, 0.05f) : Sum(shards, Place(shard, 0.05f + (random.Float() * 0.35f)));
                }

                return Finish(0.7f, Noise(random, 0.4f, 0.8f, 0.001f, 0.35f, 8000f, 2500f), Tone(0.12f, 700f, 300f, 0, 0.5f, 0.001f, 0.1f), shards);
            case "gunshot_far":
                return Finish(0.28f, Smooth(Crack(random, 0.08f, 1f), 0.35f), Place(Noise(random, 1.2f, 0.45f, 0.03f, 1.1f, 700f, 150f), 0.04f), Place(Smooth(Crack(random, 0.07f, 0.4f), 0.5f), 0.38f));
            case "thunder_b":
                return Thunder(random);
            case "thunder_c":
                return Smooth(Thunder(random), 0.25f);
            case "murmur":
                float[] crowd = Noise(random, 2.6f, 0.35f, 0.4f, 2.1f, 1100f, 600f);
                for (int i = 0; i < 7; i++)
                {
                    float baseline = 110f + (random.Float() * 90f);
                    float[] voice = Vocal(random, 0.35f + (random.Float() * 0.3f), t => baseline + (22f * MathF.Sin(t * 11f)), t => 520f, t => 1500f, 0.35f, 5f, 0.04f, 0.1f);
                    crowd = Sum(crowd, Place(voice, random.Float() * 2f));
                }

                return Finish(0.28f, Smooth(crowd, 0.3f));
            case "binoculars":
                return Finish(0.35f, Tone(0.03f, 2300f, 1800f, 0, 0.5f, 0.0005f, 0.025f), Place(Tone(0.03f, 2400f, 1900f, 0, 0.5f, 0.0005f, 0.025f), 0.06f), Place(Tone(0.03f, 2500f, 2000f, 0, 0.5f, 0.0005f, 0.025f), 0.12f), Place(Noise(random, 0.12f, 0.2f, 0.01f, 0.1f, 3000f, 1500f), 0.02f));
            case "caravanbell":
                return Finish(0.45f, Bell(0f, 660f, 1.4f, 1f), Place(Bell(0f, 880f, 1.2f, 0.8f), 0.28f), Place(Bell(0f, 990f, 1f, 0.5f), 0.6f));
        }

        return null;
    }

    /// <summary>The patter of rain on a roof heard from inside: softer than the open air rain, with now and then a heavy drop on the boards.</summary>
    private static float[] RoofRain(SeededRandom random)
    {
        float a = 0f;
        float b = 0f;
        float hit = 0f;
        float rumble = 0f;
        float[] noise = Looped(6f, t =>
        {
            float input = White(random);
            float band = Lowpass(ref a, input, 3000f) - Lowpass(ref b, input, 650f);
            float drop = random.Float() < 0.004f ? White(random) * 2.8f : 0f;
            float gust = 0.85f + (0.15f * MathF.Sin(t * Mathf.Tau / 6f));
            return ((band * 1.1f) + (Lowpass(ref hit, drop, 1700f) * 1.6f) + (Lowpass(ref rumble, input, 120f) * 0.4f)) * gust;
        });
        return Bed(0.5f, noise);
    }
}
