namespace Markwardt.ZombieSurvival;

public static partial class EncounterPaint
{
    private static readonly Dictionary<string, PixelCanvas> twelfthCache = [];

    private static readonly Color[] keypadColors = [new Color(0.85f, 0.2f, 0.18f), new Color(0.3f, 0.78f, 0.35f), new Color(0.3f, 0.5f, 0.92f)];

    // The painted pieces of the twelfth round are kept by key, bounded, since the rules draw a picture again whenever a piece of the encounter is asked for.
    private static PixelCanvas Cached(string key, Func<PixelCanvas> paint)
    {
        lock (twelfthCache)
        {
            if (twelfthCache.TryGetValue(key, out PixelCanvas? found))
            {
                return found;
            }

            if (twelfthCache.Count > 160)
            {
                twelfthCache.Clear();
            }

            return twelfthCache[key] = paint();
        }
    }

    /// <summary>Paints a grey city bus seen from the side with an evacuation board over the windscreen, bags piled in its windows and on the roof rack, and its folding door jammed shut or forced open.</summary>
    public static PixelCanvas RefugeeBus(int seed, bool forced)
        => Cached($"refbus:{seed % 4}:{forced}", () =>
        {
            PixelCanvas canvas = new(124, 56);
            Color body = new(0.55f, 0.58f, 0.6f);
            canvas.Rect(4, 52, 116, 3, new Color(0f, 0f, 0f, 0.28f));
            canvas.Bevel(2, 12, 120, 34, body);
            canvas.Frame(2, 12, 120, 34, ink);
            canvas.Rect(2, 36, 120, 3, new Color(0.2f, 0.34f, 0.5f));
            canvas.Rect(2, 44, 120, 3, steel.Darkened(0.4f));
            canvas.Rect(30, 4, 66, 8, new Color(0.62f, 0.6f, 0.56f));
            canvas.Frame(30, 4, 66, 8, ink);
            Color[] cases = [rust, new Color(0.25f, 0.3f, 0.45f), new Color(0.45f, 0.42f, 0.2f), new Color(0.35f, 0.18f, 0.2f)];
            for (int i = 0; i < 5; i++)
            {
                canvas.Rect(33 + (i * 12), 1 + ((seed + i) % 3 == 0 ? 0 : 2), 10, 7 - ((seed + i) % 3 == 0 ? 0 : 2), cases[(Math.Abs(seed) + i) % cases.Length]);
                canvas.Frame(33 + (i * 12), 1 + ((seed + i) % 3 == 0 ? 0 : 2), 10, 7 - ((seed + i) % 3 == 0 ? 0 : 2), ink.WithAlpha(0.7f));
            }

            for (int i = 0; i < 7; i++)
            {
                int x = 24 + (i * 13);
                canvas.Rect(x, 16, 11, 11, new Color(0.17f, 0.21f, 0.25f));
                canvas.Frame(x, 16, 11, 11, ink);
                if ((seed + i) % 2 == 0)
                {
                    canvas.Rect(x + 1, 19, 9, 8, cases[(Math.Abs(seed) + i + 1) % cases.Length].Darkened(0.2f));
                }
                else
                {
                    canvas.Rect(x + 3, 19, 4, 4, new Color(0.7f, 0.55f, 0.45f));
                    canvas.Rect(x + 2, 23, 6, 4, new Color(0.3f, 0.3f, 0.34f));
                }
            }

            canvas.Rect(100, 14, 20, 14, new Color(0.18f, 0.22f, 0.27f));
            canvas.Frame(100, 14, 20, 14, ink);
            canvas.Rect(102, 16, 14, 3, new Color(0.9f, 0.55f, 0.12f));
            canvas.Rect(4, 14, 16, 30, new Color(0.14f, 0.16f, 0.2f));
            canvas.Frame(4, 14, 16, 30, ink);
            if (forced)
            {
                canvas.Rect(6, 16, 5, 26, new Color(0.07f, 0.07f, 0.09f));
                canvas.Line(11, 16, 17, 22, steel, 2);
                canvas.Line(11, 42, 17, 36, steel, 2);
            }
            else
            {
                for (int i = 0; i < 4; i++)
                {
                    canvas.Rect(6 + (i * 3), 16, 2, 26, steel.Darkened(0.2f));
                }

                canvas.Rect(4, 28, 16, 2, rust);
            }

            foreach (int wheel in new[] { 26, 98 })
            {
                canvas.Ellipse(wheel - 8, 40, 16, 14, ink);
                canvas.Ellipse(wheel - 3, 45, 6, 5, steel);
            }

            canvas.Rect(116, 40, 6, 3, new Color(0.95f, 0.9f, 0.6f));
            return canvas;
        });

