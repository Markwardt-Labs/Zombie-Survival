namespace Markwardt.ZombieSurvival;

public sealed partial class WorldScene
{
    // The shapes of the tenth wave scenes. They are all drawn from rects and lines, so they need no art of their own. Returns whether the kind is one of them.
    private bool PaintTenth(DrawLayer layer)
    {
        switch (kind)
        {
            case WorldSceneKind.KettleSteam:
                layer.DrawRect(new Rect2(-9, -62, 18, 20), StreetPalette.Concrete.Dark);
                layer.DrawRect(new Rect2(-7, -60, 14, 16), new Color(0.95f, 0.78f, 0.45f, 0.75f));
                layer.DrawRect(new Rect2(-1, -60, 2, 16), StreetPalette.Concrete.Dark);
                layer.DrawRect(new Rect2(-7, -46, 4, 3), new Color(0.3f, 0.3f, 0.34f));
                for (int i = 0; i < 4; i++)
                {
                    float phase = ((age * 0.8f) + (i * 0.25f)) % 1f;
                    Puff(layer, new Vector2(-5f + (MathF.Sin((age * 2f) + i) * 3f) + (phase * 4f), -63f - (phase * 30f)), 2f + (phase * 5f), steam, 0.8f * (1f - phase));
                }

                return true;
            case WorldSceneKind.BottleRoll:
                for (int i = 0; i < 4; i++)
                {
                    float travel = Math.Clamp(age / 3.5f, 0f, 1f);
                    float eased = 1f - ((1f - travel) * (1f - travel));
                    float x = -30f + (i * 15f) + (eased * (34f + (i * 6f)));
                    bool rolling = travel < 1f;
                    Color glass = i % 2 == 0 ? new Color(0.3f, 0.6f, 0.35f) : new Color(0.55f, 0.35f, 0.18f);
                    layer.DrawRect(new Rect2(MathF.Round(x), rolling && ((int)(age * 10f) + i) % 2 == 0 ? -4f : -3f, 6, 3), glass);
                    layer.DrawRect(new Rect2(MathF.Round(x + 5f), -3f, 2, 2), glass.Lightened(0.2f));
                    layer.DrawRect(new Rect2(MathF.Round(x + 1f), -3f, 2, 1), new Color(1f, 1f, 1f, 0.7f));
                }

                return true;
            case WorldSceneKind.ClockFace:
                layer.DrawCircle(new Vector2(0f, -84f), 11f, new Color(0.18f, 0.16f, 0.14f));
                layer.DrawCircle(new Vector2(0f, -84f), 9f, new Color(0.9f, 0.86f, 0.72f));
                for (int i = 0; i < 4; i++)
                {
                    float a = i * MathF.PI / 2f;
                    layer.DrawRect(new Rect2(MathF.Round(MathF.Sin(a) * 7f) - 1f, MathF.Round(-MathF.Cos(a) * 7f) - 85f, 2, 2), new Color(0.2f, 0.18f, 0.16f));
                }

                float minute = age * 0.9f;
                layer.DrawLine(new Vector2(0f, -84f), new Vector2(MathF.Sin(minute) * 7f, -84f - (MathF.Cos(minute) * 7f)), new Color(0.12f, 0.1f, 0.1f), 1f);
                layer.DrawLine(new Vector2(0f, -84f), new Vector2(MathF.Sin(minute / 12f) * 4f, -84f - (MathF.Cos(minute / 12f) * 4f)), new Color(0.12f, 0.1f, 0.1f), 2f);
                for (int i = 0; i < 2; i++)
                {
                    float ring = ((age * 0.7f) + (i * 0.5f)) % 1f;
                    layer.DrawArc(new Vector2(0f, -84f), 12f + (ring * 22f), -2.4f, -0.74f, 10, WithAlpha(new Color(1f, 0.95f, 0.75f), (1f - ring) * 0.5f), 1f);
                }

                return true;
            case WorldSceneKind.ManholeSteam:
                float decay = Math.Clamp(1f - (age / 2.2f), 0f, 1f);
                float lift = MathF.Abs(MathF.Sin(age * 13f)) * 7f * decay * decay;
                layer.DrawRect(new Rect2(-8, -2, 16, 2), new Color(0.1f, 0.1f, 0.12f));
                layer.DrawRect(new Rect2(-7f + (MathF.Sin(age * 40f) * decay), -3f - lift, 14, 3), new Color(0.32f, 0.3f, 0.3f));
                layer.DrawRect(new Rect2(-7f, -3f - lift, 14, 1), new Color(0.5f, 0.48f, 0.46f));
                for (int i = 0; i < 6; i++)
                {
                    float phase = ((age * 0.7f) + (i / 6f)) % 1f;
                    Puff(layer, new Vector2((Noise(seed, i) - 0.5f) * 8f * (1f + phase), -5f - (phase * 40f)), 3f + (phase * 7f), steam, 0.75f * (1f - phase) * Math.Clamp(1.6f - (age / 5f), 0f, 1f));
                }

                return true;
            case WorldSceneKind.VaneSpin:
                float spin = age * 9f * Math.Clamp(1f - (age / 7f), 0.05f, 1f);
                float angle = (spin * 0.5f) + (age * 1.5f);
                Color iron = new(0.16f, 0.15f, 0.17f);
                layer.DrawRect(new Rect2(-1, -22, 2, 22), iron);
                layer.DrawRect(new Rect2(-8, -18, 16, 1), iron);
                layer.DrawLine(new Vector2(0f, -22f), new Vector2(MathF.Cos(angle) * 11f, -22f + (MathF.Sin(angle) * 3f)), iron, 2f);
                layer.DrawRect(new Rect2(MathF.Round(MathF.Cos(angle) * 11f) - 2f, MathF.Round(-22f + (MathF.Sin(angle) * 3f)) - 2f, 4, 4), new Color(0.6f, 0.48f, 0.2f));
                return true;
            case WorldSceneKind.TarpFlap:
                float gust = Math.Clamp(1f - (age / 6f), 0.15f, 1f);
                Color tarp = (seed % 2 == 0) ? new Color(0.2f, 0.42f, 0.62f) : new Color(0.42f, 0.5f, 0.28f);
                layer.DrawRect(new Rect2(-14, -64, 28, 2), new Color(0.25f, 0.22f, 0.2f));
                for (int i = 0; i < 14; i++)
                {
                    float wave = MathF.Sin((age * 11f) - (i * 0.7f)) * 4f * gust * (i / 14f + 0.2f);
                    layer.DrawRect(new Rect2(-14f + (i * 2f) + wave, -62f, 2, 30f - (i % 3 * 2f) + (MathF.Sin((age * 7f) + i) * 2f * gust)), i % 2 == 0 ? tarp : tarp.Darkened(0.12f));
                }

                return true;
            case WorldSceneKind.BarrelFlare:
                layer.DrawRect(new Rect2(-7, -16, 14, 16), new Color(0.35f, 0.18f, 0.12f));
                layer.DrawRect(new Rect2(-7, -12, 14, 1), new Color(0.2f, 0.12f, 0.1f));
                layer.DrawRect(new Rect2(-7, -6, 14, 1), new Color(0.2f, 0.12f, 0.1f));
                float tall = 6f + (Math.Clamp(1f - (age / 6f), 0.2f, 1f) * 10f);
                for (int i = 0; i < 3; i++)
                {
                    float lick = MathF.Sin((age * 9f) + (i * 2f)) * 2f;
                    layer.DrawRect(new Rect2(-5f + (i * 3.5f), -16f - tall + lick + (i == 1 ? 0f : 4f), 3, tall - lick), i == 1 ? new Color(1f, 0.82f, 0.3f) : new Color(1f, 0.5f, 0.15f));
                }

                for (int i = 0; i < 8; i++)
                {
                    float phase = ((age * 0.9f) + (i / 8f)) % 1f;
                    layer.DrawRect(new Rect2(MathF.Round(((Noise(seed, i) - 0.5f) * 20f) + (phase * 6f)), MathF.Round(-20f - (phase * 36f)), 1, 1), WithAlpha(new Color(1f, 0.7f, 0.25f), (1f - phase) * (age < 6f ? 1f : 0.4f)));
                }

                return true;
            case WorldSceneKind.LampBuzz:
                layer.DrawRect(new Rect2(-1, -52, 2, 52), new Color(0.14f, 0.14f, 0.16f));
                layer.DrawRect(new Rect2(-1, -54, 8, 2), new Color(0.14f, 0.14f, 0.16f));
                layer.DrawRect(new Rect2(3, -52, 6, 3), Level() > 0.5f ? new Color(1f, 0.95f, 0.7f) : new Color(0.45f, 0.42f, 0.34f));
                for (int i = 0; i < 5; i++)
                {
                    float orbit = (age * (2.4f + (i * 0.3f))) + (i * 1.3f);
                    layer.DrawRect(new Rect2(MathF.Round(6f + (MathF.Cos(orbit) * (7f + (i * 2f)))), MathF.Round(-50f + (MathF.Sin(orbit * 1.3f) * (6f + i))), 1, 1), new Color(0.85f, 0.82f, 0.72f));
                }

                return true;
            default:
                return false;
        }
    }

