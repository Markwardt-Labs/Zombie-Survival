namespace Markwardt.ZombieSurvival;

/// <summary>The picture of a pond, plant site, rain barrel or the parts left by a stripped wreck standing in a street. A plant shakes and drops a few leaves while hands are in it, a barrel with water has a bucket beside it, and in rain its downpipe drips into the mouth.</summary>
public sealed partial class ForageNode : Node2D
{
    private static readonly Color fleck = new(0.36f, 0.56f, 0.28f);

    private static readonly Color fleckBright = new(0.6f, 0.78f, 0.4f);

    private readonly Sprite2D sprite = new() { Centered = false };

    private Sprite2D? bucket;

    private Sprite2D? drip;

    private Sprite2D? chum;

    private int shown = -1;

    private int level;

    private float time;

    private bool handled;

    private bool raining;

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
        else if (site.Kind == ForageKind.Wreck)
        {
            // The parts lie in front of the car, so they sort over it.
            Position = site.Position + new Vector2(0f, 3f);
        }
        else if (site.Kind == ForageKind.Barrel)
        {
            bucket = new Sprite2D { Texture = ForageArt.BarrelBucket(), Centered = false, Position = new Vector2(-24f, -9f), Visible = false };
            drip = new Sprite2D { Texture = ForageArt.Drip(), Centered = false, Visible = false };
            AddChild(bucket);
            AddChild(drip);
        }

        SetProcess(false);
    }

    /// <summary>Gets the site this node shows.</summary>
    public ForageSite Site { get; }

    /// <summary>Gets whether hands are on the site now: a basket under the plant or a bucket in the barrel.</summary>
    public bool Handled => handled;

    /// <summary>Tells the node whether hands are on it and whether it rains, which only matter to a plant and a barrel; it animates only while one of them holds.</summary>
    public void Tend(bool handsOn, bool rain)
    {
        if (Site.Kind is not (ForageKind.Plant or ForageKind.Barrel))
        {
            return;
        }

        bool animate = handsOn || (rain && Site.Kind == ForageKind.Barrel && level < ForageRules.BarrelCapacity);
        if (handsOn == handled && rain == raining && animate == IsProcessing())
        {
            return;
        }

        handled = handsOn;
        raining = rain;
        SetProcess(animate);
        if (!animate)
        {
            time = 0f;
            Apply();
        }

        if (bucket != null)
        {
            bucket.Visible = level > 0 && !handled;
        }
    }

    /// <summary>Draws the site from the synced forage state: a plant is bare until it regrows (with new growth near the end) and a barrel shows its water. A pond is painted once.</summary>
    public void Refresh(ForageState state, double now)
    {
        if (Site.Kind == ForageKind.Pond)
        {
            ShowChum(state.Chum(Site.Id, now));
        }

        int key = ForageLook.Key(Site, state, now);
        if (shown == key)
        {
            return;
        }

        shown = key;
        switch (Site.Kind)
        {
            case ForageKind.Pond:
                sprite.Texture = Site.Flooded ? ForageArt.Flood(Site.Id) : ForageArt.Pond(Site.Id);
                sprite.Position = new Vector2(-ForageArt.PondWidth / 2f, -ForageArt.PondHeight + 2f);
                break;
            case ForageKind.Plant:
                sprite.Texture = ForageArt.Plant(Site.Plant, Site.Id, key);
                sprite.Position = new Vector2(PlantLeft, PlantTop);
                break;
            case ForageKind.Wreck:
                sprite.Texture = ForageArt.StrippedParts(Site.Id);
                sprite.Position = new Vector2(-42f, -18f);
                break;
            case ForageKind.Barrel:
                level = key;
                sprite.Texture = ForageArt.Barrel(key);
                sprite.Position = new Vector2(-12f, -33f);
                if (bucket != null)
                {
                    bucket.Visible = level > 0 && !handled;
                }

                break;
        }
    }

    /// <summary>Gets the groundbait seen floating on a pond, or an empty text.</summary>
    public string ChumShown { get; private set; } = string.Empty;

    private void ShowChum(string item)
    {
        if (item == ChumShown)
        {
            return;
        }

        ChumShown = item;
        if (chum == null)
        {
            chum = new Sprite2D { Centered = false, Position = new Vector2(-15f, -19f) };
            AddChild(chum);
        }

        chum.Visible = item.Length > 0;
        if (item.Length > 0)
        {
            chum.Texture = ForageArt.Chum(item);
        }
    }

    public override void _Process(double delta)
    {
        time += (float)delta;
        Apply();
        if (Site.Kind == ForageKind.Plant)
        {
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        if (!handled || Site.Kind != ForageKind.Plant)
        {
            return;
        }

        // A few leaves and crumbs drift down off the plant into the basket while it is picked.
        for (int i = 0; i < 4; i++)
        {
            float t = (time * 1.1f) + (i * 0.27f);
            float phase = t - MathF.Floor(t);
            float x = -9f + (i * 6f) + (MathF.Sin((time * 3f) + i) * 1.5f);
            float y = -26f + (phase * 22f);
            Rect2 rect = new(new Vector2(MathF.Round(x), MathF.Round(y)), new Vector2(2f, 1f));
            DrawRect(rect, i % 2 == 0 ? fleck : fleckBright);
        }
    }

    // The plant picture stands on its foot whatever its size: an apple tree is broader and taller than a bush.
    private float PlantTop => 1f - sprite.Texture.GetHeight();

    private float PlantLeft => -MathF.Floor(sprite.Texture.GetWidth() / 2f);

    private void Apply()
    {
        if (Site.Kind == ForageKind.Plant)
        {
            // The plant sways side to side with the hands in it, a pixel at about two beats a second.
            float sway = handled ? MathF.Round(MathF.Sin(time * 12f)) : 0f;
            sprite.Position = new Vector2(PlantLeft + sway, PlantTop);
            return;
        }

        if (Site.Kind != ForageKind.Barrel || drip == null)
        {
            return;
        }

        // Rain runs down the pipe and a drop falls off its end into the mouth, a drop a little under a second; a full barrel runs over and does not drip.
        bool dripping = raining && level < ForageRules.BarrelCapacity && !handled;
        drip.Visible = dripping;
        if (dripping)
        {
            float t = time * 1.3f;
            float phase = t - MathF.Floor(t);
            drip.Position = new Vector2(4f, MathF.Round(-26f + (phase * 4f)));
        }
    }
}
