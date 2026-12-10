namespace Markwardt.ZombieSurvival;

/// <summary>
/// One indoor hazard as the room shows it: the soft boards flat on the floor with a broken edge standing before the legs of whoever is in the hole, or the sagging ceiling on the back wall with its flakes and trickling dust, and the heap it leaves.
/// It is built with the room and only reads what the world says has happened to it.
/// </summary>
public sealed partial class IndoorHazardNode : Node2D
{
    private readonly GameWorld world;

    private readonly Sprite2D ground = new() { ZIndex = -1 };

    private readonly Sprite2D front = new() { Centered = false, Visible = false };

    private readonly Sprite2D? overhead;

    private readonly Node2D? dust;

    private IndoorHazardStage shown = (IndoorHazardStage)255;

    private bool active = true;

    private float age;

    private float creakWait;

    public IndoorHazardNode(GameWorld world, IndoorHazard hazard)
    {
        this.world = world;
        Hazard = hazard;
        Name = $"IndoorHazard{hazard.Id}";
        Position = hazard.Position;
        AddChild(ground);
        float half = IndoorHazardRules.Half(hazard.Kind).Y;
        // The front edge sorts by its own foot just below the middle, so it covers the shins of a figure standing there and nothing nearer the viewer.
        Front.Position = hazard.Position + new Vector2(0f, 3f);
        front.Position = new Vector2(0f, half - 15f);
        Front.AddChild(front);
        if (hazard.Kind == IndoorHazardKind.Ceiling)
        {
            // The ceiling hangs from the top of the room, above everyone, wherever on the floor its ground lies.
            overhead = new Sprite2D { Centered = false, Position = new Vector2(-IndoorHazardArt.SagWidth / 2f, -hazard.Position.Y), ZIndex = 1 };
            AddChild(overhead);
            dust = new Node2D { ZIndex = 1 };
            dust.Draw += DrawDust;
            AddChild(dust);
        }

        age = hazard.Seed % 29 * 0.31f;
        creakWait = 1f + (hazard.Seed % 5);
        Refresh();
    }

    public IndoorHazard Hazard { get; }

    /// <summary>Gets the node holding the broken edge or heap that stands in front of whoever is caught, sorted among the figures of the room.</summary>
    public Node2D Front { get; } = new();

    /// <summary>Gets how far the hazard has gone, as it is shown.</summary>
    public IndoorHazardStage Shown => shown;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        age += dt;
        Refresh();
        if (overhead != null)
        {
            bool falling = shown == IndoorHazardStage.Falling;
            overhead.Offset = falling ? new Vector2(MathF.Round(MathF.Sin(age * 55f)), MathF.Round(MathF.Abs(MathF.Sin(age * 31f)) * 3f)) : Vector2.Zero;
            creakWait -= dt;
            if (creakWait <= 0f)
            {
                creakWait = 5f + (age % 4f);
                if (shown == IndoorHazardStage.Whole && active && IsVisibleInTree() && world.Local is { Dead: false } local && local.Zone == Hazard.Zone && local.Position.DistanceTo(Hazard.Position) < 170f)
                {
                    world.PlaySound("plastercreak", Hazard.Position, Hazard.Zone, 0.5f);
                }
            }

            dust!.QueueRedraw();
        }
    }

    private void Refresh()
    {
        // A building moved into is repaired; the node itself is left to the sight of rooms to show and hide.
        active = world.IndoorHazardIn(Hazard.Building);
        ground.Visible = active;
        front.Visible = active && front.Texture != null;
        if (overhead != null)
        {
            overhead.Visible = active;
        }

        IndoorHazardStage stage = world.IndoorHazards.Stage(Hazard.Id);
        if (stage == shown)
        {
            return;
        }

        shown = stage;
        bool sprung = stage == IndoorHazardStage.Sprung;
        if (Hazard.Kind == IndoorHazardKind.Floor)
        {
            SetCentered(ground, IndoorHazardArt.Boards(stage, Hazard.Seed), Vector2.Zero);
            SetFront(sprung ? IndoorHazardArt.BoardsLip(Hazard.Seed) : null);
        }
        else
        {
            SetCentered(ground, sprung ? IndoorHazardArt.Heap(Hazard.Seed) : IndoorHazardArt.Flakes(Hazard.Seed), sprung ? new Vector2(0f, -6f) : Vector2.Zero);
            SetFront(sprung ? IndoorHazardArt.HeapFront(Hazard.Seed) : null);
            overhead!.Texture = IndoorHazardArt.Sag(sprung, Hazard.Seed);
        }
    }

    private static void SetCentered(Sprite2D sprite, Texture2D texture, Vector2 offset)
    {
        sprite.Texture = texture;
        sprite.Position = offset;
    }

    private void SetFront(Texture2D? texture)
    {
        front.Texture = texture;
        front.Visible = active && texture != null;
        if (texture != null)
        {
            front.Offset = new Vector2(-texture.GetWidth() / 2f, 0f);
        }
    }

    // Grit and drops fall the whole way from the belly to the floor, which is what shows where it will land.
    private void DrawDust()
    {
        if (!active || shown is not (IndoorHazardStage.Whole or IndoorHazardStage.Falling))
        {
            return;
        }

        bool falling = shown == IndoorHazardStage.Falling;
        float from = -Hazard.Position.Y + IndoorHazardArt.BellyBottom;
        int count = falling ? 60 : 8;
        float rate = falling ? 2.4f : 0.6f;
        float cycle = falling ? 1f : 1.8f;
        Color grit = new(0.36f, 0.29f, 0.2f, 0.95f);
        Color flake = new(0.88f, 0.83f, 0.72f, 0.95f);
        for (int i = 0; i < count; i++)
        {
            float phase = ((age * rate) + (FigureMath.Hash(Hazard.Seed, i, 61) * 3f)) % cycle;
            if (phase > 1f)
            {
                continue;
            }

            float spread = (FigureMath.Hash(Hazard.Seed, i, 62) - 0.5f) * 2f;
            float x = MathF.Round((spread * IndoorHazardRules.CeilingHalfWidth * 0.75f) + MathF.Sin((age * 3f) + i));
            float y = MathF.Round(from + (((IndoorHazardRules.CeilingHalfDepth * 0.4f * spread) - from) * phase * phase));
            if (!falling && i == 0)
            {
                dust!.DrawRect(new Rect2(x, y, 1f, 4f), new Color(0.35f, 0.55f, 0.8f, 0.95f));
                continue;
            }

            float tall = falling ? 4f : 3f;
            dust!.DrawRect(new Rect2(x, y, 2f, tall), grit);
            dust.DrawRect(new Rect2(x, y + tall - 1f, 2f, 1f), flake);
            if (phase > 0.9f)
            {
                dust.DrawRect(new Rect2(x - 3f, y + 2f, 8f, 1f), new Color(grit, 0.45f));
            }
        }
    }
}
