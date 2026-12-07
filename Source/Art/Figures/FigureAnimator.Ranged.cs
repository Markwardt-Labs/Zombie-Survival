namespace Markwardt.ZombieSurvival;

internal static partial class FigureAnimator
{
    /// <summary>Returns the resting hold of a survivor carrying a firearm or bow: the weapon low and ready in front of the body, the off hand under the fore end of the long ones.</summary>
    private static FigurePose RangedStand(FigurePose p, FigureWeapon weapon)
        => weapon switch
        {
            FigureWeapon.Pistol => p with { ArmNAngle = R(48f), ArmNReach = 0.86f, ArmNBend = 1f, WeaponAngle = R(28f) },
            FigureWeapon.Crossbow => p with { ArmNAngle = R(44f), ArmNReach = 0.82f, ArmNBend = 1f, WeaponAngle = R(34f), TwoHand = true },
            _ => p with { ArmNAngle = R(40f), ArmNReach = 0.8f, ArmNBend = 1f, WeaponAngle = R(30f), TwoHand = true },
        };

    /// <summary>Builds the shot of a survivor: the frame the gun goes off is the first, the weapon kicks up and the shoulders rock back, then it settles on the target and comes down again.</summary>
    private static FigurePose[] RangedAttack(FigureSpec spec, FigurePose stand, FigureWeapon weapon)
    {
        float ground = spec.AnkleY;
        bool pistol = weapon == FigureWeapon.Pistol;
        // frame data: hip shift, lean, near arm angle, reach, weapon angle, far arm angle
        float[][] data =
        [
            [-4.2f, -0.12f, 82f, 0.8f, -17f, 28f],
            [-3.4f, -0.06f, 85f, 0.88f, -9f, 28f],
            [-3f, 0.02f, 86f, 0.95f, -3f, 28f],
            [-3f, 0.03f, 86f, 0.95f, -2f, 28f],
            [-2.6f, 0.02f, 80f, 0.92f, 6f, 28f],
            [-1.8f, 0.04f, 66f, 0.88f, 16f, 28f],
        ];
        FigurePose[] poses = new FigurePose[6];
        for (int i = 0; i < 6; i++)
        {
            float[] d = data[i];
            Vector2 fn = Plant(spec, new Vector2(32f + 5f, ground), 0f);
            Vector2 ff = Plant(spec, new Vector2(32f - 5.5f, ground), 0f);
            float hipX = 32f + d[0];
            poses[i] = stand with
            {
                HipX = hipX,
                Lean = d[1],
                ArmNAngle = R(d[2]),
                ArmNReach = d[3],
                ArmNBend = 1f,
                WeaponAngle = R(d[4]),
                ArmFAngle = R(d[5]),
                ArmFReach = 0.9f,
                TwoHand = true,
                FootN = fn,
                FootF = ff,
                Mouth = i == 0 ? 1f : 0f,
                HairSwing = i == 0 ? -1.5f : 0f,
                HeadTilt = pistol ? -0.04f : -0.1f,
                HeadFwd = 0.6f,
                HipY = HipY(spec, hipX, fn, ff, 0.92f),
            };
        }

        return poses;
    }
}
