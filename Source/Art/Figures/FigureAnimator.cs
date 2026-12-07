namespace Markwardt.ZombieSurvival;

/// <summary>Builds the poses of every animation of a figure kind.</summary>
internal static class FigureAnimator
{
    private static float R(float degrees) => FigureMath.Rad(degrees);

    public static FigurePose[] Idle(FigureKind kind, FigureWeapon weapon)
    {
        FigureSpec spec = FigureSpec.For(kind);
        FigurePose[] poses = new FigurePose[4];
        for (int i = 0; i < 4; i++)
        {
            float theta = i * MathF.PI / 2f;
            float breath = (1f - MathF.Cos(theta)) / 2f;
            FigurePose p = Stand(kind, weapon, spec);
            if (kind == FigureKind.Survivor)
            {
                p = p with
                {
                    Breath = breath,
                    Lean = p.Lean + (0.015f * MathF.Sin(theta)),
                    ArmFAngle = p.ArmFAngle + (0.05f * MathF.Sin(theta + 1f)),
                    HeadTilt = 0.02f * MathF.Sin(theta + 2f),
                    HairSwing = MathF.Sin(theta),
                };
                if (weapon != FigureWeapon.None)
                {
                    p = p with { ArmNAngle = p.ArmNAngle + (0.02f * MathF.Sin(theta)), WeaponAngle = p.WeaponAngle + (0.02f * MathF.Sin(theta)) };
                }
            }
            else
            {
                float sway = kind == FigureKind.Brute ? 0.6f : 1f;
                p = p with
                {
                    Breath = breath * (kind == FigureKind.Brute ? 1.6f : 1f),
                    Lean = p.Lean + (0.05f * sway * MathF.Sin(theta)),
                    HeadTilt = p.HeadTilt + (0.14f * MathF.Sin(theta + 2f)),
                    HeadFwd = p.HeadFwd + (0.8f * MathF.Sin(theta + 1f)),
                    ArmNAngle = p.ArmNAngle + (0.1f * MathF.Sin(theta + 1f)),
                    ArmFAngle = p.ArmFAngle + (0.12f * MathF.Sin(theta + 2.4f)),
                    Mouth = 0.3f + (0.3f * breath),
                    Claw = 0.2f + (0.3f * breath),
                    HipX = p.HipX + MathF.Round(0.5f * MathF.Sin(theta)),
                };
            }

            poses[i] = p;
        }

        return poses;
    }

    public static FigurePose[] Walk(FigureKind kind, FigureWeapon weapon)
        => Gait(kind, weapon, false);

    /// <summary>Builds the sprint of a survivor: a long, driving stride low and leaning into the run with the elbows bent and pumping. Other kinds only have the walk.</summary>
    public static FigurePose[] Sprint(FigureKind kind, FigureWeapon weapon)
        => Gait(kind, weapon, kind == FigureKind.Survivor);

    /// <summary>Builds the search of a survivor: crouched low over the work, head down, hands reaching in and out. Other kinds only have the idle.</summary>
    public static FigurePose[] Search(FigureKind kind, FigureWeapon weapon)
    {
        if (kind != FigureKind.Survivor)
        {
            return Idle(kind, weapon);
        }

        FigureSpec spec = FigureSpec.For(kind);
        FigurePose stand = Stand(kind, weapon, spec);
        FigurePose[] poses = new FigurePose[6];
        for (int i = 0; i < 6; i++)
        {
            float theta = i / 6f * 2f * MathF.PI;
            Vector2 fn = new(32f + 6f, spec.AnkleY);
            Vector2 ff = new(32f - 5f, spec.AnkleY);
            float hipX = 30.5f;
            FigurePose p = stand with
            {
                HipX = hipX,
                HipY = HipY(spec, hipX, fn, ff, 0.8f),
                FootN = fn,
                FootF = ff,
                Lean = 0.52f + (0.05f * MathF.Sin(theta * 2f)),
                HeadTilt = 0.3f,
                HeadFwd = 1.6f,
                Breath = 0.5f + (0.5f * MathF.Sin(theta)),
                HairSwing = 0.5f * MathF.Sin(theta),
                ArmFAngle = R(62f + (40f * MathF.Sin(theta))),
                ArmFReach = 0.62f + (0.2f * MathF.Sin(theta + 1f)),
            };
            if (weapon == FigureWeapon.None)
            {
                p = p with { ArmNAngle = R(58f + (40f * MathF.Sin(theta + MathF.PI))), ArmNReach = 0.62f + (0.2f * MathF.Sin(theta + 1f + MathF.PI)) };
            }

            poses[i] = p;
        }

        return poses;
    }

