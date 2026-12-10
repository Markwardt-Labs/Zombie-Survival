namespace Markwardt.ZombieSurvival;

/// <summary>The fortified front of a building where someone lives: boards, planks, sandbags, a lantern and the rest, drawn on the facade, and the warm light of the lantern and of a peephole at night. A child of the facade sprite, so it sorts with the front and goes when its chunk goes.</summary>
public sealed partial class HomeFront : Node2D
{
    private readonly List<Sprite2D> glows = [];

    /// <summary>Gets how many pieces are drawn, for automated runs.</summary>
    public int Pieces => GetChildCount() - glows.Count;

    /// <summary>Gets how many lights burn at night.</summary>
    public int Lights => glows.Count;

    /// <summary>Adds a piece of the front at a place in the facade picture.</summary>
    public void AddPiece(Texture2D texture, Vector2 at)
        => AddChild(new Sprite2D { Texture = texture, Centered = false, Position = at });

    /// <summary>Gets the sprite of the goods the place sets out, or null.</summary>
    public Sprite2D? Goods { get; private set; }

    /// <summary>Adds the goods of the place, drawn over the pieces added before.</summary>
    public void AddGoods(Texture2D texture, Vector2 at)
    {
        AddPiece(texture, at);
        Goods = GetChild<Sprite2D>(GetChildCount() - 1);
    }

    /// <summary>Adds a light that only shows at night, centered on a point of the facade picture and stretched to a size.</summary>
    public void AddLight(Texture2D halo, Vector2 center, Vector2 size)
    {
        Sprite2D light = new()
        {
            Texture = halo,
            Position = center,
            Scale = new Vector2(size.X / halo.GetWidth(), size.Y / halo.GetHeight()),
            LightMask = 2,
            Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
            Modulate = new Color(1f, 1f, 1f, 0f),
            Visible = false,
        };
        AddChild(light);
        glows.Add(light);
    }

    /// <summary>Sets the strength of the lights for the night (zero by day to one) and the color that cancels the scene ambient. A lantern burns oil, so it does not need power.</summary>
    public void Apply(float night, Color counter)
    {
        bool show = night > 0.02f;
        foreach (Sprite2D light in glows)
        {
            if (light.Visible != show)
            {
                light.Visible = show;
            }

            if (show)
            {
                light.Modulate = new Color(counter.R, counter.G, counter.B, night);
            }
        }
    }
}
