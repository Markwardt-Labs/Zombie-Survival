namespace Markwardt.ZombieSurvival;

internal static partial class FigureAnimator
{
    /// <summary>Builds the frames of a survivor pushing a handcart: the first stands with both hands on the handles, the rest are the walk with the body put into it and the arms held out.</summary>
    public static FigurePose[] Push()
    {
        FigurePose Held(FigurePose pose, float lean)
            => pose with { Lean = lean, HeadTilt = -0.08f, HeadFwd = 0.6f, ArmNAngle = R(48f), ArmNReach = 0.9f, ArmNBend = 1f, ArmFAngle = R(56f), ArmFReach = 0.9f };

        FigurePose stand = Held(Stand(FigureKind.Survivor, FigureWeapon.None, FigureSpec.For(FigureKind.Survivor)), 0.14f);
        return [stand, .. Walk(FigureKind.Survivor, FigureWeapon.None).Select(p => Held(p, 0.26f))];
    }
}
