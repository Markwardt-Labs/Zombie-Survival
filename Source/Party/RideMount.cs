namespace Markwardt.ZombieSurvival;

/// <summary>The handcar or boat under a figure. It lifts the figure onto the deck while shown.</summary>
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
        if (ride != RideKind.None)
        {
            ImageTexture texture = TransportArt.Of(ride);
            body.Texture = texture;
            body.Position = new Vector2(0f, 4f - (texture.GetHeight() / 2f));
        }

        figure.Position = new Vector2(0f, ride == RideKind.None ? 0f : -TransportArt.Lift);
    }
}
