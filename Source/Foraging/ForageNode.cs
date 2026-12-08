namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a pond, plant site or rain barrel standing in a street.</summary>
public sealed partial class ForageNode : Node2D
{
    private readonly Sprite2D sprite = new() { Centered = false };

    private bool shown;

    public ForageNode(ForageSite site)
    {
        Site = site;
        Name = $"Forage{site.Id}";
        Position = site.Position;
        AddChild(sprite);
        if (site.Kind == ForageKind.Pond)
        {
            ZIndex = -1;
        }

        Refresh();
    }

    /// <summary>Gets the site this node shows.</summary>
    public ForageSite Site { get; }

    /// <summary>Draws the site. A pond, plant or barrel looks the same whatever was taken from it, so it is painted once.</summary>
    public void Refresh()
    {
        if (shown)
        {
            return;
        }

        shown = true;
        switch (Site.Kind)
        {
            case ForageKind.Pond:
                sprite.Texture = ForageArt.Pond(Site.Id);
                sprite.Position = new Vector2(-ForageArt.PondWidth / 2f, -ForageArt.PondHeight + 2f);
                break;
            case ForageKind.Plant:
                sprite.Texture = ForageArt.Plant(Site.Plant, Site.Id);
                sprite.Position = new Vector2(-20f, -33f);
                break;
            case ForageKind.Barrel:
                sprite.Texture = ForageArt.Barrel();
                sprite.Position = new Vector2(-12f, -33f);
                break;
        }
    }
}
