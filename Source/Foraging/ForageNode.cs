namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a pond, plant site or rain barrel standing in a street. It redraws when what it shows changes.</summary>
public sealed partial class ForageNode : Node2D
{
    private readonly Sprite2D sprite = new() { Centered = false };

    private int shown = -1;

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

        Refresh(true, 0);
    }

    /// <summary>Gets the site this node shows.</summary>
    public ForageSite Site { get; }

    /// <summary>Shows a site in its state: whether a plant is ripe and how much water a barrel holds.</summary>
    public void Refresh(bool ready, int water)
    {
        int state = Site.Kind switch
        {
            ForageKind.Plant => ready ? 1 : 0,
            ForageKind.Barrel => water,
            _ => 0,
        };
        if (state == shown)
        {
            return;
        }

        shown = state;
        switch (Site.Kind)
        {
            case ForageKind.Pond:
                sprite.Texture = ForageArt.Pond(Site.Id);
                sprite.Position = new Vector2(-ForageArt.PondWidth / 2f, -ForageArt.PondHeight + 2f);
                break;
            case ForageKind.Plant:
                sprite.Texture = ForageArt.Plant(Site.Plant, ready, Site.Id);
                sprite.Position = new Vector2(-20f, -33f);
                break;
            case ForageKind.Barrel:
                sprite.Texture = ForageArt.Barrel(water);
                sprite.Position = new Vector2(-12f, -33f);
                break;
        }
    }
}
