namespace Markwardt.ZombieSurvival;

public static partial class EncounterPaint
{
    /// <summary>Paints a field triage tent seen from the front: a canvas tent with a red cross banner over a dark opening and two cots whose tags show how it went (yellow and red while the nurse waits, green and neat sheets once she has been helped, stripped cots and a torn flap once the crate was raided).</summary>
    public static PixelCanvas TriageTent(int seed, int way)
        => Cached($"triage:{seed % 3}:{way}", () =>
        {
            PixelCanvas canvas = new(104, 66);
            Color cloth = new(0.86f, 0.84f, 0.74f);
            canvas.Rect(4, 63, 96, 2, new Color(0f, 0f, 0f, 0.28f));
            canvas.Line(8, 32, 1, 61, ink.WithAlpha(0.6f));
            canvas.Line(96, 32, 103, 61, ink.WithAlpha(0.6f));
            canvas.Polygon([new Vector2I(8, 61), new Vector2I(8, 26), new Vector2I(52, 4), new Vector2I(96, 26), new Vector2I(96, 61)], cloth);
            canvas.Polygon([new Vector2I(52, 4), new Vector2I(96, 26), new Vector2I(96, 32), new Vector2I(52, 10)], cloth.Darkened(0.12f));
            canvas.Line(8, 26, 52, 4, ink, 1);
            canvas.Line(52, 4, 96, 26, ink, 1);
            canvas.Line(8, 26, 8, 61, ink, 1);
            canvas.Line(96, 26, 96, 61, ink, 1);
            canvas.Polygon([new Vector2I(24, 61), new Vector2I(24, 33), new Vector2I(52, 19), new Vector2I(80, 33), new Vector2I(80, 61)], new Color(0.1f, 0.09f, 0.11f));
            canvas.Rect(46, 9, 12, 12, new Color(0.96f, 0.95f, 0.92f));
            canvas.Frame(46, 9, 12, 12, ink.WithAlpha(0.7f));
            canvas.Rect(50, 11, 4, 8, new Color(0.8f, 0.14f, 0.12f));
            canvas.Rect(48, 13, 8, 4, new Color(0.8f, 0.14f, 0.12f));
            if (way == 2)
            {
                canvas.Polygon([new Vector2I(24, 33), new Vector2I(36, 33), new Vector2I(30, 61), new Vector2I(24, 61)], cloth.Darkened(0.2f));
                canvas.Polygon([new Vector2I(80, 33), new Vector2I(70, 38), new Vector2I(76, 61), new Vector2I(80, 61)], cloth.Darkened(0.25f));
                canvas.Line(36, 33, 42, 46, ink.WithAlpha(0.7f), 1);
            }
            else
            {
                canvas.Polygon([new Vector2I(24, 61), new Vector2I(24, 33), new Vector2I(31, 29), new Vector2I(31, 61)], cloth.Darkened(0.2f));
                canvas.Polygon([new Vector2I(80, 61), new Vector2I(80, 33), new Vector2I(73, 29), new Vector2I(73, 61)], cloth.Darkened(0.2f));
            }

            Color sheet = way == 2 ? new Color(0.5f, 0.5f, 0.52f) : new Color(0.84f, 0.86f, 0.9f);
            Color[] tag = way == 1 ? [new Color(0.3f, 0.82f, 0.38f), new Color(0.3f, 0.82f, 0.38f)] : way == 2 ? [new Color(0.8f, 0.15f, 0.12f), new Color(0.8f, 0.15f, 0.12f)] : [new Color(0.95f, 0.78f, 0.2f), new Color(0.8f, 0.15f, 0.12f)];
            for (int cot = 0; cot < 2; cot++)
            {
                int x = 34 + (cot * 22);
                canvas.Rect(x, 52, 2, 9, steel.Darkened(0.4f));
                canvas.Rect(x + 14, 52, 2, 9, steel.Darkened(0.4f));
                canvas.Rect(x - 1, 48, 18, 5, way == 2 ? steel.Darkened(0.3f) : sheet);
                canvas.Frame(x - 1, 48, 18, 5, ink.WithAlpha(0.7f));
                if (way != 2)
                {
                    canvas.Rect(x - 1, 46, 6, 3, new Color(0.9f, 0.88f, 0.82f));
                    canvas.Rect(x + 6, 46, 10, 2, way == 1 ? new Color(0.62f, 0.72f, 0.6f) : new Color(0.72f, 0.66f, 0.62f));
                }

                canvas.Rect(x + 7, 41, 3, 5, tag[cot]);
                canvas.Frame(x + 7, 41, 3, 5, ink.WithAlpha(0.6f));
            }

            canvas.Rect(14, 52, 4, 6, new Color(0.9f, 0.7f, 0.2f));
            canvas.Rect(15, 50, 2, 2, new Color(1f, 0.9f, 0.5f));
            return canvas;
        });

