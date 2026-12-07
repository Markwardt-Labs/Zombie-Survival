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