    private static FigurePose[] Gait(FigureKind kind, FigureWeapon weapon, bool sprint)
    {
        FigureSpec spec = FigureSpec.For(kind);
        FigurePose stand = Stand(kind, weapon, spec);
        (float stride, float lift, float factor, float armAmp, float drag) = kind switch
        {
            FigureKind.Survivor when sprint => (8.4f, 5.6f, 0.86f, R(66f), 0f),
            FigureKind.Survivor => (5.4f, 3.4f, 0.95f, R(32f), 0f),
            FigureKind.Walker => (3.4f, 1.8f, 0.93f, R(6f), 1f),
            FigureKind.Runner => (7.5f, 4.8f, 0.84f, R(52f), 0f),
            _ => (5.6f, 4.2f, 0.94f, R(20f), 0f),
        };
        if (kind == FigureKind.Brute)
        {
            stride *= 1.0f;
        }

        FigurePose[] poses = new FigurePose[6];
        for (int i = 0; i < 6; i++)
        {
            float phase = i / 6f;
            (float xn, float ln, float an) = FootAt(FigureMath.Frac(phase), stride, lift, drag);
            (float xf, float lf, float af) = FootAt(FigureMath.Frac(phase + 0.5f), stride, lift, drag);
            float hipX = stand.HipX;
            Vector2 fn = Plant(spec, new Vector2(32f + xn, spec.AnkleY - ln), an);
            Vector2 ff = Plant(spec, new Vector2(32f + xf, spec.AnkleY - lf), af);
            float bob = sprint ? -1.1f * MathF.Cos(phase * 4f * MathF.PI) : kind switch { FigureKind.Brute => -0.4f * MathF.Cos(phase * 4f * MathF.PI), FigureKind.Runner => -0.6f * MathF.Cos(phase * 4f * MathF.PI), _ => 0f };
            float theta = phase * 2f * MathF.PI;
            FigurePose p = stand with
            {
                HipY = HipY(spec, hipX, fn, ff, factor) + bob,
                FootN = fn,
                FootF = ff,
                FootAngN = an,
                FootAngF = af,
                HairSwing = -MathF.Cos(theta * 2f),
            };
            float sn = xn / stride;
            float sf = xf / stride;
            if (kind == FigureKind.Survivor)
            {
                float reach = sprint ? 0.66f : 0.93f;
                float swing = sprint ? 0.1f : 0.08f;
                p = p with { ArmFAngle = (-armAmp * sf) + stand.ArmFAngle + (sprint ? R(38f) : 0f), ArmFReach = reach - (swing * MathF.Max(0f, sf)) };
                if (weapon == FigureWeapon.None)
                {
                    p = p with { ArmNAngle = (-armAmp * sn) + (sprint ? R(38f) : 0f), ArmNReach = reach - (swing * MathF.Max(0f, sn)) };
                }
                else
                {
                    float shake = sprint ? 2.5f : 1f;
                    p = p with { ArmNAngle = stand.ArmNAngle + (0.07f * shake * MathF.Sin(theta * 2f)), WeaponAngle = stand.WeaponAngle + (0.05f * shake * MathF.Sin((theta * 2f) + 1f)) };
                }

                p = p with { Lean = stand.Lean + (sprint ? 0.26f : 0.03f), HeadTilt = sprint ? -0.1f : -0.02f, HeadFwd = sprint ? 1.2f : 0f, HairSwing = sprint ? 1.6f * -MathF.Cos(theta * 2f) : p.HairSwing };
            }
            else if (kind == FigureKind.Walker)
            {
                p = p with
                {
                    ArmNAngle = stand.ArmNAngle - (armAmp * sn) + (0.05f * MathF.Sin(theta * 2f)),
                    ArmFAngle = stand.ArmFAngle - (armAmp * sf),
                    Lean = stand.Lean + (0.03f * MathF.Sin(theta * 2f)),
                    HeadTilt = stand.HeadTilt + (0.08f * MathF.Sin(theta)),
                    HeadFwd = stand.HeadFwd + (0.6f * MathF.Cos(theta * 2f)),
                    Claw = 0.3f,
                };
            }
            else if (kind == FigureKind.Runner)
            {
                p = p with
                {
                    ArmNAngle = stand.ArmNAngle - (armAmp * sn),
                    ArmNReach = 0.7f - (0.12f * sn),
                    ArmNBend = 1f,
                    ArmFAngle = stand.ArmFAngle - (armAmp * sf),
                    ArmFReach = 0.7f - (0.12f * sf),
                    Lean = stand.Lean + (0.04f * MathF.Cos(theta * 2f)),
                    HeadFwd = stand.HeadFwd + (0.8f * MathF.Sin(theta * 2f)),
                    Mouth = 0.8f,
                    Claw = 0.8f,
                };
            }
            else
            {
                p = p with
                {
                    ArmNAngle = stand.ArmNAngle - (armAmp * sn),
                    ArmFAngle = stand.ArmFAngle - (armAmp * sf),
                    Lean = stand.Lean + (0.05f * MathF.Cos(theta * 2f)),
                    HeadTilt = stand.HeadTilt + (0.05f * MathF.Sin(theta * 2f)),
                    Mouth = 0.5f,
                    Claw = 0.5f,
                };
            }

            poses[i] = p;
        }

        return poses;
    }

