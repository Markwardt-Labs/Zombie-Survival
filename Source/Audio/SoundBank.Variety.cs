namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] stepNames = ["step_concrete", "step_grass", "step_wood", "step_metal", "step_water"];

    private static readonly string[] accentNames = ["birds_a", "birds_b", "crickets", "siren_far", "churchbell", "drip", "clank", "dog_far", "gust"];

    private static readonly string[] varietyNames = [.. stepNames, .. accentNames, "creak_a", "creak_b", "shot_sawedoff", "shot_smg", "fireburst", "smokepuff", "caltrops", "foghorn", "howl", "carhorn", "plane", "menu_open", "menu_close"];

    /// <summary>Gets the footstep sounds, one for each kind of ground: concrete, grass, wood, metal and water.</summary>
    public static IReadOnlyList<string> Steps => stepNames;

    /// <summary>Gets the sounds of the ambience that play now and then on top of the loops: birds, crickets, a far siren, a church bell, drips, clanks, a far dog and a gust.</summary>
    public static IReadOnlyList<string> Accents => accentNames;

    /// <summary>Gets the names of the sounds of the content variety: steps, door creaks, new weapons and throwables, weather and event sounds and two menu sounds.</summary>
    public static IReadOnlyList<string> Variety => varietyNames;

    /// <summary>Builds one of the variety sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildVariety(string name, SeededRandom random)
    {
        switch (name)
        {
            case "step_concrete":
                return Finish(0.4f, Noise(random, 0.07f, 0.8f, 0.001f, 0.06f, 3600f, 900f), Tone(0.06f, 120f, 70f, 0, 0.7f, 0.001f, 0.05f));
            case "step_grass":
                return Finish(0.28f, HighPass(Noise(random, 0.12f, 0.7f, 0.012f, 0.1f, 2600f, 1100f), 0.05f), Tone(0.05f, 90f, 60f, 0, 0.25f, 0.003f, 0.04f));
            case "step_wood":
                return Finish(0.4f, Tone(0.08f, 190f, 105f, 0, 0.8f, 0.001f, 0.07f), Noise(random, 0.05f, 0.4f, 0.001f, 0.04f, 2400f, 800f), Place(Tone(0.05f, 330f, 220f, 0, 0.2f, 0.001f, 0.04f), 0.01f));
            case "step_metal":
                return Finish(0.4f, Tone(0.1f, 780f, 560f, 0, 0.5f, 0.001f, 0.09f), Noise(random, 0.05f, 0.6f, 0.001f, 0.04f, 5000f, 1500f), Tone(0.07f, 110f, 70f, 0, 0.5f, 0.001f, 0.06f), Chime(0.005f, 1240f, 0.14f, 0.25f));
            case "step_water":
                return Finish(0.4f, Noise(random, 0.2f, 0.7f, 0.01f, 0.18f, 1700f, 350f), Tone(0.14f, 300f, 130f, 0, 0.6f, 0.002f, 0.12f), Place(Tone(0.08f, 520f, 260f, 0, 0.3f, 0.002f, 0.07f), 0.08f));
            case "creak_a":
                return Finish(0.45f, Tone(0.7f, 180f, 260f, 1, 0.5f, 0.05f, 0.65f, 18f), Tone(0.7f, 360f, 520f, 1, 0.25f, 0.05f, 0.65f, 22f), Noise(random, 0.6f, 0.25f, 0.05f, 0.55f, 2500f, 900f));
            case "creak_b":
                return Finish(0.45f, Tone(0.55f, 330f, 170f, 1, 0.5f, 0.03f, 0.5f, 26f), Tone(0.55f, 660f, 300f, 1, 0.2f, 0.03f, 0.5f, 30f), Noise(random, 0.4f, 0.25f, 0.03f, 0.35f, 2000f, 700f), Place(Tone(0.1f, 150f, 90f, 0, 0.5f, 0.001f, 0.09f), 0.5f));
            case "shot_sawedoff":
                return Finish(0.95f, Crack(random, 0.1f, 1f), Tone(0.55f, 80f, 24f, 0, 1f, 0.001f, 0.5f), Noise(random, 0.7f, 0.9f, 0.002f, 0.65f, 2800f, 180f), Place(Crack(random, 0.08f, 0.8f), 0.015f));
            case "shot_smg":
                return Finish(0.8f, Crack(random, 0.04f, 1f), Tone(0.1f, 210f, 80f, 0, 0.8f, 0.001f, 0.09f), Noise(random, 0.16f, 0.4f, 0.002f, 0.14f, 3000f, 400f));
            case "fireburst":
                return Finish(0.7f, Place(Tone(0.06f, 1800f, 700f, 0, 0.5f, 0.001f, 0.05f), 0f), Noise(random, 0.6f, 1f, 0.02f, 0.55f, 700f, 5000f), HighPass(Noise(random, 0.9f, 0.4f, 0.05f, 0.85f, 6000f, 3000f), 0.15f), Tone(0.35f, 110f, 45f, 0, 0.7f, 0.003f, 0.32f));
            case "smokepuff":
                return Finish(0.5f, Noise(random, 1.2f, 1f, 0.04f, 1.1f, 2500f, 500f), Tone(0.15f, 200f, 90f, 0, 0.6f, 0.002f, 0.13f), HighPass(Noise(random, 0.9f, 0.35f, 0.1f, 0.8f, 7000f, 4000f), 0.2f));
            case "caltrops":
                float[] spikes = [];
                for (int i = 0; i < 9; i++)
                {
                    float pitch = 1500f + (random.Float() * 2200f);
                    float[] tick = Mix(Tone(0.05f, pitch, pitch * 0.7f, 2, 0.3f, 0.0005f, 0.04f), Noise(random, 0.03f, 0.4f, 0.0005f, 0.025f, 7000f, 3000f));
                    spikes = spikes.Length == 0 ? tick : Sum(spikes, Place(tick, i * 0.035f * (1f + random.Float())));
                }

                return Finish(0.6f, spikes);
            case "foghorn":
                return Finish(0.6f, Brass(0f, 2.2f, 82f, 78f, 1f), Brass(0.02f, 2.2f, 123f, 117f, 0.5f), Noise(random, 2.2f, 0.12f, 0.2f, 2f, 800f, 300f));
            case "howl":
                return Finish(0.5f, Vocal(random, 1.9f, t => 330f + (260f * MathF.Sin(MathF.Min(1f, t * 1.2f) * MathF.PI / 1.6f)) - (110f * t * t), t => 650f, t => 1250f, 0.12f, 6f, 0.03f, 0.2f));
            case "carhorn":
                return Finish(0.5f, Tone(0.5f, 440f, 438f, 2, 0.5f, 0.004f, 0.46f), Tone(0.5f, 554f, 552f, 2, 0.45f, 0.004f, 0.46f), Place(Tone(0.35f, 440f, 438f, 2, 0.5f, 0.004f, 0.32f), 0.6f), Place(Tone(0.35f, 554f, 552f, 2, 0.45f, 0.004f, 0.32f), 0.6f));
            case "plane":
                return Finish(0.35f, Noise(random, 3.2f, 1f, 1.1f, 2.1f, 500f, 450f), Tone(3.2f, 95f, 80f, 1, 0.5f, 1.2f, 2f, 12f), Tone(3.2f, 190f, 160f, 1, 0.2f, 1.2f, 2f, 17f));
            case "menu_open":
                return Finish(0.35f, Tone(0.07f, 480f, 760f, 2, 0.35f, 0.001f, 0.06f), Place(Tone(0.07f, 760f, 940f, 2, 0.3f, 0.001f, 0.06f), 0.05f));
            case "menu_close":
                return Finish(0.35f, Tone(0.07f, 760f, 480f, 2, 0.35f, 0.001f, 0.06f), Place(Tone(0.07f, 480f, 340f, 2, 0.3f, 0.001f, 0.06f), 0.05f));
            case "birds_a":
                return Finish(0.3f, Chirp(0f, 2500f, 3500f, 0.09f), Chirp(0.14f, 2700f, 3800f, 0.08f), Chirp(0.27f, 2400f, 3300f, 0.1f), Chirp(0.55f, 3100f, 4100f, 0.07f), Chirp(0.66f, 3000f, 4300f, 0.07f));
            case "birds_b":
                return Finish(0.3f, Chirp(0f, 4200f, 3000f, 0.12f), Chirp(0.18f, 4000f, 2900f, 0.12f), Chirp(0.4f, 3600f, 4600f, 0.05f), Chirp(0.47f, 3700f, 4700f, 0.05f), Chirp(0.54f, 3800f, 4800f, 0.05f), Chirp(0.9f, 2600f, 2000f, 0.15f));
            case "crickets":
                float[] chorus = [];
                for (int burst = 0; burst < 4; burst++)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float[] chirp = Tone(0.018f, 4300f, 4350f, 0, 0.5f, 0.002f, 0.016f);
                        float at = (burst * 0.34f) + (i * 0.045f);
                        chorus = chorus.Length == 0 ? Place(chirp, at) : Sum(chorus, Place(chirp, at));
                    }
                }

                return Finish(0.22f, chorus);
            case "siren_far":
                return Finish(0.22f, Smooth(Siren(), 0.07f));
            case "churchbell":
                return Finish(0.4f, Bell(0f, 196f, 3.2f, 1f), Bell(1.8f, 196f, 3.2f, 0.9f), Bell(3.6f, 196f, 3.2f, 0.8f));
            case "drip":
                return Finish(0.35f, Drip(random.Float() > 0.5f ? 900f : 1250f), Place(Drip(700f), 0.25f));
            case "clank":
                return Finish(0.4f, Tone(0.22f, 470f, 420f, 0, 0.6f, 0.001f, 0.2f), Bell(0f, 640f, 0.6f, 0.35f), Noise(random, 0.05f, 0.6f, 0.001f, 0.04f, 4000f, 1000f), Place(Tone(0.14f, 330f, 300f, 0, 0.4f, 0.001f, 0.12f), 0.35f));
            case "dog_far":
                return Finish(0.22f, Smooth(Vocal(random, 0.22f, t => 380f - (120f * t), t => 700f, t => 1300f, 0.15f, 0f, 0f, 0.4f), 0.2f), Place(Smooth(Vocal(random, 0.2f, t => 360f - (110f * t), t => 700f, t => 1300f, 0.15f, 0f, 0f, 0.4f), 0.2f), 0.4f));
            case "gust":
                return Finish(0.3f, Noise(random, 1.8f, 1f, 0.7f, 1.1f, 500f, 1600f), Noise(random, 1.6f, 0.3f, 0.6f, 1f, 2200f, 900f));
        }

        return null;
    }

    /// <summary>One bird note: a short sine that bends from one pitch to another.</summary>
    private static float[] Chirp(float start, float from, float to, float length)
        => Place(Tone(length, from, to, 0, 0.5f, 0.004f, length * 0.9f, 60f), start);
}
