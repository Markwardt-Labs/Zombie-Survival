namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a pond, plant site or rain barrel standing in a street.</summary>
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
    }

    /// <summary>Gets the site this node shows.</summary>
    public ForageSite Site { get; }

    /// <summary>Draws the site from the synced forage state: a plant is bare until it regrows and a barrel shows its water. A pond is painted once.</summary>
    public void Refresh(ForageState state, double now)
    {
        int key = ForageLook.Key(Site, state, now);
        if (shown == key)
        {
            return;
        }

        shown = key;
        switch (Site.Kind)
        {
            case ForageKind.Pond:
                sprite.Texture = ForageArt.Pond(Site.Id);
                sprite.Position = new Vector2(-ForageArt.PondWidth / 2f, -ForageArt.PondHeight + 2f);
                break;
            case ForageKind.Plant:
                sprite.Texture = ForageArt.Plant(Site.Plant, Site.Id, key == 1);
                sprite.Position = new Vector2(-20f, -33f);
                break;
            case ForageKind.Barrel:
                sprite.Texture = ForageArt.Barrel(key);
                sprite.Position = new Vector2(-12f, -33f);
                break;
        }
    }
}
