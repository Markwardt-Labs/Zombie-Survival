namespace Markwardt.ZombieSurvival;

/// <summary>Drawn over furniture that can be pushed against a door: while it braces one, it jumps with each blow on the door and cracks, splinters and fallen chips gather on it as the door loses health. All of it comes from the state of the door that every machine already has.</summary>
public sealed partial class BraceStrain : Node2D
{
    private static readonly Color crackDark = new(0.06f, 0.04f, 0.04f);

    private static readonly Color splinter = new(0.86f, 0.73f, 0.5f);

    /// <summary>How long the furniture jumps after a blow, in seconds.</summary>
    public static readonly float JoltSeconds = 0.22f;

    private readonly Func<DoorState?> braced;

    private readonly Sprite2D sprite;

    private readonly int seed;

    private Image? picture;

    private int stage;

    /// <summary>Creates the overlay for a prop sprite; <paramref name="braced"/> returns the door it holds shut now, or null.</summary>
    public BraceStrain(Func<DoorState?> braced, Sprite2D sprite, int seed)
    {
        this.braced = braced;
        this.sprite = sprite;
        this.seed = seed;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    /// <summary>Gets the damage stage drawn now, for automated runs.</summary>
    public int StageNow => stage;

    public override void _Process(double delta)
    {
        DoorState? door = braced();
        int wanted = door == null ? 0 : BarricadeArmRules.DamageStage(door.Health, door.MaxHealth);
        float jolt = 0f;
        if (door != null)
        {
            double since = (Time.GetTicksMsec() / 1000.0) - door.PressedAt;
            if (since < JoltSeconds)
            {
                jolt = (int)(since * 24.0) % 2 == 0 ? 2f : -1f;
            }
        }

        if (jolt != Position.X)
        {
            sprite.Offset = new Vector2(jolt, 0f);
            Position = new Vector2(jolt, 0f);
        }

        if (wanted != stage)
        {
            stage = wanted;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        if (stage <= 0)
        {
            return;
        }

        picture ??= sprite.Texture.GetImage();
        int width = picture.GetWidth();
        int height = picture.GetHeight();
        Vector2 corner = sprite.Position.Floor();
        for (int i = 0; i < stage * 2; i++)
        {
            Vector2I[] crack = AmountShowRules.Crack(width, height, seed, i);
            for (int s = 1; s < crack.Length; s++)
            {
                Vector2 from = crack[s - 1];
                Vector2 to = crack[s];
                int steps = (int)Math.Max(1f, from.DistanceTo(to));
                for (int k = 0; k <= steps; k++)
                {
                    Vector2I at = (Vector2I)from.Lerp(to, k / (float)steps).Round();
                    Dot(at, crackDark, corner, width, height);
                    Dot(at + new Vector2I(1, 0), crackDark, corner, width, height);
                    Dot(at + new Vector2I(2, 0), splinter, corner, width, height);
                }
            }
        }

        // Chips knocked off lie about the foot, more of them the nearer it is to giving way.
        for (int i = 0; i < stage * 4; i++)
        {
            uint hash = (uint)((seed * 7) + (i * 131) + 5) * 2654435761u;
            float x = (int)((hash >> 8) % (uint)(width + 12)) - ((width + 12) / 2);
            float y = (int)((hash >> 21) % 6u);
            DrawRect(new Rect2(x, y, 4f, 1f), splinter);
            DrawRect(new Rect2(x + 1f, y + 1f, 3f, 1f), crackDark);
        }
    }

    // A pixel is only marked where the furniture is solid, so no crack floats in the air beside it.
    private void Dot(Vector2I at, Color color, Vector2 corner, int width, int height)
    {
        if (at.X < 0 || at.Y < 0 || at.X >= width || at.Y >= height || picture!.GetPixel(sprite.FlipH ? width - 1 - at.X : at.X, at.Y).A < 0.5f)
        {
            return;
        }

        DrawRect(new Rect2(corner + at, Vector2.One), color);
    }
}
