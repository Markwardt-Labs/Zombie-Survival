namespace Markwardt.ZombieSurvival;

/// <summary>Drawing helpers for interior sprites, added to <see cref="PixelCanvas"/>.</summary>
internal static class InteriorBrush
{
    extension(PixelCanvas c)
    {
        /// <summary>A box with a dark outline, light top and left edges and dark bottom and right edges.</summary>
        public void Part(int x, int y, int w, int h, InteriorMat m)
        {
            c.Rect(x, y, w, h, m.Deep);
            if (w <= 2 || h <= 2)
            {
                return;
            }

            c.Rect(x + 1, y + 1, w - 2, h - 2, m.Mid);
            c.Rect(x + 1, y + 1, w - 2, 1, m.Light);
            c.Rect(x + 1, y + 1, 1, h - 2, m.Light);
            c.Rect(x + 1, y + h - 2, w - 2, 1, m.Dark);
            c.Rect(x + w - 2, y + 1, 1, h - 2, m.Dark);
            c.Set(x + 1, y + 1, m.Hi);
        }

        /// <summary>A part with its four corner pixels left as they were, which reads as rounded.</summary>
        public void Round(int x, int y, int w, int h, InteriorMat m)
        {
            Color a = c.Get(x, y);
            Color b = c.Get(x + w - 1, y);
            Color d = c.Get(x, y + h - 1);
            Color e = c.Get(x + w - 1, y + h - 1);
            c.Part(x, y, w, h, m);
            c.Put(x, y, a);
            c.Put(x + w - 1, y, b);
            c.Put(x, y + h - 1, d);
            c.Put(x + w - 1, y + h - 1, e);
            c.Set(x + 1, y + 1, m.Deep);
            c.Set(x + w - 2, y + 1, m.Deep);
            c.Set(x + 1, y + h - 2, m.Deep);
            c.Set(x + w - 2, y + h - 2, m.Deep);
            c.Set(x + 1, y + 2, m.Light);
            c.Set(x + 2, y + 1, m.Light);
        }

        /// <summary>A flat slab without outline: mid fill, light top row, dark bottom row.</summary>
        public void Slab(int x, int y, int w, int h, InteriorMat m)
        {
            c.Rect(x, y, w, h, m.Mid);
            c.Rect(x, y, w, 1, m.Light);
            c.Rect(x, y + h - 1, w, 1, m.Dark);
        }

        /// <summary>Fills a box with wood boards, running along x unless vertical.</summary>
        public void Planks(int x, int y, int w, int h, InteriorMat m, RandomNumberGenerator r, int board, bool vertical = false)
        {
            c.Rect(x, y, w, h, m.Mid);
            int length = vertical ? h : w;
            int across = vertical ? w : h;
            for (int b = 0; b < across; b += board)
            {
                int size = Math.Min(board, across - b);
                int shift = r.RandiRange(0, 12);
                for (int s = 0; s < length; s++)
                {
                    int px = vertical ? x + b : x + s;
                    int py = vertical ? y + s : y + b;
                    if (vertical)
                    {
                        c.Set(px, py, m.Light);
                        c.Set(px + size - 1, py, m.Dark);
                    }
                    else
                    {
                        c.Set(px, py, m.Light);
                        c.Set(px, py + size - 1, m.Dark);
                    }
                }

                for (int g = 0; g < length / 5; g++)
                {
                    int s = r.RandiRange(0, length - 1);
                    int o = r.RandiRange(1, Math.Max(1, size - 2));
                    Color tone = r.Randf() < 0.5f ? m.Dark : m.Light;
                    c.Set(vertical ? x + b + o : x + s, vertical ? y + s : y + b + o, tone);
                }

                int joint = x + 3 + (shift * 3 % Math.Max(1, length - 4));
                if (!vertical && size > 2 && length > 14)
                {
                    c.Rect(joint, y + b + 1, 1, size - 2, m.Deep);
                }
            }
        }

        /// <summary>Sprinkles random pixels of a color over a box.</summary>
        public void Dots(int x, int y, int w, int h, Color color, int count, RandomNumberGenerator r)
        {
            for (int i = 0; i < count; i++)
            {
                int px = x + r.RandiRange(0, w - 1);
                int py = y + r.RandiRange(0, h - 1);
                if (c.Get(px, py).A > 0.5f)
                {
                    c.Set(px, py, color);
                }
            }
        }

        /// <summary>Darkens and lightens a share of the opaque pixels in a box.</summary>
        public void Grime(int x, int y, int w, int h, RandomNumberGenerator r, float amount = 0.1f, float strength = 0.1f)
        {
            for (int py = y; py < y + h; py++)
            {
                for (int px = x; px < x + w; px++)
                {
                    Color color = c.Get(px, py);
                    if (color.A > 0.5f && r.Randf() < amount)
                    {
                        c.Put(px, py, r.Randf() < 0.65f ? color.Shadowed(strength) : color.Highlighted(strength * 0.7f));
                    }
                }
            }
        }

        /// <summary>Settles pale dust on the top most opaque pixel of random columns.</summary>
        public void Dust(int x, int y, int w, int h, RandomNumberGenerator r, float amount = 0.3f)
        {
            for (int px = x; px < x + w; px++)
            {
                if (r.Randf() > amount)
                {
                    continue;
                }

                for (int py = y; py < y + h; py++)
                {
                    Color color = c.Get(px, py);
                    if (color.A > 0.5f)
                    {
                        c.Put(px, py, color.Mixed(InteriorPalette.Dust, 0.55f));
                        break;
                    }
                }
            }
        }

