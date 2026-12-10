namespace Markwardt.ZombieSurvival;

public static partial class EncounterPaint
{
    private static readonly Color wood = new(0.5f, 0.36f, 0.22f);

    private static readonly Color paper = new(0.9f, 0.87f, 0.76f);

    private static readonly Color shade = new(0f, 0f, 0f, 0.28f);

    private static readonly Color[] kiteColors = [new Color(0.86f, 0.24f, 0.2f), new Color(0.2f, 0.52f, 0.82f), new Color(0.94f, 0.7f, 0.18f), new Color(0.34f, 0.68f, 0.36f)];

    private static readonly Color[] parcelColors = [new Color(0.66f, 0.5f, 0.3f), new Color(0.76f, 0.74f, 0.68f), new Color(0.36f, 0.5f, 0.62f)];

    private static readonly Color[] henColors = [new Color(0.7f, 0.42f, 0.2f), new Color(0.86f, 0.84f, 0.78f), new Color(0.3f, 0.26f, 0.26f), new Color(0.82f, 0.62f, 0.34f)];

    /// <summary>Paints a nest of straw: three eggs in it (0), empty with crumbs round it (1), or kicked apart with feathers and a broken shell (2).</summary>
    public static PixelCanvas Nest(int seed, int stage)
        => Cached($"nest:{seed % 5}:{stage}", () =>
        {
            PixelCanvas canvas = new(34, 14);
            Color straw = new(0.78f, 0.64f, 0.3f);
            canvas.Rect(5, 12, 24, 2, shade);
            canvas.Ellipse(6, 5, 22, 9, straw.Darkened(0.25f));
            canvas.Ellipse(9, 6, 16, 6, straw.Darkened(0.45f));
            for (int i = 0; i < 14; i++)
            {
                int x = 5 + (int)(FigureMath.Hash(seed % 5, i, 31) * 22f);
                int y = 8 + (int)(FigureMath.Hash(seed % 5, i, 32) * 5f);
                canvas.Line(x, y, x + 4, y - 2 + (i % 4), i % 2 == 0 ? straw : straw.Lightened(0.2f));
            }

            if (stage == 0)
            {
                foreach ((int x, int y) in new[] { (12, 5), (18, 4), (15, 7) })
                {
                    canvas.Ellipse(x, y, 5, 6, paper);
                    canvas.Set(x + 1, y + 1, Colors.White);
                    canvas.Rect(x + 1, y + 5, 3, 1, paper.Darkened(0.3f));
                }
            }
            else if (stage == 1)
            {
                for (int i = 0; i < 10; i++)
                {
                    canvas.Set(1 + (int)(FigureMath.Hash(seed % 5, i, 33) * 31f), 10 + (i % 4), wood.Lightened(0.35f));
                }
            }
            else
            {
                canvas.Ellipse(1, 10, 5, 3, paper);
                canvas.Rect(3, 11, 3, 2, new Color(0.95f, 0.72f, 0.16f));
                for (int i = 0; i < 6; i++)
                {
                    int x = 2 + (int)(FigureMath.Hash(seed % 5, i, 34) * 28f);
                    canvas.Line(x, 2 + (i * 2), x + 2, 3 + (i * 2), henColors[(Math.Abs(seed) + i) % 2]);
                }
            }

            return canvas;
        });

    /// <summary>Draws one hen with its feet at a point: standing (0), pecking (1) or flapping (2 and 3), facing right unless flipped.</summary>
    public static void Hen(CanvasItem canvas, Vector2 foot, int seed, int frame, bool faceLeft)
    {
        int look = Math.Abs(seed) % henColors.Length;
        Texture2D texture = ArtLibrary.Piece($"hen:{look}:{frame}", () => PaintHen(look, frame));
        Vector2 size = texture.GetSize();
        Vector2 at = new(MathF.Round(foot.X - (size.X / 2f)), MathF.Round(foot.Y - size.Y));
        canvas.DrawRect(new Rect2(MathF.Round(foot.X - 5f), MathF.Round(foot.Y - 1f), 10f, 2f), shade);
        canvas.DrawTextureRect(texture, new Rect2(at, faceLeft ? new Vector2(-size.X, size.Y) : size), false);
    }

