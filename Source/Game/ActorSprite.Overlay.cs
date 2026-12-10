namespace Markwardt.ZombieSurvival;

public sealed partial class ActorSprite
{
    private Sprite2D? band;

    private bool bandRight = true;

    /// <summary>Gets whether the figure wears an armband.</summary>
    public bool HasBand => band != null;

    /// <summary>Ties a cloth band of a look (see <see cref="SocialArt.Band"/>) round the arm of the figure, so a recruit can be told from a stranger. Pass a negative look to take it off.</summary>
    public void ShowBand(int look)
    {
        if (look < 0)
        {
            band?.QueueFree();
            band = null;
            return;
        }

        Texture2D texture = SocialArt.Texture(SocialArt.Band(look));
        if (band == null)
        {
            // Drawn after the body, so it needs no depth of its own, which would put it over whatever stands in front of the figure.
            band = new Sprite2D { Centered = true };
            pose.AddChild(band);
        }

        band.Texture = texture;
        PlaceBand();
    }

    // The band is placed for a standing arm, so a figure that falls, lies or gets up shows none.
    private void ShowBandOn(bool standing)
    {
        if (band != null)
        {
            band.Visible = standing;
        }
    }

    // Keeps the band on the arm that faces the viewer: a little forward of the middle of the chest, flipped with the facing.
    private void PlaceBand()
    {
        if (band == null)
        {
            return;
        }

        float direction = FacingRight ? 1f : -1f;
        band.Position = new Vector2(MathF.Round(direction * 2f), -MathF.Round(BodyHeight * 0.52f));
        band.FlipH = !FacingRight;
        bandRight = FacingRight;
    }

    private void KeepBand()
    {
        if (band != null && bandRight != FacingRight)
        {
            PlaceBand();
        }
    }
}