    public static FigurePose[] Attack(FigureKind kind, FigureWeapon weapon)
    {
        FigureSpec spec = FigureSpec.For(kind);
        FigurePose stand = Stand(kind, weapon, spec);
        return kind == FigureKind.Survivor ? SurvivorAttack(spec, stand, weapon) : ZombieAttack(kind, spec, stand);
    }

    public static FigurePose[] Hurt(FigureKind kind, FigureWeapon weapon)
    {
        FigureSpec spec = FigureSpec.For(kind);
        FigurePose stand = Stand(kind, weapon, spec);
        bool survivor = kind == FigureKind.Survivor;
        float k = kind == FigureKind.Brute ? 0.6f : 1f;
        FigurePose first = stand with
        {
            HipX = stand.HipX - (2.5f * k),
            Lean = stand.Lean - 0.32f,
            HeadTilt = -0.35f,
            HeadFwd = -1.5f,
            FootN = new Vector2(32f + 2f, spec.AnkleY),
            FootF = new Vector2(32f - 5f, spec.AnkleY),
            FootAngF = 0.3f,
            ArmNAngle = survivor && weapon != FigureWeapon.None ? stand.ArmNAngle + 0.4f : R(120f),
            ArmFAngle = R(100f),
            Pain = 1f,
            Mouth = 1f,
            Claw = 1f,
        };
        FigurePose second = first with
        {
            HipX = stand.HipX - (1.2f * k),
            Lean = stand.Lean - 0.16f,
            HeadTilt = -0.18f,
            ArmNAngle = survivor && weapon != FigureWeapon.None ? stand.ArmNAngle + 0.2f : R(95f),
            ArmFAngle = R(70f),
            Mouth = 0.7f,
        };
        FigurePose[] poses =
        [
            first with { HipY = HipY(spec, first.HipX, first.FootN, first.FootF, 0.9f) },
            second with { HipY = HipY(spec, second.HipX, second.FootN, second.FootF, 0.92f) },
        ];
        return poses;
    }

