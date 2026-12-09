namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] encounters17Names = ["ropehaul", "carstart", "pedalwhir", "skiffbump", "spraymist", "convoyrumble", "flarelaunch", "surgebuzz", "raidrush"];

    /// <summary>Gets the names of the sounds of the seventeenth round: the small noises of the new street vignettes (a rope hauled, a starter motor, a dynamo, a skiff nudging posts, a spray) and the four new cues (a convoy rolling past, a flare launched, a power surge and a raid on a shop).</summary>
    public static IReadOnlyList<string> Encounters17 => encounters17Names;

    /// <summary>Builds one of the seventeenth round sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildEncounters17(string name, SeededRandom random)
    {
        switch (name)
        {
            case "ropehaul":
                return Finish(0.4f, Noise(random, 0.9f, 0.5f, 0.02f, 0.85f, 1800f, 700f), Place(Tone(0.12f, 180f, 120f, 0, 0.5f, 0.002f, 0.1f), 0.15f), Place(Tone(0.12f, 190f, 125f, 0, 0.5f, 0.002f, 0.1f), 0.5f));
            case "carstart":
                return Finish(0.5f, Tone(0.5f, 70f, 90f, 1, 0.6f, 0.02f, 0.45f, 40f), Place(Tone(0.3f, 55f, 80f, 1, 0.6f, 0.01f, 0.28f, 30f), 0.5f), Place(Noise(random, 1.1f, 0.35f, 0.05f, 1f, 500f, 200f), 0.7f));
            case "pedalwhir":
                return Finish(0.35f, Tone(1.4f, 260f, 420f, 0, 0.4f, 0.1f, 1.3f, 30f), Noise(random, 1.4f, 0.15f, 0.1f, 1.3f, 2500f, 1200f), Tone(1.4f, 130f, 210f, 1, 0.2f, 0.1f, 1.3f, 20f));
            case "skiffbump":
                return Finish(0.5f, Tone(0.2f, 110f, 70f, 0, 0.8f, 0.002f, 0.18f), Place(Tone(0.3f, 90f, 55f, 0, 0.6f, 0.002f, 0.28f), 0.45f), Place(Noise(random, 0.9f, 0.18f, 0.05f, 0.85f, 900f, 300f), 0.1f));
            case "spraymist":
                return Finish(0.4f, Noise(random, 4.5f, 0.45f, 0.15f, 4.2f, 7000f, 3500f), Tone(4.5f, 3200f, 3000f, 0, 0.04f, 0.2f, 4f));
            case "convoyrumble":
                return Finish(0.55f, Tone(6f, 48f, 60f, 1, 0.55f, 1.4f, 5f, 18f), Tone(6f, 96f, 118f, 1, 0.25f, 1.4f, 5f, 24f), Noise(random, 6f, 0.2f, 1.4f, 5f, 600f, 250f), Place(Tone(0.25f, 90f, 70f, 0, 0.3f, 0.01f, 0.2f), 3.2f));
            case "flarelaunch":
                return Finish(0.55f, Place(Tone(0.12f, 150f, 80f, 0, 0.9f, 0.001f, 0.1f), 0.02f), Place(Noise(random, 1.6f, 0.5f, 0.05f, 1.5f, 5000f, 1500f), 0.1f), Place(Tone(1.2f, 400f, 1800f, 0, 0.2f, 0.05f, 1.1f), 0.12f), Place(Noise(random, 3f, 0.12f, 0.2f, 2.8f, 2500f, 900f), 1.4f));
            case "surgebuzz":
                return Finish(0.45f, Tone(1.8f, 100f, 320f, 2, 0.35f, 0.1f, 1.6f, 70f), Tone(1.8f, 50f, 160f, 1, 0.3f, 0.1f, 1.6f, 40f), Place(Noise(random, 0.05f, 0.9f, 0.0005f, 0.04f, 8000f, 3000f), 1.8f), Place(Noise(random, 0.04f, 0.8f, 0.0005f, 0.03f, 8000f, 3000f), 2.15f), Place(Tone(0.5f, 130f, 50f, 0, 0.3f, 0.002f, 0.45f), 1.82f));
            case "raidrush":
                return Finish(0.6f, Noise(random, 0.4f, 0.8f, 0.002f, 0.35f, 4000f, 800f), Place(Noise(random, 0.35f, 0.7f, 0.002f, 0.3f, 3500f, 700f), 0.5f), Place(Tone(0.28f, 220f, 170f, 2, 0.35f, 0.01f, 0.25f), 0.2f), Place(Tone(0.25f, 260f, 190f, 2, 0.3f, 0.01f, 0.22f), 0.85f), Place(Noise(random, 1.2f, 0.25f, 0.1f, 1.1f, 1400f, 500f), 1.2f));
            default:
                return null;
        }
    }
}
