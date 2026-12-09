namespace Markwardt.ZombieSurvival;

public sealed partial class WorldScene
{
    private static readonly float[] pyreHeights = [10f, 17f, 26f, 21f, 15f, 9f];

    // The shapes of the twelfth wave scenes, drawn from rects and lines like the tenth. Returns whether the kind is one of them.
    private bool PaintTwelfth(DrawLayer layer)
    {
        switch (kind)
        {
            case WorldSceneKind.SearchBeam:
                {
                    layer.DrawRect(new Rect2(-8, -8, 16, 8), new Color(0.22f, 0.23f, 0.26f));
                    layer.DrawRect(new Rect2(-6, -12, 12, 5), new Color(0.3f, 0.32f, 0.36f));
                    layer.DrawRect(new Rect2(-2, -1, 4, 6), new Color(0.18f, 0.18f, 0.2f));
                    return true;
                }

            case WorldSceneKind.TannoyHorn:
                {
                    // A pole with two flared loudspeaker horns on a crossbar and a beacon lamp on top that blinks while the horns blare; the horns shudder a pixel with the sound. Nothing is drawn in the air.
                    Color steel = new(0.74f, 0.76f, 0.8f);
                    Color dark = new(0.1f, 0.1f, 0.12f);
                    float shudder = reduced ? 0f : (((int)(age * 6f) & 1) == 0 ? 0f : 1f);
                    layer.DrawRect(new Rect2(-3, -66, 6, 66), dark);
                    layer.DrawRect(new Rect2(-2, -66, 4, 66), new Color(0.5f, 0.52f, 0.56f));
                    layer.DrawRect(new Rect2(-2, -66, 1, 66), new Color(0.7f, 0.72f, 0.76f));
                    layer.DrawRect(new Rect2(-8, -57, 16, 4), dark);
                    layer.DrawRect(new Rect2(-7, -56, 14, 2), new Color(0.5f, 0.52f, 0.56f));
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x0 = side * 7f;
                        layer.DrawRect(new Rect2(side > 0 ? x0 : x0 - 7f, -64f + shudder, 7, 12), dark);
                        layer.DrawRect(new Rect2(side > 0 ? x0 + 1f : x0 - 6f, -63f + shudder, 5, 10), new Color(0.36f, 0.38f, 0.42f));
                        for (int step = 0; step < 4; step++)
                        {
                            float h = 14f + (step * 6f);
                            float x = side > 0 ? x0 + 7f + (step * 4f) : x0 - 7f - ((step + 1) * 4f);
                            layer.DrawRect(new Rect2(x, -58f - (h / 2f) + shudder, 4, h), dark);
                            layer.DrawRect(new Rect2(x + (side > 0 ? 0f : 1f), -57f - (h / 2f) + shudder, 3, h - 2f), steel.Darkened(0.08f * (3 - step)));
                        }

                        float mouth = side > 0 ? x0 + 7f + 15f : x0 - 7f - 16f;
                        layer.DrawRect(new Rect2(mouth, -69f + shudder, 1, 22), new Color(0.06f, 0.06f, 0.08f));
                    }

                    layer.DrawRect(new Rect2(-4, -72, 8, 6), dark);
                    float lamp = WorldSceneRules.Flash(age, 1.5f, reduced);
                    layer.DrawRect(new Rect2(-3, -71, 6, 4), lamp > 0.5f ? new Color(1f, 0.32f, 0.22f) : new Color(0.5f, 0.12f, 0.1f));
                    return true;
                }

            case WorldSceneKind.PyrePlume:
                {
                    // A pyre of stacked planks and logs with tongues of flame on top, burning from a bed of embers; the flames keep a slow, small flicker when flashing is reduced.
                    Color log = new(0.2f, 0.13f, 0.08f);
                    Color logEnd = new(0.38f, 0.26f, 0.16f);
                    layer.DrawRect(new Rect2(-18, -6, 36, 6), log);
                    layer.DrawRect(new Rect2(-18, -6, 4, 6), logEnd);
                    layer.DrawRect(new Rect2(14, -6, 4, 6), logEnd);
                    layer.DrawRect(new Rect2(-14, -12, 28, 6), log.Lightened(0.08f));
                    layer.DrawRect(new Rect2(-14, -12, 4, 6), logEnd);
                    layer.DrawRect(new Rect2(10, -12, 4, 6), logEnd);
                    layer.DrawLine(new Vector2(-16f, -14f), new Vector2(6f, -4f), log.Darkened(0.2f), 3f);
                    layer.DrawLine(new Vector2(16f, -14f), new Vector2(-6f, -4f), log.Lightened(0.15f), 3f);
                    layer.DrawRect(new Rect2(-12, -14, 24, 3), new Color(0.95f, 0.38f, 0.1f));
                    float rate = reduced ? 1.2f : 5f;
                    for (int i = 0; i < 6; i++)
                    {
                        float x = MathF.Round(-12f + (i * 4.8f));
                        float wave = 0.5f + (0.5f * MathF.Sin((age * rate) + (i * 1.9f) + seed));
                        float h = MathF.Round(pyreHeights[i] + (wave * (reduced ? 2f : 7f)));
                        layer.DrawRect(new Rect2(x - 3f, -14f - h, 6, h), new Color(0.82f, 0.2f, 0.06f));
                        layer.DrawRect(new Rect2(x - 2f, -14f - (h * 0.72f), 4, h * 0.72f), new Color(1f, 0.52f, 0.1f));
                        layer.DrawRect(new Rect2(x - 1f, -14f - (h * 0.42f), 2, h * 0.42f), new Color(1f, 0.9f, 0.45f));
                        layer.DrawRect(new Rect2(x - 1f, -14f - h - 3f, 2, 3), new Color(0.82f, 0.2f, 0.06f));
                    }

                    for (int i = 0; i < 12; i++)
                    {
                        float phase = ((age * 0.18f) + (i / 12f)) % 1f;
                        float drift = (phase * 26f) + (MathF.Sin((age * 0.7f) + i) * 5f);
                        Color smoke = i % 3 == 0 ? new Color(0.12f, 0.1f, 0.1f) : new Color(0.28f, 0.25f, 0.24f);
                        Puff(layer, new Vector2(drift, -30f - (phase * 130f)), 6f + (phase * 14f), smoke, 0.7f * (1f - (phase * 0.75f)));
                    }

                    return true;
                }

            case WorldSceneKind.DroneFlyby:
                {
                    float travel = Math.Clamp(age / 9f, 0f, 1f);
                    float x = MathF.Round(-300f + (travel * 600f));
                    float bob = MathF.Round(MathF.Sin(age * 3f) * 2f);
                    layer.DrawRect(new Rect2(x - 8f, bob - 3f, 16, 5), new Color(0.1f, 0.1f, 0.12f));
                    layer.DrawRect(new Rect2(x - 3f, bob + 2f, 6, 3), new Color(0.2f, 0.2f, 0.24f));
                    layer.DrawRect(new Rect2(x - 14f, bob - 6f, 10, 1), new Color(0.22f, 0.22f, 0.26f));
                    layer.DrawRect(new Rect2(x + 4f, bob - 6f, 10, 1), new Color(0.22f, 0.22f, 0.26f));
                    layer.DrawRect(new Rect2(x - 12f, bob - 5f, 1, 2), new Color(0.1f, 0.1f, 0.12f));
                    layer.DrawRect(new Rect2(x + 11f, bob - 5f, 1, 2), new Color(0.1f, 0.1f, 0.12f));
                    layer.DrawRect(new Rect2(x - 1f, bob + 5f, 2, 2), reduced || ((age * 1.2f) % 1f) < 0.5f ? new Color(1f, 0.2f, 0.15f) : new Color(0.4f, 0.08f, 0.06f));
                    return true;
                }

            case WorldSceneKind.SparkPole:
                {
                    layer.DrawRect(new Rect2(-2, -76, 4, 76), new Color(0.3f, 0.22f, 0.16f));
                    layer.DrawRect(new Rect2(-14, -72, 28, 3), new Color(0.3f, 0.22f, 0.16f));
                    layer.DrawRect(new Rect2(-5, -66, 10, 14), new Color(0.34f, 0.36f, 0.34f));
                    layer.DrawRect(new Rect2(-5, -66, 10, 2), new Color(0.5f, 0.52f, 0.5f));
                    layer.DrawRect(new Rect2(-5, -54, 10, 2), new Color(0.2f, 0.2f, 0.2f));
                    // A transformer arcing on the pole and a snapped line hanging from the crossarm that spits sparks where it lies on the street, in bursts that thin out over the seconds.
                    float decay = Math.Clamp(1f - (age / 9f), 0.25f, 1f);
                    int tick = (int)(age * (reduced ? 1.5f : 3f));
                    Color wire = new(0.12f, 0.12f, 0.13f);
                    layer.DrawLine(new Vector2(12f, -71f), new Vector2(20f, -34f), wire, 1f);
                    layer.DrawLine(new Vector2(20f, -34f), new Vector2(26f, -3f), wire, 1f);
                    layer.DrawLine(new Vector2(26f, -3f), new Vector2(36f, -2f), wire, 1f);
                    if (reduced || Noise(seed + tick, 33) > 0.3f)
                    {
                        Vector2 from = new(5f, -60f);
                        Vector2 to = new(12f, -71f);
                        Vector2 mid = new(MathF.Round(9f + ((Noise(seed + tick, 3) - 0.5f) * 8f)), MathF.Round(-64f + ((Noise(seed + tick, 4) - 0.5f) * 6f)));
                        layer.DrawLine(from, mid, new Color(0.75f, 0.9f, 1f), 2f);
                        layer.DrawLine(mid, to, new Color(0.75f, 0.9f, 1f), 2f);
                    }

                    for (int i = 0; i < 10; i++)
                    {
                        float a = Noise(seed + tick, i) * MathF.Tau;
                        float d = (0.3f + Noise(seed + tick, i + 7)) * 11f;
                        Color tint = i % 2 == 0 ? new Color(1f, 0.9f, 0.5f) : new Color(0.7f, 0.85f, 1f);
                        layer.DrawRect(new Rect2(MathF.Round(36f + (MathF.Cos(a) * d)), MathF.Round(-4f - (MathF.Abs(MathF.Sin(a)) * d)), 2, 2), WithAlpha(tint, decay));
                    }

                    for (int i = 0; i < 4; i++)
                    {
                        float a = Noise(seed + tick, i + 40) * MathF.Tau;
                        float d = (0.4f + Noise(seed + tick, i + 50)) * 8f;
                        layer.DrawRect(new Rect2(MathF.Round(MathF.Cos(a) * d), MathF.Round(-60f + (MathF.Sin(a) * d)), 2, 2), WithAlpha(new Color(1f, 0.95f, 0.7f), decay));
                    }

                    if (age < 3f)
                    {
                        Puff(layer, new Vector2(2f + (age * 3f), -56f - (age * 8f)), 3f + (age * 2f), grey, 0.5f * (1f - (age / 3f)));
                    }

                    return true;
                }

            case WorldSceneKind.PoundedDoor:
                {
                    // A shut door of dark planks held by two crossed boards that jolts on every blow, with dust and splinters shaken loose.
                    float blow = Math.Clamp(1f - (age / 8f), 0.15f, 1f);
                    float phase = age * 2.4f % 1f;
                    float hit = phase < 0.15f ? 1f - (phase / 0.15f) : 0f;
                    float shake = MathF.Round(hit * 2f * blow * (((int)(age * 2.4f) & 1) == 0 ? 1f : -1f));
                    layer.DrawRect(new Rect2(-12, -38, 24, 40), new Color(0.12f, 0.1f, 0.1f));
                    layer.DrawRect(new Rect2(-10f + shake, -36, 20, 36), new Color(0.26f, 0.19f, 0.13f));
                    layer.DrawRect(new Rect2(-10f + shake, -36, 20, 2), new Color(0.36f, 0.27f, 0.18f));
                    layer.DrawRect(new Rect2(-1f + shake, -34, 1, 34), new Color(0.14f, 0.1f, 0.07f));
                    layer.DrawLine(new Vector2(-10f + shake, -30), new Vector2(10f + shake, -6), new Color(0.5f, 0.38f, 0.24f), 3f);
                    layer.DrawLine(new Vector2(10f + shake, -30), new Vector2(-10f + shake, -6), new Color(0.44f, 0.33f, 0.21f), 3f);
                    layer.DrawRect(new Rect2(5f + shake, -20, 2, 2), new Color(0.7f, 0.66f, 0.6f));
                    for (int i = 0; i < 5; i++)
                    {
                        float fall = ((age * 0.8f) + (i * 0.2f)) % 1f;
                        Puff(layer, new Vector2((Noise(seed, i) - 0.5f) * 24f, -30f + (fall * 32f)), 1.5f + (fall * 2f), new Color(0.62f, 0.57f, 0.52f), 0.5f * (1f - fall) * blow);
                    }

                    if (hit > 0.5f)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            layer.DrawRect(new Rect2(MathF.Round((Noise(seed + 3, i) - 0.5f) * 30f), MathF.Round(-28f + (Noise(seed + 5, i) * 24f)), 1, 2), new Color(0.5f, 0.38f, 0.24f));
                        }
                    }

