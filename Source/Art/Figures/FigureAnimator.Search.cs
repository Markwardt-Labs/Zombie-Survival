namespace Markwardt.ZombieSurvival;

internal static partial class FigureAnimator
{
    /// <summary>Builds the six frames of a survivor searching on their feet: bent over something waist high, or standing and reaching up into something tall. A weapon stays in the near hand and the far one does the work.</summary>
    public static FigurePose[] Rummage(SearchStance stance, FigureWeapon weapon)
    {
        FigureSpec spec = FigureSpec.For(FigureKind.Survivor);
        FigurePose stand = Stand(FigureKind.Survivor, weapon, spec);
        bool reach = stance == SearchStance.Reach;
        FigurePose[] poses = new FigurePose[6];
        for (int i = 0; i < poses.Length; i++)
        {
            float theta = i / 6f * 2f * MathF.PI;
            Vector2 fn = new(32f + (reach ? 4f : 3f), spec.AnkleY);
            Vector2 ff = new(32f - (reach ? 3f : 5f), spec.AnkleY);
            float hipX = reach ? 32f : 29f;
            float farAngle = reach ? 138f + (22f * MathF.Sin(theta)) : 52f + (22f * MathF.Sin(theta));
            float nearAngle = reach ? 138f + (22f * MathF.Sin(theta + MathF.PI)) : 52f + (22f * MathF.Sin(theta + MathF.PI));
            FigurePose p = stand with
            {
                HipX = hipX,
                HipY = HipY(spec, hipX, fn, ff, reach ? 0.99f : 0.93f),
                FootN = fn,
                FootF = ff,
                Lean = reach ? 0.07f + (0.03f * MathF.Sin(theta)) : 0.58f + (0.06f * MathF.Sin(theta * 2f)),
                HeadTilt = reach ? -0.2f + (0.05f * MathF.Sin(theta)) : 0.28f,
                HeadFwd = reach ? 0.4f : 1.4f,
                Breath = 0.5f + (0.5f * MathF.Sin(theta)),
                HairSwing = 0.4f * MathF.Sin(theta),
                ArmFAngle = R(farAngle),
                ArmFReach = (reach ? 0.9f : 0.78f) + ((reach ? 0.08f : 0.18f) * MathF.Sin(theta + 1f)),
            };
            if (weapon == FigureWeapon.None)
            {
                p = p with { ArmNAngle = R(nearAngle), ArmNReach = (reach ? 0.9f : 0.78f) + ((reach ? 0.08f : 0.18f) * MathF.Sin(theta + 1f + MathF.PI)) };
            }

            poses[i] = p;
        }

        return poses;
    }
}
