namespace Markwardt.ZombieSurvival;

/// <summary>What a prop is as far as ground collision goes.</summary>
public enum ColliderClass
{
    /// <summary>Stands on the ground and stops people.</summary>
    Blocks,

    /// <summary>Lies flat on the ground (decals, rugs, mats, puddles, glass, paper) and is walked over.</summary>
    Flat,

    /// <summary>Hangs on a wall or the ceiling, above the ground.</summary>
    Wall,

    /// <summary>A tall effect such as smoke that is never solid.</summary>
    Effect,

    /// <summary>Too small to stop anyone: coins, papers, small litter.</summary>
    Tiny,
}

/// <summary>Decides, from the catalog data alone, whether a prop must block. Every prop that stands on the ground blocks unless it is flat, on a wall, an effect or very small.</summary>
public static class ColliderRule
{
    /// <summary>A sprite narrower than this and lower than <see cref="TinyHeight"/> is too small to block.</summary>
    public static readonly int TinyWidth = 10;

    /// <summary>A sprite lower than this and narrower than <see cref="TinyWidth"/> is too small to block.</summary>
    public static readonly int TinyHeight = 12;

    /// <summary>The narrowest blocker a blocking prop gets, so even a pole stops a character.</summary>
    public static readonly int MinFootWidth = 6;

    /// <summary>The share of the sprite width a blocker covers, except for props at least 1.4 times as tall as wide (poles, signs, trees), whose sprite is mostly arms or a canopy.</summary>
    public static readonly float FootShare = 0.6f;

    /// <summary>The share of the painted base (the widest opaque span of the lowest rows, as deep as the foot) that a blocker covers, for every blocking prop: the base is where a person stands against the prop, so it must not be narrower than what is drawn there.</summary>
    public static readonly float BaseShare = 0.9f;

    private static readonly string[] effects = ["smoke_plume", "flare_plume"];

    private static readonly string[] flatStreet = ["mattress_st"];

    /// <summary>Returns whether a sprite is too small to block.</summary>
    public static bool IsTiny(int width, int height)
        => width < TinyWidth && height < TinyHeight;

    /// <summary>Returns the class of an outdoor prop.</summary>
    public static ColliderClass Of(StreetPropDef def)
    {
        if (effects.Contains(def.Id))
        {
            return ColliderClass.Effect;
        }

        if (def.FootDepth == 0 || flatStreet.Contains(def.Id))
        {
            return ColliderClass.Flat;
        }

        return IsTiny(def.Width, def.Height) ? ColliderClass.Tiny : ColliderClass.Blocks;
    }

    /// <summary>Returns the class of a piece of furniture or decor.</summary>
    public static ColliderClass Of(PropDef def)
    {
        if (def.Placement is PropPlacement.Wall or PropPlacement.Ceiling || def.WallHeight > 0)
        {
            return ColliderClass.Wall;
        }

        if (def.Placement == PropPlacement.Flat || def.FootDepth == 0)
        {
            return ColliderClass.Flat;
        }

        return IsTiny(def.Width, def.Height) ? ColliderClass.Tiny : ColliderClass.Blocks;
    }

    /// <summary>Returns whether an outdoor prop must block.</summary>
    public static bool MustBlock(StreetPropDef def)
        => Of(def) == ColliderClass.Blocks;

    /// <summary>Returns whether a piece of furniture must block.</summary>
    public static bool MustBlock(PropDef def)
        => Of(def) == ColliderClass.Blocks;

    /// <summary>Returns the narrowest blocker width a blocking prop whose painted base is a width wide may have.</summary>
    public static int MinBaseWidth(int baseWidth)
        => Math.Max(MinFootWidth, (int)MathF.Ceiling(baseWidth * BaseShare));

    /// <summary>Returns the narrowest blocker width a blocking sprite of a size may have: a share of the sprite, or the minimum for a pole or tree whose sprite is much taller than wide (at least 1.4 times).</summary>
    public static int MinBlockerWidth(int width, int height)
        => height * 5 >= width * 7 ? MinFootWidth : Math.Max(MinFootWidth, (int)MathF.Ceiling(width * FootShare));
}
