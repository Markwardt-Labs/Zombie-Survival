namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] twelfthNames = ["beamhum", "tannoy", "pyrecrackle", "dronebuzz", "transformerpop", "doorpound"];

    /// <summary>Gets the names of the sounds of the twelfth wave cues: a searchlight hum, a crackling loudspeaker, a burn pit, a drone, a shorting transformer and pounding on a door.</summary>
    public static IReadOnlyList<string> Twelfth => twelfthNames;

    /// <summary>Builds one of the twelfth wave sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildTwelfth(string name, SeededRandom random)
    {
        switch (name)
        {
            case "beamhum":
                return Finish(0.35f, Tone(2f, 60f, 64f, 1, 0.5f, 0.3f, 1.6f, 6f), Tone(2f, 120f, 128f, 1, 0.2f, 0.3f, 1.6f, 6f), Noise(random, 2f, 0.05f, 0.3f, 1.6f, 800f, 400f));
            case "tannoy":
                return Finish(0.45f, Noise(random, 0.25f, 0.5f, 0.002f, 0.2f, 5000f, 1500f), Place(Tone(0.5f, 440f, 440f, 2, 0.3f, 0.02f, 0.4f), 0.2f), Place(Tone(0.5f, 330f, 330f, 2, 0.3f, 0.02f, 0.4f), 0.75f), Place(Noise(random, 0.3f, 0.45f, 0.002f, 0.25f, 4500f, 1200f), 1.3f));
            case "pyrecrackle":
                return Finish(0.5f, Noise(random, 2f, 0.4f, 0.1f, 1.8f, 4000f, 800f), Place(Noise(random, 0.03f, 0.7f, 0.0005f, 0.02f, 7000f, 3000f), 0.4f), Place(Noise(random, 0.03f, 0.7f, 0.0005f, 0.02f, 7000f, 3000f), 0.9f), Place(Noise(random, 0.03f, 0.6f, 0.0005f, 0.02f, 7000f, 3000f), 1.3f));
            case "dronebuzz":
                return Finish(0.3f, Tone(2.4f, 520f, 560f, 2, 0.4f, 0.4f, 2f, 55f), Tone(2.4f, 1040f, 1120f, 2, 0.15f, 0.4f, 2f, 55f));
            case "transformerpop":
                return Finish(0.6f, Noise(random, 0.05f, 0.9f, 0.0005f, 0.04f, 8000f, 3000f), Place(Tone(0.6f, 120f, 60f, 2, 0.5f, 0.001f, 0.5f), 0.02f), Place(Noise(random, 0.8f, 0.3f, 0.01f, 0.7f, 6000f, 2000f), 0.05f));
            case "doorpound":
                return Finish(0.7f, Tone(0.15f, 90f, 55f, 0, 0.9f, 0.001f, 0.13f), Place(Tone(0.15f, 85f, 50f, 0, 0.8f, 0.001f, 0.13f), 0.5f), Place(Tone(0.15f, 95f, 55f, 0, 0.9f, 0.001f, 0.13f), 0.95f), Noise(random, 0.15f, 0.4f, 0.001f, 0.1f, 1500f, 500f));
            default:
                return null;
        }
    }
}