    private static PixelCanvas PaintHen(int look, int frame)
    {
        PixelCanvas canvas = new(16, 15);
        Color body = henColors[look];
        Color comb = new(0.85f, 0.16f, 0.14f);
        Color beak = new(0.96f, 0.72f, 0.18f);
        bool pecking = frame == 1;
        canvas.Polygon([new Vector2I(1, 3), new Vector2I(5, 7), new Vector2I(1, 8)], body.Darkened(0.25f));
        canvas.Ellipse(2, 5, 10, 7, body);
        canvas.Ellipse(3, 8, 8, 4, body.Lightened(0.12f));
        int headX = pecking ? 11 : 9;
        int headY = pecking ? 8 : 2;
        canvas.Rect(headX, headY, 4, pecking ? 4 : 5, body);
        canvas.Rect(headX + 1, headY - 1, 2, 1, comb);
        canvas.Set(headX + 4, headY + (pecking ? 3 : 2), beak);
        canvas.Set(headX + 4, headY + (pecking ? 2 : 1), beak);
        canvas.Set(headX + 3, headY + 4, comb);
        canvas.Set(headX + 2, headY + 1, ink);
        if (frame >= 2)
        {
            int tip = frame == 2 ? 0 : 12;
            canvas.Polygon([new Vector2I(4, 7), new Vector2I(2, tip), new Vector2I(8, tip), new Vector2I(9, 8)], body.Darkened(0.15f));
        }
        else
        {
            canvas.Ellipse(4, 6, 6, 4, body.Darkened(0.18f));
        }

        if (frame < 2)
        {
            canvas.Rect(5, 12, 1, 3, beak);
            canvas.Rect(8, 12, 1, 3, beak);
            canvas.Set(6, 14, beak);
            canvas.Set(9, 14, beak);
        }

        canvas.Outline(ink);
        return canvas;
    }

    /// <summary>Draws one gull, the street animals' own frames, with its feet at a point.</summary>
    public static void Gull(CanvasItem canvas, Vector2 foot, int frame, bool faceLeft)
    {
        Texture2D texture = CritterArt.Texture(CritterArt.Key(CritterKind.Gull, 0, frame));
        Vector2 size = texture.GetSize();
        Vector2 at = new(MathF.Round(foot.X - (size.X / 2f)), MathF.Round(foot.Y - size.Y));
        if (frame < 3)
        {
            canvas.DrawRect(new Rect2(MathF.Round(foot.X - 5f), MathF.Round(foot.Y - 1f), 10f, 2f), shade);
        }

        canvas.DrawTextureRect(texture, new Rect2(at, faceLeft ? new Vector2(-size.X, size.Y) : size), false);
    }

    /// <summary>Paints a net on the ground with the catch in it (0), what flies and gulls leave of it (1) or torn open and empty (2).</summary>
    public static PixelCanvas NetCatch(int seed, int stage)
        => Cached($"netcatch:{seed % 4}:{stage}", () =>
        {
            PixelCanvas canvas = new(36, 16);
            Color net = new(0.62f, 0.66f, 0.56f);
            canvas.Ellipse(1, 11, 34, 5, new Color(0.2f, 0.28f, 0.34f, 0.55f));
            if (stage < 2)
            {
                Color scale = stage == 0 ? new Color(0.7f, 0.76f, 0.82f) : new Color(0.5f, 0.52f, 0.44f);
                foreach ((int x, int y, bool left) in new[] { (7, 9, false), (17, 11, true), (14, 6, false), (22, 7, true) })
                {
                    canvas.Ellipse(x, y, 10, 5, scale);
                    canvas.Rect(x + 2, y + 1, 6, 1, scale.Lightened(0.25f));
                    int tail = left ? x + 9 : x - 2;
                    canvas.Rect(tail, y, 3, 5, scale.Darkened(0.2f));
                    canvas.Set(left ? x + 2 : x + 7, y + 2, ink);
                }

                if (stage == 1)
                {
                    canvas.Line(15, 8, 22, 8, paper);
                    for (int x = 16; x <= 21; x += 2)
                    {
                        canvas.Line(x, 6, x, 10, paper);
                    }
                }
            }

            for (int i = 0; i < 6; i++)
            {
                int x = 2 + (i * 5) + (seed % 3);
                if (stage == 2 && i is 2 or 3)
                {
                    continue;
                }

                canvas.Line(x, 5 + (Math.Abs(i - 3) / 2), x + 4, 15, net.WithAlpha(0.8f));
                canvas.Line(x + 4, 5 + (Math.Abs(i - 3) / 2), x, 15, net.WithAlpha(0.8f));
            }

            canvas.Ellipse(2, 12, 4, 4, new Color(0.84f, 0.4f, 0.2f));
            canvas.Ellipse(30, 11, 4, 4, new Color(0.84f, 0.4f, 0.2f));
            return canvas;
        });