    /// <summary>Paints the supply crate at the back of a triage tent: a pale box with a red cross, its lid thrown back and its inside bare once it has been raided.</summary>
    public static PixelCanvas SupplyCrate(bool raided)
        => Cached($"supplycrate:{raided}", () =>
        {
            PixelCanvas canvas = new(30, 26);
            Color box = new(0.84f, 0.84f, 0.8f);
            canvas.Rect(2, 23, 26, 2, new Color(0f, 0f, 0f, 0.28f));
            canvas.Bevel(2, 10, 26, 14, box);
            canvas.Frame(2, 10, 26, 14, ink);
            if (raided)
            {
                canvas.Polygon([new Vector2I(2, 10), new Vector2I(28, 10), new Vector2I(30, 2), new Vector2I(6, 1)], box.Darkened(0.15f));
                canvas.Rect(5, 11, 20, 4, new Color(0.08f, 0.08f, 0.1f));
                canvas.Rect(8, 18, 6, 1, new Color(0.9f, 0.9f, 0.9f));
                canvas.Set(22, 21, new Color(0.8f, 0.14f, 0.12f));
            }
            else
            {
                canvas.Rect(2, 10, 26, 3, box.Lightened(0.08f));
                canvas.Rect(13, 14, 4, 8, new Color(0.8f, 0.14f, 0.12f));
                canvas.Rect(10, 16, 10, 4, new Color(0.8f, 0.14f, 0.12f));
            }

            return canvas;
        });

    /// <summary>Paints a brick wall with a high window, a pulley bracket and a basket on a rope: waiting at the foot of the wall with a card against it, hauled up to the window where a hand takes hold of it, back down with a cloth bundle, and empty again.</summary>
    public static PixelCanvas RopeBasket(int seed, int stage)
        => Cached($"ropebasket:{seed % 3}:{stage}", () =>
        {
            PixelCanvas canvas = new(52, 92);
            Color brick = new[] { new Color(0.55f, 0.34f, 0.28f), new Color(0.5f, 0.45f, 0.4f), new Color(0.58f, 0.46f, 0.34f) }[Math.Abs(seed) % 3];
            canvas.Rect(6, 89, 40, 2, new Color(0f, 0f, 0f, 0.28f));
            canvas.Bevel(6, 2, 40, 86, brick);
            canvas.Frame(6, 2, 40, 86, ink);
            for (int row = 0; row < 21; row++)
            {
                canvas.Rect(7, 5 + (row * 4), 38, 1, brick.Darkened(0.22f));
                for (int col = 0; col < 5; col++)
                {
                    canvas.Rect(8 + (col * 8) + (row % 2 == 0 ? 0 : 4), 5 + (row * 4), 1, 4, brick.Darkened(0.18f));
                }
            }

            canvas.Rect(3, 0, 46, 4, new Color(0.24f, 0.22f, 0.24f));
            canvas.Rect(3, 0, 46, 1, new Color(0.4f, 0.38f, 0.4f));
            canvas.Rect(8, 4, 3, 83, steel.Darkened(0.35f));
            canvas.Rect(8, 4, 1, 83, steel);
            canvas.Rect(15, 9, 22, 22, new Color(0.06f, 0.06f, 0.08f));
            canvas.Frame(15, 9, 22, 22, ink);
            canvas.Rect(13, 31, 26, 3, new Color(0.5f, 0.5f, 0.48f));
            canvas.Rect(24, 9, 1, 22, steel.Darkened(0.3f));
            canvas.Rect(24, 3, 14, 2, steel.Darkened(0.35f));
            canvas.Ellipse(34, 3, 6, 6, steel);
            Color rope = new(0.72f, 0.62f, 0.4f);
            int basketY = stage == 1 ? 38 : 80;
            canvas.Line(37, 8, 37, basketY, rope, 1);
            if (stage == 1)
            {
                canvas.Rect(23, 20, 5, 4, new Color(0.78f, 0.6f, 0.5f));
                canvas.Rect(21, 22, 3, 4, new Color(0.78f, 0.6f, 0.5f));
            }

            canvas.Line(37, basketY, 31, basketY + 4, rope, 1);
            canvas.Line(37, basketY, 43, basketY + 4, rope, 1);
            canvas.Rect(29, basketY + 4, 16, 8, new Color(0.55f, 0.4f, 0.22f));
            canvas.Frame(29, basketY + 4, 16, 8, ink.WithAlpha(0.8f));
            for (int i = 0; i < 4; i++)
            {
                canvas.Rect(31 + (i * 4), basketY + 4, 1, 8, new Color(0.4f, 0.28f, 0.15f));
            }

            if (stage == 0)
            {
                canvas.Rect(31, basketY + 1, 12, 3, new Color(0.9f, 0.88f, 0.8f));
            }

            if (stage == 2)
            {
                canvas.Rect(31, basketY - 3, 12, 7, new Color(0.8f, 0.72f, 0.55f));
                canvas.Frame(31, basketY - 3, 12, 7, ink.WithAlpha(0.7f));
                canvas.Rect(36, basketY - 3, 2, 7, new Color(0.35f, 0.5f, 0.3f));
                canvas.Rect(34, basketY - 5, 6, 2, new Color(0.35f, 0.5f, 0.3f));
            }

            canvas.Rect(8, 78, 11, 9, new Color(0.9f, 0.88f, 0.8f));
            canvas.Frame(8, 78, 11, 9, ink.WithAlpha(0.7f));
            canvas.Rect(10, 80, 7, 1, ink.WithAlpha(0.7f));
            canvas.Rect(10, 82, 6, 1, ink.WithAlpha(0.7f));
            canvas.Rect(10, 84, 7, 1, ink.WithAlpha(0.7f));
            return canvas;
        });