    /// <summary>Paints the locked crate of a keypad drop: olive steel with a lamp for each button already pressed in the right order, and its lid up once it is open.</summary>
    public static PixelCanvas KeypadCrate(int steps, bool opened)
        => Cached($"keycrate:{steps}:{opened}", () =>
        {
            PixelCanvas canvas = new(46, 38);
            Color olive = new(0.34f, 0.38f, 0.24f);
            canvas.Rect(2, 35, 42, 2, new Color(0f, 0f, 0f, 0.3f));
            canvas.Bevel(2, 14, 42, 21, olive);
            canvas.Frame(2, 14, 42, 21, ink);
            canvas.Rect(2, 22, 42, 2, olive.Darkened(0.3f));
            for (int i = 0; i < 4; i++)
            {
                canvas.Rect(4 + (i * 11), 16, 2, 17, olive.Darkened(0.35f));
            }

            if (opened)
            {
                canvas.Rect(4, 2, 38, 12, olive.Lightened(0.05f));
                canvas.Frame(4, 2, 38, 12, ink);
                canvas.Rect(6, 14, 34, 3, new Color(0.08f, 0.08f, 0.1f));
            }
            else
            {
                canvas.Rect(4, 14, 38, 3, olive.Lightened(0.1f));
            }

            canvas.Rect(15, 24, 16, 8, steel.Darkened(0.4f));
            canvas.Frame(15, 24, 16, 8, ink);
            for (int i = 0; i < 3; i++)
            {
                bool lit = opened || i < steps;
                canvas.Rect(17 + (i * 5), 27, 3, 3, lit ? new Color(0.35f, 0.95f, 0.4f) : new Color(0.55f, 0.12f, 0.1f));
            }

            canvas.Rect(0, 12, 2, 3, steel);
            return canvas;
        });

    /// <summary>Paints a stand with one big colored button, lit once it has been pressed in its turn.</summary>
    public static PixelCanvas KeypadButton(int color, bool lit)
        => Cached($"keybtn:{color}:{lit}", () =>
        {
            PixelCanvas canvas = new(18, 30);
            Color cap = keypadColors[color % keypadColors.Length];
            canvas.Rect(8, 12, 3, 16, steel.Darkened(0.4f));
            canvas.Rect(3, 26, 13, 3, steel.Darkened(0.45f));
            canvas.Bevel(2, 4, 15, 10, steel.Darkened(0.3f));
            canvas.Frame(2, 4, 15, 10, ink);
            canvas.Ellipse(4, 1, 11, 9, lit ? cap.Lightened(0.25f) : cap.Darkened(0.35f));
            canvas.Rect(7, 3, 3, 1, new Color(1f, 1f, 1f, lit ? 0.7f : 0.25f));
            return canvas;
        });

    /// <summary>Paints the stenciled plate that shows the order of the three buttons as three colored squares, so a player reads the code in the street.</summary>
    public static PixelCanvas KeypadPlate(IReadOnlyList<int> order)
        => Cached($"keyplate:{string.Join(string.Empty, order)}", () =>
        {
            PixelCanvas canvas = new(30, 40);
            canvas.Rect(13, 20, 3, 18, steel.Darkened(0.4f));
            canvas.Bevel(1, 2, 28, 20, new Color(0.9f, 0.86f, 0.7f));
            canvas.Frame(1, 2, 28, 20, ink);
            for (int i = 0; i < order.Count; i++)
            {
                canvas.Rect(4 + (i * 8), 7, 6, 6, keypadColors[order[i] % keypadColors.Length]);
                canvas.Frame(4 + (i * 8), 7, 6, 6, ink);
            }

            canvas.Rect(4, 16, 22, 1, ink.WithAlpha(0.6f));
            canvas.Rect(0, 38, 30, 1, new Color(0f, 0f, 0f, 0.25f));
            return canvas;
        });

