namespace Markwardt.ZombieSurvival;

/// <summary>The far shapes of a district (<see cref="SkyLandmarkPlan"/>), standing among the ranks of the painted skyline, moving with the middle one and tinted with its colour through the day.</summary>
public sealed partial class SkyLandmarks : Node2D
{
    private readonly District district;

    private readonly float factor;

    private readonly IReadOnlyList<SkyLandmark> shown;

    public SkyLandmarks(float width, District district, float factor)
    {
        this.district = district;
        this.factor = factor;
        LightMask = 2;
        TextureFilter = TextureFilterEnum.Nearest;
        shown = SkyLandmarkPlan.Between(district, -400f - SkyLandmarkArt.Width, (factor * width) + 400f);
        foreach (SkyLandmark landmark in shown)
        {
            SkyLandmarkArt.Texture(landmark.Kind);
        }
    }

    /// <summary>Places the layer for a camera centre x.</summary>
    public void Follow(float cameraX)
        => Position = new Vector2(MathF.Round((1f - factor) * cameraX), 0f);

    /// <summary>Colours the shapes like the middle rank of the skyline between two times of day.</summary>
    public void Tint(SkyPhase first, SkyPhase second, float amount)
    {
        Color haze = SkyStyle.For(first, district).Skyline[1].Lerp(SkyStyle.For(second, district).Skyline[1], amount);
        float level = SkyLandmarkArt.BodyLevel;
        SelfModulate = new Color(haze.R / level, haze.G / level, haze.B / level);
    }

    public override void _Draw()
    {
        foreach (SkyLandmark landmark in shown)
        {
            Texture2D texture = SkyLandmarkArt.Texture(landmark.Kind);
            float width = landmark.Flip ? -texture.GetWidth() : texture.GetWidth();
            DrawTextureRect(texture, new Rect2(landmark.X - (texture.GetWidth() / 2f), 200f - texture.GetHeight() - SkyLandmarkPlan.Lift(district), width, texture.GetHeight()), false);
        }
    }
}
