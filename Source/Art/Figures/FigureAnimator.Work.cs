namespace Markwardt.ZombieSurvival;

internal static partial class FigureAnimator
{
    /// <summary>Builds the six frames of a piece of base work with empty hands: the arms go through it, and the tool is laid in the near hand by the figure. Poses with no work of their own stand.</summary>
    public static FigurePose[] Work(CrewPose work)
    {
        FigureSpec spec = FigureSpec.For(FigureKind.Survivor);
        FigurePose stand = Stand(FigureKind.Survivor, FigureWeapon.None, spec);
        FigurePose[] poses = new FigurePose[6];
        for (int i = 0; i < poses.Length; i++)
        {
            float theta = i / 6f * 2f * MathF.PI;
            FigurePose p = stand with { Breath = 0.5f + (0.5f * MathF.Sin(theta)), HairSwing = 0.4f * MathF.Sin(theta) };
            switch (work)
            {
                case CrewPose.Hoe:
                    {
                        float[] arm = [95f, 118f, 72f, 36f, 32f, 62f];
                        float[] lean = [0.36f, 0.26f, 0.46f, 0.6f, 0.62f, 0.48f];
                        p = Stooped(spec, p, lean[i]) with { TwoHand = true, ArmNAngle = R(arm[i]), ArmNReach = 0.82f, HeadTilt = 0.22f };
                        break;
                    }

                case CrewPose.Dress:
                    p = Stooped(spec, p, 0.52f + (0.05f * MathF.Sin(theta * 2f))) with
                    {
                        HeadTilt = 0.28f,
                        ArmNAngle = R(54f + (20f * MathF.Sin(theta))),
                        ArmNReach = 0.8f + (0.14f * MathF.Sin(theta + 1f)),
                        ArmFAngle = R(54f - (20f * MathF.Sin(theta))),
                        ArmFReach = 0.8f - (0.14f * MathF.Sin(theta + 1f)),
                    };
                    break;
                case CrewPose.Hammer:
                    {
                        float[] arm = [112f, 152f, 104f, 60f, 62f, 90f];
                        float[] lean = [0.08f, 0.02f, 0.14f, 0.28f, 0.27f, 0.16f];
                        p = p with { Lean = lean[i], HeadTilt = 0.16f, HeadFwd = 0.7f, ArmNAngle = R(arm[i]), ArmNReach = 0.88f, ArmFAngle = R(46f), ArmFReach = 0.72f };
                        break;
                    }

                case CrewPose.Stir:
                    p = p with { Lean = 0.13f, HeadTilt = 0.22f, HeadFwd = 0.8f, ArmNAngle = R(58f + (18f * MathF.Sin(theta))), ArmNReach = 0.72f + (0.16f * MathF.Cos(theta)), ArmFAngle = R(30f), ArmFReach = 0.6f };
                    break;
                case CrewPose.Eat:
                    {
                        float[] arm = [48f, 56f, 70f, 86f, 74f, 58f];
                        p = p with { Lean = 0.06f, HeadTilt = i == 3 ? -0.08f : 0.14f, HeadFwd = 0.5f, ArmNAngle = R(arm[i]), ArmNReach = 0.62f, ArmFAngle = R(46f), ArmFReach = 0.62f };
                        break;
                    }

                case CrewPose.Study:
                    {
                        float[] arm = [96f, 104f, 114f, 116f, 108f, 100f];
                        p = p with { Lean = 0.04f, HeadTilt = -0.1f + (0.08f * MathF.Sin(theta)), HeadFwd = 0.6f, ArmNAngle = R(arm[i]), ArmNReach = 0.72f, ArmFAngle = R(20f), ArmFReach = 0.7f };
                        break;
                    }

                default:
                    break;
            }

            poses[i] = p;
        }

        return poses;
    }