        /// <summary>Turns every opaque pixel touching transparency (or the canvas edge) into an outline.</summary>
        public void Seal()
        {
            List<Vector2I> edge = [];
            for (int py = 0; py < c.Height; py++)
            {
                for (int px = 0; px < c.Width; px++)
                {
                    if (c.Get(px, py).A < 0.5f)
                    {
                        continue;
                    }

                    bool open = px == 0 || py == 0 || px == c.Width - 1 || py == c.Height - 1
                        || c.Get(px - 1, py).A < 0.5f || c.Get(px + 1, py).A < 0.5f || c.Get(px, py - 1).A < 0.5f || c.Get(px, py + 1).A < 0.5f;
                    if (open)
                    {
                        edge.Add(new Vector2I(px, py));
                    }
                }
            }

            foreach (Vector2I p in edge)
            {
                Color color = c.Get(p.X, p.Y);
                c.Put(p.X, p.Y, color.Mixed(InteriorPalette.Outline, 0.78f).WithAlpha(1f));
            }
        }

        /// <summary>A small round bulb, used for knobs, handles and buttons.</summary>
        public void Knob(int x, int y, Color color)
        {
            c.Set(x, y, color.Highlighted(0.4f));
            c.Set(x + 1, y, color);
            c.Set(x, y + 1, color.Shadowed(0.2f));
            c.Set(x + 1, y + 1, color.Shadowed(0.4f));
        }

        /// <summary>A bottle with a neck and a lighter shine column.</summary>
        public void Bottle(int x, int y, int h, Color color, bool label = false)
        {
            int neck = Math.Max(2, h / 3);
            c.Rect(x + 1, y, 1, neck, color.Shadowed(0.3f));
            c.Rect(x, y + neck, 3, h - neck, color);
            c.Rect(x + 2, y + neck, 1, h - neck, color.Shadowed(0.3f));
            c.Set(x, y + neck + 1, color.Highlighted(0.45f));
            c.Set(x, y + neck + 2, color.Highlighted(0.3f));
            c.Set(x + 1, y, color.Shadowed(0.55f));
            if (label && h > 6)
            {
                c.Rect(x, y + h - 4, 3, 2, InteriorPalette.Hex(0xd8d0b8));
            }
        }

        /// <summary>A row of book spines in varied colors and heights, standing on y + h.</summary>
        public void Books(int x, int y, int w, int h, RandomNumberGenerator r, bool tilt = true)
        {
            int px = x;
            while (px < x + w - 1)
            {
                int bw = r.RandiRange(2, 4);
                if (px + bw > x + w)
                {
                    bw = x + w - px;
                }

                int bh = h - r.RandiRange(0, Math.Max(1, h / 4));
                Color color = InteriorPalette.Pick(r, InteriorPalette.BookColors);
                if (tilt && r.Randf() < 0.07f && px + bw + 2 < x + w)
                {
                    c.Line(px + 3, y + h - bh, px + 3 + bw, y + h - bh + 1, color.Shadowed(0.3f), 1);
                    c.Rect(px + 1, y + h - bh + 1, bw, bh - 1, color.Shadowed(0.2f));
                    px += bw + 2;
                    continue;
                }

                c.Rect(px, y + h - bh, bw, bh, color);
                c.Rect(px, y + h - bh, 1, bh, color.Highlighted(0.25f));
                c.Rect(px + bw - 1, y + h - bh, 1, bh, color.Shadowed(0.35f));
                if (bh > 5)
                {
                    c.Rect(px, y + h - bh + 2, bw, 1, color.Highlighted(0.5f).Mixed(color, 0.35f));
                }

                px += bw;
            }
        }

        /// <summary>A row of canned and boxed goods standing on y + h.</summary>
        public void Goods(int x, int y, int w, int h, RandomNumberGenerator r)
        {
            int px = x;
            while (px < x + w - 2)
            {
                int kind = r.RandiRange(0, 3);
                Color label = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
                if (kind == 0)
                {
                    int ch = Math.Min(h, r.RandiRange(4, 5));
                    c.Rect(px, y + h - ch, 4, ch, InteriorPalette.Steel.Mid);
                    c.Rect(px, y + h - ch + 1, 4, ch - 2, label);
                    c.Rect(px, y + h - ch, 1, ch, InteriorPalette.Steel.Hi);
                    c.Rect(px + 3, y + h - ch, 1, ch, label.Shadowed(0.35f));
                    c.Rect(px + 1, y + h - ch + 2, 2, 1, label.Highlighted(0.5f));
                    px += 4;
                }
                else if (kind == 1)
                {
                    int bh = Math.Min(h, r.RandiRange(6, 8));
                    int bw = r.RandiRange(4, 6);
                    c.Rect(px, y + h - bh, bw, bh, label);
                    c.Rect(px, y + h - bh, bw, 1, label.Highlighted(0.3f));
                    c.Rect(px, y + h - bh, 1, bh, label.Highlighted(0.2f));
                    c.Rect(px + bw - 1, y + h - bh, 1, bh, label.Shadowed(0.35f));
                    c.Rect(px + 1, y + h - bh + 2, bw - 2, 2, label.Highlighted(0.55f));
                    px += bw;
                }
                else if (kind == 2)
                {
                    int bh = Math.Min(h, r.RandiRange(6, 9));
                    c.Bottle(px, y + h - bh, bh, label, true);
                    px += 3;
                }
                else
                {
                    int bh = Math.Min(h, 5);
                    c.Rect(px, y + h - bh, 5, bh, InteriorPalette.Cardboard.Mid);
                    c.Rect(px, y + h - bh, 5, 1, InteriorPalette.Cardboard.Light);
                    c.Rect(px + 4, y + h - bh, 1, bh, InteriorPalette.Cardboard.Dark);
                    c.Rect(px + 1, y + h - bh + 2, 3, 1, label);
                    px += 5;
                }

                px += r.RandiRange(0, 1);
            }
        }
    }
}
