namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] sixthNames = ["trainhorn", "shutterbang", "glasscrash", "sirenfar", "dogchorus", "pipeburst", "lurkerrise", "rotterburst", "maulerroar", "cuttersnap", "scythecut", "radioblip", "garrisonhorn", "harvestbell", "ladlestir"];

    /// <summary>Gets the names of the sounds of the sixth content wave: a train horn, a shutter, breaking glass, a far siren, a chorus of dogs and a burst pipe for the world cues; a lurker rising, a rotter bursting and a mauler's roar; bolt cutters and a scythe; a radio blip, a garrison horn, a harvest bell and a ladle in a pot.</summary>
    public static IReadOnlyList<string> Sixth => sixthNames;

    /// <summary>Builds one of the sixth wave sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildSixth(string name, SeededRandom random)
    {
        switch (name)
        {
            case "trainhorn":
                return Finish(0.7f, Tone(1.6f, 220f, 218f, 1, 0.5f, 0.08f, 1.3f, 2f), Tone(1.6f, 277f, 275f, 1, 0.4f, 0.08f, 1.3f, 2f), Tone(1.6f, 330f, 328f, 1, 0.3f, 0.08f, 1.3f, 2f));
            case "shutterbang":
                return Finish(0.7f, Tone(0.12f, 140f, 70f, 0, 0.8f, 0.001f, 0.1f), Noise(random, 0.35f, 0.7f, 0.001f, 0.3f, 5000f, 800f), Place(Noise(random, 0.2f, 0.4f, 0.002f, 0.18f, 3500f, 600f), 0.12f));
            case "glasscrash":
                return Finish(0.7f, Noise(random, 0.5f, 0.7f, 0.001f, 0.45f, 9000f, 3500f), Place(Tone(0.12f, 3200f, 2200f, 2, 0.2f, 0.001f, 0.1f), 0.08f), Place(Tone(0.1f, 2800f, 1800f, 2, 0.15f, 0.001f, 0.08f), 0.2f));
            case "sirenfar":
                return Finish(0.5f, Tone(2.4f, 380f, 760f, 1, 0.5f, 0.4f, 2f, 3f), Place(Tone(1.8f, 760f, 380f, 1, 0.45f, 0.1f, 1.6f, 3f), 1.2f), Noise(random, 2.4f, 0.1f, 0.4f, 2f, 800f, 400f));
            case "dogchorus":
                return Finish(0.5f, Vocal(random, 0.25f, t => 340f - (90f * t), t => 600f, t => 1300f, 0.2f, 0f, 0f, 0.6f), Place(Vocal(random, 0.22f, t => 300f - (70f * t), t => 580f, t => 1250f, 0.2f, 0f, 0f, 0.6f), 0.33f), Place(Vocal(random, 0.28f, t => 380f - (100f * t), t => 620f, t => 1320f, 0.2f, 0f, 0f, 0.6f), 0.62f));
            case "pipeburst":
                return Finish(0.7f, Tone(0.18f, 90f, 40f, 0, 0.9f, 0.001f, 0.16f), Noise(random, 1.1f, 0.6f, 0.01f, 1f, 6000f, 1800f), Place(Noise(random, 0.6f, 0.3f, 0.01f, 0.55f, 3000f, 900f), 0.3f));
            case "lurkerrise":
                return Finish(0.5f, Vocal(random, 0.55f, t => 70f + (60f * t), t => 300f, t => 680f, 0.5f, 0f, 0f, 0.3f), Noise(random, 0.3f, 0.2f, 0.02f, 0.28f, 1200f, 300f));
            case "rotterburst":
                return Finish(0.7f, Tone(0.3f, 110f, 45f, 0, 0.9f, 0.002f, 0.28f), Noise(random, 0.7f, 0.7f, 0.004f, 0.65f, 1800f, 200f), Place(Noise(random, 0.4f, 0.4f, 0.1f, 0.35f, 5000f, 2000f), 0.1f));
            case "maulerroar":
                return Finish(0.7f, Vocal(random, 0.9f, t => 62f + (22f * t), t => 260f, t => 560f, 0.35f, 0f, 0f, 0.9f), Tone(0.5f, 90f, 50f, 1, 0.3f, 0.02f, 0.45f, 6f));
            case "cuttersnap":
                return Finish(0.6f, Tone(0.05f, 2400f, 900f, 2, 0.6f, 0.0005f, 0.045f), Noise(random, 0.08f, 0.5f, 0.0005f, 0.07f, 8000f, 3000f), Place(Tone(0.12f, 620f, 300f, 0, 0.3f, 0.001f, 0.1f), 0.04f));
            case "scythecut":
                return Finish(0.5f, Noise(random, 0.28f, 0.6f, 0.04f, 0.24f, 6500f, 1800f), Place(Tone(0.1f, 1800f, 700f, 2, 0.2f, 0.001f, 0.09f), 0.16f));
            case "radioblip":
                return Finish(0.4f, Tone(0.07f, 1500f, 1500f, 2, 0.4f, 0.001f, 0.06f), Place(Tone(0.07f, 1200f, 1200f, 2, 0.4f, 0.001f, 0.06f), 0.1f), Place(Tone(0.12f, 1800f, 1800f, 2, 0.4f, 0.001f, 0.1f), 0.2f), Noise(random, 0.35f, 0.12f, 0.01f, 0.3f, 4000f, 2000f));
            case "garrisonhorn":
                return Finish(0.6f, Tone(0.9f, 196f, 196f, 1, 0.55f, 0.06f, 0.8f, 1.5f), Place(Tone(1.1f, 262f, 262f, 1, 0.55f, 0.06f, 1f, 1.5f), 0.55f), Place(Tone(1.1f, 392f, 392f, 1, 0.3f, 0.06f, 1f, 1.5f), 0.55f));
            case "harvestbell":
                return Finish(0.6f, Tone(0.8f, 880f, 878f, 2, 0.45f, 0.001f, 0.75f), Tone(0.7f, 1320f, 1316f, 2, 0.25f, 0.001f, 0.65f), Place(Tone(0.8f, 1100f, 1098f, 2, 0.35f, 0.001f, 0.75f), 0.3f));
            case "ladlestir":
                return Finish(0.4f, Noise(random, 0.6f, 0.3f, 0.1f, 0.5f, 1400f, 500f), Place(Tone(0.08f, 700f, 500f, 0, 0.3f, 0.002f, 0.07f), 0.15f), Place(Tone(0.08f, 640f, 460f, 0, 0.3f, 0.002f, 0.07f), 0.4f));
            default:
                return null;
        }
    }
}
