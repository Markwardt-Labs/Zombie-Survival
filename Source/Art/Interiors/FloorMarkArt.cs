namespace Markwardt.ZombieSurvival;

/// <summary>Draws the flat marks of room floors straight onto the floor layer, thin enough that they never read as a thing to pick up or walk round.</summary>
public static class FloorMarkArt
{
    /// <summary>Draws a mark.</summary>
    public static void Paint(CanvasItem layer, RoomFloorMark mark)
    {
        Rect2 a = mark.Area;
        SeededRandom random = SeededRandom.From(mark.Seed, 11);
        switch (mark.Kind)
        {
            case RoomFloorMarkKind.Doormat:
                Color mat = new Color[] { new(0.35f, 0.27f, 0.18f), new(0.25f, 0.27f, 0.3f), new(0.34f, 0.2f, 0.18f) }[mark.Seed % 3];
                layer.DrawRect(a, mat.Darkened(0.35f) with { A = 0.9f });
                layer.DrawRect(a.Grow(-1f), mat with { A = 0.9f });
                for (float x = a.Position.X + 3f; x < a.End.X - 2f; x += 3f)
                {
                    layer.DrawRect(new Rect2(x, a.Position.Y + 3f, 1f, a.Size.Y - 6f), mat.Lightened(0.18f) with { A = 0.7f });
                }

                break;
            case RoomFloorMarkKind.Drain:
                layer.DrawRect(a.Grow(2f), new Color(0.1f, 0.12f, 0.12f, 0.18f));
                layer.DrawRect(a, new Color(0.45f, 0.46f, 0.46f));
                for (float x = a.Position.X + 2f; x < a.End.X - 1f; x += 3f)
                {
                    layer.DrawRect(new Rect2(x, a.Position.Y + 2f, 1.5f, a.Size.Y - 4f), new Color(0.1f, 0.1f, 0.11f));
                }

                break;
            case RoomFloorMarkKind.BayLines:
                Color paint = mark.Seed % 2 == 0 ? new Color(0.86f, 0.72f, 0.28f, 0.5f) : new Color(0.85f, 0.85f, 0.8f, 0.45f);
                layer.DrawRect(new Rect2(a.Position.X, a.Position.Y, 2f, a.Size.Y), paint);
                layer.DrawRect(new Rect2(a.End.X - 2f, a.Position.Y, 2f, a.Size.Y), paint);
                layer.DrawRect(new Rect2(a.Position.X, a.Position.Y, a.Size.X, 2f), paint);
                break;
            case RoomFloorMarkKind.HazardStripe:
                layer.DrawRect(a, new Color(0.78f, 0.64f, 0.18f, 0.6f));
                for (float x = a.Position.X; x < a.End.X - 4f; x += 8f)
                {
                    layer.DrawColoredPolygon([new Vector2(x, a.End.Y), new Vector2(x + 4f, a.Position.Y), new Vector2(x + 8f, a.Position.Y), new Vector2(x + 4f, a.End.Y)], new Color(0.1f, 0.1f, 0.1f, 0.55f));
                }

                break;
            case RoomFloorMarkKind.OilStain:
                Blob(layer, a, new Color(0.05f, 0.04f, 0.06f, 0.3f), random, 5);
                layer.DrawRect(new Rect2(a.GetCenter().X - 3f, a.GetCenter().Y - 2f, 4f, 1f), new Color(0.5f, 0.55f, 0.75f, 0.3f));
                break;
            case RoomFloorMarkKind.AisleRunner:
                layer.DrawRect(a, new Color(0.45f, 0.13f, 0.14f, 0.82f));
                layer.DrawRect(new Rect2(a.Position.X + 2f, a.Position.Y, 2f, a.Size.Y), new Color(0.75f, 0.6f, 0.3f, 0.7f));
                layer.DrawRect(new Rect2(a.End.X - 4f, a.Position.Y, 2f, a.Size.Y), new Color(0.75f, 0.6f, 0.3f, 0.7f));
                for (int i = 0; i < (int)(a.Size.Y / 14f); i++)
                {
                    float y = a.Position.Y + 8f + (i * 14f);
                    layer.DrawRect(new Rect2(a.GetCenter().X - 1f, y, 2f, 2f), new Color(0.3f, 0.07f, 0.09f, 0.8f));
                    if (random.Chance(0.15f))
                    {
                        layer.DrawRect(new Rect2(a.Position.X + random.Range(5f, a.Size.X - 12f), y + 4f, 7f, 3f), new Color(0.12f, 0.07f, 0.07f, 0.4f));
                    }
                }

                break;
            case RoomFloorMarkKind.Flour:
                Dust(layer, a, new Color(0.93f, 0.9f, 0.82f, 0.55f), random, 70);
                layer.DrawRect(new Rect2(a.Position.X + 8f, a.GetCenter().Y, 5f, 2f), new Color(0.35f, 0.3f, 0.26f, 0.25f));
                layer.DrawRect(new Rect2(a.Position.X + 18f, a.GetCenter().Y + 5f, 5f, 2f), new Color(0.35f, 0.3f, 0.26f, 0.25f));
                break;
            case RoomFloorMarkKind.Sawdust:
                Dust(layer, a, new Color(0.82f, 0.64f, 0.38f, 0.65f), random, 60);
                for (int i = 0; i < 6; i++)
                {
                    Vector2 at = Scatter(a, random);
                    layer.DrawRect(new Rect2(at, new Vector2(3f, 1f)), new Color(0.9f, 0.76f, 0.5f, 0.8f));
                    layer.DrawRect(new Rect2(at + new Vector2(2f, 1f), new Vector2(1f, 2f)), new Color(0.9f, 0.76f, 0.5f, 0.8f));
                }

                break;
            case RoomFloorMarkKind.Hopscotch:
                float size = 10f;
                float mid = a.GetCenter().Y - (size / 2f);
                int number = 1;
                for (int i = 0; i < 5; i++)
                {
                    float x = a.Position.X + (i * size);
                    if (i % 2 == 0)
                    {
                        HopSquare(layer, new Rect2(x, mid, size, size), number++);
                    }
                    else
                    {
                        HopSquare(layer, new Rect2(x, mid - 5f, size, size), number++);
                        HopSquare(layer, new Rect2(x, mid + 5f, size, size), number++);
                    }
                }

                // The stone thrown for the next turn.
                layer.DrawRect(new Rect2(a.Position.X - 5f, mid + 4f, 3f, 2f), new Color(0.2f, 0.18f, 0.2f, 0.85f));
                layer.DrawRect(new Rect2(a.Position.X - 4f, mid + 3f, 1f, 1f), new Color(0.62f, 0.6f, 0.58f, 0.85f));
                break;
            case RoomFloorMarkKind.QueueLine:
                for (float x = a.Position.X; x < a.End.X - 6f; x += 11f)
                {
                    layer.DrawRect(new Rect2(x, a.Position.Y, 7f, 2f), new Color(0.84f, 0.7f, 0.26f, 0.55f));
                }

                break;
            case RoomFloorMarkKind.Scrapes:
                for (int i = 0; i < 3; i++)
                {
                    float y = a.Position.Y + 3f + (i * 5f);
                    Vector2 from = new(a.Position.X + random.Range(0f, 8f), y + random.Range(0f, 4f));
                    layer.DrawLine(from, new Vector2(a.End.X - random.Range(0f, 10f), y + random.Range(2f, 7f)), new Color(0.08f, 0.05f, 0.05f, 0.25f), 1f);
                }

                break;
            case RoomFloorMarkKind.Cracks:
                Color crack = new(0.07f, 0.05f, 0.07f, 0.42f);
                Vector2 point = new(a.Position.X, a.GetCenter().Y);
                while (point.X < a.End.X - 6f)
                {
                    Vector2 next = new(point.X + random.Range(5f, 11f), Math.Clamp(point.Y + random.Range(-8f, 8f), a.Position.Y, a.End.Y));
                    layer.DrawLine(point, next, crack, 1f);
                    if (random.Chance(0.35f))
                    {
                        layer.DrawLine(next, next + new Vector2(random.Range(-5f, 5f), random.Range(-9f, 9f)), crack with { A = 0.3f }, 1f);
                    }

                    point = next;
                }

                break;
            case RoomFloorMarkKind.Puddle:
                Blob(layer, a, new Color(0.18f, 0.28f, 0.38f, 0.28f), random, 4);
                layer.DrawRect(new Rect2(a.Position.X + (a.Size.X * 0.3f), a.Position.Y + (a.Size.Y * 0.35f), 7f, 1f), new Color(0.8f, 0.9f, 1f, 0.35f));
                break;
            default:
                Dust(layer, a, new Color(0.72f, 0.68f, 0.6f, 0.5f), random, 40);
                for (int i = 0; i < 7; i++)
                {
                    Vector2 at = new(a.Position.X + random.Range(2f, a.Size.X - 6f), a.Position.Y + random.Range(0f, 5f));
                    Color brick = i % 3 == 0 ? new Color(0.55f, 0.28f, 0.22f) : new Color(0.66f, 0.63f, 0.56f);
                    layer.DrawRect(new Rect2(at, new Vector2(random.Range(2f, 5f), 2f)), brick);
                    layer.DrawRect(new Rect2(at + new Vector2(0f, 2f), new Vector2(3f, 1f)), new Color(0f, 0f, 0f, 0.3f));
                }

                break;
        }
    }