    /// <summary>Paints a drinks machine on short legs: lit with its cans behind the glass, with a can in its tray after a coin, or with the glass smashed, the cans gone, the lamp dark and a few spilled on the pavement.</summary>
    public static PixelCanvas VendingMachine(int seed, int way)
        => Cached($"vending:{seed % 3}:{way}", () =>
        {
            PixelCanvas canvas = new(38, 62);
            Color body = new[] { new Color(0.72f, 0.16f, 0.14f), new Color(0.18f, 0.34f, 0.66f), new Color(0.2f, 0.5f, 0.3f) }[Math.Abs(seed) % 3];
            canvas.Rect(3, 59, 32, 2, new Color(0f, 0f, 0f, 0.28f));
            canvas.Bevel(4, 3, 30, 54, body);
            canvas.Frame(4, 3, 30, 54, ink);
            canvas.Rect(6, 5, 26, 5, way == 2 ? body.Darkened(0.5f) : new Color(0.98f, 0.95f, 0.8f));
            canvas.Rect(9, 7, 20, 1, way == 2 ? ink.WithAlpha(0.5f) : body.Darkened(0.2f));
            canvas.Rect(6, 12, 17, 32, new Color(0.08f, 0.12f, 0.14f));
            canvas.Frame(6, 12, 17, 32, ink);
            Color[] cans = [new Color(0.85f, 0.2f, 0.18f), new Color(0.9f, 0.8f, 0.25f), new Color(0.3f, 0.6f, 0.85f), new Color(0.88f, 0.88f, 0.9f)];
            if (way != 2)
            {
                for (int row = 0; row < 4; row++)
                {
                    canvas.Rect(7, 18 + (row * 7), 15, 1, steel.Darkened(0.2f));
                    // The coin bought the lower rows empty.
                    for (int i = 0; i < 4 && (way != 1 || row < 2); i++)
                    {
                        canvas.Rect(8 + (i * 4), 13 + (row * 7), 3, 5, cans[(row + i + Math.Abs(seed)) % cans.Length]);
                    }
                }

                canvas.Rect(7, 13, 2, 30, new Color(1f, 1f, 1f, 0.12f));
            }
            else
            {
                canvas.Line(7, 14, 14, 24, new Color(0.7f, 0.8f, 0.85f), 1);
                canvas.Line(22, 14, 15, 30, new Color(0.7f, 0.8f, 0.85f), 1);
                canvas.Rect(7, 38, 15, 5, new Color(0.04f, 0.04f, 0.05f));
                canvas.Set(9, 41, cans[1]);
                for (int i = 0; i < 5; i++)
                {
                    canvas.Set(5 + (i * 4), 55 + (i % 2), new Color(0.75f, 0.85f, 0.9f));
                }
            }

            canvas.Rect(25, 13, 7, 14, body.Darkened(0.35f));
            canvas.Frame(25, 13, 7, 14, ink.WithAlpha(0.8f));
            canvas.Rect(27, 16, 3, 5, way == 2 ? new Color(0.1f, 0.1f, 0.1f) : way == 1 ? new Color(0.95f, 0.25f, 0.2f) : new Color(0.3f, 0.9f, 0.4f));
            canvas.Rect(26, 23, 5, 1, steel);
            canvas.Rect(26, 25, 2, 1, way == 2 ? new Color(0.1f, 0.1f, 0.1f) : new Color(0.95f, 0.8f, 0.3f));
            canvas.Rect(8, 46, 15, 8, new Color(0.07f, 0.07f, 0.08f));
            canvas.Frame(8, 46, 15, 8, ink);
            if (way == 1)
            {
                canvas.Rect(9, 48, 4, 5, cans[0]);
                canvas.Rect(9, 48, 4, 1, steel);
                canvas.Rect(15, 49, 6, 4, cans[2]);
                canvas.Rect(15, 49, 1, 4, steel);
            }

            canvas.Rect(7, 57, 3, 3, steel.Darkened(0.4f));
            canvas.Rect(28, 57, 3, 3, steel.Darkened(0.4f));
            if (way == 2)
            {
                canvas.Rect(30, 56, 4, 3, cans[2]);
                canvas.Rect(2, 56, 3, 3, cans[3]);
            }

            return canvas;
        });