    /// <summary>Paints a shop front closed up with a grille: a dark window behind bars with a hatch where goods pass, a half lowered shutter and a lit sign when the keeper is still trading.</summary>
    public static PixelCanvas ShopFront(int seed, int trades)
        => Cached($"shopfront:{seed % 3}:{trades}", () =>
        {
            PixelCanvas canvas = new(86, 64);
            Color[] walls = [new Color(0.52f, 0.34f, 0.28f), new Color(0.4f, 0.44f, 0.4f), new Color(0.5f, 0.46f, 0.36f)];
            Color wall = walls[Math.Abs(seed) % walls.Length];
            canvas.Rect(2, 61, 82, 2, new Color(0f, 0f, 0f, 0.3f));
            canvas.Bevel(2, 1, 82, 60, wall);
            canvas.Frame(2, 1, 82, 60, ink);
            canvas.Rect(8, 4, 70, 6, new Color(0.2f, 0.18f, 0.16f));
            canvas.Rect(10, 6, 66, 2, trades >= 2 ? new Color(0.5f, 0.42f, 0.34f) : new Color(0.92f, 0.82f, 0.5f));
            for (int py = 13; py < 52; py++)
            {
                for (int px = 8; px < 78; px++)
                {
                    canvas.Put(px, py, new Color(0f, 0f, 0f, 0f));
                }
            }

            canvas.Rect(8, 13, 70, 39, new Color(0.04f, 0.05f, 0.07f, 0.28f));
            canvas.Frame(8, 13, 70, 39, ink);
            for (int i = 0; i < 9; i++)
            {
                canvas.Rect(11 + (i * 8), 13, 1, 39, steel.Darkened(0.2f));
            }

            canvas.Rect(8, 45, 70, 2, steel);
            canvas.Rect(30, 46, 26, 6, new Color(0.12f, 0.13f, 0.15f));
            canvas.Frame(30, 46, 26, 6, ink);
            canvas.Rect(26, 50, 34, 4, new Color(0.45f, 0.34f, 0.22f));
            canvas.Rect(8, 13, 70, 3, new Color(0.38f, 0.4f, 0.42f));
            for (int i = 0; i < 7; i++)
            {
                canvas.Rect(9 + (i * 10), 14, 8, 1, new Color(0.5f, 0.52f, 0.54f));
            }

            canvas.Rect(34, 54, 18, 6, new Color(0.9f, 0.88f, 0.8f));
            canvas.Frame(34, 54, 18, 6, ink);
            canvas.Rect(37, 56, 12, 1, ink.WithAlpha(0.7f));
            return canvas;
        });

