namespace Markwardt.ZombieSurvival;

/// <summary>Where the muzzle of a held weapon is on screen, so the flash and tracer start at the barrel.</summary>
public static class ShotLook
{
    /// <summary>Returns the muzzle of a weapon style as pixels in front of the feet and up from them.</summary>
    public static Vector2 Muzzle(WeaponStyle style)
        => Enum.TryParse(style.ToString(), out FigureWeapon weapon) && FigureWeaponArt.IsRanged(weapon) ? FigureWeaponArt.Muzzle(weapon) : new Vector2(20f, 26f);
}