    /// <summary>Paints a delivery drone down on its side arms with its parcel clipped under it, or with the parcel unclipped and torn open.</summary>
    public static PixelCanvas Drone(int seed, bool opened)
        => Cached($"drone:{seed % 3}:{opened}", () =>
        {
            PixelCanvas canvas = new(40, 22);
            Color shell = new(0.76f, 0.77f, 0.8f);
            Color dark = new(0.2f, 0.21f, 0.25f);
            Color parcel = parcelColors[Math.Abs(seed) % parcelColors.Length];
            canvas.Rect(4, 20, 32, 2, shade);
            int bodyY = opened ? 9 : 5;
            if (opened)
            {
                canvas.Bevel(24, 13, 13, 8, parcel);
                canvas.Polygon([new Vector2I(24, 13), new Vector2I(22, 8), new Vector2I(28, 13)], parcel.Lightened(0.15f));
                canvas.Rect(26, 14, 9, 2, dark);
                canvas.Line(14, 20, 22, 18, dark);
            }
            else
            {
                canvas.Bevel(13, 11, 14, 10, parcel);
                canvas.Frame(13, 11, 14, 10, ink);
                canvas.Rect(19, 11, 2, 10, new Color(0.84f, 0.74f, 0.3f));
                canvas.Rect(15, 15, 3, 2, paper);
            }

            int left = opened ? 11 : 13;
            canvas.Line(left + 3, bodyY + 3, left - 8, bodyY + 1, dark, 2);
            canvas.Line(left + 11, bodyY + 3, left + 22, bodyY - 1, dark, 2);
            canvas.Ellipse(left, bodyY, 14, 7, shell);
            canvas.Rect(left + 3, bodyY + 1, 8, 1, Colors.White);
            canvas.Rect(left + 4, bodyY + 4, 6, 2, new Color(0.22f, 0.45f, 0.7f));
            canvas.Rect(left - 11, bodyY - 1, 7, 1, shell.Darkened(0.35f));
            canvas.Rect(left - 8, bodyY, 2, 3, dark);
            canvas.Rect(left + 19, bodyY - 3, 6, 1, shell.Darkened(0.35f));
            canvas.Rect(left + 21, bodyY - 2, 2, 3, dark);
            return canvas;
        });

    /// <summary>Draws the signs of life of a fallen drone: the lamp that blinks with each chirp and a rotor that still twitches.</summary>
    public static void DroneSigns(CanvasItem canvas, Vector2 foot, double clock, float period)
    {
        bool lit = clock % period < 0.35d;
        Vector2 lamp = foot + new Vector2(-1f, -19f);
        canvas.DrawRect(new Rect2(lamp, new Vector2(3f, 2f)), lit ? new Color(1f, 0.28f, 0.2f) : new Color(0.38f, 0.08f, 0.08f));
        if (lit)
        {
            canvas.DrawRect(new Rect2(lamp - new Vector2(3f, 2f), new Vector2(9f, 6f)), new Color(1f, 0.25f, 0.2f, 0.16f));
        }

        if (clock % 2.3d < 0.6d)
        {
            float spin = MathF.Round(MathF.Sin((float)clock * 31f) * 6f);
            canvas.DrawRect(new Rect2(foot.X - 16f - MathF.Abs(spin), foot.Y - 18f, 1f + (2f * MathF.Abs(spin)), 1f), new Color(0.82f, 0.84f, 0.88f, 0.75f));
        }
    }

