namespace Markwardt.ZombieSurvival;

/// <summary>The ways one zombie differs from another in motion: how it carries itself, how it falls and how it feeds.</summary>
internal static partial class FigureAnimator
{
    /// <summary>Returns the standing frames of a zombie that carries itself a certain way.</summary>
    public static FigurePose[] Idle(FigureKind kind, FigureWeapon weapon, ZombieCarriage carriage)
        => carriage == ZombieCarriage.Plain ? Idle(kind, weapon) : Carried(kind, carriage, Idle(kind, weapon), false);

    /// <summary>Returns the walking frames of a zombie that carries itself a certain way.</summary>
    public static FigurePose[] Walk(FigureKind kind, FigureWeapon weapon, ZombieCarriage carriage)
        => carriage == ZombieCarriage.Plain ? Walk(kind, weapon) : Carried(kind, carriage, Walk(kind, weapon), true);

    /// <summary>Builds the death of a zombie that lands a certain way.</summary>
    public static FigurePose[] Die(FigureKind kind, FigureWeapon weapon, ZombieFall fall)
    {
        FigurePose[] pitch = Die(kind, weapon);
        if (fall == ZombieFall.Pitch || kind == FigureKind.Crawler)
        {
            return pitch;
        }

        return fall switch
        {
            ZombieFall.OnBack => Backwards(FigureSpec.For(kind), pitch[0]),
            ZombieFall.Crumple => Crumpled(FigureSpec.For(kind), pitch[0]),
            _ => Sprawled(pitch),
        };
    }

    /// <summary>Builds the frames of a zombie on its knees over something on the ground, tearing at it and lifting it to its mouth.</summary>
    public static FigurePose[] Feed(FigureKind kind)
    {
        FigureSpec spec = FigureSpec.For(kind);
        FigurePose stand = Stand(kind, FigureWeapon.None, spec);
        float ground = spec.AnkleY;
        FigurePose Knelt(float lean, float tilt, float armN, float reachN, float armF, float mouth)
            => stand with
            {
                HipX = 29f,
                HipY = ground - (spec.Thigh * 0.72f),
                Lean = lean,
                HeadTilt = tilt,
                HeadFwd = 2f,
                FootN = new Vector2(29f - (spec.Shin * 0.55f), ground),
                FootF = new Vector2(29f - (spec.Shin * 0.8f), ground),
                FootAngN = 1.1f,
                FootAngF = 1.2f,
                ArmNAngle = R(armN),
                ArmNReach = reachN,
                ArmFAngle = R(armF),
                ArmFReach = 0.95f,
                Mouth = mouth,
                Claw = 1f,
            };

        return
        [
            Knelt(0.95f, 0.45f, 32f, 0.98f, 48f, 0.9f),
            Knelt(0.78f, 0.3f, 62f, 0.62f, 40f, 0.4f),
            Knelt(0.6f, -0.15f, 105f, 0.42f, 30f, 1.3f),
        ];
    }

    // Bends the arms, head and gait of the standing or walking frames of a kind. The swing of the walk is kept as the difference from the stance.
    private static FigurePose[] Carried(FigureKind kind, ZombieCarriage carriage, FigurePose[] poses, bool walking)
    {
        FigureSpec spec = FigureSpec.For(kind);
        FigurePose stand = Stand(kind, FigureWeapon.None, spec);
        FigurePose[] made = new FigurePose[poses.Length];
        for (int i = 0; i < poses.Length; i++)
        {
            FigurePose p = poses[i];
            float swingN = p.ArmNAngle - stand.ArmNAngle;
            float swingF = p.ArmFAngle - stand.ArmFAngle;
            float phase = i / (float)poses.Length * 2f * MathF.PI;
            FigurePose Arms(float angleN, float reachN, float angleF, float reachF, float swing)
                => p with { ArmNAngle = R(angleN) + (swingN * swing), ArmNReach = reachN, ArmFAngle = R(angleF) + (swingF * swing), ArmFReach = reachF };

            made[i] = carriage switch
            {
                ZombieCarriage.Hanging => Arms(10f, 0.99f, -5f, 0.99f, 1.6f) with { Lean = p.Lean + 0.1f, HeadTilt = p.HeadTilt + 0.34f, HeadFwd = p.HeadFwd + 1f, Claw = 0.1f },
                ZombieCarriage.OneArm => p with { ArmNAngle = R(8f) + (swingN * 1.5f), ArmNReach = 0.99f, ArmFAngle = p.ArmFAngle + R(8f), HeadTilt = p.HeadTilt + 0.16f },
                ZombieCarriage.Clutching => Arms(24f, 0.5f, 52f, 0.45f, 0.4f) with { Lean = p.Lean + 0.2f, HeadTilt = p.HeadTilt + 0.26f, HeadFwd = p.HeadFwd + 1f, Claw = 0.2f },
                ZombieCarriage.Craning => Arms(26f, 0.9f, 44f, 0.9f, 1f) with { Lean = p.Lean - 0.24f, HeadTilt = p.HeadTilt - 0.52f, HeadFwd = p.HeadFwd - 1f, Mouth = p.Mouth + 0.5f },
                ZombieCarriage.Grasping => p with { ArmNAngle = R(128f) + (swingN * 0.8f), ArmNReach = 0.98f, ArmFAngle = R(48f) + (swingF * 0.8f), ArmFReach = 0.75f, Claw = 1f, HeadTilt = p.HeadTilt - 0.1f },
                ZombieCarriage.Trailing => Arms(-58f, 0.96f, -42f, 0.96f, 0.25f) with { Lean = p.Lean + 0.08f, HeadFwd = p.HeadFwd + 1.5f, HeadTilt = p.HeadTilt - 0.2f },
                ZombieCarriage.Limping => Arms(36f, 0.7f, 12f, 0.97f, 0.7f) with { Lean = p.Lean - 0.06f + (walking ? 0.16f * MathF.Cos(phase) : 0f), HeadTilt = p.HeadTilt + 0.22f },
                _ => p,
            };
            if (carriage == ZombieCarriage.Limping && walking)
            {
                // The bad leg hardly steps: it stays low, drags its toe and the hips drop onto it.
                FigurePose bad = made[i];
                Vector2 foot = new(32f + ((bad.FootN.X - 32f) * 0.35f) - 1f, spec.AnkleY - (Math.Max(0f, spec.AnkleY - bad.FootN.Y) * 0.15f));
                made[i] = bad with { FootN = Plant(spec, foot, 0.5f), FootAngN = 0.5f, HipY = bad.HipY + (1.4f * Math.Max(0f, MathF.Sin(phase))) };
            }
        }

        return made;
    }

