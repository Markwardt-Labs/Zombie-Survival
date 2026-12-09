namespace Markwardt.ZombieSurvival;

internal static partial class AmbientLoopArt
{
    private static PixelCanvas PaintEleventh(AmbientLoopKind kind, int frame, int variant)
        => kind switch
        {
            AmbientLoopKind.ScreenFlicker => ScreenFlicker(frame, variant),
            AmbientLoopKind.VentHiss => VentHiss(frame),
            AmbientLoopKind.BannerSwing => BannerSwing(frame, variant),
            AmbientLoopKind.TapDrip => TapDrip(frame),
            _ => DriftSmoke(frame, variant),
        };

    // A screen on its last battery: mostly dark with a faint wash, then a red fault bar, then a few pale scan lines. The change is slow (a little over two a second) and never a full flash.
    private static PixelCanvas ScreenFlicker(int frame, int variant)
    {
        int w = variant == 0 ? 10 : 20;
        int h = variant == 0 ? 12 : 26;
        PixelCanvas c = new(w, h);
        switch (frame)
        {
            case 0:
                c.Rect(1, 1, w - 2, h - 2, StreetPalette.Hex(0x3a5a68).WithAlpha(0.18f));
                c.Set(w - 3, 2, StreetPalette.Hex(0x9ac8d8).WithAlpha(0.5f));
                break;
            case 1:
                c.Rect(1, h / 2, w - 2, Math.Max(2, h / 6), StreetPalette.Hex(0xc03a34).WithAlpha(0.7f));
                c.Rect(1, 1, w - 2, h - 2, StreetPalette.Hex(0x4a2a2a).WithAlpha(0.15f));
                break;
            default:
                for (int y = 2; y < h - 1; y += 3)
                {
                    c.Rect(1, y, w - 2, 1, StreetPalette.Hex(0xa8dce8).WithAlpha(0.55f));
                }

                c.Rect(2, 2, 2, 2, StreetPalette.Hex(0xe8f4f8).WithAlpha(0.8f));
                break;
        }

        return c;
    }

    private static PixelCanvas VentHiss(int frame)
    {
        PixelCanvas c = new(12, 20);
        Puffs(c, frame, 6, 19, StreetPalette.Hex(0xe8ecee), 4);
        c.Rect(5, 18, 2, 2, StreetPalette.Hex(0xe8ecee).WithAlpha(0.9f));
        return c;
    }

    private static PixelCanvas BannerSwing(int frame, int variant)
    {
        PixelCanvas c = new(16, 32);
        Color field = variant == 0 ? StreetPalette.Hex(0x2a3a7a) : variant == 1 ? StreetPalette.Hex(0x7a2a2a) : StreetPalette.Hex(0xc8c4b0);
        float[] sway = [-2.4f, 0f, 2.4f, 1.1f];
        float amount = sway[frame % 4];
        for (int y = 2; y < 30; y++)
        {
            float t = (y - 2) / 27f;
            int shift = (int)MathF.Round(amount * t * t);
            int width = 14 - (int)(t * 5f);
            Color row = y % 5 == 1 ? field.Highlighted(0.2f) : field;
            if (frame % 2 == 1 && y % 7 == 0)
            {
                row = row.Shadowed(0.18f);
            }

            c.Rect(1 + shift, y, width, 1, row);
            c.Set(1 + shift, y, row.Shadowed(0.3f));
        }

        for (int i = 0; i < 3; i++)
        {
            int y = 8 + (i * 6);
            int shift = (int)MathF.Round(amount * ((y - 2) / 27f) * ((y - 2) / 27f));
            c.Rect(3 + shift, y, 10 - i, 1, StreetPalette.Hex(0xe0dcd0).WithAlpha(0.75f));
        }

        c.Rect(0, 1, 2, 3, StreetPalette.Steel.Light);
        return c;
    }

    private static PixelCanvas TapDrip(int frame)
    {
        PixelCanvas c = new(4, 16);
        Color water = StreetPalette.Hex(0x8ab8e0);
        switch (frame)
        {
            case 0:
                c.Rect(1, 0, 2, 2, water.WithAlpha(0.9f));
                c.Set(1, 2, water.WithAlpha(0.6f));
                break;
            case 1:
                c.Rect(1, 6, 2, 3, water.WithAlpha(0.9f));
                c.Set(2, 5, water.WithAlpha(0.5f));
                break;
            default:
                c.Rect(0, 14, 4, 1, water.WithAlpha(0.7f));
                c.Set(0, 13, water.WithAlpha(0.8f));
                c.Set(3, 13, water.WithAlpha(0.8f));
                c.Set(1, 15, water.WithAlpha(0.6f));
                break;
        }

        return c;
    }

    // A trail that rises and leans to the right more the higher it climbs; the canister smoke is red, the smoking rack grey.
    private static PixelCanvas DriftSmoke(int frame, int variant)
    {
        PixelCanvas c = new(14, variant == 1 ? 28 : 30);
        Color color = variant == 1 ? StreetPalette.Hex(0xd86a50) : StreetPalette.Hex(0xb8b4b0);
        int height = c.Height;
        for (int i = 0; i < 5; i++)
        {
            float t = ((i / 5f) + (frame * 0.25f)) % 1f;
            int y = height - 2 - (int)(t * (height - 5));
            int x = 2 + (int)(t * 8f) + (int)MathF.Round(MathF.Sin((t * 6f) + i) * 1f);
            int r = 1 + (int)(t * 2f);
            c.Ellipse(x - r, y - r, (r * 2) + 1, (r * 2) + 1, color.WithAlpha(0.8f - (t * 0.55f)));
        }

        return c;
    }
}
