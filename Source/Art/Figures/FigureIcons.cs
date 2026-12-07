namespace Markwardt.ZombieSurvival;

/// <summary>Inventory icons for the figure weapons.</summary>
public static class FigureIcons
{
    private static readonly Dictionary<FigureWeapon, Texture2D> cache = [];

    /// <summary>Returns a 24 by 24 outlined icon of the weapon, or a small fist for none.</summary>
    public static Texture2D Weapon(FigureWeapon weapon)
    {
        if (cache.TryGetValue(weapon, out Texture2D? known))
        {
            return known;
        }

        FigureBuffer b = new(24, 24);
        if (weapon == FigureWeapon.None)
        {
            DrawFist(b);
        }
        else
        {
            (float tail, float tip) = FigureWeaponArt.Extent(weapon);
            float scale = MathF.Min(1.5f, 25f / (tip - tail));
            float angle = FigureMath.Rad(-48f);
            float center = (tail + tip) / 2f * scale;
            Vector2 grip = new Vector2(12f, 12f) - (new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * center);
            if (weapon is FigureWeapon.FireAxe or FigureWeapon.Cleaver or FigureWeapon.FryingPan or FigureWeapon.HockeyStick)
            {
                grip += new Vector2(-1.5f, -1.5f);
            }

            FigureWeaponArt.Draw(b, weapon, grip, angle, scale);
        }

        b.Outline();
        ImageTexture texture = b.ToTexture();
        cache[weapon] = texture;
        return texture;
    }

    private static void DrawFist(FigureBuffer b)
    {
        Color skin = new(0.86f, 0.66f, 0.54f);
        b.Begin();
        b.Ellipse(12f, 13f, 6.5f, 5.5f, (u, v) => skin);
        b.Capsule(new Vector2(6f, 15f), new Vector2(4f, 20f), 3f, 3.4f, (t, w) => skin.Mixed(new Color(0.3f, 0.4f, 0.6f), 0.5f));
        b.Capsule(new Vector2(9f, 15f), new Vector2(14f, 12f), 1.3f, 1.3f, (t, w) => skin);
        b.End(0.3f);
        Color crease = skin.Shadowed(0.4f);
        for (int i = 0; i < 3; i++)
        {
            b.Stamp(new Vector2(15f + (i * 0.6f), 10.5f + (i * 2.5f)), crease);
            b.Stamp(new Vector2(16f + (i * 0.6f), 10.5f + (i * 2.5f)), crease);
        }
    }
}
