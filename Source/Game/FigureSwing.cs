namespace Markwardt.ZombieSurvival;

/// <summary>An arm movement of a survivor beyond the plain blow of their weapon.</summary>
public enum FigureSwing : byte
{
    /// <summary>The plain swing of the weapon in hand.</summary>
    None = 0,

    /// <summary>A two handed chop from behind the head down to the ground.</summary>
    Heavy = 1,

    /// <summary>A turn on the spot that carries the weapon round behind.</summary>
    Whirl = 2,

    /// <summary>An overhand throw with an empty weapon hand.</summary>
    Throw = 3,

    /// <summary>A rising cut from low behind to high in front.</summary>
    Backhand = 4,

    /// <summary>A level blow at chest height, drawn back and driven straight through.</summary>
    Sweep = 5,
}

/// <summary>The pure rules of <see cref="FigureSwing"/>: which swing a melee skill gives and how it travels to the other peers.</summary>
public static class SwingRules
{
    /// <summary>Returns the swing a melee level gives: the whirlwind turn once it hits behind, the heavy chop once it hits one more zombie.</summary>
    public static FigureSwing ForMelee(int level)
        => SkillRules.Whirlwind(level) ? FigureSwing.Whirl : SkillRules.ExtraTargets(level) > 0 ? FigureSwing.Heavy : FigureSwing.None;

    /// <summary>Returns the swing of a plain blow with no skill behind it, going through three ways of striking one after another.</summary>
    /// <param name="blow">How many plain blows came before this one.</param>
    public static FigureSwing Plain(int blow)
        => (blow % 3) switch
        {
            1 => FigureSwing.Backhand,
            2 => FigureSwing.Sweep,
            _ => FigureSwing.None,
        };

    /// <summary>Returns the clip the other peers are told: an attack with a swing of its own travels as its own clip number.</summary>
    public static AnimClip ToWire(AnimClip clip, FigureSwing swing)
        => clip != AnimClip.Attack ? clip : swing switch
        {
            FigureSwing.Heavy => AnimClip.HeavySwing,
            FigureSwing.Whirl => AnimClip.Whirl,
            FigureSwing.Throw => AnimClip.Throw,
            FigureSwing.Backhand => AnimClip.Backhand,
            FigureSwing.Sweep => AnimClip.Sweep,
            _ => AnimClip.Attack,
        };

    /// <summary>Splits a clip off the wire back into the clip the figure plays and its swing.</summary>
    public static (AnimClip Clip, FigureSwing Swing) FromWire(AnimClip wire)
        => wire switch
        {
            AnimClip.HeavySwing => (AnimClip.Attack, FigureSwing.Heavy),
            AnimClip.Whirl => (AnimClip.Attack, FigureSwing.Whirl),
            AnimClip.Throw => (AnimClip.Attack, FigureSwing.Throw),
            AnimClip.Backhand => (AnimClip.Attack, FigureSwing.Backhand),
            AnimClip.Sweep => (AnimClip.Attack, FigureSwing.Sweep),
            _ => (wire, FigureSwing.None),
        };
}
