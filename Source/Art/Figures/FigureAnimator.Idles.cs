namespace Markwardt.ZombieSurvival;

internal static partial class FigureAnimator
{
    /// <summary>Builds the frames of one calm idle pose of a survivor; <see cref="NpcIdlePose.None"/> and <see cref="NpcIdlePose.Pace"/> have none of their own.</summary>
    public static FigurePose[] IdlePose(NpcIdlePose kind)
    {
        FigureSpec spec = FigureSpec.For(FigureKind.Survivor);
        FigurePose stand = Stand(FigureKind.Survivor, FigureWeapon.None, spec);
        float ground = spec.AnkleY;
        int frames = kind switch
        {
            NpcIdlePose.Hammer or NpcIdlePose.Stir or NpcIdlePose.Write or NpcIdlePose.Stretch => 4,
            NpcIdlePose.Sleep or NpcIdlePose.Lean => 2,
            NpcIdlePose.None or NpcIdlePose.Pace => 0,
            _ => 3,
        };
        FigurePose[] poses = new FigurePose[frames];
        for (int i = 0; i < frames; i++)
        {
            float theta = i * 2f * MathF.PI / Math.Max(1, frames);
            float breath = (1f - MathF.Cos(theta)) / 2f;
            FigurePose p = stand with { Breath = breath, HairSwing = MathF.Sin(theta) * 0.5f };
            switch (kind)
            {
                case NpcIdlePose.Sit:
                    {
                        float hipX = 27f;
                        Vector2 fn = new(hipX + 14f, ground);
                        Vector2 ff = new(hipX + 11f, ground);
                        p = p with { HipX = hipX, HipY = HipY(spec, hipX, fn, ff, 0.62f), FootN = fn, FootF = ff, FootAngN = -0.2f, FootAngF = -0.15f, Lean = 0.05f, HeadTilt = 0.04f * MathF.Sin(theta), ArmNAngle = R(38f), ArmNReach = 0.72f, ArmFAngle = R(28f), ArmFReach = 0.74f };
                        break;
                    }

                case NpcIdlePose.Lean:
                    {
                        float hipX = 29f;
                        Vector2 fn = new(32f + 8f, ground);
                        Vector2 ff = new(32f + 3f, ground);
                        p = p with { HipX = hipX, HipY = HipY(spec, hipX, fn, ff, 0.95f), FootN = fn, FootF = ff, Lean = -0.17f, HeadTilt = -0.05f, ArmNAngle = R(62f), ArmNReach = 0.58f, ArmFAngle = R(72f), ArmFReach = 0.55f };
                        break;
                    }

                case NpcIdlePose.Read:
                    p = p with { Lean = 0.07f, HeadTilt = 0.28f, HeadFwd = 1f, ArmNAngle = R(72f), ArmNReach = 0.6f, ArmFAngle = R(78f), ArmFReach = 0.58f, Prop = i == 2 ? 2 : 1 };
                    break;
                case NpcIdlePose.Hammer:
                    {
                        float[] arm = [125f, 100f, 62f, 100f];
                        float[] weapon = [-75f, -20f, 40f, -20f];
                        float[] lean = [0.08f, 0.14f, 0.28f, 0.14f];
                        p = p with { Lean = lean[i], HeadTilt = 0.15f, HeadFwd = 0.6f, ArmNAngle = R(arm[i]), ArmNReach = 0.9f, ArmFAngle = R(30f), ArmFReach = 0.6f, WeaponAngle = R(weapon[i]) };
                        break;
                    }

                case NpcIdlePose.Stir:
                    p = p with { Lean = 0.13f, HeadTilt = 0.22f, HeadFwd = 0.8f, ArmNAngle = R(58f + (14f * MathF.Sin(theta))), ArmNReach = 0.72f + (0.1f * MathF.Cos(theta)), ArmFAngle = R(30f), ArmFReach = 0.6f, Prop = 5 };
                    break;
                case NpcIdlePose.Write:
                    p = p with { Lean = 0.2f, HeadTilt = 0.3f, HeadFwd = 1.2f, ArmNAngle = R(60f + (10f * MathF.Sin(theta * 2f))), ArmNReach = 0.64f, ArmFAngle = R(42f), ArmFReach = 0.6f, Prop = 3 };
                    break;
                case NpcIdlePose.Sleep:
                    p = Die(FigureKind.Survivor, FigureWeapon.None)[5] with { Pain = 0.6f, Mouth = 0f, Claw = 0f, Breath = breath, Prop = 4 };
                    break;
                case NpcIdlePose.LookOut:
                    p = p with { Lean = 0.07f, HeadFwd = 1.5f, HeadTilt = -0.1f + (0.03f * MathF.Sin(theta)), ArmNAngle = R(150f), ArmNReach = 0.55f, ArmFAngle = R(10f) };
                    break;
                case NpcIdlePose.Stretch:
                    {
                        float[] reach = [0.7f, 0.9f, 1f, 0.85f];
                        float[] up = [120f, 150f, 168f, 140f];
                        p = p with { Lean = -0.12f * (i is 1 or 2 ? 1f : 0.4f), HeadTilt = -0.2f, HeadFwd = -0.5f, Breath = i is 1 or 2 ? 1f : 0.3f, ArmNAngle = R(up[i]), ArmNReach = reach[i], ArmFAngle = R(up[i] + 8f), ArmFReach = reach[i] };
                        break;
                    }

                default:
                    break;
            }

            poses[i] = p;
        }

        return poses;
    }
}
