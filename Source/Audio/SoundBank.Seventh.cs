namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] seventhNames = ["hymn", "shiftwhistle", "crackerstring", "scaffoldfall", "radiosong", "packthud", "roofcollapse", "cartrattle", "pillshake", "kettlesteam", "coughfit", "dogyip", "dogsniffs", "armorclank", "gateknock"];

    /// <summary>Gets the names of the sounds of the seventh content wave: a far hymn, a factory whistle, a string of firecrackers, a scaffold falling, a radio left playing, a dropped pack, a roof coming down and a rattling cart for the world events; a pill bottle, a steaming cup and a cough for the remedies; a dog's yip and sniffs for its tricks; a clank of armor; a knock at the base gate.</summary>
    public static IReadOnlyList<string> Seventh => seventhNames;

    /// <summary>Builds one of the seventh wave sounds, or returns null when the name is not one of them. Each is scaled to its own peak so none clips.</summary>
    private static float[]? BuildSeventh(string name, SeededRandom random)
    {
        switch (name)
        {
            case "hymn":
                return Finish(0.5f, Tone(2.4f, 262f, 262f, 1, 0.4f, 0.4f, 1.9f, 4f), Place(Tone(2.2f, 330f, 330f, 1, 0.35f, 0.4f, 1.8f, 4f), 0.15f), Place(Tone(2f, 392f, 392f, 1, 0.3f, 0.4f, 1.6f, 4f), 0.3f), Noise(random, 2.4f, 0.04f, 0.4f, 2f, 1500f, 500f));
            case "shiftwhistle":
                return Finish(0.6f, Tone(1.3f, 880f, 910f, 2, 0.5f, 0.03f, 1.1f, 9f), Tone(1.3f, 1320f, 1340f, 2, 0.15f, 0.03f, 1.1f, 9f), Noise(random, 1.3f, 0.12f, 0.03f, 1.1f, 7000f, 3000f));
            case "crackerstring":
                {
                    List<float[]> pops = [];
                    float[] times = [0f, 0.07f, 0.12f, 0.21f, 0.25f, 0.34f, 0.38f, 0.52f, 0.55f, 0.7f];
                    foreach (float at in times)
                    {
                        pops.Add(Place(Noise(random, 0.05f, 0.8f, 0.0005f, 0.045f, 9000f, 2000f), at));
                    }

                    return Finish(0.6f, [.. pops]);
                }

            case "scaffoldfall":
                return Finish(0.7f, Tone(0.12f, 900f, 400f, 2, 0.5f, 0.001f, 0.1f), Place(Tone(0.14f, 700f, 300f, 2, 0.45f, 0.001f, 0.12f), 0.14f), Place(Tone(0.18f, 1100f, 450f, 2, 0.4f, 0.001f, 0.15f), 0.3f), Place(Noise(random, 0.9f, 0.6f, 0.002f, 0.8f, 6000f, 700f), 0.1f), Place(Tone(0.2f, 90f, 40f, 0, 0.8f, 0.001f, 0.18f), 0.55f));
            case "radiosong":
                {
                    List<float[]> notes = [Noise(random, 1.5f, 0.1f, 0.05f, 1.4f, 4000f, 2500f)];
                    float[] tune = [392f, 440f, 494f, 440f, 392f, 330f];
                    for (int i = 0; i < tune.Length; i++)
                    {
                        notes.Add(Place(Tone(0.24f, tune[i], tune[i], 2, 0.3f, 0.01f, 0.2f), i * 0.25f));
                    }

                    return Finish(0.4f, [.. notes]);
                }

            case "packthud":
                return Finish(0.7f, Tone(0.14f, 120f, 55f, 0, 0.9f, 0.001f, 0.12f), Noise(random, 0.2f, 0.4f, 0.002f, 0.18f, 2500f, 400f), Place(Noise(random, 0.12f, 0.2f, 0.002f, 0.1f, 4500f, 1500f), 0.18f));
            case "roofcollapse":
                return Finish(0.8f, Tone(0.5f, 85f, 32f, 0, 0.9f, 0.002f, 0.45f), Noise(random, 1.3f, 0.7f, 0.003f, 1.2f, 3500f, 400f), Place(Noise(random, 0.6f, 0.4f, 0.01f, 0.55f, 6000f, 900f), 0.45f), Place(Tone(0.2f, 110f, 45f, 0, 0.6f, 0.001f, 0.18f), 0.8f));
            case "cartrattle":
                {
                    List<float[]> clicks = [];
                    float at = 0f;
                    for (int i = 0; i < 8; i++)
                    {
                        clicks.Add(Place(Noise(random, 0.05f, 0.5f, 0.0005f, 0.04f, 5000f, 1500f), at));
                        clicks.Add(Place(Tone(0.06f, 300f + (i * 20f), 180f, 2, 0.2f, 0.001f, 0.05f), at));
                        at += 0.07f + (i * 0.015f);
                    }

                    return Finish(0.5f, [.. clicks]);
                }

            case "pillshake":
                {
                    List<float[]> rattle = [];
                    foreach (float t in new[] { 0f, 0.06f, 0.11f, 0.19f, 0.24f, 0.3f })
                    {
                        rattle.Add(Place(Noise(random, 0.03f, 0.4f, 0.0005f, 0.025f, 8000f, 3500f), t));
                    }

                    return Finish(0.4f, [.. rattle]);
                }

            case "kettlesteam":
                return Finish(0.4f, Noise(random, 1f, 0.4f, 0.15f, 0.8f, 7000f, 3000f), Tone(1f, 1500f, 1650f, 2, 0.06f, 0.2f, 0.7f, 6f), Place(Tone(0.08f, 700f, 500f, 0, 0.25f, 0.002f, 0.07f), 0.05f));
            case "coughfit":
                return Finish(0.5f, Vocal(random, 0.14f, t => 190f - (50f * t), t => 520f, t => 1100f, 0.5f, 0f, 0f, 0.8f), Place(Vocal(random, 0.12f, t => 180f - (40f * t), t => 500f, t => 1050f, 0.5f, 0f, 0f, 0.8f), 0.19f), Place(Vocal(random, 0.16f, t => 170f - (45f * t), t => 480f, t => 1000f, 0.5f, 0f, 0f, 0.8f), 0.36f));
            case "dogyip":
                return Finish(0.5f, Vocal(random, 0.18f, t => 560f - (140f * t), t => 700f, t => 1500f, 0.2f, 0f, 0f, 0.6f), Place(Vocal(random, 0.14f, t => 600f - (160f * t), t => 720f, t => 1560f, 0.2f, 0f, 0f, 0.6f), 0.24f));
            case "dogsniffs":
                {
                    List<float[]> sniffs = [];
                    foreach (float t in new[] { 0f, 0.14f, 0.27f, 0.46f })
                    {
                        sniffs.Add(Place(Noise(random, 0.1f, 0.3f, 0.01f, 0.09f, 3500f, 900f), t));
                    }

                    return Finish(0.35f, [.. sniffs]);
                }

            case "armorclank":
                return Finish(0.5f, Tone(0.06f, 2200f, 900f, 2, 0.5f, 0.0005f, 0.05f), Tone(0.22f, 620f, 480f, 2, 0.3f, 0.001f, 0.2f), Noise(random, 0.06f, 0.4f, 0.0005f, 0.05f, 7000f, 2500f));
            case "gateknock":
                return Finish(0.7f, Tone(0.08f, 170f, 90f, 0, 0.9f, 0.001f, 0.07f), Place(Tone(0.08f, 160f, 85f, 0, 0.9f, 0.001f, 0.07f), 0.22f), Place(Tone(0.1f, 165f, 80f, 0, 0.9f, 0.001f, 0.09f), 0.44f), Noise(random, 0.5f, 0.1f, 0.001f, 0.45f, 2500f, 500f));
            default:
                return null;
        }
    }
}
