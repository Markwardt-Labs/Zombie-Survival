namespace Markwardt.ZombieSurvival;

public sealed partial class WorldScene
{
    private static readonly Color steam = new(0.92f, 0.94f, 0.96f);

    private static readonly Color grey = new(0.6f, 0.58f, 0.56f);

    private static readonly Color brick = new(0.62f, 0.34f, 0.26f);

    private static readonly Color water = new(0.6f, 0.78f, 0.95f);

    // A cheap repeatable number in [0, 1) from two integers, so particles are the same on every machine and every frame.
    private static float Noise(int a, int b)
    {
        uint h = (uint)((a * 73856093) ^ (b * 19349663) ^ 0x5bd1e995);
        h ^= h >> 15;
        h *= 2246822519u;
        h ^= h >> 13;
        return (h & 0xffff) / 65536f;
    }

    private static Color WithAlpha(Color color, float alpha)
        => new(color.R, color.G, color.B, Math.Clamp(alpha, 0f, 1f));

    // Moves the sprites of the kinds that shake, swing or fall.
    private void Animate()
    {
        float life = seconds;
        switch (kind)
        {
            case WorldSceneKind.AmbushDust when age < AmbushFireSeconds && fireLight != null:
                fireLight.Energy = 1f + (0.15f * MathF.Sin(age * 11f)) + (0.1f * MathF.Sin(age * 29f));
                break;
            case WorldSceneKind.AmbushDust when prop != null && age >= AmbushFireSeconds:
                prop.Texture = WorldMarkArt.Texture(WorldMarkArt.Lantern(false));
                if (fireLight != null)
                {
                    fireLight.Visible = false;
                }

                break;
            case WorldSceneKind.ChurchBell or WorldSceneKind.SchoolBell or WorldSceneKind.BuoySwing or WorldSceneKind.CanSway when pivot != null:
                float pace = kind == WorldSceneKind.ChurchBell ? 6f : kind == WorldSceneKind.CanSway ? 9f : 8f;
                pivot.Rotation = WorldSceneRules.Swing(age, kind == WorldSceneKind.ChurchBell ? 4.5f : life, kind == WorldSceneKind.CanSway ? 0.5f : 0.6f, pace);
                break;
            case WorldSceneKind.Generator when prop != null:
                prop.Position = new Vector2(-13f + (MathF.Sin(age * 70f) > 0f ? 1f : 0f), -16f + (MathF.Sin(age * 53f) > 0.4f ? 1f : 0f));
                break;
            case WorldSceneKind.GateShake when prop != null:
                prop.Position = new Vector2(-13f + (MathF.Sin(age * 60f) * 2f * Math.Clamp(1f - (age / 3f), 0f, 1f)), -32f);
                break;
            case WorldSceneKind.TowerSway when pivot != null:
                pivot.Rotation = WorldSceneRules.Swing(age, life, 0.07f, 3.2f);
                break;
            case WorldSceneKind.CartRattle when prop != null:
                float rattle = age < 3.5f ? MathF.Sin(age * 55f) : 0f;
                prop.Position = new Vector2(-17f + (rattle > 0f ? 1f : 0f), -20f + (rattle > 0.7f ? -1f : 0f));
                break;
            case WorldSceneKind.ShutterDrop when prop != null:
                prop.Position = new Vector2(-17f, -28f - (Math.Clamp(1f - (age / 0.3f), 0f, 1f) * 46f));
                break;
            case WorldSceneKind.PackDrop when prop != null:
                float fall = Math.Clamp(1f - (age / 0.35f), 0f, 1f);
                prop.Position = new Vector2(-7f, -10f - (fall * fall * 50f));
                break;
            case WorldSceneKind.LootBag when prop != null:
                float pop = Math.Clamp(age / 0.35f, 0f, 1f);
                float hop = MathF.Sin(pop * MathF.PI) * 16f;
                float fly = Math.Clamp((age - 0.4f) / 0.6f, 0f, 1f);
                Vector2 to = target - Position;
                prop.Position = new Vector2(-7f, -10f - hop) + (to * fly * fly) + new Vector2(0f, -MathF.Sin(fly * MathF.PI) * 14f);
                prop.Scale = Vector2.One * (1f - (fly * 0.5f));
                break;
            case WorldSceneKind.OwlRoof when prop != null:
                prop.FlipH = ((int)(age / 2.2f) + seed) % 2 == 0;
                break;
            case WorldSceneKind.DogFlock:
                for (int i = 0; i < body.GetChildCount(); i++)
                {
                    if (body.GetChild(i) is Sprite2D dog)
                    {
                        dog.Offset = new Vector2(0f, ((int)((age * 2.4f) + i)) % 2 == 0 ? -1f : 0f);
                    }
                }

                break;
        }
    }