    public static FigurePose[] Die(FigureKind kind, FigureWeapon weapon)
    {
        FigureSpec spec = FigureSpec.For(kind);
        FigurePose stand = Stand(kind, weapon, spec);
        bool survivor = kind == FigureKind.Survivor;
        bool armed = survivor && weapon != FigureWeapon.None;
        float ground = spec.AnkleY;
        float standHip = HipY(spec, 32f, new Vector2(35f, ground), new Vector2(28f, ground), 0.96f);
        float lyHipY = 62f - (spec.ChestR * 0.95f);
        float lyHipX = kind == FigureKind.Brute ? 31f : 30f;
        float legK = kind == FigureKind.Brute ? 0.74f : 0.97f;
        float L = spec.Leg;
        (float tail, float tip) = FigureWeaponArt.Extent(weapon);
        float lyingGrip = 61f - tip;
        FigurePose Frame(float hx, float hy, float lean, float footK, float footY, float footAng, float armN, float armF, float tilt)
        {
            Vector2 fn = new(hx - (L * footK), footY);
            Vector2 ff = new(hx - (L * footK) - 3f, footY + 0.3f);
            return new FigurePose
            {
                HipX = hx,
                HipY = hy,
                Lean = lean,
                HeadTilt = tilt,
                HeadFwd = lean > 1f ? 1.5f : 0f,
                FootN = fn,
                FootF = ff,
                FootAngN = footAng,
                FootAngF = footAng + 0.15f,
                ArmNAngle = R(armN),
                ArmFAngle = R(armF),
                ArmNReach = 0.98f,
                ArmFReach = 0.98f,
                Pain = 1f,
                Mouth = 0.8f,
                Claw = 0.6f,
            };
        }

        FigurePose f0 = stand with
        {
            HipX = 30.5f,
            Lean = -0.34f,
            HeadTilt = -0.4f,
            HeadFwd = -1.5f,
            FootN = new Vector2(34f, ground),
            FootF = new Vector2(27f, ground),
            ArmNAngle = armed ? R(150f) : R(140f),
            ArmFAngle = R(120f),
            WeaponAngle = armed ? R(-70f) : 0f,
            TwoHand = false,
            Pain = 1f,
            Mouth = 1f,
            Claw = 1f,
        };
        f0 = f0 with { HipY = HipY(spec, f0.HipX, f0.FootN, f0.FootF, 0.94f) };
        FigurePose f1 = Frame(30.5f, standHip + (0.25f * L), -0.05f, -0.1f, ground, 0f, 100f, 70f, -0.1f) with { FootN = new Vector2(34f, ground), FootF = new Vector2(28f, ground), WeaponPos = armed ? new Vector2(41f, 40f) : null, WeaponAngle = R(10f) };
        FigurePose f2 = Frame(30f, standHip + (0.5f * L), 0.45f, 0.1f, ground, 0f, 110f, 90f, 0.1f) with { FootN = new Vector2(34f, ground), FootF = new Vector2(27f, ground), WeaponPos = armed ? new Vector2(45f, 51f) : null, WeaponAngle = R(70f) };
        FigurePose f3 = Frame(29f, FigureMath.Lerp(standHip + (0.5f * L), lyHipY, 0.5f), 0.95f, 0.45f, ground, 0.2f, 100f, 85f, 0.2f) with { WeaponPos = armed ? new Vector2(48f, 57f) : null, WeaponAngle = R(120f) };
        FigurePose f4 = Frame(29f, FigureMath.Lerp(standHip + (0.5f * L), lyHipY, 0.82f), 1.35f, legK * 0.8f, ground - 1f, 0.7f, 90f, 75f, 0.15f) with { WeaponPos = armed ? new Vector2(lyingGrip - 3f, 59f) : null, WeaponAngle = R(-25f) };
        FigurePose f5 = Frame(lyHipX, lyHipY, MathF.PI / 2f, legK, lyHipY + 0.8f, 1.25f, 75f, 55f, 0.1f) with { Mouth = 0.4f, WeaponPos = armed ? new Vector2(lyingGrip, 60.5f) : null, WeaponAngle = R(-6f), Claw = 0.3f };
        FigurePose[] frames = [f0, f1, f2, f3, f4, f5];
        if (kind == FigureKind.Brute)
        {
            float[] armsN = [150f, 100f, 80f, 30f, -30f, -75f];
            float[] armsF = [120f, 70f, 60f, 10f, -45f, -85f];
            for (int i = 0; i < 6; i++)
            {
                frames[i] = frames[i] with { ArmNAngle = R(armsN[i]), ArmFAngle = R(armsF[i]) };
            }
        }

        return frames;
    }