    /// <summary>Paints a field telephone on a crate with its wire run to a stake: the handset on its cradle, or left dangling once answered.</summary>
    public static PixelCanvas FieldPhone(int seed, bool answered)
        => Cached($"fieldphone:{seed % 2}:{answered}", () =>
        {
            PixelCanvas canvas = new(40, 32);
            Color olive = seed % 2 == 0 ? new Color(0.36f, 0.4f, 0.24f) : new Color(0.46f, 0.4f, 0.3f);
            canvas.Rect(6, 30, 28, 2, shade);
            canvas.Bevel(8, 19, 20, 12, wood);
            canvas.Frame(8, 19, 20, 12, ink);
            canvas.Line(9, 25, 27, 25, wood.Darkened(0.3f));
            canvas.Bevel(11, 11, 14, 8, olive);
            canvas.Frame(11, 11, 14, 8, ink);
            canvas.Ellipse(15, 13, 5, 5, paper.Darkened(0.2f));
            canvas.Set(17, 15, ink);
            canvas.Rect(34, 6, 2, 25, wood.Darkened(0.35f));
            canvas.Line(25, 15, 31, 20, ink);
            canvas.Line(31, 20, 35, 8, ink);
            canvas.Line(35, 8, 39, 3, ink);
            if (answered)
            {
                canvas.Line(11, 14, 5, 18, ink);
                canvas.Line(5, 18, 7, 24, ink);
                canvas.Rect(5, 23, 4, 7, ink);
                canvas.Rect(4, 23, 3, 2, olive.Darkened(0.2f));
                canvas.Rect(4, 29, 3, 2, olive.Darkened(0.2f));
            }
            else
            {
                canvas.Rect(11, 7, 14, 3, ink);
                canvas.Rect(10, 8, 4, 3, olive.Darkened(0.25f));
                canvas.Rect(22, 8, 4, 3, olive.Darkened(0.25f));
            }

            return canvas;
        });

    /// <summary>Draws a field telephone ringing: the handset hopping on its cradle and the call lamp lit through each ring.</summary>
    public static void PhoneRing(CanvasItem canvas, Vector2 foot, double clock, float period)
    {
        double into = clock % period;
        bool ringing = into < 1.5d && into % 0.75d < 0.55d;
        canvas.DrawRect(new Rect2(foot.X + 2f, foot.Y - 20f, 2f, 2f), ringing ? new Color(1f, 0.75f, 0.2f) : new Color(0.35f, 0.24f, 0.08f));
        if (!ringing)
        {
            return;
        }

        float hop = (int)(clock * 24d) % 2 == 0 ? -2f : -1f;
        canvas.DrawRect(new Rect2(foot.X - 9f, foot.Y - 25f + hop, 14f, 3f), ink);
        canvas.DrawRect(new Rect2(foot.X - 10f, foot.Y - 24f + hop, 4f, 3f), new Color(0.27f, 0.3f, 0.18f));
        canvas.DrawRect(new Rect2(foot.X + 2f, foot.Y - 24f + hop, 4f, 3f), new Color(0.27f, 0.3f, 0.18f));
        canvas.DrawRect(new Rect2(foot.X + 1f, foot.Y - 21f, 4f, 4f), new Color(1f, 0.72f, 0.2f, 0.18f));
    }

