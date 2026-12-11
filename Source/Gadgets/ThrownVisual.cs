namespace Markwardt.ZombieSurvival;

/// <summary>Something flying from a thrower's hand to where it lands, drawn as what it is: a firecracker, a flare, a lit bottle, a smoke tin, a flashbang, a pipe bomb, a knife, an axe, a javelin, a bolas, a dart or a net. It frees itself on arrival.</summary>
public sealed partial class ThrownVisual : Node2D
{
    private static readonly Color steel = new(0.82f, 0.85f, 0.9f);

    private static readonly Color dark = new(0.14f, 0.13f, 0.15f);

    private static readonly Color wood = new(0.58f, 0.4f, 0.22f);

    private static readonly Color rope = new(0.72f, 0.6f, 0.38f);

    // Where the throwing hand of the figure is, from its feet and facing right: drawn back by the hip, then cocked behind the head.
    private static readonly Vector2 drawnBackHand = new(-8f, -23f);

    private static readonly Vector2 cockedHand = new(-7f, -42f);

    private static readonly float cockedAge = -0.075f;

    private readonly Vector2 from;

    private readonly Vector2 to;

    private readonly float seconds;

    private readonly int kind;

    private float age;

    /// <summary>Creates the flight of a thrown thing: a gadget of <see cref="GadgetRules"/> or a weapon look of <see cref="ThrowRules.LookOf"/>.</summary>
    public ThrownVisual(Vector2 from, Vector2 to, int kind)
    {
        this.from = from;
        this.to = to;
        this.kind = kind;
        seconds = SecondsOf(kind, from.DistanceTo(to));
        age = -ThrowRules.ReleaseSeconds;
        Position = InHand();
        ZIndex = 30;
    }

    /// <summary>Gets the item a weapon look stands for, or null for a gadget.</summary>
    public static string? WeaponOf(int kind)
        => kind >= ThrowRules.LookBase && kind - ThrowRules.LookBase < ThrowRules.All.Count ? ThrowRules.All[kind - ThrowRules.LookBase].Id : null;

    /// <summary>Returns the seconds of a flight after it leaves the hand; the host lands it by the same clock.</summary>
    public static float SecondsOf(int kind, float distance)
        => WeaponOf(kind) == null ? GadgetRules.FlightSeconds : ThrowRules.FlightSeconds(distance);

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        age += (float)delta;
        float t = Math.Clamp(age / seconds, 0f, 1f);

        // Until the arm comes over, the thing is still in the hand.
        Position = age < 0f ? InHand() : At(t);
        string? weapon = WeaponOf(kind);
        float side = to.X >= from.X ? 1f : -1f;
        if (weapon is "javelin" or "darts")
        {
            Rotation = (At(Math.Min(1f, t + 0.05f)) - At(Math.Max(0f, t - 0.05f))).Angle();
        }
        else if (weapon != "castnet")
        {
            Rotation = t * side * (weapon == "throwingaxe" ? 12f : weapon is "throwingknife" or "bolas" ? 17f : 9f);
        }