    private static Vector2 Scatter(Rect2 a, SeededRandom random)
    {
        float x = (random.Float() + random.Float()) / 2f;
        float y = (random.Float() + random.Float()) / 2f;
        return (a.Position + new Vector2(x * a.Size.X, y * a.Size.Y)).Floor();
    }

    // Three colors of chalk and lines that skip where the stick jumped: even white outlines read as stray boxes, not as a game.
    private static void HopSquare(CanvasItem layer, Rect2 square, int number)
    {
        Color chalk = (number % 3) switch
        {
            0 => new Color(0.62f, 0.82f, 0.9f, 0.55f),
            1 => new Color(0.92f, 0.62f, 0.74f, 0.55f),
            _ => new Color(0.94f, 0.88f, 0.55f, 0.55f),
        };
        float size = square.Size.X;
        Vector2 at = square.Position;
        float gap = 2f + (number % 4);
        layer.DrawRect(new Rect2(at, new Vector2(gap, 1f)), chalk);
        layer.DrawRect(new Rect2(at + new Vector2(gap + 1f, 0f), new Vector2(size - gap - 1f, 1f)), chalk);
        layer.DrawRect(new Rect2(at + new Vector2(0f, size - 1f), new Vector2(size, 1f)), chalk);
        layer.DrawRect(new Rect2(at, new Vector2(1f, size)), chalk);
        layer.DrawRect(new Rect2(at + new Vector2(size - 1f, 0f), new Vector2(1f, size - gap)), chalk);
        layer.DrawRect(new Rect2(at + new Vector2((size / 2f) - 1f, (size / 2f) - 1f), new Vector2(2f, number % 2 == 0 ? 1f : 2f)), chalk);
    }

    private static void Dust(CanvasItem layer, Rect2 a, Color color, SeededRandom random, int grains)
    {
        for (int i = 0; i < grains; i++)
        {
            layer.DrawRect(new Rect2(Scatter(a, random), new Vector2(random.Chance(0.3f) ? 2f : 1f, 1f)), color);
        }
    }

    private static void Blob(CanvasItem layer, Rect2 a, Color color, SeededRandom random, int parts)
    {
        for (int i = 0; i < parts; i++)
        {
            float w = a.Size.X * random.Range(0.4f, 0.8f);
            float h = a.Size.Y * random.Range(0.35f, 0.7f);
            Vector2 center = a.Position + new Vector2((w / 2f) + (random.Float() * (a.Size.X - w)), (h / 2f) + (random.Float() * (a.Size.Y - h)));
            Vector2[] points = new Vector2[10];
            for (int p = 0; p < points.Length; p++)
            {
                float angle = p * Mathf.Tau / points.Length;
                points[p] = center + new Vector2(MathF.Cos(angle) * w / 2f, MathF.Sin(angle) * h / 2f);
            }

            layer.DrawColoredPolygon(points, color);
        }
    }
}