    /// <summary>Paints a family sedan seen from the side with a bag on the roof: hood up and steaming while stalled, or hood shut with the fuel flap open, a hose hanging from it and a dark stain beneath once it has been siphoned.</summary>
    public static PixelCanvas StalledCar(int seed, int way)
        => Cached($"stalled:{seed % 4}:{way}", () =>
        {
            PixelCanvas canvas = new(96, 50);
            Color body = new[] { new Color(0.62f, 0.62f, 0.64f), new Color(0.22f, 0.36f, 0.5f), new Color(0.55f, 0.2f, 0.18f), new Color(0.76f, 0.72f, 0.5f) }[Math.Abs(seed) % 4];
            canvas.Rect(6, 46, 86, 3, new Color(0f, 0f, 0f, 0.28f));
            canvas.Bevel(4, 22, 88, 18, body);
            canvas.Frame(4, 22, 88, 18, ink);
            canvas.Polygon([new Vector2I(22, 22), new Vector2I(30, 8), new Vector2I(62, 8), new Vector2I(72, 22)], body.Lightened(0.04f));
            canvas.Line(22, 22, 30, 8, ink, 1);
            canvas.Line(30, 8, 62, 8, ink, 1);
            canvas.Line(62, 8, 72, 22, ink, 1);
            canvas.Polygon([new Vector2I(26, 22), new Vector2I(32, 11), new Vector2I(45, 11), new Vector2I(45, 22)], new Color(0.17f, 0.21f, 0.25f));
            canvas.Polygon([new Vector2I(48, 22), new Vector2I(48, 11), new Vector2I(61, 11), new Vector2I(68, 22)], new Color(0.17f, 0.21f, 0.25f));
            canvas.Rect(46, 11, 2, 11, ink);
            canvas.Rect(4, 28, 88, 2, body.Darkened(0.25f));
            canvas.Rect(32, 5, 26, 3, steel.Darkened(0.4f));
            canvas.Rect(34, 1, 10, 5, new Color(0.35f, 0.18f, 0.2f));
            canvas.Rect(46, 2, 9, 4, new Color(0.25f, 0.3f, 0.45f));
            foreach (int wheel in new[] { 22, 72 })
            {
                canvas.Ellipse(wheel - 9, 32, 18, 17, ink);
                canvas.Ellipse(wheel - 4, 37, 8, 8, steel);
            }

            canvas.Rect(88, 28, 5, 5, new Color(0.95f, 0.9f, 0.6f));
            canvas.Rect(3, 28, 3, 6, new Color(0.7f, 0.12f, 0.1f));
            if (way == 0)
            {
                canvas.Polygon([new Vector2I(70, 22), new Vector2I(92, 22), new Vector2I(90, 6), new Vector2I(74, 3)], body.Darkened(0.18f));
                canvas.Line(70, 22, 74, 3, ink, 1);
                canvas.Line(74, 3, 90, 6, ink, 1);
                canvas.Line(90, 6, 92, 22, ink, 1);
                canvas.Rect(76, 23, 14, 5, new Color(0.1f, 0.09f, 0.1f));
                for (int i = 0; i < 4; i++)
                {
                    canvas.Rect(77 + (i * 3), 20 - (i * 3 % 5), 2, 3, new Color(0.72f, 0.72f, 0.74f, 0.7f - (i * 0.1f)));
                }
            }
            else
            {
                canvas.Rect(8, 23, 6, 4, new Color(0.06f, 0.06f, 0.08f));
                canvas.Line(11, 25, 6, 42, new Color(0.18f, 0.4f, 0.22f), 1);
                canvas.Line(6, 42, 10, 47, new Color(0.18f, 0.4f, 0.22f), 1);
                canvas.Ellipse(2, 44, 22, 4, new Color(0.12f, 0.1f, 0.14f, 0.6f));
            }

            return canvas;
        });

    /// <summary>Paints two faint parallel strips of tyre marks across the pavement, left where a car was pushed clear and drove off.</summary>
    public static PixelCanvas TyreTracks(int seed)
        => Cached($"tracks:{seed % 3}", () =>
        {
            PixelCanvas canvas = new(100, 12);
            for (int x = 0; x < 100; x++)
            {
                float fade = 1f - (x / 130f);
                int wobble = (int)MathF.Round(MathF.Sin((x * 0.09f) + seed) * 1.2f);
                canvas.Set(x, 3 + wobble, new Color(0.04f, 0.03f, 0.04f, 0.8f * fade));
                canvas.Set(x, 8 + wobble, new Color(0.04f, 0.03f, 0.04f, 0.8f * fade));
                if (x % 4 == 0)
                {
                    canvas.Set(x, 4 + wobble, new Color(0.08f, 0.07f, 0.08f, 0.55f * fade));
                    canvas.Set(x, 9 + wobble, new Color(0.08f, 0.07f, 0.08f, 0.55f * fade));
                }
            }

            return canvas;
        });

    /// <summary>Paints a small wicker basket with a cloth over a loaf and a bottle, left by a family that drove off.</summary>
    public static PixelCanvas GiftBasket()
        => Cached("giftbasket", () =>
        {
            PixelCanvas canvas = new(22, 20);
            canvas.Rect(3, 17, 16, 2, new Color(0f, 0f, 0f, 0.28f));
            canvas.Rect(13, 2, 3, 8, new Color(0.3f, 0.55f, 0.4f));
            canvas.Rect(13, 1, 3, 2, new Color(0.7f, 0.65f, 0.5f));
            canvas.Ellipse(4, 5, 11, 7, new Color(0.78f, 0.6f, 0.34f));
            canvas.Rect(3, 9, 16, 8, new Color(0.62f, 0.44f, 0.24f));
            canvas.Frame(3, 9, 16, 8, ink.WithAlpha(0.8f));
            for (int i = 0; i < 4; i++)
            {
                canvas.Rect(5 + (i * 4), 9, 1, 8, new Color(0.45f, 0.3f, 0.16f));
            }

            canvas.Rect(3, 9, 16, 3, new Color(0.88f, 0.84f, 0.74f));
            canvas.Rect(3, 9, 5, 3, new Color(0.8f, 0.3f, 0.28f));
            return canvas;
        });