    /// <summary>Paints a medic's cooler: shut with ice heaped under the lid and a small puddle, sweated out into a wide one, or open and emptied.</summary>
    public static PixelCanvas Cooler(int seed, bool warm, bool opened)
        => Cached($"cooler:{seed % 2}:{warm}:{opened}", () =>
        {
            PixelCanvas canvas = new(36, 28);
            Color white = new(0.86f, 0.88f, 0.9f);
            Color lid = seed % 2 == 0 ? new Color(0.24f, 0.46f, 0.72f) : new Color(0.72f, 0.24f, 0.22f);
            Color water = new(0.55f, 0.74f, 0.86f, 0.7f);
            canvas.Ellipse(warm ? 1 : 22, warm ? 22 : 24, warm ? 34 : 11, warm ? 6 : 3, water);
            canvas.Rect(8, 26, 22, 2, shade);
            canvas.Bevel(7, 13, 22, 14, white);
            canvas.Frame(7, 13, 22, 14, ink);
            canvas.Rect(16, 16, 4, 8, new Color(0.84f, 0.18f, 0.16f));
            canvas.Rect(14, 18, 8, 4, new Color(0.84f, 0.18f, 0.16f));
            if (opened)
            {
                canvas.Rect(9, 12, 18, 3, ink);
                canvas.Bevel(9, 1, 20, 6, lid);
                canvas.Frame(9, 1, 20, 6, ink);
                canvas.Line(28, 7, 28, 13, ink);
            }
            else
            {
                canvas.Bevel(6, 8, 24, 6, lid);
                canvas.Frame(6, 8, 24, 6, ink);
                canvas.Rect(14, 6, 8, 2, white.Darkened(0.3f));
                if (!warm)
                {
                    foreach ((int x, int y) in new[] { (3, 22), (6, 24), (30, 23), (31, 19) })
                    {
                        canvas.Bevel(x, y, 4, 3, new Color(0.78f, 0.93f, 1f), 0.3f);
                    }
                }
            }

            return canvas;
        });

    /// <summary>Draws a drop of meltwater falling from a point to the ground, over and over.</summary>
    public static void Drip(CanvasItem canvas, Vector2 from, double clock)
    {
        float fall = (float)(clock % 1.1d / 1.1d);
        canvas.DrawRect(new Rect2(MathF.Round(from.X), MathF.Round(from.Y + (fall * fall * 11f)), 1f, 2f), new Color(0.7f, 0.9f, 1f, 0.95f));
    }

    /// <summary>Draws a few flies circling a point.</summary>
    public static void Flies(CanvasItem canvas, Vector2 center, double clock, int seed)
    {
        for (int i = 0; i < 5; i++)
        {
            double turn = (clock * (2.4d + (i * 0.37d))) + i + (seed % 9);
            Vector2 at = center + new Vector2(MathF.Round((float)Math.Cos(turn) * (6f + (i * 2f))), MathF.Round((float)Math.Sin(turn * 1.7d) * (3f + i)));
            canvas.DrawRect(new Rect2(at, new Vector2(2f, 1f)), new Color(0.05f, 0.05f, 0.05f, 0.95f));
        }
    }

    /// <summary>Paints a bundle of leaflets burst open on the walk with its ration tin, or picked through and flat.</summary>
    public static PixelCanvas Leaflets(int seed, bool read)
        => Cached($"leaflets:{seed % 5}:{read}", () =>
        {
            PixelCanvas canvas = new(44, 15);
            canvas.Rect(14, 13, 18, 2, shade);
            for (int i = 0; i < (read ? 6 : 9); i++)
            {
                int x = (int)(FigureMath.Hash(seed % 5, i, 41) * 37f);
                int y = 9 + (int)(FigureMath.Hash(seed % 5, i, 42) * 4f);
                canvas.Rect(x, y, 6, 2, paper.Darkened(i % 3 * 0.08f));
                canvas.Rect(x + 1, y, 4, 1, i % 4 == 0 ? new Color(0.72f, 0.2f, 0.16f) : paper.Darkened(0.4f));
            }

            int height = read ? 3 : 8;
            canvas.Bevel(16, 14 - height, 13, height, paper);
            canvas.Frame(16, 14 - height, 13, height, ink);
            canvas.Rect(18, 14 - height, 9, 1, new Color(0.72f, 0.2f, 0.16f));
            if (!read)
            {
                canvas.Line(22, 6, 22, 13, wood);
                canvas.Line(16, 10, 28, 10, wood);
                canvas.Bevel(31, 7, 6, 7, new Color(0.42f, 0.46f, 0.3f));
                canvas.Frame(31, 7, 6, 7, ink);
                canvas.Rect(32, 9, 4, 2, paper);
            }

            return canvas;
        });

