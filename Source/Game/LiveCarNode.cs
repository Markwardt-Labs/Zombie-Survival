namespace Markwardt.ZombieSurvival;

/// <summary>What shows on a parked car whose alarm is live: the small red lamp on the dash that blinks while it is armed, and while it wails the orange hazard lamps at both ends, their light on the road and the shudder of the car. A flat battery shows nothing.</summary>
public sealed partial class LiveCarNode : Node2D
{
    /// <summary>The blinks a second of the armed lamp.</summary>
    public static readonly float ArmedHz = 0.8f;

    private readonly GameWorld world;

    private readonly Vector2 dash;

    private readonly Vector2 rear;

    private readonly Vector2 front;

    private readonly PointLight2D light = new() { Texture = LightTextures.Radial, TextureScale = 1.5f, Color = new Color(1f, 0.62f, 0.18f), Energy = 0.9f, Enabled = false };

    private float age;

    public LiveCarNode(GameWorld world, LiveCar car)
    {
        this.world = world;
        Car = car;
        Name = $"LiveCar{car.Id}";
        // The lamps give their own light, so the night does not swallow them.
        Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        // Just after the car in the draw order, so it lies on the picture of the car and under whoever stands in front.
        Position = car.Prop.Position + new Vector2(0f, 1f);
        light.Position = new Vector2(0f, -11f);
        AddChild(light);
        (dash, rear, front) = Spots(ArtLibrary.StreetPropIn(car.Prop.Id, car.Prop.Seed, world.City.Zones[car.Zone].District).GetImage(), car.Prop.Flip);
        dash.Y -= 1f;
        rear.Y -= 1f;
        front.Y -= 1f;
        age = car.Prop.Seed % 11 * 0.17f;
    }

    public LiveCar Car { get; }

    /// <summary>Gets or sets the picture of the car itself while its stretch of street is built, which the alarm shakes.</summary>
    public Sprite2D? Body { get; set; }

    private float bodyHome = float.NaN;

    /// <summary>Returns where the lamps of a car sit on its picture, from its foot: on the dash at the lower of its two ends, and at the two ends of its body.</summary>
    public static (Vector2 Dash, Vector2 Rear, Vector2 Front) Spots(Image image, bool flip)
    {
        int width = image.GetWidth();
        int height = image.GetHeight();
        int TopOf(int x)
        {
            for (int y = 0; y < height; y++)
            {
                if (image.GetPixel(x, y).A > 0.9f)
                {
                    return y;
                }
            }

            return height;
        }

        // The cab is the end that stands lower; the lamp sits just inside its window.
        int a = (int)(width * 0.34f);
        int b = (int)(width * 0.66f);
        int column = TopOf(a) >= TopOf(b) ? a : b;
        int top = Math.Min(height - 12, TopOf(column));
        int dashY = top + Math.Clamp((height - top) / 4, 5, 12);

        int row = height - Math.Clamp(height / 4, 9, 16);
        int left = 2;
        int right = width - 3;
        for (int x = 0; x < width; x++)
        {
            if (image.GetPixel(x, row).A > 0.9f)
            {
                left = x + 2;
                break;
            }
        }

        for (int x = width - 1; x >= 0; x--)
        {
            if (image.GetPixel(x, row).A > 0.9f)
            {
                right = x - 2;
                break;
            }
        }

        Vector2 At(int x, int y)
            => new((flip ? width - 1 - x : x) - (width / 2), y - height);

        return (At(column, dashY), At(left, row), At(right, row));
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        bool ringing = world.StreetHazards.Ringing.ContainsKey(Car.Id);
        bool reduce = GameSettings.Current.ReduceFlashing;
        light.Enabled = ringing && AlarmLamp.IsLit(age, reduce);
        if (Body != null && IsInstanceValid(Body))
        {
            if (float.IsNaN(bodyHome))
            {
                bodyHome = Body.Position.X;
            }

            Body.Position = new Vector2(bodyHome + (ringing && !reduce ? MathF.Round(MathF.Sin(age * 38f)) : 0f), Body.Position.Y);
        }

        QueueRedraw();
    }

    /// <summary>Forgets the shaken picture, which a rebuilt stretch of street replaces.</summary>
    public void Hold(Sprite2D? body)
    {
        if (body != Body)
        {
            Body = body;
            bodyHome = float.NaN;
        }
    }

    public override void _Draw()
    {
        bool reduce = GameSettings.Current.ReduceFlashing;
        if (world.StreetHazards.Ringing.ContainsKey(Car.Id))
        {
            bool lit = AlarmLamp.IsLit(age, reduce);
            foreach (Vector2 at in (ReadOnlySpan<Vector2>)[rear, front])
            {
                DrawRect(new Rect2(at - new Vector2(2f, 1f), new Vector2(4f, 3f)), new Color(0.25f, 0.14f, 0.04f));
                if (!lit)
                {
                    continue;
                }

                DrawRect(new Rect2(at - new Vector2(5f, 2f), new Vector2(10f, 5f)), new Color(1f, 0.55f, 0.08f, reduce ? 0.2f : 0.38f));
                DrawRect(new Rect2(at - new Vector2(3f, 4f), new Vector2(6f, 9f)), new Color(1f, 0.55f, 0.08f, reduce ? 0.12f : 0.22f));
                DrawRect(new Rect2(at - new Vector2(2f, 1f), new Vector2(4f, 3f)), new Color(1f, 0.74f, 0.2f));
                DrawRect(new Rect2(at - new Vector2(1f, 1f), new Vector2(2f, 1f)), new Color(1f, 0.96f, 0.7f));
            }

            if (lit)
            {
                DrawRect(new Rect2(dash - new Vector2(1f, 1f), new Vector2(3f, 2f)), new Color(1f, 0.2f, 0.1f));
            }

            return;
        }

        if (!world.StreetHazards.Armed(Car.Id))
        {
            return;
        }

        DrawRect(new Rect2(dash - new Vector2(1f, 1f), new Vector2(3f, 3f)), new Color(0.12f, 0.03f, 0.03f));
        if (reduce || age * ArmedHz % 1f < 0.5f)
        {
            DrawRect(new Rect2(dash - new Vector2(3f, 2f), new Vector2(7f, 5f)), new Color(1f, 0.1f, 0.08f, 0.28f));
            DrawRect(new Rect2(dash - new Vector2(1f, 1f), new Vector2(3f, 3f)), new Color(0.96f, 0.12f, 0.08f));
            DrawRect(new Rect2(dash, new Vector2(1f, 1f)), new Color(1f, 0.72f, 0.6f));
        }
    }
}