    /// <summary>Builds the six frames of the standing pose of someone who ails, breathing or heaving through them.</summary>
    public static FigurePose[] Ailment(AilmentStance stance)
    {
        FigureSpec spec = FigureSpec.For(FigureKind.Survivor);
        FigurePose stand = Stand(FigureKind.Survivor, FigureWeapon.None, spec);
        FigurePose sit = IdlePose(NpcIdlePose.Sit)[0];
        FigurePose[] poses = new FigurePose[6];
        for (int i = 0; i < poses.Length; i++)
        {
            float theta = i / 6f * 2f * MathF.PI;
            float wave = MathF.Sin(theta);
            float rub = MathF.Sin(theta * 2f);
            FigurePose p = stand with { Breath = 0.5f + (0.5f * wave), HairSwing = 0.3f * wave };
            poses[i] = stance switch
            {
                AilmentStance.Peer => p with { Lean = 0.1f, HeadTilt = 0.3f + (0.04f * wave), HeadFwd = 1f, ArmNAngle = R(42f + (6f * wave)), ArmNReach = 0.76f, ArmFAngle = R(58f), ArmFReach = 0.66f },
                AilmentStance.Clutch => Stooped(spec, p, 0.3f + (0.04f * wave)) with { HeadTilt = 0.24f, ArmNAngle = R(72f + (3f * wave)), ArmNReach = 0.52f, ArmFAngle = R(48f), ArmFReach = 0.62f },
                AilmentStance.Retch => Stooped(spec, p, 0.66f + (0.1f * wave)) with { HeadTilt = 0.42f, ArmNAngle = R(70f), ArmNReach = 0.55f, ArmFAngle = R(22f + (4f * wave)), ArmFReach = 0.92f, Mouth = 1f },
                AilmentStance.Parched => p with { Lean = 0.04f, HeadTilt = -0.16f + (0.04f * wave), HeadFwd = 0.6f, ArmNAngle = R(96f + (7f * wave)), ArmNReach = 0.42f, ArmFAngle = R(6f), ArmFReach = 0.9f },
                AilmentStance.Yawn => p with { Lean = -0.07f, HeadTilt = -0.26f + (0.06f * wave), ArmNAngle = R(112f), ArmNReach = 0.36f, ArmFAngle = R(164f + (7f * wave)), ArmFReach = 0.92f, Mouth = i is >= 1 and <= 4 ? 1f : 0f },
                AilmentStance.Huddle => Stooped(spec, p, 0.2f + (0.02f * wave)) with { HeadTilt = 0.26f, ArmNAngle = R(80f + (4f * MathF.Sin(theta * 3f))), ArmNReach = 0.32f, ArmFAngle = R(66f - (4f * MathF.Sin(theta * 3f))), ArmFReach = 0.4f },
                AilmentStance.Warming => Stooped(spec, p, 0.16f) with { HeadTilt = 0.14f, ArmNAngle = R(76f + (6f * rub)), ArmNReach = 0.9f, ArmFAngle = R(66f - (6f * rub)), ArmFReach = 0.92f },
                AilmentStance.WarmingSat => sit with { Breath = p.Breath, Lean = 0.18f, HeadTilt = 0.12f, ArmNAngle = R(80f + (6f * rub)), ArmNReach = 0.92f, ArmFAngle = R(70f - (6f * rub)), ArmFReach = 0.94f },
                AilmentStance.Wipe => p with { Lean = 0.03f, HeadTilt = 0.12f, ArmNAngle = R(140f + (12f * wave)), ArmNReach = 0.46f, ArmFAngle = R(6f), ArmFReach = 0.9f },
                _ => p with { Lean = 0.08f, HeadTilt = 0.2f + (0.06f * wave), ArmNAngle = R(14f + (4f * wave)), ArmNReach = 0.36f, ArmFAngle = R(4f), ArmFReach = 0.88f },
            };
        }

        return poses;
    }

    // Bent at the waist over the work with the feet apart.
    private static FigurePose Stooped(FigureSpec spec, FigurePose pose, float lean)
    {
        Vector2 near = new(32f + 3f, spec.AnkleY);
        Vector2 far = new(32f - 5f, spec.AnkleY);
        return pose with { HipX = 29f, HipY = HipY(spec, 29f, near, far, 0.92f), FootN = near, FootF = far, Lean = lean, HeadFwd = 1.4f };
    }
}