    private static FigurePose Lying(FigurePose stand, float hipX, float hipY, float lean, float tilt, Vector2 footN, Vector2 footF, float footAngle, float armN, float armF)
        => stand with
        {
            HipX = hipX,
            HipY = hipY,
            Lean = lean,
            HeadTilt = tilt,
            HeadFwd = 0f,
            FootN = footN,
            FootF = footF,
            FootAngN = footAngle,
            FootAngF = footAngle,
            ArmNAngle = R(armN),
            ArmFAngle = R(armF),
            ArmNReach = 0.98f,
            ArmFReach = 0.98f,
            Pain = 1f,
            Mouth = 0.8f,
            Claw = 0.5f,
        };

    // Over backwards: the head goes to the left and the legs end up pointing the way the zombie faced.
    private static FigurePose[] Backwards(FigureSpec spec, FigurePose hit)
    {
        float ground = spec.AnkleY;
        float lyHip = 62f - (spec.ChestR * 0.95f);
        float standHip = ground - (spec.Leg * 0.9f);
        float leg = spec.Leg;
        return
        [
            hit,
            Lying(hit, 30f, standHip + (leg * 0.18f), -0.65f, -0.4f, new Vector2(36f, ground), new Vector2(31f, ground), 0f, 150f, 125f),
            Lying(hit, 31f, standHip + (leg * 0.45f), -1.05f, -0.5f, new Vector2(41f, ground), new Vector2(37f, ground), -0.2f, 165f, 150f),
            Lying(hit, 33f, lyHip - 3f, -1.38f, -0.55f, new Vector2(33f + (leg * 0.72f), ground - 2f), new Vector2(32f + (leg * 0.64f), ground), -0.6f, 150f, 110f),
            Lying(hit, 34f, lyHip - 1f, -1.55f, -0.7f, new Vector2(34f + (leg * 0.92f), lyHip - 2f), new Vector2(32f + (leg * 0.9f), lyHip - 1f), -1.1f, -118f, 70f),
            Lying(hit, 34f, lyHip, -MathF.PI / 2f, -0.7f, new Vector2(34f + (leg * 0.95f), lyHip + 0.8f), new Vector2(33f + (leg * 0.82f), lyHip + 1f), -1.2f, -104f, 78f) with { Mouth = 0.6f, Claw = 0.3f },
        ];
    }

    // Straight down onto the knees, then over onto the side with the legs drawn up.
    private static FigurePose[] Crumpled(FigureSpec spec, FigurePose hit)
    {
        float ground = spec.AnkleY;
        float lyHip = 62f - (spec.ChestR * 0.95f);
        float standHip = ground - (spec.Leg * 0.9f);
        Vector2 knelt = new(31f - (spec.Shin * 0.7f), ground);
        Vector2 knelt2 = new(31f - (spec.Shin * 0.95f), ground);
        return
        [
            hit,
            Lying(hit, 30f, standHip + (spec.Leg * 0.25f), -0.1f, 0.1f, new Vector2(33f, ground), new Vector2(27f, ground), 0f, 40f, 15f),
            Lying(hit, 31f, ground - (spec.Thigh * 0.7f), 0.1f, 0.6f, knelt, knelt2, 1.1f, 6f, -8f),
            Lying(hit, 31f, ground - (spec.Thigh * 0.55f), 0.72f, 0.5f, knelt, knelt2, 1.1f, 40f, 20f),
            Lying(hit, 28f, lyHip - 1f, 1.3f, 0.4f, new Vector2(24f, ground - 1f), new Vector2(22f, ground), 0.9f, 30f, 55f),
            Lying(hit, 27f, lyHip, 1.46f, 0.55f, new Vector2(23f, ground), new Vector2(26f, ground), 0.8f, 18f, 48f) with { ArmNReach = 0.72f, ArmFReach = 0.7f, Mouth = 0.4f, Claw = 0.2f },
        ];
    }

    private static FigurePose[] Sprawled(FigurePose[] pitch)
    {
        FigurePose[] made = [.. pitch];
        made[3] = made[3] with { ArmNAngle = R(140f), ArmFAngle = R(20f) };
        made[4] = made[4] with { ArmNAngle = R(112f), ArmFAngle = R(-40f), FootN = made[4].FootN + new Vector2(4f, -3f) };
        made[5] = made[5] with { ArmNAngle = R(92f), ArmFAngle = R(-80f), FootN = made[5].FootN + new Vector2(8f, -1f), HeadTilt = -0.2f, Mouth = 0.7f };
        return made;
    }
}
