namespace Markwardt.ZombieSurvival;

/// <summary>The handcar, boat or car under a figure. A handcar or boat lifts the figure onto the deck; a car is drawn in front of the figure, so the rider sits behind its body with the legs hidden, and it faces where the figure faces.</summary>
public sealed partial class RideMount : Node2D
{
    private readonly Sprite2D body = new() { Centered = true };

    private readonly ActorSprite figure;

    private MarkerGlow? lamp;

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

    /// <summary>Lights the lamp of the ride in the dark: the headlights of a car, the lantern on the bow of a boat or the pole of a handcar. It burns by day too underground. The light is made on the first ride and only switched after.</summary>
    public void Light(LightRig rig, bool underground)
    {
        if (!Visible)
        {
            if (lamp != null)
            {
                lamp.Visible = false;
            }

            return;
        }

        if (lamp == null)
        {
            lamp = new MarkerGlow(BaseMarkerArt.Bulb(2, new Color(1f, 0.92f, 0.65f)), new Color(1f, 0.9f, 0.62f), 120f, 0.9f, false);
            AddChild(lamp);
        }

        (float x, float y) = TransportArt.LampSpot(Ride);
        lamp.Position = new Vector2(figure.FacingRight ? x : -x, y);
        lamp.Always = underground;
        lamp.Visible = true;
        lamp.Apply(rig);
    }

    public override void _Process(double delta)
    {
        if (Visible)
        {
            body.FlipH = !figure.FacingRight;
        }
    }
}