    /// <summary>Paints a van with two horn loudspeakers on its roof, a cracked amber lamp and a faded city seal, dark once its power is cut.</summary>
    public static PixelCanvas LoudspeakerTruck(int seed, bool on)
        => Cached($"loudtruck:{seed % 3}:{on}", () =>
        {
            PixelCanvas canvas = new(112, 70);
            Color[] paints = [new Color(0.72f, 0.72f, 0.7f), new Color(0.3f, 0.4f, 0.32f), new Color(0.78f, 0.74f, 0.55f)];
            Color body = paints[Math.Abs(seed) % paints.Length];
            canvas.Rect(4, 66, 104, 3, new Color(0f, 0f, 0f, 0.28f));
            canvas.Bevel(2, 30, 108, 32, body);
            canvas.Frame(2, 30, 108, 32, ink);
            canvas.Rect(2, 48, 108, 2, body.Darkened(0.3f));
            canvas.Rect(76, 33, 30, 13, new Color(0.17f, 0.22f, 0.27f));
            canvas.Frame(76, 33, 30, 13, ink);
            canvas.Rect(78, 35, 12, 3, new Color(0.45f, 0.55f, 0.62f));
            canvas.Ellipse(10, 38, 16, 16, new Color(0.7f, 0.64f, 0.4f));
            canvas.Ellipse(13, 41, 10, 10, body.Darkened(0.1f));
            canvas.Rect(16, 44, 4, 4, new Color(0.35f, 0.35f, 0.4f));
            canvas.Rect(32, 36, 38, 8, body.Darkened(0.12f));
            canvas.Rect(34, 38, 34, 1, ink.WithAlpha(0.5f));
            canvas.Rect(34, 41, 24, 1, ink.WithAlpha(0.5f));
            canvas.Rect(12, 28, 78, 3, steel.Darkened(0.4f));
            for (int h = 0; h < 2; h++)
            {
                int x = 20 + (h * 40);
                canvas.Rect(x + 2, 22, 3, 7, steel.Darkened(0.5f));
                canvas.Polygon([new Vector2I(x, 12), new Vector2I(x + 24, 4), new Vector2I(x + 24, 22), new Vector2I(x, 18)], steel.Darkened(0.15f));
                canvas.Line(x, 12, x + 24, 4, ink);
                canvas.Line(x, 18, x + 24, 22, ink);
                canvas.Line(x + 24, 4, x + 24, 22, ink);
                canvas.Rect(x + 20, 8, 3, 11, on ? new Color(0.78f, 0.8f, 0.85f) : new Color(0.3f, 0.3f, 0.34f));
            }

            canvas.Rect(86, 22, 12, 7, new Color(0.2f, 0.2f, 0.22f));
            canvas.Rect(88, 23, 8, 5, on ? new Color(0.98f, 0.7f, 0.2f) : new Color(0.4f, 0.28f, 0.1f));
            canvas.Rect(106, 52, 4, 3, new Color(0.95f, 0.9f, 0.6f));
            foreach (int wheel in new[] { 24, 86 })
            {
                canvas.Ellipse(wheel - 9, 52, 18, 16, ink);
                canvas.Ellipse(wheel - 4, 57, 8, 7, steel);
            }

            return canvas;
        });

    /// <summary>Paints a nest of sandbags with a crate on top, a rifle laid on its bipod, a scatter of brass and a folded note under a stone.</summary>
    public static PixelCanvas SniperPerch(int seed, bool searched)
        => Cached($"perch:{seed % 2}:{searched}", () =>
        {
            PixelCanvas canvas = new(54, 40);
            Color sand = new(0.64f, 0.56f, 0.38f);
            canvas.Rect(2, 36, 50, 3, new Color(0f, 0f, 0f, 0.28f));
            for (int row = 0; row < 3; row++)
            {
                for (int i = 0; i < 4 - (row == 2 ? 1 : 0); i++)
                {
                    int x = 4 + (i * 12) + (row == 1 ? 6 : 0) + (row == 2 ? 6 : 0);
                    canvas.Bevel(x, 28 - (row * 8), 12, 8, sand.Shadowed(row * 0.04f));
                    canvas.Frame(x, 28 - (row * 8), 12, 8, ink.WithAlpha(0.6f));
                }
            }

            canvas.Rect(16, 6, 22, 10, new Color(0.34f, 0.28f, 0.2f));
            canvas.Frame(16, 6, 22, 10, ink);
            canvas.Rect(8, 3, 36, 3, new Color(0.14f, 0.14f, 0.16f));
            canvas.Rect(40, 2, 8, 2, new Color(0.14f, 0.14f, 0.16f));
            canvas.Line(22, 6, 18, 12, steel, 1);
            canvas.Line(26, 6, 30, 12, steel, 1);
            canvas.Rect(11, 1, 6, 2, new Color(0.2f, 0.3f, 0.35f));
            for (int i = 0; i < 6; i++)
            {
                canvas.Set(6 + ((i * 7 + seed) % 40), 36 + (i % 2), new Color(0.85f, 0.7f, 0.25f));
            }

            if (!searched)
            {
                canvas.Rect(44, 32, 6, 4, new Color(0.9f, 0.88f, 0.78f));
                canvas.Rect(46, 31, 3, 2, steel.Darkened(0.2f));
            }

            return canvas;
        });

