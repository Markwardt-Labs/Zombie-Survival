namespace Markwardt.ZombieSurvival;

/// <summary>What people strapped to, sprayed on or patched their parked vehicles with.</summary>
internal static class VehicleExtras
{
    public static void RoofRack(PixelCanvas p, int x, int width)
    {
        p.Rect(x, 4, width, 1, StreetPalette.Iron.Light);
        p.Rect(x + 2, 5, 1, 2, StreetPalette.Iron.Dark);
        p.Rect(x + width - 3, 5, 1, 2, StreetPalette.Iron.Dark);
    }

    // Suitcases and a rolled blanket, drawn above a roof whose top is at row 5 or 6.
    public static void Luggage(PixelCanvas p, int x)
    {
        p.Rect(x, 0, 8, 5, StreetPalette.Hex(0x7a4a34));
        p.Rect(x, 0, 8, 1, StreetPalette.Hex(0x9a6a48));
        p.Rect(x + 3, 0, 1, 5, StreetPalette.Hex(0xc8a050));
        p.Rect(x + 9, 1, 7, 4, StreetPalette.Hex(0x4a5a7a));
        p.Rect(x + 9, 1, 7, 1, StreetPalette.Hex(0x6a7a9a));
        p.Ellipse(x + 15, 0, 7, 6, StreetPalette.Hex(0x8a8a62));
        p.Rect(x + 18, 0, 1, 6, StreetPalette.Hex(0x4a4a34));
    }

    public static void Mattress(PixelCanvas p, int x, int width)
    {
        p.Rect(x, 1, width, 4, StreetPalette.Hex(0xc8c0ac));
        p.Rect(x, 3, width, 1, StreetPalette.Hex(0x8a8aa8));
        p.Rect(x + 6, 0, 1, 6, StreetPalette.Hex(0x6a4a2c));
        p.Rect(x + width - 7, 0, 1, 6, StreetPalette.Hex(0x6a4a2c));
    }

    public static void Bicycle(PixelCanvas p, int x)
    {
        p.Ellipse(x, 0, 6, 6, StreetPalette.Rubber.Mid);
        p.Ellipse(x + 2, 2, 2, 2, StreetPalette.Steel.Mid);
        p.Ellipse(x + 16, 0, 6, 6, StreetPalette.Rubber.Mid);
        p.Ellipse(x + 18, 2, 2, 2, StreetPalette.Steel.Mid);
        p.Line(x + 3, 3, x + 10, 0, StreetPalette.Hex(0xc8a030), 1);
        p.Line(x + 10, 0, x + 19, 3, StreetPalette.Hex(0xc8a030), 1);
        p.Line(x + 3, 3, x + 12, 4, StreetPalette.Hex(0xc8a030), 1);
    }

    public static void Ladder(PixelCanvas p, int x, int y, int length)
    {
        p.Rect(x, y, length, 1, StreetPalette.Steel.Light);
        p.Rect(x, y + 3, length, 1, StreetPalette.Steel.Dark);
        for (int rung = x + 2; rung < x + length; rung += 5)
        {
            p.Rect(rung, y, 1, 4, StreetPalette.Steel.Mid);
        }
    }

    // The mark searchers sprayed on a vehicle they had checked.
    public static void SprayCross(PixelCanvas p, int x, int y, Color paint)
    {
        p.Line(x, y, x + 8, y + 8, paint, 2);
        p.Line(x + 8, y, x, y + 8, paint, 2);
        p.Rect(x + 7, y + 8, 1, 3, paint.WithAlpha(0.8f));
    }

    public static void Chevrons(PixelCanvas p, int x, int y, int width, int height, Color first, Color second)
    {
        for (int row = 0; row < height; row++)
        {
            for (int column = 0; column < width; column++)
            {
                p.Set(x + column, y + row, (column + row) / 5 % 2 == 0 ? first : second);
            }
        }
    }

    // A window blown out and taped over with sheeting.
    public static void TapedPlastic(PixelCanvas p, int x, int y, int width, int height)
    {
        Color sheet = StreetPalette.Hex(0xaab4ac);
        p.Rect(x, y, width, height, sheet);
        p.Line(x, y + 1, x + width - 1, y + height - 2, sheet.Shadowed(0.2f), 1);
        p.Rect(x, y, width, 1, StreetPalette.Hex(0x8a7a58));
        p.Rect(x, y + height - 1, width, 1, StreetPalette.Hex(0x8a7a58));
        p.Line(x + 2, y, x + width - 3, y + height - 1, StreetPalette.Hex(0x8a7a58), 2);
    }

    public static void Plywood(PixelCanvas p, int x, int y, int width, int height)
    {
        StreetRamp wood = StreetPalette.WoodGrey;
        p.Rect(x, y, width, height, wood.Mid);
        p.Rect(x, y, width, 1, wood.Light);
        p.Rect(x, y + (height / 2), width, 1, wood.Dark);
        p.Set(x + 1, y + 2, StreetPalette.Iron.Deep);
        p.Set(x + width - 2, y + 2, StreetPalette.Iron.Deep);
    }
}
