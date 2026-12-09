namespace Markwardt.ZombieSurvival;

public sealed partial class WorldScene
{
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
                    layer.DrawRect(new Rect2(-2, -34, 4, 34), new Color(0.2f, 0.2f, 0.22f));
                    layer.DrawRect(new Rect2(-6, -44, 6, 10), new Color(0.35f, 0.36f, 0.4f));
                    layer.DrawRect(new Rect2(0, -48, 5, 18), new Color(0.42f, 0.43f, 0.47f));
                    layer.DrawRect(new Rect2(5, -52, 5, 26), new Color(0.5f, 0.51f, 0.55f));
                    layer.DrawRect(new Rect2(4, -50, 1, 22), new Color(0.2f, 0.2f, 0.22f));
                    int tick = (int)(age * (reduced ? 1.5f : 3f));
                    for (int i = 0; i < 5; i++)
                    {
                        if (Noise(seed + tick, i) > 0.45f)
                        {
                            layer.DrawRect(new Rect2(MathF.Round(12f + (Noise(seed + tick, i + 9) * 8f)), MathF.Round(-54f + (Noise(seed + tick, i + 19) * 30f)), 1, 1), new Color(0.9f, 0.9f, 0.8f));
                        }
                    }

                    return true;
                }

            case WorldSceneKind.PyrePlume:
                {
                    for (int i = 0; i < 12; i++)
                    {
                        float phase = ((age * 0.18f) + (i / 12f)) % 1f;
                        float drift = (phase * 26f) + (MathF.Sin((age * 0.7f) + i) * 5f);
                        Color smoke = i % 3 == 0 ? new Color(0.12f, 0.1f, 0.1f) : new Color(0.28f, 0.25f, 0.24f);
                        Puff(layer, new Vector2(drift, -phase * 130f), 6f + (phase * 14f), smoke, 0.7f * (1f - (phase * 0.75f)));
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
                    float decay = Math.Clamp(1f - (age / 5f), 0f, 1f);
                    int tick = (int)(age * 3f);
                    for (int i = 0; i < 8; i++)
                    {
                        float a = Noise(seed + tick, i) * MathF.Tau;
                        float d = (0.3f + Noise(seed + tick, i + 7)) * 12f;
                        layer.DrawRect(new Rect2(MathF.Round(MathF.Cos(a) * d), MathF.Round(-60f + (MathF.Sin(a) * d) + ((age % 0.33f) * 20f)), 1, 1), WithAlpha(i % 2 == 0 ? new Color(1f, 0.9f, 0.5f) : new Color(0.6f, 0.8f, 1f), decay));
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
                Halo(layer, new Vector2(0f, -60f) + shift, 34f, new Color(0.7f, 0.85f, 1f), 0.6f * Math.Clamp(1.2f - (age / 4f), 0f, 1f) * edgeShare);
                return true;
            default:
                return false;
        }
    }
}