    /// <summary>Paints a wall of the lost: photographs, scribbled names and paper flowers pinned and taped over a patch of plaster, and with more candles at its foot once it is tended.</summary>
    public static PixelCanvas MemorialWall(int seed, bool tended)
        => Cached($"memwall:{seed % 4}:{tended}", () =>
        {
            PixelCanvas canvas = new(76, 62);
            Color plaster = new(0.58f, 0.55f, 0.5f);
            canvas.Rect(2, 59, 72, 2, new Color(0f, 0f, 0f, 0.28f));
            canvas.Bevel(2, 2, 72, 56, plaster);
            canvas.Frame(2, 2, 72, 56, ink);
            Color[] papers = [new Color(0.9f, 0.88f, 0.8f), new Color(0.82f, 0.86f, 0.9f), new Color(0.92f, 0.82f, 0.74f), new Color(0.85f, 0.9f, 0.82f)];
            for (int i = 0; i < 18; i++)
            {
                int x = 6 + ((i % 6) * 11) + ((int)(FigureMath.Hash(seed, i, 1) * 3f));
                int y = 6 + ((i / 6) * 14) + ((int)(FigureMath.Hash(seed, i, 2) * 3f));
                canvas.Rect(x, y, 8, 10, papers[(Math.Abs(seed) + i) % papers.Length]);
                canvas.Frame(x, y, 8, 10, ink.WithAlpha(0.5f));
                if (i % 3 != 1)
                {
                    canvas.Rect(x + 2, y + 2, 4, 4, new Color(0.55f, 0.4f, 0.34f));
                    canvas.Rect(x + 1, y + 7, 6, 2, new Color(0.3f, 0.34f, 0.44f));
                }
                else
                {
                    canvas.Rect(x + 1, y + 2, 6, 1, ink.WithAlpha(0.6f));
                    canvas.Rect(x + 1, y + 5, 5, 1, ink.WithAlpha(0.6f));
                    canvas.Rect(x + 1, y + 8, 6, 1, ink.WithAlpha(0.6f));
                }
            }

            Color[] flowers = tended ? [new Color(0.95f, 0.4f, 0.4f), new Color(0.95f, 0.85f, 0.3f), new Color(0.95f, 0.95f, 0.95f)] : [new Color(0.5f, 0.38f, 0.28f), new Color(0.45f, 0.4f, 0.3f), new Color(0.4f, 0.34f, 0.28f)];
            for (int i = 0; i < 9; i++)
            {
                canvas.Rect(5 + (i * 7), 50, 3, 4, flowers[i % flowers.Length]);
                canvas.Set(6 + (i * 7), 54, new Color(0.25f, 0.4f, 0.22f));
            }

            return canvas;
        });


    /// <summary>Paints the heap of a fallen wall with bricks, a slab and a bent rod, and a dog's head, forepaws and tail showing at a gap it cannot get out of.</summary>
    public static PixelCanvas RubbleDog(int seed)
        => Cached($"rubbledog:{seed % 4}", () =>
        {
            PixelCanvas canvas = new(84, 46);
            Color brick = new(0.55f, 0.34f, 0.28f);
            Color grey = new(0.52f, 0.52f, 0.5f);
            canvas.Rect(4, 42, 76, 3, new Color(0f, 0f, 0f, 0.28f));
            canvas.Polygon([new Vector2I(2, 43), new Vector2I(14, 14), new Vector2I(38, 6), new Vector2I(60, 10), new Vector2I(80, 30), new Vector2I(82, 43)], grey.Darkened(0.12f));
            for (int i = 0; i < 16; i++)
            {
                int x = 6 + ((i * 11 + seed) % 66);
                int y = 14 + ((i * 7 + seed) % 24);
                bool red = i % 3 != 0;
                canvas.Bevel(x, y, 9 + (i % 3 * 2), 6, red ? brick.Shadowed((i % 4) * 0.05f) : grey.Lightened(0.05f));
            }

            canvas.Rect(34, 3, 30, 5, grey.Lightened(0.12f));
            canvas.Frame(34, 3, 30, 5, ink.WithAlpha(0.6f));
            canvas.Line(60, 4, 70, 14, rust, 2);
            canvas.Rect(8, 28, 20, 14, new Color(0.06f, 0.05f, 0.06f));
            Color[] coats = [new Color(0.62f, 0.44f, 0.26f), new Color(0.2f, 0.18f, 0.18f), new Color(0.78f, 0.7f, 0.55f), new Color(0.5f, 0.5f, 0.52f)];
            Color fur = coats[Math.Abs(seed) % coats.Length];
            canvas.Rect(10, 30, 9, 9, fur);
            canvas.Rect(8, 32, 4, 4, fur.Darkened(0.2f));
            canvas.Rect(9, 30, 2, 3, fur.Darkened(0.35f));
            canvas.Set(14, 32, ink);
            canvas.Rect(12, 38, 12, 3, fur.Darkened(0.1f));
            canvas.Rect(2, 36, 4, 2, fur);
            canvas.Rect(11, 36, 3, 1, new Color(0.75f, 0.15f, 0.12f));
            return canvas;
        });