    /// <summary>Draws loose sheets that lift in the wind, turn over and settle again.</summary>
    public static void BlowingSheets(CanvasItem canvas, Vector2 foot, double clock, int seed)
    {
        for (int i = 0; i < 3; i++)
        {
            double period = 4.6d + (i * 1.3d);
            float along = (float)((clock + (i * 1.9d) + (seed % 7)) % period / 2.2d);
            if (along > 1f)
            {
                continue;
            }

            float lift = MathF.Sin(along * MathF.PI) * (10f + (i * 5f));
            Vector2 at = foot + new Vector2(-12f + (i * 7f) + (along * 26f), -4f - lift);
            bool edgeOn = (int)((clock + i) * 7d) % 3 == 0;
            canvas.DrawRect(new Rect2(MathF.Round(at.X), MathF.Round(at.Y), edgeOn ? 2f : 6f, edgeOn ? 5f : 4f), paper);
            canvas.DrawRect(new Rect2(MathF.Round(at.X) + (edgeOn ? 0f : 1f), MathF.Round(at.Y) + 1f, edgeOn ? 1f : 4f, 1f), paper.Darkened(0.45f));
        }
    }

    /// <summary>Paints a hand trolley of batteries beside the post it charges from, the cable looping frayed behind it, plugged in or pulled out, with or without the batteries.</summary>
    public static PixelCanvas Trolley(int seed, bool plugged, bool taken)
        => Cached($"trolley:{seed % 2}:{plugged}:{taken}", () =>
        {
            PixelCanvas canvas = new(60, 34);
            Color frame = seed % 2 == 0 ? new Color(0.82f, 0.6f, 0.16f) : new Color(0.36f, 0.5f, 0.66f);
            canvas.Rect(15, 32, 28, 2, shade);
            canvas.Rect(48, 6, 4, 28, wood.Darkened(0.3f));
            canvas.Bevel(45, 12, 10, 9, steel);
            canvas.Frame(45, 12, 10, 9, ink);
            canvas.Rect(48, 7, 4, 3, plugged ? new Color(1f, 0.86f, 0.35f) : new Color(0.3f, 0.26f, 0.16f));
            canvas.Rect(17, 26, 28, 3, frame);
            canvas.Line(43, 27, 46, 12, frame, 2);
            canvas.Ellipse(19, 28, 6, 6, ink);
            canvas.Ellipse(35, 28, 6, 6, ink);
            if (!taken)
            {
                for (int i = 0; i < 2; i++)
                {
                    int x = 18 + (i * 12);
                    canvas.Bevel(x, 16, 11, 10, new Color(0.2f, 0.24f, 0.3f));
                    canvas.Frame(x, 16, 11, 10, ink);
                    canvas.Rect(x + 2, 14, 2, 2, new Color(0.86f, 0.2f, 0.16f));
                    canvas.Rect(x + 7, 14, 2, 2, steel.Lightened(0.3f));
                    canvas.Rect(x + 2, 20, 7, 2, new Color(0.35f, 0.8f, 0.4f));
                }
            }

            Color cable = new(0.08f, 0.08f, 0.1f);
            if (plugged)
            {
                canvas.Line(46, 17, 40, 14, cable);
                canvas.Line(40, 14, 31, 14, cable);
            }
            else
            {
                canvas.Line(45, 20, 46, 31, cable);
                canvas.Rect(44, 31, 5, 2, ink);
            }

            // The bare, frayed loop lies behind the trolley, at BatteryTrolleyEncounter.ArcAt from the middle of the piece.
            canvas.Line(20, 14, 12, 20, cable);
            canvas.Line(12, 20, 9, 31, cable);
            canvas.Line(9, 31, 3, 33, cable);
            canvas.Set(8, 30, new Color(0.95f, 0.62f, 0.3f));
            canvas.Set(10, 31, new Color(0.95f, 0.62f, 0.3f));
            canvas.Set(8, 33, new Color(0.95f, 0.62f, 0.3f));
            return canvas;
        });

