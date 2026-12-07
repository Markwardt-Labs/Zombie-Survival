namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] combatNames = ["shot_pistol", "shot_revolver", "shot_rifle", "shot_shotgun", "shot_assault", "shot_crossbow", "dryfire", "reload_out", "reload_in", "reload_done"];

    /// <summary>Gets the names of the weapon sounds: a shot for every firearm and the crossbow, the empty click and the three steps of a reload.</summary>
    public static IReadOnlyList<string> Combat => combatNames;

    /// <summary>Builds one of the weapon sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildCombat(string name, SeededRandom random)
    {
        switch (name)
        {
            case "shot_pistol":
                return Finish(0.8f, Crack(random, 0.05f, 1f), Tone(0.16f, 190f, 60f, 0, 0.9f, 0.001f, 0.14f), Noise(random, 0.28f, 0.45f, 0.002f, 0.26f, 2400f, 300f));
            case "shot_revolver":
                return Finish(0.85f, Crack(random, 0.06f, 1f), Tone(0.3f, 140f, 42f, 0, 1f, 0.001f, 0.27f), Noise(random, 0.4f, 0.55f, 0.002f, 0.38f, 2000f, 200f), Place(Tone(0.12f, 1500f, 1100f, 0, 0.12f, 0.001f, 0.1f), 0.02f));
            case "shot_rifle":
                return Finish(0.9f, Crack(random, 0.07f, 1f), Tone(0.45f, 110f, 34f, 0, 1f, 0.001f, 0.42f), Noise(random, 0.7f, 0.6f, 0.002f, 0.65f, 1800f, 150f), Place(Noise(random, 0.3f, 0.2f, 0.01f, 0.28f, 900f, 120f), 0.16f));
            case "shot_shotgun":
                return Finish(0.92f, Crack(random, 0.09f, 1f), Tone(0.5f, 90f, 28f, 0, 1f, 0.001f, 0.46f), Noise(random, 0.6f, 0.8f, 0.002f, 0.55f, 2600f, 200f), Place(Noise(random, 0.05f, 0.5f, 0.001f, 0.04f, 3000f, 1500f), 0.5f));
            case "shot_assault":
                return Finish(0.85f, Crack(random, 0.05f, 1f), Tone(0.14f, 170f, 55f, 0, 0.9f, 0.001f, 0.12f), Noise(random, 0.22f, 0.4f, 0.002f, 0.2f, 2200f, 300f));
            case "shot_crossbow":
                return Finish(0.55f, Tone(0.4f, 230f, 95f, 0, 0.9f, 0.001f, 0.38f, 40f), Tone(0.3f, 470f, 220f, 0, 0.35f, 0.001f, 0.27f, 55f), Noise(random, 0.06f, 0.5f, 0.001f, 0.05f, 4500f, 1200f));
            case "dryfire":
                return Finish(0.5f, Tone(0.03f, 1700f, 1100f, 2, 0.5f, 0.0005f, 0.025f), Place(Tone(0.04f, 800f, 500f, 0, 0.4f, 0.0005f, 0.035f), 0.012f), Noise(random, 0.03f, 0.3f, 0.0005f, 0.025f, 5000f, 2000f));
            case "reload_out":
                return Finish(0.5f, Tone(0.05f, 600f, 300f, 0, 0.7f, 0.001f, 0.045f), Noise(random, 0.08f, 0.5f, 0.001f, 0.06f, 3500f, 900f), Place(Tone(0.04f, 420f, 250f, 0, 0.4f, 0.001f, 0.035f), 0.07f));
            case "reload_in":
                return Finish(0.5f, Tone(0.04f, 900f, 650f, 2, 0.5f, 0.0005f, 0.035f), Noise(random, 0.05f, 0.5f, 0.0005f, 0.04f, 5000f, 1500f), Place(Tone(0.06f, 480f, 320f, 0, 0.6f, 0.001f, 0.05f), 0.04f));
            case "reload_done":
                return Finish(0.6f, Tone(0.05f, 1300f, 800f, 2, 0.5f, 0.0005f, 0.04f), Noise(random, 0.06f, 0.6f, 0.0005f, 0.05f, 4500f, 1500f), Place(Tone(0.05f, 1700f, 1200f, 2, 0.5f, 0.0005f, 0.04f), 0.09f), Place(Tone(0.08f, 300f, 160f, 0, 0.7f, 0.001f, 0.07f), 0.09f));
        }

        return null;
    }

    // The sharp front of a gunshot: a very short burst of bright noise.
    private static float[] Crack(SeededRandom random, float duration, float amplitude)
        => Noise(random, duration, amplitude, 0.0004f, duration * 0.9f, 9000f, 2500f);
}
