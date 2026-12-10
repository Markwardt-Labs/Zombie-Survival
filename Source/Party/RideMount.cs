namespace Markwardt.ZombieSurvival;

/// <summary>The handcar, boat or car under a figure. A handcar or boat lifts the figure onto the deck; a car is drawn in front of the figure and lets it down, so the rider sits behind its body with the legs hidden, and it faces where the figure faces.</summary>
public sealed partial class RideMount : Node2D
{
    private readonly Sprite2D body = new() { Centered = true };

    private readonly ActorSprite figure;

    private MarkerGlow? lamp;

    private Sprite2D? dial;

    private Sprite2D? can;

    private int fuelStage = FuelGauge.MaxStage;

    private bool spareCan;

    /// <summary>Creates a mount that moves a figure while it is shown.</summary>
    public RideMount(ActorSprite figure)
    {
        this.figure = figure;
        AddChild(body);
        Visible = false;
    }

    /// <summary>Gets what is shown now.</summary>
    public RideKind Ride { get; private set; }

    /// <summary>Gets how the ride looks now.</summary>
    public RideLook Look { get; private set; }

    /// <summary>Shows a ride with the figure on or in it, or hides the mount for none.</summary>
    public void Set(RideKind ride, RideLook look = default)
    {
        if (ride == Ride)
        {
            if (look != Look)
            {
                Look = look;
                if (ride != RideKind.None)
                {
                    body.Texture = TransportArt.Of(ride, look);
                }
            }

            return;
        }

        Ride = ride;
        Look = look;
        Visible = ride != RideKind.None;
        if (GetParent() is Node parent)
        {
            // Tree order decides the draw order among the children of one actor: a car follows the figure so its body covers the legs.
            int figureAt = figure.GetIndex();
            parent.MoveChild(this, ride is RideKind.Car or RideKind.UpgradedCar ? (GetIndex() > figureAt ? figureAt + 1 : figureAt) : 0);
        }

        if (ride != RideKind.None)
        {
            ImageTexture texture = TransportArt.Of(ride, look);
            body.Texture = texture;
            body.Position = new Vector2(0f, 4f - (texture.GetHeight() / 2f));
        }

        figure.Position = new Vector2(0f, ride switch { RideKind.None => 0f, RideKind.Car or RideKind.UpgradedCar => TransportArt.Seat, _ => -TransportArt.Lift });
        body.Offset = Vector2.Zero;
        SetFuel(fuelStage, spareCan);
    }

    /// <summary>Gets whether the engine of a car coughs now: the tank is in the red and no spare can waits in the bed.</summary>
    public bool Sputtering => Visible && VehicleRules.BurnsFuel(Ride) && FuelGauge.Sputters(fuelStage, spareCan);

    /// <summary>Sets what a car shows of its fuel: the dial seen through the windshield and the jerry can on the rear deck. Other rides ignore it.</summary>
    public void SetFuel(int stage, bool spare)
    {
        fuelStage = Math.Clamp(stage, 0, FuelGauge.MaxStage);
        spareCan = spare;
        bool car = VehicleRules.BurnsFuel(Ride);
        if (!car)
        {
            if (dial != null)
            {
                dial.Visible = false;
            }

            if (can != null)
            {
                can.Visible = false;
            }

            return;
        }

        if (dial == null)
        {
            dial = new Sprite2D { Centered = true };
            can = new Sprite2D { Centered = true, Texture = FuelGaugeArt.Can() };
            AddChild(dial);
            AddChild(can);
        }

        dial.Texture = FuelGaugeArt.Dial(fuelStage);
        dial.Visible = true;
        can!.Visible = spareCan;
        PlaceFuelParts();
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
        if (!Visible)
        {
            return;
        }

        body.FlipH = !figure.FacingRight;
        if (dial != null && dial.Visible)
        {
            PlaceFuelParts();
        }
    }

    // The parts sit at fixed pixels of the car sprite and swap sides with its facing; a coughing engine shakes the body by a pixel on each puff.
    private void PlaceFuelParts()
    {
        if (dial == null || can == null)
        {
            return;
        }

        float side = figure.FacingRight ? 1f : -1f;
        Vector2 origin = body.Position;
        float shake = Sputtering && FuelGauge.CoughAt((long)(Time.GetTicksMsec() / 200UL)) ? 1f : 0f;
        body.Offset = new Vector2(0f, shake);
        Vector2 half = new(body.Texture.GetWidth() / 2f, body.Texture.GetHeight() / 2f);
        dial.Position = origin + new Vector2((FuelGaugeArt.DialSpot.X - half.X) * side, FuelGaugeArt.DialSpot.Y - half.Y + shake);
        can.Position = origin + new Vector2((FuelGaugeArt.CanSpot.X - half.X + 0.5f) * side, FuelGaugeArt.CanSpot.Y - half.Y + 0.5f + shake);
        dial.FlipH = side < 0f;
        can.FlipH = side < 0f;
    }
}