    // The additive glows of the tenth wave lights and windows. Returns whether the kind is one of them.
    private bool GlowTenth(DrawLayer layer, Vector2 shift, float edgeShare)
    {
        switch (kind)
        {
            case WorldSceneKind.KettleSteam:
                layer.DrawRect(new Rect2(-7, -60, 14, 16), new Color(1f, 0.75f, 0.4f, 0.35f));
                Halo(layer, new Vector2(0f, -52f), 24f, new Color(1f, 0.7f, 0.35f), 0.4f);
                return true;
            case WorldSceneKind.ClockFace:
                Halo(layer, new Vector2(0f, -84f), 26f, new Color(1f, 0.9f, 0.6f), 0.25f);
                return true;
            case WorldSceneKind.BarrelFlare:
                float flame = reduced ? 0.7f : 0.65f + (0.35f * MathF.Sin(age * 8f));
                Halo(layer, new Vector2(0f, -20f) + shift, 38f, new Color(1f, 0.55f, 0.2f), 0.7f * flame * edgeShare * Math.Clamp(1.4f - (age / 8f), 0.2f, 1f));
                return true;
            case WorldSceneKind.LampBuzz:
                float lamp = Level();
                Halo(layer, new Vector2(6f, -50f) + shift, 34f, new Color(1f, 0.95f, 0.65f), (0.15f + (0.55f * lamp)) * edgeShare);
                return true;
            case WorldSceneKind.ManholeSteam:
                Halo(layer, new Vector2(0f, -20f), 20f, new Color(0.9f, 0.95f, 1f), 0.12f);
                return true;
            default:
                return false;
        }
    }
}