    /// <summary>Paints a cauldron on a tripod over a ring of stones: full and ladle in, boiled black, or empty tripod with the pot set down beside it.</summary>
    public static PixelCanvas BrazierPot(int seed, bool burnt, bool done)
        => Cached($"brazier:{seed % 2}:{burnt}:{done}", () =>
        {
            PixelCanvas canvas = new(44, 42);
            Color iron = new(0.13f, 0.13f, 0.16f);
            Color pot = burnt ? new Color(0.07f, 0.05f, 0.05f) : seed % 2 == 0 ? new Color(0.27f, 0.29f, 0.36f) : new Color(0.62f, 0.36f, 0.22f);
            canvas.Rect(8, 40, 28, 2, shade);
            canvas.Line(22, 2, 7, 40, wood.Darkened(0.35f), 2);
            canvas.Line(22, 2, 36, 40, wood.Darkened(0.35f), 2);
            canvas.Rect(20, 1, 5, 4, wood.Darkened(0.5f));
            canvas.Line(13, 37, 30, 40, wood.Darkened(0.55f), 3);
            canvas.Line(30, 36, 14, 40, wood.Darkened(0.45f), 3);
            foreach (int x in new[] { 10, 16, 26, 32 })
            {
                canvas.Ellipse(x, 37, 6, 5, new Color(0.48f, 0.47f, 0.46f));
                canvas.Rect(x + 1, 37, 3, 1, new Color(0.66f, 0.65f, 0.63f));
            }

            int px = done ? 28 : 13;
            int py = done ? 28 : 17;
            int width = done ? 15 : 19;
            int height = done ? 12 : 15;
            if (!done)
            {
                canvas.Line(22, 4, 22, 11, iron);
                canvas.Line(px + 1, py + 2, 22, 10, iron);
                canvas.Line(px + width - 2, py + 2, 22, 10, iron);
            }

            canvas.Ellipse(px, py, width, height, pot);
            canvas.Rect(px + 2, py + 1, width - 4, 4, pot);
            canvas.Rect(px, py, width, 2, pot.Lightened(0.3f));
            canvas.Rect(px + 3, py + 6, 2, 4, pot.Lightened(0.22f));
            if (!done && !burnt)
            {
                canvas.Rect(px + 2, py - 1, width - 4, 1, new Color(0.84f, 0.52f, 0.2f));
                canvas.Line(px + 12, py - 1, px + 19, py - 9, wood.Lightened(0.2f), 2);
            }

            return canvas;
        });

    /// <summary>Draws the fire under a cauldron and what rises from it: nothing but a glow (0), flames and white steam (1) or low flames and black smoke (2).</summary>
    public static void PotFire(CanvasItem canvas, Vector2 foot, double clock, int seed, int mode)
    {
        if (mode == 0)
        {
            canvas.DrawRect(new Rect2(foot.X - 6f, foot.Y - 4f, 13f, 3f), new Color(1f, 0.4f, 0.1f, 0.22f + (0.08f * MathF.Sin((float)clock * 2f))));
            return;
        }

        canvas.DrawRect(new Rect2(foot.X - 14f, foot.Y - 3f, 29f, 6f), new Color(1f, 0.6f, 0.2f, 0.12f));
        for (int i = 0; i < 4; i++)
        {
            float flick = 3f + (4f * (0.5f + (0.5f * MathF.Sin((float)(clock * 11d) + (i * 2.4f) + seed))));
            Vector2 at = new(foot.X - 7f + (i * 4f), foot.Y - 3f);
            canvas.DrawRect(new Rect2(at.X, at.Y - flick, 2f, flick), new Color(1f, 0.55f, 0.12f));
            canvas.DrawRect(new Rect2(at.X, at.Y - (flick / 2f), 1f, flick / 2f), new Color(1f, 0.86f, 0.35f));
        }

        int puffs = mode == 2 ? 11 : 6;
        for (int i = 0; i < puffs; i++)
        {
            float rise = (float)(((clock * (mode == 2 ? 0.3d : 0.42d)) + (i / (double)puffs)) % 1d);
            float size = 4f + (rise * (mode == 2 ? 11f : 6f));
            float sway = MathF.Sin((float)clock + (i * 2f)) * 5f * rise;
            float thin = 1f - (rise * rise);
            Color color = mode == 2 ? new Color(0.09f, 0.08f, 0.08f, 0.85f * thin) : new Color(0.94f, 0.95f, 0.97f, 0.7f * thin);
            Vector2 at = new(MathF.Round(foot.X + sway - (size / 2f)), MathF.Round(foot.Y - 30f - (rise * (mode == 2 ? 58f : 30f))));
            canvas.DrawRect(new Rect2(at, new Vector2(MathF.Round(size), MathF.Round(size * 0.75f))), color);
            canvas.DrawRect(new Rect2(at + new Vector2(1f, -1f), new Vector2(MathF.Round(size) - 2f, 1f)), color);
        }
    }

