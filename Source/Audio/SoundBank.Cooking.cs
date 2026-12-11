namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] cookingNames = ["sizzle", "charhiss"];

    // The food on a campfire: fat spitting as it goes on or comes done, and the dry hiss of something catching.
    private static float[]? BuildCooking(string name, SeededRandom random)
    {
        switch (name)
        {
            case "sizzle":
                {
                    List<float[]> spits = [HighPass(Noise(random, 0.9f, 0.22f, 0.05f, 0.75f, 7500f, 4500f), 0.3f)];
                    for (int i = 0; i < 14; i++)
                    {
                        spits.Add(Place(Noise(random, 0.018f, 0.55f, 0.0004f, 0.015f, 6500f, 2200f), random.Float() * 0.75f));
                    }

                    return Finish(0.24f, [.. spits]);
                }

            case "charhiss":
                {
                    List<float[]> cracks = [HighPass(Noise(random, 1.1f, 0.35f, 0.15f, 0.9f, 5200f, 1800f), 0.2f)];
                    for (int i = 0; i < 6; i++)
                    {
                        cracks.Add(Place(Noise(random, 0.03f, 0.7f, 0.0004f, 0.025f, 2400f, 600f), 0.1f + (random.Float() * 0.85f)));
                    }

                    return Finish(0.28f, [.. cracks]);
                }

            default:
                return null;
        }
    }
}