    // The particles and small shapes of the kinds that need them, in the ordinary blend.
    private void PaintDust(DrawLayer layer)
    {
        if (PaintTenth(layer) || PaintTwelfth(layer) || PaintSeventeenth(layer))
        {
            return;
        }

        switch (kind)
        {
            case WorldSceneKind.Generator:
                for (int i = 0; i < 4; i++)
                {
                    float phase = ((age * 0.9f) + (i * 0.25f)) % 1f;
                    Puff(layer, new Vector2(8f + (MathF.Sin((age * 2f) + i) * 2f), -20f - (phase * 24f)), 2f + (phase * 4f), grey, 0.55f * (1f - phase));
                }

                break;
            case WorldSceneKind.FlareArc:
                if (age > 2.6f)
                {
                    float fall = (age - 2.6f) / 2.4f;
                    Puff(layer, new Vector2(70f + (fall * 8f), -6f + (fall * 70f)), 3f + (fall * 5f), new Color(0.7f, 0.5f, 0.45f), 0.4f * (1f - fall));
                }

                break;
            case WorldSceneKind.ShutterDrop:
                if (age > 0.25f && age < 2.2f)
                {
                    float spread = (age - 0.25f) / 1.9f;
                    Puff(layer, new Vector2(-14f - (spread * 10f), -4f), 3f + (spread * 4f), grey, 0.6f * (1f - spread));
                    Puff(layer, new Vector2(14f + (spread * 10f), -4f), 3f + (spread * 4f), grey, 0.6f * (1f - spread));
                }

                break;
            case WorldSceneKind.GlassShards:
                for (int i = 0; i < 16; i++)
                {
                    float vx = (Noise(seed, i) - 0.5f) * 36f;
                    float t = Math.Min(age, 1.4f);
                    float y = -52f + (t * t * 48f) - (t * 10f);
                    bool landed = y >= -1f;
                    Vector2 at = new((vx * t) + (Noise(seed + 3, i) * 6f), landed ? -1f - (i % 3) : y);
                    layer.DrawRect(new Rect2(MathF.Round(at.X), MathF.Round(at.Y), i % 3 == 0 ? 2 : 1, landed ? 1 : 2), i % 2 == 0 ? new Color(0.85f, 0.94f, 1f) : new Color(0.55f, 0.72f, 0.86f));
                }

                break;
            case WorldSceneKind.PipeSpray:
                layer.DrawRect(new Rect2(-2, -34, 5, 4), new Color(0.2f, 0.2f, 0.24f));
                for (int i = 0; i < 18; i++)
                {
                    float phase = ((age * 1.6f) + (i / 18f)) % 1f;
                    float vx = 16f + (Noise(seed, i) * 14f);
                    layer.DrawRect(new Rect2(MathF.Round(2f + (vx * phase)), MathF.Round(-32f + (phase * phase * 34f) - (phase * 8f)), 1, 2), WithAlpha(water, 0.9f - (phase * 0.4f)));
                }

                float wet = Math.Clamp(age / 4f, 0f, 1f);
                layer.DrawRect(new Rect2(-4f, 0f, 16f + (wet * 26f), 2f), new Color(0.2f, 0.3f, 0.42f, 0.5f));
                break;
            case WorldSceneKind.WhistleSteam:
                layer.DrawRect(new Rect2(-2, -10, 4, 10), new Color(0.2f, 0.2f, 0.24f));
                for (int i = 0; i < 3; i++)
                {
                    float phase = Math.Clamp((age - (i * 1.1f)) / 1.8f, 0f, 1f);
                    if (phase > 0f && phase < 1f)
                    {
                        Puff(layer, new Vector2(4f + (phase * 6f), -12f - (phase * 30f)), 3f + (phase * 9f), steam, 0.85f * (1f - phase));
                    }
                }

                break;
            case WorldSceneKind.Crackers:
                for (int i = 0; i < 9; i++)
                {
                    float at = i * 0.34f;
                    float t = age - at;
                    if (t < 0f)
                    {
                        continue;
                    }

                    Vector2 pop = new((Noise(seed, i) - 0.5f) * 44f, -2f - (Noise(seed + 1, i) * 6f));
                    if (t < 1.8f)
                    {
                        Puff(layer, pop + new Vector2(0f, -(t * 10f)), 2f + (t * 4f), grey, 0.55f * (1f - (t / 1.8f)));
                    }
                }

                break;
            case WorldSceneKind.ScaffoldDust:
                for (int i = 0; i < 6; i++)
                {
                    float x = ((i - 2.5f) * 7f) + ((Noise(seed, i) - 0.5f) * 6f);
                    float t = Math.Clamp(age / 0.5f, 0f, 1f);
                    float y = -78f + (t * t * 76f);
                    layer.DrawRect(new Rect2(MathF.Round(x - 8f), MathF.Round(y), 17, 2), StreetPalette.Wood.Mid);
                    layer.DrawRect(new Rect2(MathF.Round(x - 8f), MathF.Round(y), 17, 1), StreetPalette.Wood.Light);
                }

                if (age > 0.4f)
                {
                    float spread = (age - 0.4f) / 5f;
                    for (int i = 0; i < 5; i++)
                    {
                        Puff(layer, new Vector2((i - 2f) * 11f * (0.6f + spread), -6f - (spread * 8f)), 6f + (spread * 8f), grey, 0.6f * Math.Clamp(1f - spread, 0f, 1f));
                    }
                }

                break;
            case WorldSceneKind.RoofDust:
                for (int i = 0; i < 10; i++)
                {
                    float x = (Noise(seed, i) - 0.5f) * 40f;
                    float t = Math.Clamp((age - (Noise(seed + 2, i) * 0.4f)) / 0.9f, 0f, 1f);
                    float y = t * t * 98f;
                    if (t > 0f && t < 1f)
                    {
                        layer.DrawRect(new Rect2(MathF.Round(x), MathF.Round(y), i % 3 == 0 ? 4 : 2, i % 3 == 0 ? 3 : 2), i % 2 == 0 ? StreetPalette.Concrete.Dark : brick);
                    }
                }

                float cloud = Math.Clamp(age / 6f, 0f, 1f);
                for (int i = 0; i < 4; i++)
                {
                    Puff(layer, new Vector2((i - 1.5f) * 14f, 6f + (cloud * 30f) + (i % 2 * 6f)), 7f + (cloud * 9f), grey, 0.55f * (1f - cloud));
                }

                break;
            case WorldSceneKind.ChimneyDust:
                layer.DrawRect(new Rect2(-5, -2, 10, 3), brick.Darkened(0.3f));
                for (int i = 0; i < 8; i++)
                {
                    float t = Math.Clamp((age - (Noise(seed, i) * 0.5f)) / 0.9f, 0f, 1f);
                    if (t > 0f && t < 1f)
                    {
                        layer.DrawRect(new Rect2(MathF.Round(((Noise(seed + 1, i) - 0.5f) * 14f) + (t * 6f)), MathF.Round(-4f + (t * t * 100f)), 2, 2), i % 2 == 0 ? brick : brick.Lightened(0.2f));
                    }
                }

                float haze = Math.Clamp(age / 5f, 0f, 1f);
                Puff(layer, new Vector2(0f, -8f - (haze * 14f)), 6f + (haze * 10f), new Color(0.7f, 0.5f, 0.42f), 0.6f * (1f - haze));
                break;
            case WorldSceneKind.WingFlap:
                for (int i = 0; i < 6; i++)
                {
                    float t = age - (Noise(seed, i) * 0.4f);
                    if (t < 0f)
                    {
                        continue;
                    }

                    float dir = i % 2 == 0 ? 1f : -1f;
                    Vector2 at = new((dir * (6f + (t * (24f + (Noise(seed + 1, i) * 20f))))) + ((i - 2.5f) * 4f), -(t * (26f + (Noise(seed + 2, i) * 18f))));
                    Texture2D bird = AmbientArt.Texture(AmbientArt.Crow(2 + (((int)(t * 9f) + i) % 2)));
                    layer.DrawTexture(bird, new Vector2(MathF.Round(at.X - 8f), MathF.Round(at.Y - 6f)), new Color(0.82f, 0.84f, 0.88f, Math.Clamp(1f - (t / 5f), 0f, 1f)));
                }

                break;
            case WorldSceneKind.Crows:
                for (int i = 0; i < 4; i++)
                {
                    float angle = (age * (0.9f + (i * 0.08f))) + (i * 1.6f);
                    Vector2 at = new((MathF.Cos(angle) * (34f + (i * 6f))) - 8f, -52f - (i * 6f) + (MathF.Sin(angle) * 8f));
                    Texture2D bird = AmbientArt.Texture(AmbientArt.Crow(2 + (((int)((age * 7f) + i)) % 2)));
                    layer.DrawTexture(bird, new Vector2(MathF.Round(at.X), MathF.Round(at.Y)));
                }

                break;
            case WorldSceneKind.RubbleHeap:
                float settle = Math.Clamp(age / 7f, 0f, 1f);
                if (settle < 1f)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        Puff(layer, new Vector2((i - 2f) * 12f, -10f - (settle * 14f)), 8f + (settle * 8f), grey, 0.55f * (1f - settle));
                    }
                }

