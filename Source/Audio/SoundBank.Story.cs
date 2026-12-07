namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] storyNames = ["static", "tune"];

    /// <summary>Gets the names of the radio sounds of the story: a burst of static and a tuning sweep.</summary>
    public static IReadOnlyList<string> Story => storyNames;

    /// <summary>Builds one of the radio sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildStory(string name, SeededRandom random)
    {
        switch (name)
        {
            case "static":
                float[] hiss = Noise(random, 1.1f, 0.5f, 0.02f, 1f, 6500f, 2600f);
                float[] crackle = [];
                for (int i = 0; i < 14; i++)
                {
                    float[] pop = Noise(random, 0.03f, 0.9f, 0.001f, 0.025f, 7000f, 1500f);
                    crackle = crackle.Length == 0 ? Place(pop, 0.02f) : Sum(crackle, Place(pop, 0.02f + (random.Float() * 0.9f)));
                }

                return Finish(0.6f, hiss, crackle);
            case "tune":
                float[] sweep = Tone(0.5f, 380f, 1900f, 0, 0.5f, 0.02f, 0.45f, 11f);
                float[] whistle = Tone(0.35f, 1500f, 700f, 0, 0.3f, 0.02f, 0.3f);
                float[] bed = Noise(random, 0.9f, 0.35f, 0.03f, 0.85f, 5000f, 1800f);
                return Finish(0.6f, sweep, Place(whistle, 0.25f), bed, Place(Tone(0.08f, 1320f, 1320f, 0, 0.45f, 0.004f, 0.07f), 0.75f));
        }

        return null;
    }
}
