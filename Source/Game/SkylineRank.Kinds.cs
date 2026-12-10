namespace Markwardt.ZombieSurvival;

public sealed partial class SkylineRank
{
    private static readonly Color beacon = new(1f, 0.45f, 0.4f);

    /// <summary>Draws the lit windows of a rank over the grey towers, warm or cold, so the night skyline has life in it. Its modulate cancels the tint of the parent.</summary>
    private sealed partial class LitWindowLayer(List<(Rect2 Rect, bool Warm)> windows) : Node2D
    {
        public override void _Draw()
        {
            foreach ((Rect2 rect, bool warm) in windows)
            {
                DrawRect(rect, warm ? new Color(1f, 0.82f, 0.45f) : new Color(0.7f, 0.86f, 1f));
            }
        }
    }

    private void DrawCustom(Tower tower, SeededRandom random, float shade, float x, float w, float top, float height, float mid)
    {
        switch (tower.Kind)
        {
            case TowerKind.House:
                for (float hx = x; hx < x + w - 14; hx += 22f)
                {
                    float hw = Math.Min(20f, x + w - hx);
                    float hh = random.Range(10f, 16f);
                    Block(hx, CityMap.BaseY - hh, hw, hh, shade);
                    DrawColoredPolygon([new Vector2(hx - 2, CityMap.BaseY - hh), new Vector2(hx + hw + 2, CityMap.BaseY - hh), new Vector2(hx + (hw / 2f), CityMap.BaseY - hh - 8)], Grey(shade * 0.84f));
                    Pane(hx + 4, CityMap.BaseY - hh + 4, 3, 4, shade);
                    Pane(hx + hw - 8, CityMap.BaseY - hh + 4, 3, 4, shade);
                    if (random.Chance(0.4f))
                    {
                        DrawRect(new Rect2(hx + hw - 6, CityMap.BaseY - hh - 10, 3, 6), Grey(shade * 0.7f));
                    }
                }

                break;
            case TowerKind.Spire:
                Block(x, top + 30, w, height - 30, shade);
                Block(x + (w * 0.3f), top + 10, w * 0.4f, 24, shade * 0.97f);
                DrawColoredPolygon([new Vector2(x + (w * 0.3f) - 1, top + 10), new Vector2(x + (w * 0.7f) + 1, top + 10), new Vector2(mid, top - 24)], Grey(shade * 0.82f));
                DrawRect(new Rect2(mid, top - 32, 1, 8), Grey(shade * 0.7f));
                DrawRect(new Rect2(mid - 2, top - 29, 5, 1), Grey(shade * 0.7f));
                Windows(random, x, top + 30, w, shade, 0);
                break;
            case TowerKind.Crane:
                Block(x, CityMap.BaseY - 16, w, 16, shade * 0.9f);
                for (float cx = x + 2; cx < x + w - 6; cx += 12)
                {
                    DrawRect(new Rect2(cx, CityMap.BaseY - 15, 10, 6), Grey(shade * 0.7f));
                    DrawRect(new Rect2(cx + 1, CityMap.BaseY - 8, 10, 6), Grey(shade * 0.78f));
                }

                float mastX = x + (w * 0.35f);
                DrawRect(new Rect2(mastX, top, 3, height - 16), Grey(shade * 0.78f));
                DrawRect(new Rect2(mastX + 5, top, 1, height - 16), Grey(shade * 0.78f));
                for (float cy = top + 4; cy < CityMap.BaseY - 20; cy += 8)
                {
                    DrawLine(new Vector2(mastX, cy), new Vector2(mastX + 6, cy + 8), Grey(shade * 0.7f), 1f);
                }

                DrawRect(new Rect2(mastX - 28, top, 64, 3), Grey(shade * 0.76f));
                DrawRect(new Rect2(mastX + 30, top + 3, 8, 6), Grey(shade * 0.6f));
                DrawRect(new Rect2(mastX - 20, top + 3, 1, 22), Grey(shade * 0.66f));
                DrawRect(new Rect2(mastX - 23, top + 25, 7, 3), Grey(shade * 0.6f));
                DrawRect(new Rect2(mastX, top - 4, 3, 4), beacon);
                break;
            case TowerKind.Masts:
                DrawColoredPolygon([new Vector2(x, CityMap.BaseY - 8), new Vector2(x + w, CityMap.BaseY - 8), new Vector2(x + w - 8, CityMap.BaseY), new Vector2(x + 6, CityMap.BaseY)], Grey(shade * 0.7f));
                DrawRect(new Rect2(x + 4, CityMap.BaseY - 10, w - 8, 2), Grey(shade * 0.85f));
                for (int m = 0; m < 2; m++)
                {
                    float mx = x + (w * (m == 0 ? 0.3f : 0.7f));
                    float mh = random.Range(26f, 38f);
                    DrawRect(new Rect2(mx, CityMap.BaseY - 10 - mh, 1, mh), Grey(shade * 0.7f));
                    DrawRect(new Rect2(mx - 6, CityMap.BaseY - 10 - mh + 6, 13, 1), Grey(shade * 0.7f));
                    DrawRect(new Rect2(mx - 5, CityMap.BaseY - 10 - mh + 15, 11, 1), Grey(shade * 0.7f));
                    DrawLine(new Vector2(mx, CityMap.BaseY - 10 - mh), new Vector2(x + 2, CityMap.BaseY - 9), Grey(shade * 0.6f), 1f);
                    DrawLine(new Vector2(mx, CityMap.BaseY - 10 - mh), new Vector2(x + w - 2, CityMap.BaseY - 9), Grey(shade * 0.6f), 1f);
                }

                break;
            case TowerKind.Hangar:
                Block(x, top + 10, w, height - 10, shade);
                for (int i = 0; i < 10; i++)
                {
                    float f = i / 10f;
                    float inset = (1f - MathF.Sqrt(1f - (f * f))) * (w * 0.12f);
                    DrawRect(new Rect2(x + inset, top + 10 - (10f * MathF.Sqrt(1f - (f * f))) + 1f, w - (2 * inset), 2), Grey(shade * 0.92f));
                }

                DrawRect(new Rect2(x + 6, top + 12, w - 12, 2), Grey(shade * 0.72f));
                DrawRect(new Rect2(mid - 12, top + 16, 24, height - 16), Grey(shade * 0.55f));
                DrawRect(new Rect2(mid, top + 16, 1, height - 16), Grey(shade * 0.7f));
                break;
            case TowerKind.Hospital:
                Block(x, top + 6, w, height - 6, shade);
                Block(x + 4, top, w - 8, 10, shade * 0.97f);
                // The sign stands on the roof itself: on a tall thin mast, which fades into the night sky, it seemed to float.
                DrawRect(new Rect2(mid - 5, top - 4, 3, 4), Grey(shade * 0.9f));
                DrawRect(new Rect2(mid + 3, top - 4, 3, 4), Grey(shade * 0.9f));
                DrawRect(new Rect2(mid - 6, top - 16, 13, 13), Grey(shade * 0.92f));
                DrawRect(new Rect2(mid - 1, top - 14, 3, 9), beacon);
                DrawRect(new Rect2(mid - 4, top - 11, 9, 3), beacon);
                DrawRect(new Rect2(x + 6, top + 12, w - 12, 1), Grey(shade * 0.7f));
                Windows(random, x, top + 10, w, shade, 0);
                break;
            case TowerKind.Dome:
                Block(x + 4, top + 22, w - 8, height - 22, shade);
                for (int i = 0; i < 14; i++)
                {
                    float f = i / 14f;
                    float half = (w * 0.34f) * MathF.Sqrt(1f - (f * f));
                    DrawRect(new Rect2(mid - half, top + 22 - (i * 1.4f), half * 2f, 2f), Grey(shade * (0.8f + (0.1f * f))));
                }

                DrawRect(new Rect2(mid - 2, top - 4, 4, 6), Grey(shade * 0.8f));
                DrawRect(new Rect2(mid, top - 12, 1, 8), Grey(shade * 0.7f));
                for (float cx = x + 8; cx < x + w - 8; cx += 8)
                {
                    DrawRect(new Rect2(cx, top + 24, 2, height - 24), Grey(shade * 0.8f));
                }

                Windows(random, x + 4, top + 28, w - 8, shade, 1);
                break;
            default:
                Block(x, top, w, height, shade * 0.9f);
                DrawRect(new Rect2(x - 1, top, w + 2, 3), Grey(shade * 0.78f));
                DrawRect(new Rect2(x + 2, top + 12, w - 4, 3), Grey(shade * 0.62f));
                DrawRect(new Rect2(x + 3, top + (height * 0.5f), w - 6, 3), Grey(shade * 0.62f));
                for (int p = 0; p < 4; p++)
                {
                    float size = 5f + (p * 2f);
                    DrawRect(new Rect2(x + 4 + (p * 3) - (p % 2), top - 5 - (p * 7), size, size), new Color(shade, shade, shade, 0.4f - (p * 0.08f)));
                }

                break;
        }
    }

    private void Pane(float x, float y, float w, float h, float shade)
    {
        DrawRect(new Rect2(x, y, w, h), Grey(shade * 0.62f));
        int hash = ((int)x * 73856093) ^ ((int)y * 19349663);
        if ((hash & 0x7fffffff) % 100 < SkylineStyle.LitPercent(district) * 3)
        {
            lit.Add((new Rect2(x, y, w, h), (hash & 4) != 0));
        }
    }
}