    /// <summary>Paints a pigeon coop on a handcart: wire front with a door, birds on the perch and eggs in a tray; the door open with two birds left and seed on the planks once it has been fed, or hanging with no birds and feathers around it once the eggs were taken.</summary>
    public static PixelCanvas PigeonLoft(int seed, int way)
        => Cached($"loft:{seed % 3}:{way}", () =>
        {
            PixelCanvas canvas = new(64, 58);
            Color wood = new Color(0.5f, 0.38f, 0.24f).Shadowed(Math.Abs(seed) % 3 * 0.05f);
            canvas.Rect(4, 55, 56, 2, new Color(0f, 0f, 0f, 0.28f));
            canvas.Polygon([new Vector2I(4, 14), new Vector2I(32, 5), new Vector2I(60, 14)], new Color(0.26f, 0.26f, 0.3f));
            canvas.Line(4, 14, 32, 5, ink, 1);
            canvas.Line(32, 5, 60, 14, ink, 1);
            canvas.Bevel(6, 14, 52, 28, wood);
            canvas.Frame(6, 14, 52, 28, ink);
            canvas.Rect(10, 18, 30, 20, new Color(0.1f, 0.09f, 0.1f));
            canvas.Rect(12, 28, 26, 1, wood.Lightened(0.15f));
            canvas.Rect(12, 20, 26, 1, wood.Lightened(0.15f));
            Color bird = new(0.58f, 0.6f, 0.66f);
            int birds = way == 0 ? 6 : way == 1 ? 2 : 0;
            for (int i = 0; i < birds; i++)
            {
                int x = 13 + (i % 3 * 8);
                int y = i < 3 ? 22 : 31;
                Color feather = i % 2 == 0 ? bird : bird.Darkened(0.22f);
                canvas.Ellipse(x, y, 7, 5, feather);
                canvas.Line(x, y + 1, x - 2, y + 4, feather.Darkened(0.2f), 1);
                canvas.Rect(x + 4, y - 3, 3, 3, feather.Lightened(0.22f));
                canvas.Set(x + 5, y - 2, ink);
                canvas.Set(x + 7, y - 1, new Color(0.95f, 0.62f, 0.18f));
                canvas.Rect(x + 4, y, 2, 1, new Color(0.35f, 0.7f, 0.55f));
                canvas.Set(x + 2, y + 5, new Color(0.9f, 0.45f, 0.4f));
                canvas.Set(x + 4, y + 5, new Color(0.9f, 0.45f, 0.4f));
            }

            canvas.Rect(42, 20, 14, 18, new Color(0.18f, 0.16f, 0.14f));
            if (way == 0)
            {
                canvas.Rect(42, 20, 14, 18, wood.Lightened(0.05f));
                canvas.Frame(42, 20, 14, 18, ink);
                canvas.Rect(48, 28, 3, 3, new Color(0.9f, 0.8f, 0.3f));
                canvas.Rect(8, 36, 2, 2, new Color(0.94f, 0.9f, 0.8f));
                canvas.Rect(12, 36, 2, 2, new Color(0.94f, 0.9f, 0.8f));
                canvas.Rect(16, 36, 2, 2, new Color(0.94f, 0.9f, 0.8f));
            }
            else if (way == 1)
            {
                canvas.Polygon([new Vector2I(56, 20), new Vector2I(63, 24), new Vector2I(63, 40), new Vector2I(56, 38)], wood.Lightened(0.05f));
                canvas.Line(56, 20, 63, 24, ink, 1);
                canvas.Line(63, 24, 63, 40, ink, 1);
                for (int i = 0; i < 9; i++)
                {
                    canvas.Set(14 + (i * 5 % 40), 54 + (i % 2), new Color(0.9f, 0.8f, 0.4f));
                }

                canvas.Rect(8, 36, 2, 2, new Color(0.94f, 0.9f, 0.8f));
            }
            else
            {
                canvas.Polygon([new Vector2I(42, 20), new Vector2I(48, 24), new Vector2I(46, 44), new Vector2I(42, 38)], wood.Lightened(0.05f));
                canvas.Line(42, 20, 48, 24, ink, 1);
                for (int i = 0; i < 8; i++)
                {
                    canvas.Rect(8 + (i * 7 % 50), 52 + (i % 3), 3, 1, new Color(0.9f, 0.9f, 0.92f));
                }
            }

            canvas.Rect(8, 40, 3, 15, steel.Darkened(0.4f));
            canvas.Rect(52, 40, 3, 15, steel.Darkened(0.4f));
            canvas.Ellipse(6, 42, 14, 13, ink);
            canvas.Ellipse(10, 46, 6, 6, wood.Darkened(0.2f));
            canvas.Line(58, 36, 63, 50, wood.Darkened(0.3f), 2);
            return canvas;
        });

