namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] hazardNames = ["caralarm", "fuelwhoosh", "glasscrunch", "floorcreak", "floorcrash", "plastercreak", "plasterfall"];

    /// <summary>Gets the names of the hazard sounds: a wailing car alarm, fuel catching, a foot on broken glass, rotten boards creaking and breaking, and a sagging ceiling groaning and coming down.</summary>
    public static IReadOnlyList<string> Hazards => hazardNames;

    /// <summary>Builds one of the hazard sounds, or returns null when the name is not one of them.</summary>
    private static float[]? BuildHazard(string name, SeededRandom random)
    {
        switch (name)
        {
            case "caralarm":
                // The whooping of a car siren: three rising sweeps and two short blasts of the horn.
                float[] whoops = [];
                for (int i = 0; i < 3; i++)
                {
                    float[] whoop = Place(Mix(Tone(0.34f, 620f, 1380f, 2, 0.42f, 0.004f, 0.32f), Tone(0.34f, 626f, 1392f, 1, 0.2f, 0.004f, 0.32f)), i * 0.36f);
                    whoops = whoops.Length == 0 ? whoop : Sum(whoops, whoop);
                }

                float[] blast = Mix(Tone(0.22f, 466f, 464f, 2, 0.4f, 0.004f, 0.2f), Tone(0.22f, 587f, 585f, 2, 0.35f, 0.004f, 0.2f));
                return Finish(0.6f, whoops, Place(blast, 1.14f), Place(blast, 1.44f));
            case "fuelwhoosh":
                return Finish(0.85f, Noise(random, 1.2f, 1f, 0.07f, 1.05f, 300f, 2600f), Tone(0.7f, 120f, 38f, 0, 0.9f, 0.01f, 0.65f), Place(Noise(random, 0.9f, 0.45f, 0.05f, 0.8f, 5200f, 1400f), 0.2f));
            case "glasscrunch":
                float[] grind = Noise(random, 0.2f, 0.7f, 0.004f, 0.18f, 6800f, 2400f);
                for (int i = 0; i < 9; i++)
                {
                    float pitch = 2600f + (random.Float() * 3200f);
                    grind = Sum(grind, Place(Tone(0.03f, pitch, pitch * 0.9f, 2, 0.28f, 0.001f, 0.025f), random.Float() * 0.17f));
                }

                return Finish(0.6f, grind);
            case "floorcreak":
                // A long dry groan of wood taking a weight, then two sharp ticks of fibres letting go.
                return Finish(0.6f, Tone(0.55f, 190f, 132f, 2, 0.3f, 0.05f, 0.45f, 14f), Tone(0.5f, 96f, 74f, 1, 0.35f, 0.08f, 0.4f, 9f), Place(Noise(random, 0.05f, 0.8f, 0.001f, 0.04f, 3600f, 1200f), 0.31f), Place(Noise(random, 0.04f, 0.6f, 0.001f, 0.03f, 4200f, 1500f), 0.44f));
            case "floorcrash":
                float[] boards = Mix(Noise(random, 0.5f, 1f, 0.002f, 0.42f, 3400f, 500f), Tone(0.4f, 130f, 46f, 0, 0.9f, 0.004f, 0.36f));
                for (int i = 0; i < 6; i++)
                {
                    boards = Sum(boards, Place(Noise(random, 0.05f, 0.75f, 0.001f, 0.04f, 5200f, 1800f), 0.04f + (i * 0.06f) + (random.Float() * 0.03f)));
                }

                return Finish(0.85f, boards, Place(Tone(0.22f, 92f, 52f, 0, 0.8f, 0.003f, 0.2f), 0.45f));
            case "plastercreak":
                float[] ticks = Tone(0.6f, 74f, 60f, 1, 0.22f, 0.1f, 0.45f, 6f);
                for (int i = 0; i < 5; i++)
                {
                    ticks = Sum(ticks, Place(Noise(random, 0.035f, 0.55f, 0.001f, 0.03f, 2600f, 900f), 0.05f + (i * 0.1f) + (random.Float() * 0.05f)));
                }

                return Finish(0.5f, ticks);
            case "plasterfall":
                return Finish(0.85f, Noise(random, 0.9f, 1f, 0.01f, 0.8f, 1900f, 260f), Tone(0.55f, 105f, 34f, 0, 0.9f, 0.006f, 0.5f), Place(Noise(random, 0.7f, 0.35f, 0.08f, 0.6f, 5600f, 2200f), 0.25f));
        }

        return null;
    }
}