                break;
            case WorldSceneKind.AmbushDust:
                PaintAmbush(layer);
                break;
            case WorldSceneKind.TowerSway:
                float shake = Math.Clamp(age / 5f, 0f, 1f);
                Puff(layer, new Vector2(-10f, -3f), 4f + (shake * 4f), grey, 0.5f * (1f - shake));
                Puff(layer, new Vector2(10f, -3f), 4f + (shake * 4f), grey, 0.5f * (1f - shake));
                break;
            case WorldSceneKind.GateShake:
                if (age < 2f)
                {
                    layer.DrawRect(new Rect2(-3f + (MathF.Sin(age * 30f) * 8f), -34f, 1, 1), new Color(1f, 0.85f, 0.4f));
                }

                break;
            case WorldSceneKind.OwlRoof:
                layer.DrawRect(new Rect2(-9, 0, 18, 2), StreetPalette.Concrete.Dark);
                break;
            case WorldSceneKind.HornLamp:
                layer.DrawRect(new Rect2(-4, -4, 8, 4), new Color(0.2f, 0.2f, 0.24f));
                layer.DrawRect(new Rect2(-3, -8, 6, 4), new Color(0.9f, 0.62f, 0.2f));
                break;
            case WorldSceneKind.SirenLamp:
                layer.DrawRect(new Rect2(-5, -2, 10, 3), new Color(0.2f, 0.2f, 0.24f));
                layer.DrawRect(new Rect2(-3, -7, 6, 5), (int)(age * 2f) % 2 == 0 ? new Color(0.85f, 0.15f, 0.15f) : new Color(0.2f, 0.4f, 0.95f));
                break;
            case WorldSceneKind.TrainGlow:
                float slide = Math.Clamp(age / 9f, 0f, 1f);
                float x0 = -150f + (slide * 340f);
                layer.DrawRect(new Rect2(MathF.Round(x0), -4f, 110, 9), new Color(0.12f, 0.12f, 0.16f));
                for (int i = 0; i < 9; i++)
                {
                    layer.DrawRect(new Rect2(MathF.Round(x0 + 6f + (i * 11f)), -2f, 6, 3), new Color(1f, 0.9f, 0.55f));
                }