    /// <summary>Paints a tarp strung between two poles that funnels rain through a spout into jugs of clear water; with fewer jugs as they are taken and a sagging, dry tarp once all are gone.</summary>
    public static PixelCanvas RainCatcher(int seed, int jugs)
        => Cached($"rain:{seed % 3}:{jugs}", () =>
        {
            PixelCanvas canvas = new(84, 62);
            Color tarp = new[] { new Color(0.22f, 0.42f, 0.62f), new Color(0.4f, 0.5f, 0.3f), new Color(0.55f, 0.55f, 0.58f) }[Math.Abs(seed) % 3];
            canvas.Rect(8, 59, 68, 2, new Color(0f, 0f, 0f, 0.28f));
            canvas.Rect(7, 8, 3, 52, Wood());
            canvas.Rect(73, 8, 3, 52, Wood());
            canvas.Polygon([new Vector2I(8, 10), new Vector2I(75, 10), new Vector2I(75, 18), new Vector2I(48, 31), new Vector2I(36, 31), new Vector2I(8, 18)], jugs == 0 ? tarp.Darkened(0.12f) : tarp);
            canvas.Line(8, 10, 75, 10, ink, 1);
            canvas.Line(8, 18, 36, 31, ink.WithAlpha(0.7f), 1);
            canvas.Line(75, 18, 48, 31, ink.WithAlpha(0.7f), 1);
            canvas.Line(20, 11, 38, 29, tarp.Darkened(0.2f), 1);
            canvas.Line(60, 11, 46, 29, tarp.Darkened(0.2f), 1);
            canvas.Rect(40, 31, 4, 5, steel);
            if (jugs > 0)
            {
                canvas.Set(42, 37, new Color(0.7f, 0.85f, 1f));
                canvas.Set(42, 40, new Color(0.7f, 0.85f, 1f));
            }

            for (int i = 0; i < jugs; i++)
            {
                int x = jugs == 3 ? 22 + (i * 18) : 30 + (i * 20);
                canvas.Bevel(x, 38, 12, 20, new Color(0.75f, 0.85f, 0.9f, 0.9f));
                canvas.Frame(x, 38, 12, 20, ink.WithAlpha(0.8f));
                canvas.Rect(x + 3, 35, 6, 4, new Color(0.9f, 0.9f, 0.9f));
                canvas.Rect(x + 1, 44, 10, 13, new Color(0.35f, 0.62f, 0.85f));
                canvas.Rect(x + 2, 40, 2, 15, new Color(1f, 1f, 1f, 0.3f));
            }

            if (jugs == 0)
            {
                canvas.Ellipse(26, 52, 30, 5, new Color(0.15f, 0.14f, 0.16f, 0.5f));
            }

            return canvas;

            static Color Wood()
                => new(0.42f, 0.3f, 0.2f);
        });

    /// <summary>Paints a bicycle on a stand with its rear wheel against a dynamo, wired to a battery crate with four lamps and a bulb on a post: dark, half lit, full, or dark again with the crate empty and its lid open.</summary>
    public static PixelCanvas PedalCharger(int seed, int level)
        => Cached($"pedal:{seed % 3}:{level}", () =>
        {
            PixelCanvas canvas = new(78, 56);
            Color frame = new[] { new Color(0.7f, 0.2f, 0.18f), new Color(0.2f, 0.4f, 0.55f), new Color(0.3f, 0.45f, 0.3f) }[Math.Abs(seed) % 3];
            canvas.Rect(4, 53, 70, 2, new Color(0f, 0f, 0f, 0.28f));
            foreach (int wheel in new[] { 14, 44 })
            {
                canvas.Ellipse(wheel - 11, 28, 22, 22, ink);
                canvas.Ellipse(wheel - 8, 31, 16, 16, steel.Lightened(0.1f));
                canvas.Ellipse(wheel - 6, 33, 12, 12, new Color(0.18f, 0.2f, 0.22f));
                for (int s = 0; s < 4; s++)
                {
                    float angle = s * MathF.PI / 4f;
                    canvas.Line(wheel, 39, wheel + (int)(MathF.Cos(angle) * 8), 39 + (int)(MathF.Sin(angle) * 8), steel.Lightened(0.15f), 1);
                    canvas.Line(wheel, 39, wheel - (int)(MathF.Cos(angle) * 8), 39 - (int)(MathF.Sin(angle) * 8), steel.Lightened(0.15f), 1);
                }
            }

            canvas.Line(14, 39, 26, 22, frame, 2);
            canvas.Line(26, 22, 44, 22, frame, 2);
            canvas.Line(26, 22, 30, 39, frame, 2);
            canvas.Line(30, 39, 14, 39, frame, 2);
            canvas.Line(44, 22, 44, 39, frame, 2);
            canvas.Line(44, 22, 40, 16, steel, 2);
            canvas.Rect(36, 14, 9, 2, ink);
            canvas.Rect(20, 18, 11, 3, ink);
            canvas.Line(26, 22, 24, 19, steel, 1);
            canvas.Rect(2, 36, 7, 7, steel.Darkened(0.35f));
            canvas.Frame(2, 36, 7, 7, ink);
            canvas.Rect(0, 49, 28, 3, steel.Darkened(0.4f));
            canvas.Rect(30, 49, 24, 3, steel.Darkened(0.4f));
            canvas.Line(5, 43, 5, 51, ink.WithAlpha(0.9f), 1);
            canvas.Line(5, 51, 60, 51, ink.WithAlpha(0.9f), 1);
            Color wood = new(0.5f, 0.36f, 0.22f);
            canvas.Bevel(56, 30, 20, 21, wood);
            canvas.Frame(56, 30, 20, 21, ink);
            if (level == 3)
            {
                canvas.Rect(58, 32, 16, 4, new Color(0.08f, 0.08f, 0.1f));
            }

            for (int i = 0; i < 4; i++)
            {
                bool lit = level == 2 || (level == 1 && i < 2);
                Color lamp = lit ? (level == 2 ? new Color(0.4f, 0.95f, 0.4f) : new Color(0.98f, 0.75f, 0.2f)) : new Color(0.3f, 0.1f, 0.1f);
                canvas.Rect(58 + (i * 4), 40, 3, 6, lamp);
                canvas.Frame(58 + (i * 4), 40, 3, 6, ink.WithAlpha(0.6f));
            }

            canvas.Rect(66, 4, 2, 26, steel.Darkened(0.4f));
            canvas.Ellipse(62, 0, 10, 8, level is 1 or 2 ? new Color(1f, 0.92f, 0.6f) : new Color(0.3f, 0.3f, 0.3f));
            canvas.Line(60, 38, 66, 30, ink.WithAlpha(0.8f), 1);
            return canvas;
        });