    private static (float X, float Lift, float Ang) FootAt(float q, float stride, float lift, float drag)
    {
        float duty = 0.6f;
        if (q < duty)
        {
            float u = q / duty;
            float x = stride * (1f - (2f * u));
            float ang = 0f;
            float l = 0f;
            if (u < 0.18f)
            {
                ang = -0.3f * (1f - (u / 0.18f));
            }
            else if (u > 0.72f)
            {
                float k = (u - 0.72f) / 0.28f;
                ang = 0.65f * k;
                l = 1.5f * k;
            }

            return (x, l, ang);
        }

        float s = (q - duty) / (1f - duty);
        float sx = -stride + (2f * stride * FigureMath.Smooth(s));
        float sl = (lift * MathF.Sin(MathF.PI * s)) + (1.5f * (1f - s));
        float sa = FigureMath.Lerp(0.65f, -0.3f, FigureMath.Smooth(s));
        if (drag > 0f)
        {
            sa = FigureMath.Lerp(0.8f, 0.3f, s);
        }

        return (sx, sl, sa);
    }

    private static Vector2 Plant(FigureSpec spec, Vector2 ankle, float angle)
    {
        float drop = spec.AnkleH - spec.FootR;
        float heel = new Vector2(-spec.FootHeel, drop).Rotated(angle).Y;
        float toe = new Vector2(spec.FootToe, drop).Rotated(angle).Y;
        float bottom = MathF.Max(heel, toe) + spec.FootR;
        return new Vector2(ankle.X, MathF.Min(ankle.Y, 62f - bottom));
    }

    private static float HipY(FigureSpec spec, float hipX, Vector2 fn, Vector2 ff, float factor)
    {
        float lm = spec.Leg * factor;
        float Need(Vector2 f)
        {
            float dx = f.X - hipX;
            return f.Y - MathF.Sqrt(MathF.Max((lm * lm) - (dx * dx), 1f));
        }

        return MathF.Max(Need(fn), Need(ff));
    }

