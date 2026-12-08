namespace Markwardt.ZombieSurvival;

/// <summary>Body proportions of a figure kind, in pixels.</summary>
internal sealed record FigureSpec
{
    public float Thigh { get; init; }

    public float Shin { get; init; }

    public float Torso { get; init; }

    public float Neck { get; init; }

    public float UpperArm { get; init; }

    public float ForeArm { get; init; }

    public float PelvisR { get; init; }

    public float ChestR { get; init; }

    public float ThighR { get; init; }

    public float ShinR { get; init; }

    public float ArmR { get; init; }

    public float ForeR { get; init; }

    public float HandR { get; init; }

    public float HeadRx { get; init; }

    public float HeadRy { get; init; }

    public float AnkleH { get; init; }

    public float FootHeel { get; init; }

    public float FootToe { get; init; }

    public float FootR { get; init; }

    /// <summary>Gets the torso radius at the waist, or zero to blend between pelvis and chest.</summary>
    public float WaistR { get; init; }

    public float Waist => WaistR > 0f ? WaistR : (PelvisR + ChestR) / 2f;

    public float Leg => Thigh + Shin;

    public float ArmLen => UpperArm + ForeArm;

    public float AnkleY => 62f - AnkleH;

    /// <summary>Returns how far a build bends the spine forward on top of the pose, in radians: only the hunched build (4) stoops, and its head hangs lower and forward.</summary>
    public static float StoopOf(int build)
        => build == 4 ? 0.34f : 0f;

    /// <summary>Returns the proportions of a body build (see <see cref="FigureLook.Build"/>): lanky is thin everywhere, stout is wide at the waist and legs, broad is wide at the chest and arms, hunched has a short neck and heavy shoulders (the renderer also stoops its spine, see <see cref="StoopOf"/>) and small is a short, slight adult with a shorter torso and arms. The legs keep their length, so the rig and the feet are the same.</summary>
    public FigureSpec Built(int build)
        => build switch
        {
            1 => this with { PelvisR = PelvisR * 0.8f, ChestR = ChestR * 0.8f, WaistR = WaistR * 0.8f, ThighR = ThighR * 0.82f, ShinR = ShinR * 0.86f, ArmR = ArmR * 0.82f, ForeR = ForeR * 0.86f, HeadRx = HeadRx * 0.95f },
            2 => this with { PelvisR = PelvisR * 1.22f, ChestR = ChestR * 1.12f, WaistR = WaistR > 0f ? WaistR * 1.2f : (PelvisR + ChestR) / 2f * 1.3f, ThighR = ThighR * 1.14f, ArmR = ArmR * 1.1f },
            3 => this with { ChestR = ChestR * 1.24f, ArmR = ArmR * 1.2f, ForeR = ForeR * 1.16f, HandR = HandR * 1.1f, PelvisR = PelvisR * 0.96f },
            4 => this with { Torso = Torso * 0.92f, Neck = Neck * 0.6f, ChestR = ChestR * 1.1f, ArmR = ArmR * 1.05f, HeadRx = HeadRx * 1.04f, PelvisR = PelvisR * 0.94f },
            5 => this with { Torso = Torso * 0.86f, Neck = Neck * 0.8f, UpperArm = UpperArm * 0.9f, ForeArm = ForeArm * 0.9f, PelvisR = PelvisR * 0.9f, ChestR = ChestR * 0.88f, WaistR = WaistR * 0.9f, ThighR = ThighR * 0.92f, ShinR = ShinR * 0.94f, ArmR = ArmR * 0.9f, ForeR = ForeR * 0.92f, HandR = HandR * 0.92f, HeadRx = HeadRx * 0.9f, HeadRy = HeadRy * 0.9f },
            6 => this with { UpperArm = UpperArm * 1.22f, ForeArm = ForeArm * 1.3f, ArmR = ArmR * 0.8f, ForeR = ForeR * 0.84f, ChestR = ChestR * 0.86f, PelvisR = PelvisR * 0.86f, WaistR = WaistR * 0.86f, Neck = Neck * 1.2f },
            _ => this,
        };