    /// <summary>Paints a leaning pole with a crossbar, with the kite's string wound round it, or with the kite lying folded at its foot.</summary>
    public static PixelCanvas KitePole(int seed, bool reeled)
        => Cached($"kitepole:{seed % 4}:{reeled}", () =>
        {
            PixelCanvas canvas = new(32, 62);
            Color color = kiteColors[Math.Abs(seed) % kiteColors.Length];
            canvas.Rect(10, 60, 14, 2, shade);
            canvas.Line(15, 60, 18, 4, wood.Darkened(0.2f), 3);
            canvas.Line(11, 12, 25, 10, wood.Darkened(0.3f), 2);
            if (reeled)
            {
                canvas.Polygon([new Vector2I(18, 56), new Vector2I(24, 50), new Vector2I(31, 58), new Vector2I(23, 61)], color);
                canvas.Line(18, 56, 31, 58, wood.Lightened(0.2f));
                canvas.Line(24, 50, 23, 61, wood.Lightened(0.2f));
                canvas.Rect(3, 56, 8, 5, paper);
                canvas.Frame(3, 56, 8, 5, ink);
            }
            else
            {
                canvas.Line(18, 6, 14, 30, paper.Darkened(0.2f));
                canvas.Line(14, 30, 17, 44, paper.Darkened(0.2f));
                canvas.Rect(12, 29, 6, 5, paper);
                canvas.Frame(12, 29, 6, 5, ink);
            }

            return canvas;
        });

    /// <summary>Draws the kite caught at the top of its pole, rocking in the wind with its tail of ribbons streaming.</summary>
    public static void Kite(CanvasItem canvas, Vector2 top, double clock, int seed)
    {
        Color color = kiteColors[Math.Abs(seed) % kiteColors.Length];
        float rock = MathF.Round((MathF.Sin((float)clock * 2.3f) * 2f) + MathF.Sin((float)clock * 5.1f));
        Vector2 center = top + new Vector2(8f + rock, -6f - MathF.Abs(rock));
        Vector2 up = center + new Vector2(2f, -11f);
        Vector2 right = center + new Vector2(10f, 0f);
        Vector2 down = center + new Vector2(-2f, 10f);
        Vector2 left = center + new Vector2(-9f, -3f);
        canvas.DrawLine(top, center, paper.Darkened(0.2f), 1f);
        canvas.DrawColoredPolygon([up, right, center], color);
        canvas.DrawColoredPolygon([center, right, down], color.Darkened(0.25f));
        canvas.DrawColoredPolygon([center, down, left], color.Lightened(0.2f));
        canvas.DrawColoredPolygon([left, up, center], color.Darkened(0.1f));
        canvas.DrawLine(up, down, wood, 1f);
        canvas.DrawLine(left, right, wood, 1f);
        canvas.DrawPolyline([up, right, down, left, up], ink, 1f);
        Vector2 last = down;
        for (int i = 1; i <= 5; i++)
        {
            Vector2 next = down + new Vector2(i * 4f, (i * 3f) + MathF.Round(MathF.Sin((float)(clock * 6d) - i) * 2f));
            canvas.DrawLine(last, next, paper.Darkened(0.3f), 1f);
            canvas.DrawRect(new Rect2(next.X - 1f, next.Y - 1f, 3f, 2f), kiteColors[(Math.Abs(seed) + i) % kiteColors.Length]);
            last = next;
        }
    }
}
