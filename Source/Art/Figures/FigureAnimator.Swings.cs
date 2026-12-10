namespace Markwardt.ZombieSurvival;

internal static partial class FigureAnimator
{
    /// <summary>Builds the frames of a swing beyond the plain blow. The frames of a whirlwind that are marked turned are drawn facing the other way, so the weapon goes round behind.</summary>
    public static (FigurePose[] Poses, bool[] Turned, bool[] Arc, int HitFrame) Swing(FigureSwing swing, FigureWeapon weapon)
    {
        FigureSpec spec = FigureSpec.For(FigureKind.Survivor);
        FigurePose stand = Stand(FigureKind.Survivor, weapon, spec);
        bool two = weapon != FigureWeapon.None;

        // Frame data: hip shift, lean, near arm angle, reach, bend, weapon angle, front foot, back foot, far arm angle, crouch.
        float[][] data = swing switch
        {
            FigureSwing.Heavy =>
            [
                [-2f, -0.08f, 150f, 0.85f, -1f, -105f, 3f, -6f, 40f, 0.95f],
                [-4f, -0.3f, 205f, 0.95f, -1f, -160f, 2f, -7f, 150f, 0.99f],
                [-2f, -0.1f, 160f, 1f, -1f, -75f, 4f, -7f, 130f, 0.99f],
                [1f, 0.62f, 52f, 1f, 1f, 55f, 8f, -7f, 55f, 0.74f],
                [1.5f, 0.72f, 34f, 1f, 1f, 74f, 8f, -7f, 35f, 0.7f],
                [-0.5f, 0.3f, 40f, 0.92f, 1f, 70f, 6f, -6f, 20f, 0.88f],
            ],
            FigureSwing.Whirl =>
            [
                [-2f, -0.05f, -60f, 0.8f, 1f, 170f, 5f, -7f, 80f, 0.88f],
                [-1f, 0.12f, 55f, 0.95f, 1f, 35f, 7f, -7f, -30f, 0.82f],
                [1f, 0.2f, 95f, 1f, 1f, -5f, 8f, -7f, -70f, 0.82f],
                [1f, 0.2f, 95f, 1f, 1f, -5f, 7f, -7f, -70f, 0.84f],
                [0f, 0.12f, 70f, 0.95f, 1f, 25f, 6f, -6f, -40f, 0.86f],
                [-1f, 0.08f, 35f, 0.9f, 1f, 65f, 5f, -5f, 5f, 0.94f],
            ],
            FigureSwing.Backhand =>
            [
                [-1f, 0.12f, 15f, 0.9f, 1f, 80f, 4f, -6f, 40f, 0.9f],
                [-3f, 0.26f, -45f, 0.92f, 1f, 150f, 3f, -7f, 70f, 0.84f],
                [-0.5f, 0.24f, 25f, 0.95f, 1f, 70f, 6f, -7f, 30f, 0.84f],
                [2.5f, 0.1f, 98f, 1f, 1f, -8f, 8f, -7f, -30f, 0.9f],
                [2f, -0.12f, 152f, 0.92f, -1f, -70f, 8f, -6.5f, -55f, 0.96f],
                [0.5f, -0.02f, 88f, 0.8f, 1f, -30f, 5f, -5f, -15f, 0.95f],
            ],
            FigureSwing.Sweep =>
            [
                [-2f, -0.05f, 55f, 0.7f, 1f, -140f, 2f, -6f, 60f, 0.95f],
                [-3.5f, -0.14f, 20f, 0.6f, 1f, 185f, 1f, -7f, 80f, 0.93f],
                [-0.5f, 0.06f, 65f, 0.6f, 1f, 178f, 6f, -7f, 40f, 0.9f],
                [3f, 0.22f, 90f, 1f, 1f, 2f, 9f, -7f, -60f, 0.87f],
                [2.5f, 0.24f, 104f, 0.95f, 1f, -35f, 9f, -6.5f, -75f, 0.88f],
                [0.5f, 0.1f, 55f, 0.82f, 1f, 20f, 5f, -5f, -20f, 0.94f],
            ],
            _ =>
            [
                [-3f, -0.14f, -35f, 0.85f, 1f, 0f, 2f, -6f, 60f, 0.95f],
                [-4.5f, -0.28f, 215f, 0.8f, -1f, 0f, 1f, -7f, 85f, 0.96f],
                [-0.5f, 0.12f, 150f, 1f, -1f, 0f, 6f, -7f, 20f, 0.93f],
                [3f, 0.45f, 85f, 1f, 1f, 0f, 9f, -7f, -50f, 0.86f],
                [3f, 0.52f, 25f, 0.95f, 1f, 0f, 9f, -6.5f, -65f, 0.84f],
                [0.5f, 0.18f, 10f, 0.9f, 1f, 0f, 5f, -5f, -15f, 0.93f],
            ],
        };
        FigurePose[] poses = new FigurePose[data.Length];
        float ground = spec.AnkleY;
        for (int i = 0; i < data.Length; i++)
        {
            float[] d = data[i];
            float angF = i is 3 or 4 ? 0.5f : 0f;
            Vector2 fn = Plant(spec, new Vector2(32f + d[6], ground), 0f);
            Vector2 ff = Plant(spec, new Vector2(32f + d[7], ground), angF);
            float hipX = 32f + d[0];
            bool plain = swing is FigureSwing.Backhand or FigureSwing.Sweep;
            bool bothHands = two && (swing == FigureSwing.Heavy || (plain && i < 5 && FigureWeaponArt.TwoHanded(weapon)));
            poses[i] = stand with
            {
                HipX = hipX,
                Lean = d[1],
                ArmNAngle = R(d[2]),
                ArmNReach = d[3],
                ArmNBend = d[4],
                WeaponAngle = R(d[5]),
                FootN = fn,
                FootF = ff,
                FootAngF = angF,
                ArmFAngle = R(d[8]),
                ArmFReach = 0.92f,

                // Unarmed, the far hand joins the near one for the hammer blow of both fists.
                TwoHand = bothHands,
                Mouth = i is >= 2 and <= 4 ? 1f : 0f,
                HairSwing = swing == FigureSwing.Whirl ? 2f - (i % 3) : i - 2f,
                HeadTilt = i < 2 ? -0.12f : 0.08f,
                HipY = HipY(spec, hipX, fn, ff, d[9]),
            };
            if (swing == FigureSwing.Heavy && !two)
            {
                poses[i] = poses[i] with { ArmFAngle = R(d[2] + 8f), ArmFReach = d[3], ArmFBend = d[4] };
            }
        }

        return swing switch
        {
            FigureSwing.Heavy => (poses, [false, false, false, false, false, false], [false, false, true, true, true, false], 3),
            FigureSwing.Whirl => (poses, [false, false, false, true, true, false], [false, true, true, true, true, false], 2),
            FigureSwing.Backhand => (poses, [false, false, false, false, false, false], [false, false, true, true, true, false], 3),
            FigureSwing.Sweep => (poses, [false, false, false, false, false, false], [false, false, false, true, true, false], 3),
            _ => (poses, [false, false, false, false, false, false], [false, false, false, false, false, false], 2),
        };
    }

    /// <summary>Builds the poses of a hand held out with something: part way and full out standing, then the same two sitting by a fire.</summary>
    public static FigurePose[] HandOut()
    {
        FigureSpec spec = FigureSpec.For(FigureKind.Survivor);
        FigurePose stand = Stand(FigureKind.Survivor, FigureWeapon.None, spec);
        FigurePose sit = IdlePose(NpcIdlePose.Sit)[0];
        return
        [
            stand with { ArmNAngle = R(45f), ArmNReach = 0.72f, Lean = 0.08f, HeadTilt = 0.08f },
            stand with { ArmNAngle = R(82f), ArmNReach = 0.98f, ArmFAngle = R(14f), Lean = 0.2f, HeadTilt = 0.04f, HeadFwd = 0.6f },
            sit with { ArmNAngle = R(62f), ArmNReach = 0.8f, Lean = 0.14f },
            sit with { ArmNAngle = R(88f), ArmNReach = 0.98f, Lean = 0.24f, HeadFwd = 0.6f },
        ];
    }
}
