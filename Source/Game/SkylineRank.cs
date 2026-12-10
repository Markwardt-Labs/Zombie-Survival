namespace Markwardt.ZombieSurvival;

/// <summary>One rank of hazy towers behind the street's buildings, scrolling at its own fraction of the camera's speed. Rank 0 is the near rank, which stands shorter than the far rank so both can be seen.</summary>
public sealed partial class SkylineRank : Node2D
{
    private static readonly TowerKind[] kinds = Enum.GetValues<TowerKind>();

    private readonly List<Tower> towers = [];

    private readonly float factor;

    private readonly int rank;

    private readonly District district;

    private readonly List<(Rect2 Rect, bool Warm)> lit = [];

    private LitWindowLayer? lights;

    public SkylineRank(float width, int seed, int rank, float factor, District district)
    {
        this.district = district;
        this.rank = rank;
        this.factor = factor;
        LightMask = 2;
        SeededRandom random = SeededRandom.From(seed, 61 + rank);
        float end = (factor * width) + 380f;
        float x = -360f - random.Range(0f, 50f);
        TowerKind last = TowerKind.Slab;
        while (x < end)
        {
            TowerKind kind = Choose(random, last, district);
            last = kind;
            float w = Math.Max(MinWidth(kind), random.Range(rank == 0 ? 40f : 36f, rank == 0 ? 90f : 84f));
            float height = random.Range(rank == 0 ? 56f : 84f, rank == 0 ? 92f : 118f) * SkylineStyle.HeightScale(district);
            if (kind == TowerKind.Factory)
            {
                height *= 0.55f;
            }
            else if (kind is TowerKind.House or TowerKind.Masts or TowerKind.Hangar)
            {
                height = random.Range(rank == 0 ? 22f : 30f, rank == 0 ? 34f : 46f);
                w = Math.Max(w, kind == TowerKind.Hangar ? 80f : 56f);
            }
            else if (kind == TowerKind.Stack)
            {
                w = random.Range(14f, 20f);
                height = random.Range(rank == 0 ? 60f : 84f, rank == 0 ? 90f : 120f);
            }
            else if (kind == TowerKind.Crane)
            {
                w = Math.Max(w, 60f);
                height = random.Range(rank == 0 ? 52f : 70f, rank == 0 ? 78f : 104f);
            }
            else if (kind is TowerKind.Spire or TowerKind.Hospital or TowerKind.Dome)
            {
                w = Math.Max(w, kind == TowerKind.Spire ? 34f : 50f);
            }
            else if (kind == TowerKind.Clock)
            {
                w = random.Range(26f, 34f);
            }

            towers.Add(new Tower(x, CityMap.BaseY - height, w, kind, random.Int(1, int.MaxValue)));
            x += w + random.Range(-10f, 6f);
        }
    }

    /// <summary>Places the rank for a camera centre x so it moves at its fraction of the world's speed.</summary>
    public void Follow(float cameraX)
        => Position = new Vector2(MathF.Round((1f - factor) * cameraX), 0f);

    public override void _Draw()
    {
        lit.Clear();
        foreach (Tower tower in towers)
        {
            DrawTower(tower);
        }

        if (lights == null)
        {
            lights = new LitWindowLayer(lit) { LightMask = 2 };
            AddChild(lights);
        }
        else
        {
            lights.QueueRedraw();
        }
    }

    /// <summary>Sets how strongly the windows are lit, from 0 by day to 1 at night, and how much the near rank is dimmed, and undoes both tints for the windows so they keep their own colours.</summary>
    public void SetNight(float weight, Color tint, float near)
    {
        float dim = rank == 0 ? near : 1f;
        Modulate = new Color(dim, dim, dim);
        if (lights != null)
        {
            lights.Visible = weight > 0.02f;
            lights.Modulate = new Color(1f / Math.Max(0.05f, tint.R * dim), 1f / Math.Max(0.05f, tint.G * dim), 1f / Math.Max(0.05f, tint.B * dim), weight);
        }
    }

    private static float MinWidth(TowerKind kind)
        => kind switch
        {
            TowerKind.Factory => 70f,
            TowerKind.Setback or TowerKind.Deco => 46f,
            _ => 0f,
        };

    private static TowerKind Choose(SeededRandom random, TowerKind last, District district)
    {
        TowerKind kind = kinds[random.Weighted(SkylineStyle.Weights(district))];
        return kind == last && kind != TowerKind.Slab ? TowerKind.Slab : kind;
    }

    internal static Color Grey(float value)
        => new(value, value, value);

    private void Block(float x, float top, float w, float height, float shade)
    {
        DrawRect(new Rect2(x, top, w, height), Grey(shade));
        DrawRect(new Rect2(x + w - 4, top, 4, height), Grey(shade * 0.86f));
        DrawRect(new Rect2(x, top, w, 1), Grey(Math.Min(1f, shade * 1.08f)));
    }