    public static FigureSpec For(FigureKind kind, bool female = false)
        => kind switch
        {
            FigureKind.Brute => new FigureSpec
            {
                Thigh = 15f,
                Shin = 13.5f,
                Torso = 17f,
                Neck = 1f,
                UpperArm = 11.5f,
                ForeArm = 10.5f,
                PelvisR = 7f,
                ChestR = 8.6f,
                ThighR = 5.2f,
                ShinR = 4.2f,
                ArmR = 4f,
                ForeR = 3.5f,
                HandR = 3.5f,
                HeadRx = 5.2f,
                HeadRy = 5.4f,
                AnkleH = 4f,
                FootHeel = 3.5f,
                FootToe = 6.5f,
                FootR = 2.5f,
            },
            FigureKind.Riot => new FigureSpec
            {
                Thigh = 10f,
                Shin = 9.2f,
                Torso = 12.5f,
                Neck = 1f,
                UpperArm = 6.8f,
                ForeArm = 6.2f,
                PelvisR = 4.4f,
                ChestR = 5.7f,
                ThighR = 3.2f,
                ShinR = 2.7f,
                ArmR = 2.3f,
                ForeR = 2.1f,
                HandR = 1.9f,
                HeadRx = 4.7f,
                HeadRy = 4.9f,
                AnkleH = 3f,
                FootHeel = 2.4f,
                FootToe = 4.2f,
                FootR = 1.8f,
            },
            FigureKind.Screamer => new FigureSpec
            {
                Thigh = 10.6f,
                Shin = 9.6f,
                Torso = 12.8f,
                Neck = 1.6f,
                UpperArm = 7.4f,
                ForeArm = 6.8f,
                PelvisR = 3.3f,
                ChestR = 3.8f,
                ThighR = 2.3f,
                ShinR = 1.8f,
                ArmR = 1.5f,
                ForeR = 1.3f,
                HandR = 1.4f,
                HeadRx = 4.6f,
                HeadRy = 5.1f,
                AnkleH = 2.7f,
                FootHeel = 2.0f,
                FootToe = 3.5f,
                FootR = 1.4f,
            },
            FigureKind.Bloater => new FigureSpec
            {
                Thigh = 9.2f,
                Shin = 8.6f,
                Torso = 13f,
                Neck = 0.6f,
                UpperArm = 6.4f,
                ForeArm = 5.8f,
                PelvisR = 8.2f,
                ChestR = 7.6f,
                WaistR = 10.2f,
                ThighR = 3.8f,
                ShinR = 2.8f,
                ArmR = 2.6f,
                ForeR = 2.2f,
                HandR = 2.0f,
                HeadRx = 4.1f,
                HeadRy = 4.2f,
                AnkleH = 2.8f,
                FootHeel = 2.4f,
                FootToe = 4.0f,
                FootR = 1.9f,
            },
            FigureKind.Burned => new FigureSpec
            {
                Thigh = 10f,
                Shin = 9.2f,
                Torso = 12.5f,
                Neck = 1.2f,
                UpperArm = 6.9f,
                ForeArm = 6.3f,
                PelvisR = 3.2f,
                ChestR = 4.0f,
                ThighR = 2.4f,
                ShinR = 1.9f,
                ArmR = 1.6f,
                ForeR = 1.4f,
                HandR = 1.4f,
                HeadRx = 4.4f,
                HeadRy = 4.6f,
                AnkleH = 2.7f,
                FootHeel = 2.2f,
                FootToe = 3.8f,
                FootR = 1.5f,
            },
            FigureKind.Stalker => new FigureSpec
            {
                Thigh = 11.4f,
                Shin = 10.4f,
                Torso = 13.6f,
                Neck = 1.8f,
                UpperArm = 8.6f,
                ForeArm = 8.2f,
                PelvisR = 2.7f,
                ChestR = 3.3f,
                ThighR = 1.9f,
                ShinR = 1.5f,
                ArmR = 1.3f,
                ForeR = 1.1f,
                HandR = 1.4f,
                HeadRx = 4.1f,
                HeadRy = 5.0f,
                AnkleH = 2.6f,
                FootHeel = 1.9f,
                FootToe = 3.4f,
                FootR = 1.3f,
            },
            FigureKind.Soldier => new FigureSpec
            {
                Thigh = 10.2f,
                Shin = 9.4f,
                Torso = 13.0f,
                Neck = 1.0f,
                UpperArm = 7.2f,
                ForeArm = 6.6f,
                PelvisR = 4.8f,
                ChestR = 6.4f,
                ThighR = 3.5f,
                ShinR = 3.0f,
                ArmR = 2.6f,
                ForeR = 2.3f,
                HandR = 2.1f,
                HeadRx = 4.8f,
                HeadRy = 5.0f,
                AnkleH = 3.2f,
                FootHeel = 2.6f,
                FootToe = 4.6f,
                FootR = 2.0f,
            },
            FigureKind.Drowned => new FigureSpec
            {
                Thigh = 9.4f,
                Shin = 8.8f,
                Torso = 13.0f,
                Neck = 0.6f,
                UpperArm = 6.6f,
                ForeArm = 6.0f,
                PelvisR = 7.6f,
                ChestR = 7.0f,
                WaistR = 9.4f,
                ThighR = 3.6f,
                ShinR = 2.7f,
                ArmR = 2.4f,
                ForeR = 2.1f,
                HandR = 2.1f,
                HeadRx = 4.2f,
                HeadRy = 4.4f,
                AnkleH = 2.8f,
                FootHeel = 2.4f,
                FootToe = 4.2f,
                FootR = 1.9f,
            },
            FigureKind.HiveMother => new FigureSpec
            {
                Thigh = 6.4f,
                Shin = 5.8f,
                Torso = 15.0f,
                Neck = 0.4f,
                UpperArm = 8.0f,
                ForeArm = 7.0f,
                PelvisR = 11.0f,
                ChestR = 9.4f,
                WaistR = 13.0f,
                ThighR = 5.2f,
                ShinR = 4.0f,
                ArmR = 3.0f,
                ForeR = 2.6f,
                HandR = 2.5f,
                HeadRx = 4.6f,
                HeadRy = 4.4f,
                AnkleH = 2.6f,
                FootHeel = 3.0f,
                FootToe = 5.2f,
                FootR = 2.4f,
            },
            FigureKind.Swimmer => new FigureSpec
            {
                Thigh = 10.6f,
                Shin = 9.8f,
                Torso = 12.4f,
                Neck = 1.4f,
                UpperArm = 7.8f,
                ForeArm = 7.4f,
                PelvisR = 3.1f,
                ChestR = 4.2f,
                ThighR = 2.5f,
                ShinR = 2.0f,
                ArmR = 1.7f,
                ForeR = 1.5f,
                HandR = 1.9f,
                HeadRx = 4.4f,
                HeadRy = 4.4f,
                AnkleH = 2.7f,
                FootHeel = 2.0f,
                FootToe = 5.0f,
                FootR = 1.6f,
            },
            FigureKind.Grinder => new FigureSpec
            {
                Thigh = 14.5f,
                Shin = 13.0f,
                Torso = 18.0f,
                Neck = 0.8f,
                UpperArm = 11.8f,
                ForeArm = 11.2f,
                PelvisR = 9.0f,
                ChestR = 10.6f,
                WaistR = 11.4f,
                ThighR = 6.2f,
                ShinR = 5.0f,
                ArmR = 5.0f,
                ForeR = 4.6f,
                HandR = 4.4f,
                HeadRx = 4.6f,
                HeadRy = 4.8f,
                AnkleH = 4.2f,
                FootHeel = 3.8f,
                FootToe = 7.0f,
                FootR = 2.9f,
            },
            FigureKind.Revenant => new FigureSpec
            {
                Thigh = 10.6f,
                Shin = 9.8f,
                Torso = 13.2f,
                Neck = 1.2f,
                UpperArm = 7.2f,
                ForeArm = 6.8f,
                PelvisR = 3.4f,
                ChestR = 5.4f,
                ThighR = 2.4f,
                ShinR = 2.0f,
                ArmR = 1.8f,
                ForeR = 1.6f,
                HandR = 1.7f,
                HeadRx = 4.5f,
                HeadRy = 4.9f,
                AnkleH = 2.8f,
                FootHeel = 2.2f,
                FootToe = 3.8f,
                FootR = 1.6f,
            },
            FigureKind.Warden => new FigureSpec
            {
                Thigh = 15.0f,
                Shin = 12f,
                Torso = 17.4f,
                Neck = 0.8f,
                UpperArm = 12.0f,
                ForeArm = 11.0f,
                PelvisR = 8.0f,
                ChestR = 10.2f,
                WaistR = 9.6f,
                ThighR = 5.8f,
                ShinR = 4.8f,
                ArmR = 4.6f,
                ForeR = 4.2f,
                HandR = 4.0f,
                HeadRx = 5.2f,
                HeadRy = 5.4f,
                AnkleH = 4.2f,
                FootHeel = 3.6f,
                FootToe = 6.8f,
                FootR = 2.7f,
            },
            _ when female => new FigureSpec
            {
                Thigh = 10.2f,
                Shin = 9.3f,
                Torso = 11.6f,
                Neck = 1.2f,
                UpperArm = 6.4f,
                ForeArm = 5.9f,
                PelvisR = 4.5f,
                WaistR = 2.8f,
                ChestR = 3.8f,
                ThighR = 3.2f,
                ShinR = 2.1f,
                ArmR = 1.6f,
                ForeR = 1.4f,
                HandR = 1.4f,
                HeadRx = 4.4f,
                HeadRy = 4.7f,
                AnkleH = 2.7f,
                FootHeel = 2.0f,
                FootToe = 3.5f,
                FootR = 1.4f,
            },
            _ => new FigureSpec
            {
                Thigh = 10f,
                Shin = 9.2f,
                Torso = 12.5f,
                Neck = 1.2f,
                UpperArm = 6.8f,
                ForeArm = 6.2f,
                PelvisR = 3.7f,
                ChestR = 4.6f,
                ThighR = 2.8f,
                ShinR = 2.25f,
                ArmR = 1.85f,
                ForeR = 1.6f,
                HandR = 1.55f,
                HeadRx = 4.5f,
                HeadRy = 4.7f,
                AnkleH = 2.7f,
                FootHeel = 2.2f,
                FootToe = 3.8f,
                FootR = 1.5f,
            },
        };
}
