namespace Markwardt.ZombieSurvival;

/// <summary>The colors a district gives the sky at dawn or dusk: the tone of the upper sky, of the middle and of the horizon glow, the rim light, the sun and the clouds.</summary>
/// <param name="Upper">The tone the upper bands lean toward.</param>
/// <param name="Mid">The tone of the middle bands.</param>
/// <param name="Horizon">The glow at the horizon.</param>
/// <param name="Rim">The rim light on the skyline and clouds.</param>
/// <param name="Sun">The color of the sun disc.</param>
/// <param name="Cloud">The lit side of the clouds.</param>
/// <param name="Shade">The shaded side of the clouds.</param>
/// <param name="Strength">How far the palette pulls the common sky toward itself, from zero to one.</param>
/// <param name="SunDrop">How many pixels lower the sun sits than in the common sky.</param>
internal readonly record struct SkyCast(Color Upper, Color Mid, Color Horizon, Color Rim, Color Sun, Color Cloud, Color Shade, float Strength, int SunDrop);

/// <summary>Dawn and dusk palettes by district: the same ten band gradient everywhere, pulled toward a cast of the district (golden suburbs, magenta downtown, pale clinical medical blocks, dusty red base, ochre smog over the Industrial Zone, coral over the water, amber in Old Town). The pull grows from the top of the sky to the horizon along a smooth curve, and the sky is blended between bands without steps (<see cref="SkyStyle.Smooth"/>).</summary>
internal static class SkyPalettes
{
    /// <summary>Returns the cast of a district at dawn or dusk, or null for the common sky (midtown, and any other time of day).</summary>
    public static SkyCast? CastOf(District district, SkyPhase phase)
    {
        bool dawn = phase == SkyPhase.Dawn;
        if (phase is not (SkyPhase.Dawn or SkyPhase.Dusk))
        {
            return null;
        }

        return district switch
        {
            District.Suburbs => dawn
                ? new SkyCast(Hex(0x5a6aa0), Hex(0xe0a8a0), Hex(0xffd8a0), Hex(0xffd8a8), Hex(0xffe8a8), Hex(0xffd8b8), Hex(0x6a5a88), 0.55f, 0)
                : new SkyCast(Hex(0x3a3a7a), Hex(0xe88a5a), Hex(0xffc068), Hex(0xffc878), Hex(0xffd070), Hex(0xffc890), Hex(0x6a3a5a), 0.55f, 0),
            District.Downtown => dawn
                ? new SkyCast(Hex(0x3a3a7a), Hex(0xc07aa0), Hex(0xff9aa0), Hex(0xffa8b0), Hex(0xffc0a0), Hex(0xffb0c0), Hex(0x4a3a78), 0.62f, 4)
                : new SkyCast(Hex(0x2a1e66), Hex(0xb03a8a), Hex(0xff6a8a), Hex(0xff80a0), Hex(0xff9080), Hex(0xff80b0), Hex(0x3a1e5a), 0.66f, 6),
            District.Medical => dawn
                ? new SkyCast(Hex(0x5a8aa0), Hex(0xb0d0d0), Hex(0xe8f0d0), Hex(0xe8f0d8), Hex(0xfff4d0), Hex(0xf0f4e8), Hex(0x6a8a9a), 0.6f, 0)
                : new SkyCast(Hex(0x4a5a8a), Hex(0xb89aa8), Hex(0xe8c0b0), Hex(0xe8c8b8), Hex(0xf8d8b0), Hex(0xe8d0c8), Hex(0x5a5a80), 0.55f, 2),
            District.Military => dawn
                ? new SkyCast(Hex(0x4a4a60), Hex(0xa8706a), Hex(0xd8905a), Hex(0xe09868), Hex(0xf0a060), Hex(0xd89070), Hex(0x4a3a48), 0.62f, 6)
                : new SkyCast(Hex(0x3a2a40), Hex(0x8a3a3a), Hex(0xd0602a), Hex(0xd87038), Hex(0xe86a28), Hex(0xc87050), Hex(0x3a2230), 0.68f, 8),
            District.Industrial => dawn
                ? new SkyCast(Hex(0x6a6a70), Hex(0xb09a70), Hex(0xd8b060), Hex(0xd8b068), Hex(0xe8c068), Hex(0xc8b080), Hex(0x585048), 0.65f, 8)
                : new SkyCast(Hex(0x4a3a40), Hex(0x9a6a3a), Hex(0xd8a030), Hex(0xd8a040), Hex(0xe8a028), Hex(0xc8a060), Hex(0x4a3a30), 0.7f, 10),
            District.Waterfront => dawn
                ? new SkyCast(Hex(0x3a7a9a), Hex(0xe8a0a8), Hex(0xffc8b0), Hex(0xffc8b8), Hex(0xffe0b8), Hex(0xffc8c0), Hex(0x4a7098), 0.62f, 12)
                : new SkyCast(Hex(0x2a5a7a), Hex(0xe0708a), Hex(0xffa890), Hex(0xffa898), Hex(0xffb890), Hex(0xffa0a0), Hex(0x3a4a78), 0.66f, 14),
            District.OldTown => dawn
                ? new SkyCast(Hex(0x5a5078), Hex(0xc09070), Hex(0xe8b068), Hex(0xe8b878), Hex(0xf0c070), Hex(0xe8b890), Hex(0x5a4468), 0.58f, 0)
                : new SkyCast(Hex(0x3a2a58), Hex(0x8a4a5a), Hex(0xe0a050), Hex(0xe8a860), Hex(0xf0a848), Hex(0xd89870), Hex(0x3a2848), 0.62f, 2),
            _ => null,
        };
    }

    /// <summary>Returns a style pulled toward the cast of a district for a phase; unchanged when the district has none.</summary>
    public static SkyStyle Apply(SkyStyle style, SkyPhase phase, District district)
    {
        if (CastOf(district, phase) is not { } cast)
        {
            return style;
        }

        Color[] bands = [.. style.Bands.Select((band, i) =>
        {
            float t = i / (float)(style.Bands.Length - 1);
            Color target = t < 0.5f ? cast.Upper.Lerp(cast.Mid, t * 2f) : cast.Mid.Lerp(cast.Horizon, (t - 0.5f) * 2f);
            float pull = cast.Strength * (0.2f + (0.8f * Smooth(t)));
            return band.Lerp(target, pull);
        })];
        Color[] skyline = [.. style.Skyline.Select((tone, i) => tone.Lerp(cast.Mid.Lerp(cast.Shade, 0.45f + (i * 0.2f)), cast.Strength * 0.6f))];
        return style with
        {
            Bands = bands,
            Skyline = skyline,
            Rim = style.Rim.Lerp(cast.Rim, 0.7f),
            SunColor = style.SunColor.Lerp(cast.Sun, 0.8f),
            SunY = style.SunY > 0 ? style.SunY + cast.SunDrop : 0,
            CloudLight = style.CloudLight.Lerp(cast.Cloud, 0.7f),
            CloudShade = style.CloudShade.Lerp(cast.Shade, 0.6f),
        };
    }

    private static float Smooth(float t)
        => t * t * (3f - (2f * t));

    private static Color Hex(int rgb)
        => StreetPalette.Hex(rgb);
}
