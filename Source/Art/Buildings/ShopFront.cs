namespace Markwardt.ZombieSurvival;

/// <summary>Paints a shop ground floor: pilasters, display window, door, awning and sign.</summary>
internal static class ShopFront
{
    public static int Paint(FacadeContext f, int x0, int x1, ShopFrontOptions o)
    {
        FacadeCanvas c = f.C;
        int h = f.H;
        int wallW = x1 - x0 + 1;
        int layout = o.Layout == 2 && wallW < 140 ? f.Pick(0, 1) : o.Layout;
        int doorW = o.DoorWidth;
        int doorX = layout switch { 0 => x0 + 9 + (doorW / 2) + 3, 1 => x1 - 9 - (doorW / 2) - 3, _ => (x0 + x1) / 2 };
        int winTop = h - 54;
        int winH = 43;

        c.Rect(x0, h - 10, wallW, 10, o.BulkheadRamp.Base);
        FacadeWalls.Fill(f, x0, winTop + winH - 1, wallW, 11, o.Bulkhead, o.BulkheadRamp);
        FacadeWalls.Pilaster(c, x0, winTop - 4, 6, h - winTop + 4, o.Frame);
        FacadeWalls.Pilaster(c, x1 - 5, winTop - 4, 6, h - winTop + 4, o.Frame);
        FacadeWalls.Plinth(f, x0, wallW, 5, o.BulkheadRamp);

        int left = x0 + 7;
        int right = x1 - 6;
        int doorLo = doorX - (doorW / 2) - 3;
        int doorHi = doorX + (doorW / 2) + 3;
        if (layout == 2)
        {
            WindowIn(f, left, doorLo - 1, winTop, winH, o);
            WindowIn(f, doorHi + 1, right, winTop, winH, o);
        }
        else if (layout == 0)
        {
            WindowIn(f, doorHi + 1, right, winTop, winH, o);
        }
        else
        {
            WindowIn(f, left, doorLo - 1, winTop, winH, o);
        }

        int bottom = FacadeOpenings.Stoop(f, doorX, doorW, f.Chance(0.5f) ? 1 : 0, Ramp.Of(new Color(0.5f, 0.5f, 0.54f)));
        FacadeOpenings.Door(f, doorX, bottom, doorW, 46, o.DoorRamp, o.Frame, o.Door);
        f.DoorX = doorX;
        f.DoorW = doorW;
        c.Rect(x0, winTop - 5, wallW, 1, new Color(0.06f, 0.05f, 0.08f, 0.3f));

        if (o.Awning is (Color a, Color b))
        {
            FacadeDecor.Awning(f, x0 + 2, h - 61, wallW - 4, 11, a, b, o.Striped);
        }

        int signY = h - 76;
        switch (o.Sign)
        {
            case ShopSign.Board:
                FacadeDecor.SignBoard(f, x0 + 8, signY, wallW - 16, 12, o.SignRamp, o.SignText, f.Name);
                break;
            case ShopSign.Neon:
                FacadeDecor.NeonSign(f, x0 + 10, signY, wallW - 20, 12, f.Name, o.SignText);
                break;
            default:
                f.SignY = signY;
                break;
        }

        return doorX;
    }

    private static void WindowIn(FacadeContext f, int x0, int x1, int top, int height, ShopFrontOptions o)
    {
        int w = x1 - x0 + 1;
        if (w < 20)
        {
            return;
        }

        FacadeParts.ShopWindow(f, x0, top, w, height, o.Frame, o.Display, o.Decal, o.Dividers);
    }
}