    /// <summary>Paints a flooded landing: planks on posts with a coil of rope and a lantern, water beside it, and a skiff tied up with an oar, loaded with crates and loose on its rope, or gone leaving the rope trailing in the water.</summary>
    public static PixelCanvas FerryDock(int seed, int stage)
        => Cached($"ferry:{seed % 3}:{stage}", () =>
        {
            PixelCanvas canvas = new(120, 66);
            Color plank = new(0.46f, 0.34f, 0.22f);
            Color water = new(0.2f, 0.32f, 0.42f, 0.9f);
            canvas.Ellipse(40, 40, 80, 24, water);
            canvas.Ellipse(46, 44, 68, 16, new Color(0.26f, 0.4f, 0.5f, 0.8f));
            for (int i = 0; i < 6; i++)
            {
                canvas.Rect(54 + (i * 10) + (seed % 3), 46 + (i % 3 * 5), 6, 1, new Color(0.7f, 0.85f, 0.9f, 0.4f));
            }

            canvas.Polygon([new Vector2I(4, 48), new Vector2I(62, 48), new Vector2I(58, 64), new Vector2I(0, 64)], plank);
            canvas.Line(4, 48, 62, 48, ink, 1);
            canvas.Line(0, 64, 58, 64, ink, 1);
            for (int i = 1; i < 7; i++)
            {
                canvas.Line(4 + (i * 8), 49, i * 8, 63, plank.Darkened(0.35f), 1);
            }

            foreach (int post in new[] { 8, 54 })
            {
                canvas.Rect(post, 28, 5, 24, plank.Darkened(0.25f));
                canvas.Frame(post, 28, 5, 24, ink.WithAlpha(0.8f));
                canvas.Rect(post - 1, 28, 7, 2, plank.Lightened(0.1f));
            }

            canvas.Ellipse(24, 53, 12, 6, new Color(0.7f, 0.62f, 0.4f));
            canvas.Ellipse(27, 55, 6, 3, plank.Darkened(0.2f));
            canvas.Rect(15, 40, 5, 8, new Color(0.2f, 0.2f, 0.22f));
            canvas.Rect(16, 42, 3, 4, new Color(1f, 0.78f, 0.3f));
            if (stage == 2)
            {
                canvas.Line(57, 32, 60, 50, new Color(0.7f, 0.62f, 0.4f), 1);
                canvas.Line(60, 50, 70, 54, new Color(0.7f, 0.62f, 0.4f), 1);
                canvas.Rect(38, 56, 6, 3, new Color(0.3f, 0.2f, 0.18f));
                return canvas;
            }

            int shift = stage == 1 ? 10 : 0;
            Color hull = new(0.36f, 0.3f, 0.26f);
            canvas.Polygon([new Vector2I(58 + shift, 38), new Vector2I(112 + shift, 38), new Vector2I(104 + shift, 52), new Vector2I(66 + shift, 52)], hull);
            canvas.Line(58 + shift, 38, 112 + shift, 38, ink, 1);
            canvas.Line(58 + shift, 38, 66 + shift, 52, ink, 1);
            canvas.Line(112 + shift, 38, 104 + shift, 52, ink, 1);
            canvas.Line(66 + shift, 52, 104 + shift, 52, ink, 1);
            canvas.Rect(62 + shift, 40, 46, 2, hull.Lightened(0.2f));
            canvas.Rect(84 + shift, 20, 2, 18, steel.Darkened(0.2f));
            if (stage == 1)
            {
                canvas.Bevel(66 + shift, 28, 14, 10, Wood2());
                canvas.Frame(66 + shift, 28, 14, 10, ink);
                canvas.Bevel(94 + shift, 30, 12, 8, Wood2().Darkened(0.1f));
                canvas.Frame(94 + shift, 30, 12, 8, ink);
                canvas.Line(57, 32, 58 + shift, 38, new Color(0.7f, 0.62f, 0.4f), 1);
            }
            else
            {
                canvas.Line(57, 32, 60, 38, new Color(0.7f, 0.62f, 0.4f), 1);
                canvas.Line(70, 36, 100, 30, steel.Darkened(0.2f), 1);
                canvas.Rect(98, 29, 6, 2, Wood2());
            }

            return canvas;

            static Color Wood2()
                => new(0.6f, 0.45f, 0.26f);
        });