        QueueRedraw();
        if (age >= seconds)
        {
            QueueFree();
        }
    }

    private Vector2 InHand()
    {
        Vector2 hand = age < cockedAge ? drawnBackHand : cockedHand;

        // The start of a weapon's flight is given at chest height, the start of a gadget's at the feet.
        Vector2 feet = WeaponOf(kind) != null ? from + new Vector2(0f, 18f) : from;
        return feet + new Vector2(to.X >= from.X ? hand.X : -hand.X, hand.Y);
    }

    private Vector2 At(float t)
    {
        bool weapon = WeaponOf(kind) != null;
        float lift = weapon ? -8f : -22f;
        float arc = weapon ? (WeaponOf(kind) is "javelin" or "castnet" ? 20f : 9f) : 50f;
        // It leaves the hand above the head and drops into its flight.
        float high = 14f * MathF.Max(0f, 1f - (t * 3f));
        return from.Lerp(to, t) + new Vector2(0f, lift - high - (arc * MathF.Sin(t * MathF.PI)));
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (WeaponOf(kind) is { } weapon)
        {
            // The net opens as it flies.
            DrawWeapon(this, weapon, 4f + (13f * Math.Clamp(age / seconds, 0f, 1f)));
            return;
        }

        if (kind == GadgetRules.ThrowFlare)
        {
            DrawRect(new Rect2(-4f, -1f, 8f, 2f), new Color(0.75f, 0.12f, 0.1f));
            DrawRect(new Rect2(3f, -2f, 3f, 3f), new Color(1f, 0.85f, 0.6f));
        }
        else if (kind == GadgetRules.ThrowMolotov)
        {
            DrawRect(new Rect2(-4f, -3f, 9f, 6f), dark);
            DrawRect(new Rect2(-3f, -2f, 7f, 4f), new Color(0.35f, 0.55f, 0.3f));
            DrawRect(new Rect2(-1f, -2f, 4f, 4f), new Color(0.85f, 0.6f, 0.2f));
            DrawRect(new Rect2(4f, -1f, 3f, 2f), new Color(0.82f, 0.78f, 0.68f));
            DrawColoredPolygon([new Vector2(6f, -3f), new Vector2(13f, 0f), new Vector2(6f, 3f)], new Color(1f, 0.5f, 0.1f));
            DrawRect(new Rect2(7f, -1f, 3f, 2f), new Color(1f, 0.9f, 0.4f));
        }
        else if (kind == GadgetRules.ThrowFlashbang)
        {
            DrawRect(new Rect2(-4f, -3f, 8f, 6f), dark);
            DrawRect(new Rect2(-3f, -2f, 6f, 4f), new Color(0.36f, 0.39f, 0.46f));
            DrawRect(new Rect2(-1f, -2f, 1f, 4f), new Color(0.88f, 0.72f, 0.2f));
            DrawRect(new Rect2(3f, -3f, 3f, 1f), steel);
        }
        else if (kind == GadgetRules.ThrowPipeBomb)
        {
            DrawRect(new Rect2(-6f, -3f, 11f, 6f), dark);
            DrawRect(new Rect2(-5f, -2f, 9f, 4f), new Color(0.46f, 0.49f, 0.55f));
            DrawRect(new Rect2(-2f, -2f, 2f, 4f), new Color(0.72f, 0.25f, 0.22f));
            DrawRect(new Rect2(5f, -1f, 3f, 1f), new Color(0.85f, 0.77f, 0.56f));
            DrawRect(new Rect2(8f, -2f, 2f, 2f), new Color(1f, 0.85f, 0.4f));
        }
        else if (kind == GadgetRules.ThrowSmoke)
        {
            DrawRect(new Rect2(-4f, -3f, 8f, 6f), dark);
            DrawRect(new Rect2(-3f, -2f, 6f, 4f), new Color(0.42f, 0.5f, 0.36f));
            DrawRect(new Rect2(-3f, -1f, 6f, 1f), new Color(0.85f, 0.85f, 0.8f));
            DrawCircle(new Vector2(-7f, 0f), 3f, new Color(0.75f, 0.76f, 0.78f, 0.75f));
            DrawCircle(new Vector2(-11f, -1f), 2f, new Color(0.7f, 0.71f, 0.74f, 0.5f));
        }
        else
        {
            DrawRect(new Rect2(-2f, -2f, 4f, 4f), new Color(0.78f, 0.15f, 0.12f));
            DrawRect(new Rect2(-2f, -1f, 4f, 1f), new Color(0.95f, 0.8f, 0.3f));
        }
    }

    /// <summary>Draws a thrown weapon about the origin of a canvas, pointing right; <paramref name="net"/> is the half width of an opened net.</summary>
    public static void DrawWeapon(CanvasItem on, string weapon, float net)
    {
        switch (weapon)
        {
            case "throwingknife":
                on.DrawRect(new Rect2(-1f, -2f, 8f, 4f), dark);
                on.DrawRect(new Rect2(0f, -1f, 6f, 2f), steel);
                on.DrawRect(new Rect2(-7f, -2f, 6f, 3f), dark);
                on.DrawRect(new Rect2(-6f, -1f, 5f, 1f), wood);
                break;
            case "throwingaxe":
                on.DrawRect(new Rect2(-8f, -2f, 15f, 4f), dark);
                on.DrawRect(new Rect2(-7f, -1f, 13f, 2f), wood);
                on.DrawColoredPolygon([new Vector2(2f, -1f), new Vector2(9f, -3f), new Vector2(10f, 5f), new Vector2(7f, 9f), new Vector2(3f, 5f)], dark);
                on.DrawColoredPolygon([new Vector2(3f, 0f), new Vector2(8f, -2f), new Vector2(9f, 4f), new Vector2(7f, 7f), new Vector2(4f, 4f)], steel);
                break;
            case "javelin":
                on.DrawRect(new Rect2(-18f, -2f, 32f, 3f), dark);
                on.DrawRect(new Rect2(-17f, -1f, 31f, 1f), wood);
                on.DrawColoredPolygon([new Vector2(12f, -3f), new Vector2(20f, -0.5f), new Vector2(12f, 2f)], steel);
                break;
            case "darts":
                on.DrawRect(new Rect2(-3f, -1f, 8f, 1f), steel);
                on.DrawRect(new Rect2(5f, -1f, 2f, 1f), dark);
                on.DrawRect(new Rect2(-7f, -3f, 4f, 5f), new Color(0.85f, 0.2f, 0.18f));
                on.DrawRect(new Rect2(-7f, -1f, 4f, 1f), steel);
                break;
            case "bolas":
                on.DrawLine(new Vector2(-8f, 0f), new Vector2(0f, -1f), rope, 1f);
                on.DrawLine(new Vector2(0f, -1f), new Vector2(7f, 4f), rope, 1f);
                on.DrawLine(new Vector2(0f, -1f), new Vector2(5f, -7f), rope, 1f);
                foreach (Vector2 ball in new[] { new Vector2(-9f, 0f), new Vector2(8f, 5f), new Vector2(6f, -8f) })
                {
                    on.DrawCircle(ball, 3f, dark);
                    on.DrawCircle(ball, 2f, new Color(0.55f, 0.5f, 0.45f));
                }

                break;
            case "castnet":
                float half = net;
                for (int i = 0; i < 5; i++)
                {
                    float at = -half + (i * half / 2f);
                    on.DrawLine(new Vector2(at, -half * 0.8f), new Vector2(at * 0.8f, half * 0.8f), rope, 1f);
                    on.DrawLine(new Vector2(-half, at * 0.8f), new Vector2(half, at * 0.7f), rope, 1f);
                }

                foreach (Vector2 weight in new[] { new Vector2(-half, -half * 0.8f), new Vector2(half, -half * 0.8f), new Vector2(-half * 0.8f, half * 0.8f), new Vector2(half * 0.8f, half * 0.8f) })
                {
                    on.DrawRect(new Rect2(weight - new Vector2(2f, 2f), new Vector2(3f, 3f)), dark);
                }

                break;
        }
    }
}