                break;
        }
    }

    // The lights, painted additively and kept bright through the night tint.
    private void PaintGlow(DrawLayer layer)
    {
        float edgeShare = 1f;
        Vector2 shift = Vector2.Zero;
        if (!onScreen)
        {
            if (!WorldSceneRules.IsLight(kind))
            {
                return;
            }

            float side = Position.X > cameraX ? 1f : -1f;
            shift = new Vector2(((cameraX + (side * 296f)) - Position.X) - LightPoint().X, 0f);
            edgeShare = 0.5f;
        }

        if (GlowTenth(layer, shift, edgeShare) || GlowTwelfth(layer, shift, edgeShare) || GlowSeventeenth(layer, shift, edgeShare))
        {
            return;
        }

        float level = Level();
        switch (kind)
        {
            case WorldSceneKind.Generator:
                float flicker = 0.8f + (0.2f * MathF.Sin(age * 9f));
                layer.DrawRect(new Rect2(-8, -66, 16, 13), new Color(1f, 0.78f, 0.38f, 0.8f * flicker));
                Halo(layer, new Vector2(0f, -60f), 30f, new Color(1f, 0.7f, 0.3f), 0.55f * flicker);
                break;
            case WorldSceneKind.HymnNotes or WorldSceneKind.FiddleNotes:
                layer.DrawRect(new Rect2(-5, -66, 10, 14), new Color(1f, 0.8f, 0.45f, 0.55f));
                layer.DrawRect(new Rect2(-3, -70, 6, 4), new Color(1f, 0.8f, 0.45f, 0.55f));
                break;
            case WorldSceneKind.RadioGlow:
                float tune = 0.7f + (0.3f * MathF.Sin(age * 7f));
                layer.DrawRect(new Rect2(-7, -62, 14, 10), new Color(0.5f, 1f, 0.7f, 0.5f * tune));
                Halo(layer, new Vector2(0f, -57f), 22f, new Color(0.5f, 1f, 0.7f), 0.35f * tune);
                break;
            case WorldSceneKind.FlareArc:
                float t2 = Math.Clamp(age / 2.6f, 0f, 1f);
                for (int i = 0; i < 9; i++)
                {
                    float back = Math.Clamp(t2 - (i * 0.025f), 0f, 1f);
                    Vector2 at = FlarePoint(back) + shift;
                    layer.DrawRect(new Rect2(MathF.Round(at.X), MathF.Round(at.Y), i < 2 ? 3 : 2, i < 2 ? 3 : 2), WithAlpha(new Color(1f, 0.45f - (i * 0.03f), 0.25f), (1f - (i / 9f)) * (age < 2.7f ? 1f : 0.4f)));
                }

                Halo(layer, FlarePoint(t2) + shift, 22f, new Color(1f, 0.35f, 0.2f), age < 2.7f ? 0.7f * edgeShare : Math.Max(0f, 0.5f - ((age - 2.7f) * 0.2f)) * edgeShare);
                break;
            case WorldSceneKind.SirenLamp:
                Color tint = (int)(age * 2f) % 2 == 0 ? new Color(1f, 0.2f, 0.2f) : new Color(0.3f, 0.5f, 1f);
                Halo(layer, new Vector2(0f, -5f) + shift, 34f, tint, (reduced ? 0.4f : 0.75f) * edgeShare);
                break;
            case WorldSceneKind.HornLamp:
                Halo(layer, new Vector2(0f, -6f) + shift, 26f, new Color(1f, 0.7f, 0.25f), (0.4f + (0.4f * MathF.Abs(MathF.Sin(age * 3f)))) * edgeShare);
                break;
            case WorldSceneKind.TrainGlow:
                float slide = Math.Clamp(age / 9f, 0f, 1f);
                float head = -150f + (slide * 340f) + 110f;
                Halo(layer, new Vector2(head, 0f) + shift, 30f, new Color(1f, 0.95f, 0.75f), 0.7f * edgeShare);
                layer.DrawRect(new Rect2(head - 2f + shift.X, -2f, 5, 4), new Color(1f, 1f, 0.9f));
                break;
            case WorldSceneKind.Crackers:
                for (int i = 0; i < 9 && !reduced; i++)
                {
                    float t = age - (i * 0.34f);
                    if (t >= 0f && t < 0.1f)
                    {
                        Vector2 pop = new((Noise(seed, i) - 0.5f) * 44f, -2f - (Noise(seed + 1, i) * 6f));
                        Halo(layer, pop, 9f, new Color(1f, 0.8f, 0.35f), 0.9f);
                    }
                }

                break;
            case WorldSceneKind.OwlRoof:
                float blink = ((age + seed) % 3.4f) < 0.2f ? 0f : 1f;
                layer.DrawRect(new Rect2(-3, -9, 2, 2), new Color(1f, 0.9f, 0.4f, 0.7f * blink));
                layer.DrawRect(new Rect2(1, -9, 2, 2), new Color(1f, 0.9f, 0.4f, 0.7f * blink));
                break;
            case WorldSceneKind.AmbushDust:
                if (age < AmbushFireSeconds)
                {
                    float flame = 0.8f + (0.2f * MathF.Sin(age * 8f));
                    Halo(layer, new Vector2(14f, -5f), 30f, new Color(1f, 0.55f, 0.2f), 0.5f * flame);
                    // The glow layer adds light, so the tongues are laid over again faintly to burn bright at night without washing out by day.
                    PaintFlames(layer, 0.4f);
                }

                break;
        }
    }

    // The spilled oil burns for as long as the warning stands and a while after; then only the dust is left.
    private static readonly float AmbushFireSeconds = RoutePlan.WarningSeconds + 20f;

    private static readonly Color kickedDust = new(0.76f, 0.64f, 0.44f);

    private static readonly Color oilSmoke = new(0.1f, 0.09f, 0.1f);

    // Read from across the street: tan dust boiling up where boots shuffle behind cover, and a thread of black smoke standing over the burning oil, both taller than the parked cars.
    private void PaintAmbush(DrawLayer layer)
    {
        for (int i = 0; i < 10; i++)
        {
            float phase = ((age * 0.45f) + (i * 0.37f)) % 1f;
            float x = (i % 2 == 0 ? -1f : 1f) * (10f + (i * 3.5f)) + (MathF.Sin((age * 1.3f) + i) * 3f);
            Puff(layer, new Vector2(x, -3f - (phase * (22f + (i % 3 * 10f)))), 4f + (phase * 8f), kickedDust, 0.85f * (1f - phase));
        }

        if (age >= AmbushFireSeconds)
        {
            return;
        }

        for (int i = 0; i < 12; i++)
        {
            float phase = ((age * 0.28f) + (i / 12f)) % 1f;
            Puff(layer, new Vector2(15f + (phase * phase * 16f) + (MathF.Sin((phase * 7f) + age) * 2f), -10f - (phase * 82f)), 3f + (phase * 7f), oilSmoke, 1f - (phase * phase * 0.9f));
        }

        PaintFlames(layer, 1f);
    }

    // Five tongues of uneven height, each wide at the foot and narrowing to a flickering tip.
    private void PaintFlames(DrawLayer layer, float alpha)
    {
        Color outer = WithAlpha(new Color(0.93f, 0.34f, 0.06f), alpha);
        Color inner = WithAlpha(new Color(1f, 0.82f, 0.32f), alpha);
        for (int i = 0; i < 5; i++)
        {
            float height = 5f + (i % 2 * 4f) + MathF.Round(MathF.Sin((age * (11f + i)) + (i * 2f)) * 2f);
            float x = 8f + (i * 3f);
            float lean = MathF.Round(MathF.Sin((age * 7f) + i));
            layer.DrawRect(new Rect2(x - 1f, -3f, 5f, 3f), outer);
            layer.DrawRect(new Rect2(x, -MathF.Round(height * 0.7f), 3f, MathF.Round(height * 0.7f)), outer);
            layer.DrawRect(new Rect2(x + 1f + lean, -height, 1f, MathF.Round(height * 0.4f)), outer);
            layer.DrawRect(new Rect2(x + 1f, -MathF.Round(height * 0.45f), 1f, MathF.Round(height * 0.45f)), inner);
        }
    }

    private float Level()
        => WorldSceneRules.Flash(age, 2.5f, reduced);

    private Vector2 LightPoint()
        => kind switch
        {
            WorldSceneKind.FlareArc => FlarePoint(Math.Clamp(age / 2.6f, 0f, 1f)),
            WorldSceneKind.TrainGlow => new Vector2(-40f + (Math.Clamp(age / 9f, 0f, 1f) * 340f), 0f),
            _ => Vector2.Zero,
        };

    private static Vector2 FlarePoint(float t)
        => new((-110f) + (t * 190f), -(MathF.Sin(t * MathF.PI) * 42f) + (t * t * 24f));

    private static void Halo(DrawLayer layer, Vector2 at, float radius, Color color, float strength)
    {
        if (strength <= 0.01f)
        {
            return;
        }

        layer.DrawTextureRect(LightTextures.Radial, new Rect2(at - new Vector2(radius, radius), new Vector2(radius * 2f, radius * 2f)), false, WithAlpha(color, strength));
    }

    // A blocky puff of three overlapping squares, the look of the dust of the other effects.
    private static void Puff(DrawLayer layer, Vector2 at, float radius, Color color, float alpha)
    {
        if (alpha <= 0.02f)
        {
            return;
        }

        float r = MathF.Max(1f, MathF.Round(radius));
        layer.DrawRect(new Rect2(MathF.Round(at.X - r), MathF.Round(at.Y - (r * 0.6f)), r * 2f, r * 1.2f), WithAlpha(color, alpha * 0.7f));
        layer.DrawRect(new Rect2(MathF.Round(at.X - (r * 0.6f)), MathF.Round(at.Y - r), r * 1.2f, r * 2f), WithAlpha(color, alpha * 0.7f));
        layer.DrawRect(new Rect2(MathF.Round(at.X - (r * 0.5f)), MathF.Round(at.Y - (r * 0.5f)), r, r), WithAlpha(color.Lightened(0.15f), alpha));
    }
}
