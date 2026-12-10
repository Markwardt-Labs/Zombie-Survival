namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] gadgetNames = ["whistle", "bang", "clatter", "snap", "alarm", "unlock", "flashbang", "fuse", "explosion", "shot_nailgun"];

    /// <summary>Gets the names of the gadget sounds: whistle, firecracker bang, tripwire clatter, trap snap, wind-up alarm, a lock giving way, a flashbang, a burning fuse, a blast and the nail gun.</summary>
    public static IReadOnlyList<string> Gadgets => gadgetNames;

    /// <summary>Builds one of the gadget sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildGadget(string name, SeededRandom random)
    {
        switch (name)
        {
            case "whistle":
                return Finish(0.55f, Tone(0.55f, 2700f, 3100f, 0, 0.8f, 0.01f, 0.5f, 90f), Tone(0.55f, 2720f, 3140f, 0, 0.5f, 0.01f, 0.5f, 60f), Noise(random, 0.5f, 0.18f, 0.01f, 0.45f, 6500f, 5000f));
            case "bang":
                float[] pops = [];
                for (int i = 0; i < 5; i++)
                {
                    float[] pop = Mix(Noise(random, 0.09f, 1f, 0.001f, 0.07f, 6000f, 600f), Tone(0.07f, 220f, 70f, 0, 0.7f, 0.001f, 0.06f));
                    pops = pops.Length == 0 ? pop : Sum(pops, Place(pop, i * 0.07f));
                }

                return Finish(0.85f, pops);
            case "clatter":
                float[] cans = [];
                for (int i = 0; i < 7; i++)
                {
                    float pitch = 900f + (random.Float() * 1400f);
                    float[] can = Mix(Tone(0.12f, pitch, pitch * 0.8f, 2, 0.35f, 0.001f, 0.1f), Noise(random, 0.08f, 0.5f, 0.001f, 0.06f, 7000f, 2500f));
                    cans = cans.Length == 0 ? can : Sum(cans, Place(can, i * 0.05f * (1f + random.Float())));
                }

                return Finish(0.7f, cans);
            case "snap":
                return Finish(0.85f, Noise(random, 0.1f, 1f, 0.001f, 0.08f, 7000f, 1500f), Tone(0.12f, 1200f, 300f, 0, 0.8f, 0.001f, 0.1f), Place(Tone(0.18f, 180f, 60f, 0, 0.7f, 0.002f, 0.16f), 0.03f));
            case "alarm":
                float[] bell = [];
                for (int i = 0; i < 12; i++)
                {
                    float[] ring = Tone(0.05f, i % 2 == 0 ? 1850f : 1650f, i % 2 == 0 ? 1830f : 1630f, 2, 0.4f, 0.001f, 0.045f);
                    bell = bell.Length == 0 ? ring : Sum(bell, Place(ring, i * 0.06f));
                }

                return Finish(0.55f, bell, Noise(random, 0.75f, 0.05f, 0.01f, 0.7f, 3000f, 3000f));
            case "flashbang":
                return Finish(0.9f, Noise(random, 0.12f, 1f, 0.001f, 0.1f, 8000f, 1500f), Tone(0.9f, 3400f, 3300f, 0, 0.25f, 0.02f, 0.85f), Tone(0.15f, 160f, 60f, 0, 0.7f, 0.001f, 0.13f));
            case "fuse":
                float[] spits = Noise(random, 2.8f, 0.2f, 0.02f, 2.75f, 7500f, 5000f);
                for (int i = 0; i < 22; i++)
                {
                    spits = Sum(spits, Place(Noise(random, 0.03f, 0.35f + (random.Float() * 0.3f), 0.001f, 0.025f, 9000f, 3000f), (i * 0.12f) + (random.Float() * 0.05f)));
                }

                return Finish(0.45f, spits);
            case "explosion":
                return Finish(0.95f, Noise(random, 0.08f, 1f, 0.001f, 0.07f, 8000f, 800f), Noise(random, 0.9f, 0.9f, 0.004f, 0.85f, 1400f, 120f), Tone(0.7f, 95f, 28f, 0, 1f, 0.002f, 0.65f), Place(Noise(random, 0.4f, 0.3f, 0.02f, 0.36f, 5000f, 1500f), 0.25f));
            case "shot_nailgun":
                return Finish(0.6f, Noise(random, 0.05f, 1f, 0.001f, 0.045f, 6000f, 1800f), Tone(0.06f, 900f, 300f, 2, 0.35f, 0.001f, 0.055f), Place(Noise(random, 0.08f, 0.35f, 0.002f, 0.07f, 3000f, 700f), 0.06f), Place(Tone(0.03f, 2600f, 2400f, 0, 0.25f, 0.001f, 0.025f), 0.1f));
            case "unlock":
                return Finish(0.5f, Tone(0.04f, 1500f, 1400f, 2, 0.5f, 0.001f, 0.035f), Place(Tone(0.04f, 1900f, 1800f, 2, 0.5f, 0.001f, 0.035f), 0.12f), Place(Tone(0.08f, 700f, 500f, 0, 0.7f, 0.002f, 0.07f), 0.26f), Place(Noise(random, 0.08f, 0.4f, 0.001f, 0.06f, 4000f, 1000f), 0.26f));
        }

        return null;
    }
}