    private static FigurePose Stand(FigureKind kind, FigureWeapon weapon, FigureSpec spec)
    {
        float ground = spec.AnkleY;
        FigurePose p;
        switch (kind)
        {
            case FigureKind.Survivor:
                p = new FigurePose
                {
                    HipX = 32f,
                    Lean = 0.04f,
                    FootN = new Vector2(32f + 3f, ground),
                    FootF = new Vector2(32f - 3.5f, ground),
                    ArmNAngle = R(-4f),
                    ArmFAngle = R(5f),
                    ArmNReach = 0.96f,
                    ArmFReach = 0.96f,
                };
                if (weapon != FigureWeapon.None)
                {
                    bool shoulder = FigureWeaponArt.OnShoulder(weapon);
                    p = p with
                    {
                        ArmNAngle = shoulder ? R(58f) : R(22f),
                        ArmNReach = shoulder ? 0.62f : 0.97f,
                        ArmNBend = 1f,
                        WeaponAngle = shoulder ? R(-158f) : weapon == FigureWeapon.Knife ? R(-10f) : R(68f),
                    };
                    if (weapon == FigureWeapon.Knife)
                    {
                        p = p with { ArmNAngle = R(70f), ArmNReach = 0.62f };
                    }
                }

                return p with { HipY = HipY(spec, 32f, p.FootN, p.FootF, 0.97f) };
            case FigureKind.Walker:
                p = new FigurePose
                {
                    HipX = 29.5f,
                    Lean = 0.3f,
                    HeadTilt = 0.12f,
                    HeadFwd = 1.5f,
                    FootN = new Vector2(32f + 3f, ground),
                    FootF = new Vector2(32f - 3f, ground),
                    ArmNAngle = R(72f),
                    ArmFAngle = R(86f),
                    ArmNReach = 1f,
                    ArmFReach = 1f,
                    Mouth = 0.4f,
                    Claw = 0.3f,
                };
                return p with { HipY = HipY(spec, p.HipX, p.FootN, p.FootF, 0.93f) };
            case FigureKind.Runner:
                p = new FigurePose
                {
                    HipX = 28f,
                    Lean = 0.55f,
                    HeadTilt = 0.1f,
                    HeadFwd = 2f,
                    FootN = new Vector2(32f + 4f, ground),
                    FootF = new Vector2(32f - 4f, ground),
                    ArmNAngle = R(40f),
                    ArmFAngle = R(55f),
                    ArmNReach = 0.85f,
                    ArmFReach = 0.85f,
                    Mouth = 0.8f,
                    Claw = 0.7f,
                };
                return p with { HipY = HipY(spec, p.HipX, p.FootN, p.FootF, 0.86f) };
            default:
                p = new FigurePose
                {
                    HipX = 29f,
                    Lean = 0.3f,
                    HeadTilt = -0.12f,
                    HeadFwd = 0.5f,
                    FootN = new Vector2(32f + 4.5f, ground),
                    FootF = new Vector2(32f - 4.5f, ground),
                    ArmNAngle = R(26f),
                    ArmFAngle = R(40f),
                    ArmNReach = 0.98f,
                    ArmFReach = 0.98f,
                    Mouth = 0.5f,
                    Claw = 0.5f,
                };
                return p with { HipY = HipY(spec, p.HipX, p.FootN, p.FootF, 0.94f) };
        }
    }

    private static FigurePose[] SurvivorAttack(FigureSpec spec, FigurePose stand, FigureWeapon weapon)
    {
        bool stab = weapon is FigureWeapon.Knife or FigureWeapon.None;
        bool two = FigureWeaponArt.TwoHanded(weapon);
        float ground = spec.AnkleY;
        // frame data: hip shift, lean, near arm angle, reach, bend, weapon angle, front foot, back foot, far arm angle
        float[][] data = stab
            ?
            [
                [-4f, -0.12f, -25f, 0.55f, 1f, 8f, 1f, -6f, -30f],
                [-5f, -0.18f, -35f, 0.5f, 1f, 4f, 0f, -7f, -45f],
                [-1.5f, 0.12f, 50f, 0.85f, 1f, -2f, 3f, -6f, -20f],
                [-0.5f, 0.3f, 88f, 0.92f, 1f, -4f, 5f, -6f, -35f],
                [0f, 0.32f, 84f, 0.92f, 1f, 2f, 5f, -5.5f, -25f],
                [-1f, 0.15f, 55f, 0.75f, 1f, 6f, 4f, -5f, -10f],
            ]
            :
            [
                [-3f, -0.1f, 195f, 0.75f, -1f, -140f, 1f, -6f, -10f],
                [-4f, -0.22f, 215f, 0.85f, -1f, -152f, 0f, -7f, -20f],
                [-2.5f, 0.12f, 130f, 0.92f, -1f, -34f, 2f, -6f, 5f],
                [-1.5f, 0.34f, 72f, 0.9f, 1f, 40f, 5f, -6f, 20f],
                [-1f, 0.38f, 55f, 0.92f, 1f, 78f, 5f, -5.5f, 15f],
                [-1.5f, 0.2f, 35f, 0.9f, 1f, 82f, 4f, -5f, 8f],
            ];
        FigurePose[] poses = new FigurePose[6];
        for (int i = 0; i < 6; i++)
        {
            float[] d = data[i];
            float angN = i is 3 or 4 ? -0.05f : 0f;
            float angF = i is 3 or 4 ? 0.5f : 0f;
            Vector2 fn = Plant(spec, new Vector2(32f + d[6], ground), angN);
            Vector2 ff = Plant(spec, new Vector2(32f + d[7], ground), angF);
            float hipX = 32f + d[0];
            FigurePose p = stand with
            {
                HipX = hipX,
                Lean = d[1],
                ArmNAngle = R(d[2]),
                ArmNReach = d[3],
                ArmNBend = d[4],
                WeaponAngle = R(d[5]),
                FootN = fn,
                FootF = ff,
                FootAngN = angN,
                FootAngF = angF,
                ArmFAngle = R(d[8]),
                ArmFReach = 0.9f,
                TwoHand = two && i < 5,
                Mouth = i is 2 or 3 or 4 ? 1f : 0f,
                HairSwing = i - 2f,
                HeadTilt = i < 2 ? -0.1f : 0.05f,
                HipY = HipY(spec, hipX, fn, ff, i is 3 or 4 ? 0.9f : 0.94f),
            };
            poses[i] = p;
        }

        return poses;
    }

