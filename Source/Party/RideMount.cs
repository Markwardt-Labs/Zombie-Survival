namespace Markwardt.ZombieSurvival;

/// <summary>The handcar, boat or car under a figure. A handcar or boat lifts the figure onto the deck; a car is drawn in front of the figure, so the rider sits behind its body with the legs hidden, and it faces where the figure faces.</summary>
public sealed partial class RideMount : Node2D
{
    private readonly Sprite2D body = new() { Centered = true };

    private readonly ActorSprite figure;

    /// <summary>Creates a mount that lifts a figure while it is shown.</summary>
    public RideMount(ActorSprite figure)
    {
        this.figure = figure;
        AddChild(body);
        Visible = false;
    }

    /// <summary>Gets what is shown now.</summary>
    public RideKind Ride { get; private set; }

    /// <summary>Shows a ride under the figure, or hides the mount for none.</summary>
    public void Set(RideKind ride)
    {
        if (ride == Ride)
        {
            return;
        }

        Ride = ride;
        Visible = ride != RideKind.None;
        if (GetParent() is Node parent)
        {
            // Tree order decides the draw order among the children of one actor: a car follows the figure so its body covers the legs.
            int figureAt = figure.GetIndex();
            parent.MoveChild(this, ride is RideKind.Car or RideKind.UpgradedCar ? (GetIndex() > figureAt ? figureAt + 1 : figureAt) : 0);
        }

        if (ride != RideKind.None)
        {
            ImageTexture texture = TransportArt.Of(ride);
            body.Texture = texture;
            body.Position = new Vector2(0f, 4f - (texture.GetHeight() / 2f));
        }

        figure.Position = new Vector2(0f, ride == RideKind.None ? 0f : -TransportArt.Lift);
    }

    public override void _Process(double delta)
    {
        if (Visible)
        {
            body.FlipH = !figure.FacingRight;
        }
    }
}