    /// <summary>Paints a decontamination arch with hazard striped legs, pipes and nozzles, a lamp on top and a tank with a hose coil beside it: dry with a red lamp, spraying with an amber lamp and a darkened floor, or dripping with a green lamp and a wet shine.</summary>
    public static PixelCanvas DisinfectionArch(int seed, int stage)
        => Cached($"arch:{seed % 3}:{stage}", () =>
        {
            PixelCanvas canvas = new(104, 68);
            canvas.Rect(4, 65, 96, 2, new Color(0f, 0f, 0f, 0.28f));
            if (stage >= 1)
            {
                canvas.Ellipse(36, 58, 62, 8, new Color(0.08f, 0.1f, 0.14f, stage == 1 ? 0.55f : 0.4f));
            }

            if (stage == 2)
            {
                canvas.Rect(46, 61, 18, 1, new Color(0.7f, 0.85f, 0.95f, 0.6f));
            }

            Color yellow = new(0.92f, 0.78f, 0.15f);
            foreach (int leg in new[] { 38, 82 })
            {
                canvas.Rect(leg, 8, 8, 56, yellow);
                for (int i = 0; i < 12; i++)
                {
                    canvas.Line(leg, 12 + (i * 5), leg + 7, 8 + (i * 5), ink, 1);
                }

                canvas.Frame(leg, 8, 8, 56, ink);
            }

            canvas.Bevel(36, 4, 54, 10, steel.Darkened(0.1f));
            canvas.Frame(36, 4, 54, 10, ink);
            for (int i = 0; i < 6; i++)
            {
                canvas.Rect(48 + (i * 7), 14, 2, 4, steel.Darkened(0.4f));
                canvas.Rect(47 + (i * 7), 18, 4, 2, steel);
            }

            canvas.Rect(40, 20, 4, 2, steel);
            canvas.Rect(84, 20, 4, 2, steel);
            Color lamp = stage == 0 ? new Color(0.9f, 0.15f, 0.12f) : stage == 1 ? new Color(0.98f, 0.7f, 0.15f) : new Color(0.3f, 0.9f, 0.4f);
            canvas.Rect(58, 0, 10, 5, ink);
            canvas.Rect(59, 1, 8, 3, lamp);
            canvas.Bevel(4, 36, 24, 28, new Color(0.25f, 0.4f, 0.55f));
            canvas.Frame(4, 36, 24, 28, ink);
            canvas.Rect(4, 44, 24, 2, ink.WithAlpha(0.6f));
            canvas.Rect(4, 56, 24, 2, ink.WithAlpha(0.6f));
            canvas.Rect(14, 32, 4, 4, steel);
            canvas.Ellipse(8, 48, 14, 10, new Color(0.15f, 0.2f, 0.22f));
            canvas.Line(28, 46, 36, 20, new Color(0.1f, 0.1f, 0.12f), 2);
            canvas.Line(36, 20, 40, 21, new Color(0.1f, 0.1f, 0.12f), 2);
            return canvas;
        });

    /// <summary>Paints a postman's two wheeled handcart with a grey blue box, a horn badge and a stack of letters tied with string and brown parcels; the bundle gone once taken, or the cart tipped with the parcels torn open and wrapping paper and loose letters on the stones.</summary>
    public static PixelCanvas PostalCart(int seed, int way)
        => Cached($"postal:{seed % 3}:{way}", () =>
        {
            PixelCanvas canvas = new(72, 50);
            Color box = new(0.3f, 0.4f, 0.55f);
            int tilt = way == 2 ? 3 : 0;
            canvas.Rect(6, 47, 58, 2, new Color(0f, 0f, 0f, 0.28f));
            canvas.Bevel(10, 20 + tilt, 44, 18, box);
            canvas.Frame(10, 20 + tilt, 44, 18, ink);
            canvas.Rect(10, 24 + tilt, 44, 2, box.Darkened(0.3f));
            canvas.Rect(26, 28 + tilt, 12, 6, new Color(0.92f, 0.78f, 0.2f));
            canvas.Rect(30, 29 + tilt, 4, 2, ink);
            canvas.Line(54, 26 + tilt, 70, 40, Wood3(), 2);
            canvas.Line(54, 32 + tilt, 70, 42, Wood3(), 1);
            canvas.Ellipse(20, 32 + tilt, 16, 16, ink);
            canvas.Ellipse(24, 36 + tilt, 8, 8, steel);
            Color paper = new(0.92f, 0.9f, 0.82f);
            Color brown = new(0.6f, 0.46f, 0.3f);
            if (way != 2)
            {
                canvas.Rect(34, 12, 14, 9, brown);
                canvas.Frame(34, 12, 14, 9, ink.WithAlpha(0.7f));
                canvas.Line(34, 16, 47, 16, ink.WithAlpha(0.5f), 1);
                canvas.Rect(14, 14, 16, 7, brown.Darkened(0.1f));
                canvas.Frame(14, 14, 16, 7, ink.WithAlpha(0.7f));
            }
            else
            {
                canvas.Rect(34, 16 + tilt, 14, 5, brown);
                canvas.Polygon([new Vector2I(34, 16 + tilt), new Vector2I(48, 16 + tilt), new Vector2I(50, 12), new Vector2I(36, 11)], brown.Lightened(0.1f));
                for (int i = 0; i < 11; i++)
                {
                    int x = 2 + (i * 17 % 62);
                    canvas.Rect(x, 41 + (i % 4 * 2), 7, 4, i % 3 == 0 ? brown.Lightened(0.15f) : paper);
                    canvas.Frame(x, 41 + (i % 4 * 2), 7, 4, ink.WithAlpha(0.5f));
                }

                canvas.Rect(56, 34, 10, 8, brown);
                canvas.Frame(56, 34, 10, 8, ink.WithAlpha(0.7f));
                canvas.Line(56, 34, 62, 30, brown.Lightened(0.2f), 2);
            }

            if (way == 0)
            {
                canvas.Rect(16, 6, 18, 8, paper);
                canvas.Frame(16, 6, 18, 8, ink.WithAlpha(0.7f));
                canvas.Rect(16, 9, 18, 1, new Color(0.7f, 0.6f, 0.4f));
                canvas.Rect(24, 6, 1, 8, new Color(0.7f, 0.6f, 0.4f));
                canvas.Rect(18, 8, 6, 1, new Color(0.8f, 0.2f, 0.2f));
            }

            return canvas;

            static Color Wood3()
                => new(0.42f, 0.3f, 0.2f);
        });
}