    private static FigurePose[] ZombieAttack(FigureKind kind, FigureSpec spec, FigurePose stand)
    {
        float ground = spec.AnkleY;
        bool brute = kind == FigureKind.Brute;
        float scale = brute ? 1.2f : kind == FigureKind.Runner ? 1.3f : 1f;
        float baseShift = brute ? -3f : kind == FigureKind.Runner ? -2f : 0f;
        float[] shift = [-1f, -2.5f, 2f, 5f, 3f, 0.5f];
        if (brute)
        {
            shift = [-2f, -3f, -1f, 1f, 0f, -1.5f];
        }

        float[] lean = brute ? [-0.1f, -0.18f, 0f, 0.1f, 0.04f, 0f] : [-0.12f, -0.22f, 0.12f, 0.3f, 0.18f, 0.04f];
        float[] arm = brute ? [65f, 40f, 82f, 90f, 80f, 68f] : [75f, 50f, 98f, 108f, 92f, 78f];
        float[] armFar = brute ? [75f, 55f, 78f, 85f, 78f, 75f] : [88f, 62f, 90f, 100f, 90f, 86f];
        float[] mouth = [0.3f, 0.6f, 1f, 1f, 0.7f, 0.4f];
        float[] claw = [0.2f, 0.4f, 0.9f, 1f, 0.7f, 0.3f];
        float[] fwd = [0f, -1f, 2f, 3.5f, 2f, 0.5f];
        float[] foot = brute ? [3f, 1f, 4f, 6f, 5f, 3f] : [3f, 1f, 6f, 9f, 7f, 4f];
        FigurePose[] poses = new FigurePose[6];
        for (int i = 0; i < 6; i++)
        {
            float hipX = stand.HipX + (shift[i] * scale) + baseShift;
            float angF = i is 2 or 3 ? 0.55f : 0f;
            Vector2 fn = new(32f + (foot[i] * scale * 0.9f) + (kind == FigureKind.Runner ? 1f : 0f) + baseShift, ground);
            Vector2 ff = Plant(spec, new Vector2(32f - 4f - (i is 2 or 3 ? 0f : 1f) + baseShift, ground), angF);
            float baseLean = stand.Lean + (lean[i] * (brute ? 1.1f : 1f));
            poses[i] = stand with
            {
                HipX = hipX,
                Lean = baseLean,
                ArmNAngle = R(arm[i]),
                ArmFAngle = R(armFar[i]),
                ArmNReach = 1f,
                ArmFReach = 1f,
                HeadFwd = stand.HeadFwd + (fwd[i] * scale),
                HeadTilt = i is 2 or 3 ? -0.15f : stand.HeadTilt,
                Mouth = mouth[i],
                Claw = claw[i],
                FootN = fn,
                FootF = ff,
                FootAngN = i is 2 or 3 ? -0.05f : 0f,
                FootAngF = angF,
                HipY = HipY(spec, hipX, fn, ff, i is 3 ? 0.92f : 0.9f),
            };
        }

        return poses;
    }
}