    private void Windows(SeededRandom random, float x, float top, float w, float shade, int style)
    {
        float pitchX = style == 1 ? 5f : random.Pick(new[] { 6f, 7f, 8f });
        float pitchY = style == 1 ? 10f : random.Pick(new[] { 7f, 8f, 9f });
        float skip = random.Range(0.05f, 0.3f);
        for (float wy = top + 6; wy < CityMap.BaseY - 6f; wy += pitchY)
        {
            for (float wx = x + 4; wx < x + w - 6; wx += pitchX)
            {
                if (random.Chance(skip))
                {
                    continue;
                }

                float tone = shade * (random.Chance(0.12f) ? 0.95f : 0.62f);
                Rect2 pane = style == 1 ? new Rect2(wx, wy, 2, 7) : new Rect2(wx, wy, 3, 4);
                DrawRect(pane, Grey(tone));
                int hash = ((int)wx * 73856093) ^ ((int)wy * 19349663) ^ (rank * 83492791);
                if ((hash & 0x7fffffff) % 100 < SkylineStyle.LitPercent(district))
                {
                    lit.Add((pane, ((hash >> 8) & 3) != 0));
                }
            }
        }
    }

    private void DrawTower(Tower tower)
    {
        SeededRandom random = SeededRandom.From(tower.Seed, 62);
        float shade = rank == 0 ? 1f : 0.74f;
        float x = MathF.Round(tower.X);
        float w = MathF.Round(tower.Width);
        float top = MathF.Round(tower.Top);
        float height = CityMap.BaseY - top;
        float mid = x + (w / 2f);
        int windowStyle = random.Chance(0.3f) ? 1 : 0;
        switch (tower.Kind)
        {
            case TowerKind.Setback:
                Block(x, top + 26, w, height - 26, shade);
                Block(x + (w * 0.2f), top, w * 0.6f, 30, shade * 0.97f);
                DrawRect(new Rect2(x + (w * 0.2f) - 1, top + 26, (w * 0.6f) + 2, 3), Grey(shade * 0.82f));
                Windows(random, x, top + 26, w, shade, windowStyle);
                Windows(random, x + (w * 0.2f), top, w * 0.6f, shade, windowStyle);
                break;
            case TowerKind.Deco:
                Block(x, top + 40, w, height - 40, shade);
                Block(x + 5, top + 20, w - 10, 24, shade * 0.97f);
                Block(x + 10, top + 6, w - 20, 18, shade * 0.94f);
                DrawRect(new Rect2(mid, top - 12, 1, 18), Grey(shade * 0.78f));
                DrawRect(new Rect2(mid - 1, top - 4, 3, 1), Grey(shade * 0.78f));
                for (float rx = x + 6; rx < x + w - 8; rx += 6)
                {
                    DrawRect(new Rect2(rx, top + 44, 2, height - 50), Grey(shade * 0.8f));
                }

                Windows(random, x, top + 44, w, shade, 1);
                break;
            case TowerKind.Tank:
                Block(x, top, w, height, shade);
                float tx = x + random.Range(6f, Math.Max(7f, w - 22f));
                DrawRect(new Rect2(tx + 1, top - 6, 1, 6), Grey(shade * 0.7f));
                DrawRect(new Rect2(tx + 9, top - 6, 1, 6), Grey(shade * 0.7f));
                DrawRect(new Rect2(tx, top - 15, 12, 9), Grey(shade * 0.8f));
                DrawRect(new Rect2(tx + 2, top - 18, 8, 3), Grey(shade * 0.7f));
                DrawRect(new Rect2(tx + 5, top - 20, 2, 2), Grey(shade * 0.7f));
                Windows(random, x, top, w, shade, windowStyle);
                break;
            case TowerKind.Mast:
                Block(x, top, w, height, shade);
                DrawRect(new Rect2(mid, top - 26, 1, 26), Grey(shade * 0.76f));
                for (int i = 0; i < 4; i++)
                {
                    DrawRect(new Rect2(mid - 4 + i, top - 6 - (i * 5), 9 - (2 * i), 1), Grey(shade * 0.76f));
                }

                DrawRect(new Rect2(mid - 1, top - 28, 3, 2), new Color(1f, 0.45f, 0.4f));
                Windows(random, x, top, w, shade, windowStyle);
                break;
            case TowerKind.Billboard:
                Block(x, top, w, height, shade);
                DrawRect(new Rect2(x + 8, top - 8, 1, 8), Grey(shade * 0.7f));
                DrawRect(new Rect2(x + w - 12, top - 8, 1, 8), Grey(shade * 0.7f));
                DrawRect(new Rect2(x + 4, top - 22, w - 12, 14), Grey(shade * 0.55f));
                DrawRect(new Rect2(x + 6, top - 20, w - 16, 10), Grey(shade * 0.92f));
                DrawRect(new Rect2(x + 10, top - 18, (w - 24) * 0.5f, 3), Grey(shade * 0.6f));
                DrawRect(new Rect2(x + 10, top - 13, (w - 24) * 0.7f, 2), Grey(shade * 0.7f));
                Windows(random, x, top, w, shade, windowStyle);
                break;
            case TowerKind.Ruin:
                Block(x, top + 10, w, height - 10, shade);
                for (float cx = x; cx < x + w; cx += 4)
                {
                    float jag = random.Range(0f, 12f);
                    DrawRect(new Rect2(cx, top + jag - 2, Math.Min(4f, x + w - cx), 12f - jag + 2), Grey(shade));
                }

                for (int i = 0; i < 3; i++)
                {
                    DrawRect(new Rect2(x + 4 + random.Range(0f, w - 12f), top - 5 + random.Range(0f, 6f), 1, 8), Grey(shade * 0.6f));
                }

                DrawRect(new Rect2(x + random.Range(6f, w - 22f), top + 20, 14, 18), Grey(shade * 0.45f));
                Windows(random, x, top + 14, w, shade, windowStyle);
                break;
            case TowerKind.Factory:
                Block(x, top, w, height, shade);
                for (float sx = x + 2; sx < x + w - 14; sx += 10)
                {
                    DrawColoredPolygon([new Vector2(sx, top), new Vector2(sx + 10, top), new Vector2(sx + 10, top - 7)], Grey(shade * 0.9f));
                }

                for (int i = 0; i < 2; i++)
                {
                    float cx = x + w - 10 - (i * 18);
                    float chimney = random.Range(18f, 32f);
                    DrawRect(new Rect2(cx, top - chimney, 5, chimney), Grey(shade * 0.78f));
                    DrawRect(new Rect2(cx - 1, top - chimney, 7, 2), Grey(shade * 0.66f));
                    for (int p = 0; p < 4; p++)
                    {
                        float size = 4f + (p * 2f);
                        DrawRect(new Rect2(cx - 1 + (p * 3) - (p % 2), top - chimney - 4 - (p * 6), size, size), new Color(shade, shade, shade, 0.4f - (p * 0.08f)));
                    }
                }

                DrawRect(new Rect2(x + 6, top + 12, w - 30, 3), Grey(shade * 0.6f));
                Windows(random, x, top + 18, w - 16, shade, 0);
                break;
            case TowerKind.Clock:
                Block(x, top + 12, w, height - 12, shade);
                DrawColoredPolygon([new Vector2(x - 2, top + 12), new Vector2(x + w + 2, top + 12), new Vector2(mid, top - 14)], Grey(shade * 0.84f));
                DrawRect(new Rect2(mid, top - 22, 1, 10), Grey(shade * 0.7f));
                DrawRect(new Rect2(mid - 5, top + 18, 11, 11), Grey(shade * 0.5f));
                DrawRect(new Rect2(mid - 4, top + 19, 9, 9), Grey(Math.Min(1f, shade * 1.05f)));
                DrawRect(new Rect2(mid, top + 20, 1, 5), Grey(shade * 0.5f));
                DrawRect(new Rect2(mid, top + 24, 3, 1), Grey(shade * 0.5f));
                Windows(random, x, top + 36, w, shade, 0);
                break;
            case TowerKind.House or TowerKind.Spire or TowerKind.Crane or TowerKind.Masts or TowerKind.Hangar or TowerKind.Hospital or TowerKind.Dome or TowerKind.Stack:
                DrawCustom(tower, random, shade, x, w, top, height, mid);
                break;
            default:
                Block(x, top, w, height, shade);
                Crown(random, x, top, w, mid, shade);
                Windows(random, x, top, w, shade, windowStyle);
                break;
        }
    }

