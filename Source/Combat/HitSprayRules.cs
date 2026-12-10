namespace Markwardt.ZombieSurvival;

/// <summary>The way blood leaves a body shows what struck it and from where.</summary>
public static class HitSprayRules
{
    /// <summary>Returns the burst of a melee blow that goes one way: blades fling a long thin arc, everything blunt knocks out heavy gobs.</summary>
    public static FxKind Melee(WeaponStyle style, bool toRight)
        => style is WeaponStyle.Knife or WeaponStyle.Machete or WeaponStyle.FireAxe or WeaponStyle.Cleaver
            ? (toRight ? FxKind.SlashRight : FxKind.SlashLeft)
            : (toRight ? FxKind.BluntRight : FxKind.BluntLeft);

    /// <summary>Returns the burst of a bullet, bolt or arrow that flew one way: a fine fast spray out of the far side.</summary>
    public static FxKind Shot(bool toRight)
        => toRight ? FxKind.ShotRight : FxKind.ShotLeft;

    /// <summary>Returns whether a burst is blood of any shape, which falls and leaves stains.</summary>
    public static bool IsBlood(FxKind kind)
        => kind is FxKind.Blood or (>= FxKind.SlashLeft and <= FxKind.ShotRight);

    /// <summary>Returns the way a blood burst leaves the body: -1 left, 1 right, 0 all round.</summary>
    public static int Direction(FxKind kind)
        => kind switch
        {
            FxKind.SlashLeft or FxKind.BluntLeft or FxKind.ShotLeft => -1,
            FxKind.SlashRight or FxKind.BluntRight or FxKind.ShotRight => 1,
            _ => 0,
        };

    /// <summary>Returns the drops of a blood burst: how many, how fast, the angles they leave at when thrown to the right and the share of them that are big.</summary>
    public static (int Count, float Speed, float From, float To, float Big) Spray(FxKind kind)
        => kind switch
        {
            FxKind.SlashLeft or FxKind.SlashRight => (14, 96f, -1.25f, -0.35f, 0.18f),
            FxKind.BluntLeft or FxKind.BluntRight => (9, 62f, -1.1f, 0.15f, 0.85f),
            FxKind.ShotLeft or FxKind.ShotRight => (13, 128f, -0.5f, 0.12f, 0.15f),
            _ => (9, 70f, -MathF.PI, 0f, 0.4f),
        };
}
