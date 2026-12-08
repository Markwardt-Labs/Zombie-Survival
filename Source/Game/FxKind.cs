namespace Markwardt.ZombieSurvival;

/// <summary>Kinds of short visual bursts.</summary>
public enum FxKind : byte
{
    Blood = 0,
    Dust = 1,
    Wood = 2,
    Scare = 3,
    Spark = 4,

    /// <summary>A few slow grains of dust kicked up by a sprinting step; local only, never sent to peers.</summary>
    Puff = 5,
}