    private void Crown(SeededRandom random, float x, float top, float w, float mid, float shade)
    {
        switch (random.Int(0, 4))
        {
            case 0:
                DrawRect(new Rect2(x + (w * 0.22f), top - 7, w * 0.56f, 7), Grey(shade * 0.95f));
                DrawRect(new Rect2(x + (w * 0.22f), top - 7, w * 0.56f, 1), Grey(Math.Min(1f, shade * 1.08f)));
                break;
            case 1:
                DrawRect(new Rect2(mid, top - 14, 1, 14), Grey(shade * 0.8f));
                DrawRect(new Rect2(mid - 2, top - 10, 5, 1), Grey(shade * 0.8f));
                break;
            case 2:
                DrawRect(new Rect2(x + 6, top - 6, 7, 6), Grey(shade * 0.82f));
                DrawRect(new Rect2(x + 5, top - 8, 9, 2), Grey(shade * 0.9f));
                break;
            default:
                DrawRect(new Rect2(x + 4, top - 4, w - 8, 4), Grey(shade * 0.92f));
                DrawRect(new Rect2(x + 9, top - 8, w - 18, 4), Grey(shade * 0.96f));
                break;
        }
    }

    private readonly record struct Tower(float X, float Top, float Width, TowerKind Kind, int Seed);
}
