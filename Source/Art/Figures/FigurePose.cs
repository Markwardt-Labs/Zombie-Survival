namespace Markwardt.ZombieSurvival;

/// <summary>Joint targets for one figure frame, in cell pixel coordinates.</summary>
internal sealed record FigurePose
{
    public float HipX { get; init; } = 32f;

    public float HipY { get; init; } = 41f;

    public float Lean { get; init; }

    public float HeadTilt { get; init; }

    public float HeadFwd { get; init; }

    public float Breath { get; init; }

    public Vector2 FootN { get; init; }

    public Vector2 FootF { get; init; }

    public float FootAngN { get; init; }

    public float FootAngF { get; init; }

    public float ArmNAngle { get; init; }

    public float ArmNReach { get; init; } = 0.95f;

    public float ArmNBend { get; init; } = 1f;

    public float ArmFAngle { get; init; }

    public float ArmFReach { get; init; } = 0.95f;

    public float ArmFBend { get; init; } = 1f;

    public bool TwoHand { get; init; }

    public float WeaponAngle { get; init; }

    public Vector2? WeaponPos { get; init; }

    public float Mouth { get; init; }

    public float Pain { get; init; }

    public float Claw { get; init; }

    public float HairSwing { get; init; }

    /// <summary>Gets the small prop held or laid on the figure by a calm idle pose: 1 a book, 2 a book with a page turning, 3 a writing board, 4 a blanket over a sleeper, 0 none.</summary>
    public int Prop { get; init; }

    public static FigurePose Lerp(FigurePose a, FigurePose b, float t)
    {
        float L(float x, float y) => FigureMath.Lerp(x, y, t);
        Vector2 V(Vector2 x, Vector2 y) => x.Lerp(y, t);
        return new FigurePose
        {
            HipX = L(a.HipX, b.HipX),
            HipY = L(a.HipY, b.HipY),
            Lean = L(a.Lean, b.Lean),
            HeadTilt = L(a.HeadTilt, b.HeadTilt),
            HeadFwd = L(a.HeadFwd, b.HeadFwd),
            Breath = L(a.Breath, b.Breath),
            FootN = V(a.FootN, b.FootN),
            FootF = V(a.FootF, b.FootF),
            FootAngN = L(a.FootAngN, b.FootAngN),
            FootAngF = L(a.FootAngF, b.FootAngF),
            ArmNAngle = L(a.ArmNAngle, b.ArmNAngle),
            ArmNReach = L(a.ArmNReach, b.ArmNReach),
            ArmNBend = t < 0.5f ? a.ArmNBend : b.ArmNBend,
            ArmFAngle = L(a.ArmFAngle, b.ArmFAngle),
            ArmFReach = L(a.ArmFReach, b.ArmFReach),
            ArmFBend = t < 0.5f ? a.ArmFBend : b.ArmFBend,
            TwoHand = t < 0.5f ? a.TwoHand : b.TwoHand,
            WeaponAngle = L(a.WeaponAngle, b.WeaponAngle),
            WeaponPos = a.WeaponPos is null || b.WeaponPos is null ? (t < 0.5f ? a.WeaponPos : b.WeaponPos) : V(a.WeaponPos.Value, b.WeaponPos.Value),
            Mouth = L(a.Mouth, b.Mouth),
            Pain = L(a.Pain, b.Pain),
            Claw = L(a.Claw, b.Claw),
            HairSwing = L(a.HairSwing, b.HairSwing),
            Prop = t < 0.5f ? a.Prop : b.Prop,
        };
    }
}