                    return true;
                }

            default:
                return false;
        }
    }

    // The additive glows of the twelfth wave: the searchlight lamp, the fire at the foot of the smoke and the sparking transformer. Returns whether the kind is one of them.
    private bool GlowTwelfth(DrawLayer layer, Vector2 shift, float edgeShare)
    {
        switch (kind)
        {
            case WorldSceneKind.SearchBeam:
                {
                    // A cone of light from the lamp that widens along its length and thins out, swinging over the street.
                    Vector2 lamp = new Vector2(0f, -6f) + shift;
                    float sweep = MathF.Sin(age * 0.8f) * 0.75f;
                    Vector2 along = new(MathF.Sin(sweep), MathF.Cos(sweep));
                    Vector2 across = new(along.Y, -along.X);
                    Vector2 far = lamp + (along * 300f);
                    Color beam = new(0.9f, 0.95f, 1f);
                    layer.DrawPolygon(
                        [lamp - (across * 2f), lamp + (across * 2f), far + (across * 40f), far - (across * 40f)],
                        [WithAlpha(beam, 0.3f * edgeShare), WithAlpha(beam, 0.3f * edgeShare), WithAlpha(beam, 0.04f * edgeShare), WithAlpha(beam, 0.04f * edgeShare)]);
                    Halo(layer, lamp, 40f, beam, 0.6f * edgeShare);
                    return true;
                }
            case WorldSceneKind.PyrePlume:
                {
                    float flame = reduced ? 0.7f : 0.7f + (0.3f * MathF.Sin(age * 2.2f));
                    Halo(layer, new Vector2(0f, 0f) + shift, 46f, new Color(1f, 0.5f, 0.15f), 0.55f * flame * edgeShare);
                    return true;
                }

            case WorldSceneKind.SparkPole:
                Halo(layer, new Vector2(8f, -64f) + shift, 34f, new Color(0.7f, 0.85f, 1f), 0.6f * Math.Clamp(1.2f - (age / 9f), 0.3f, 1f) * edgeShare);
                Halo(layer, new Vector2(36f, -4f) + shift, 22f, new Color(1f, 0.8f, 0.4f), 0.5f * Math.Clamp(1.2f - (age / 9f), 0.25f, 1f) * edgeShare);
                return true;
            case WorldSceneKind.TannoyHorn:
                Halo(layer, new Vector2(0f, -69f) + shift, 24f, new Color(1f, 0.25f, 0.18f), 0.55f * WorldSceneRules.Flash(age, 1.5f, reduced) * edgeShare);
                return true;
            default:
                return false;
        }
    }
}