    // How far up each layer of a flame reaches, how wide it is and its colour, from the outside in.
    private static readonly (float Reach, float Spread, Color Tone)[] flameLayers =
    [
        (1f, 1f, new Color(0.9f, 0.3f, 0.07f, 0.92f)),
        (0.72f, 0.78f, new Color(1f, 0.55f, 0.12f, 0.95f)),
        (0.46f, 0.56f, new Color(1f, 0.8f, 0.28f, 0.95f)),
        (0.24f, 0.36f, new Color(1f, 0.94f, 0.66f, 0.95f)),
    ];

    /// <summary>Draws flames of a burning thing: tongues rising from a foot line over a width, with smoke above, as strong as an intensity from zero to one.</summary>
    public static void Flames(CanvasItem canvas, Vector2 foot, double clock, float width, float height, float intensity)
    {
        int tongues = Math.Max(3, (int)(width / 7f));

        // Whole layers at a time, so neighbouring tongues melt into one body of fire instead of standing apart like bars.
        foreach ((float reach, float spread, Color tone) in flameLayers)
        {
            for (int i = 0; i < tongues; i++)
            {
                float x = foot.X - (width / 2f) + ((i + 0.5f) * width / tongues);
                float sway = MathF.Sin((float)(clock * 3.2d) + (i * 1.9f));
                float uneven = 0.65f + (0.35f * FigureMath.Hash(3, i, 5));
                float tall = ((height * 0.45f) + (height * 0.55f * (0.5f + (0.5f * MathF.Sin((float)(clock * 4.4d) + (i * 2.7f)))))) * intensity * uneven;
                int rows = (int)MathF.Round(tall * reach);
                for (int row = 0; row < rows; row++)
                {
                    float up = row / (float)rows;
                    float half = MathF.Max(0.5f, 6.5f * spread * (1f - up) * (0.8f + (0.5f * MathF.Sin(up * MathF.PI))));
                    float lean = (sway * up * up * 4f) + (MathF.Sin((float)(clock * 6d) + (row * 0.7f) + i) * up);
                    float left = MathF.Round(x + lean - half);
                    canvas.DrawRect(new Rect2(left, foot.Y - row - 1f, MathF.Max(1f, MathF.Round(half * 2f)), 1f), tone);
                }
            }
        }

        canvas.DrawCircle(new Vector2(foot.X, foot.Y - (height * 0.3f)), width * 0.7f, new Color(1f, 0.5f, 0.15f, 0.05f * intensity));
        canvas.DrawCircle(new Vector2(foot.X, foot.Y - (height * 0.3f)), width * 0.4f, new Color(1f, 0.6f, 0.2f, 0.07f * intensity));

        for (int i = 0; i < 5; i++)
        {
            float phase = (float)(((clock * 0.6d) + (i / 5d)) % 1d);
            canvas.DrawRect(new Rect2(MathF.Round(foot.X + ((FigureMath.Hash(7, i, 1) - 0.5f) * width * 0.8f) + (phase * 4f)), MathF.Round(foot.Y - height - (phase * 26f)), 3, 3), new Color(0.2f, 0.2f, 0.22f, 0.5f * (1f - phase) * intensity));
        }
    }
}
