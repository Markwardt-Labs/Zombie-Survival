namespace Markwardt.ZombieSurvival;

/// <summary>The nodes that show one encounter in the street the local player is in: one node per piece so each sorts with the people walking by, and one that draws the moving parts.</summary>
public sealed class EncounterView
{
    private readonly List<Node2D> nodes = [];

    private readonly Dictionary<string, Node2D> figures = [];

    private readonly GameWorld world;

    private readonly EncounterPlan plan;

    private readonly EncounterState state;

    public EncounterView(GameWorld world, EncounterPlan plan, EncounterState state)
    {
        this.world = world;
        this.plan = plan;
        this.state = state;
        Rebuild();
    }

    /// <summary>Gets what is shown.</summary>
    public EncounterPlan Plan => plan;

    /// <summary>Gets the version of the state the nodes were built for.</summary>
    public int Version { get; private set; } = -1;

    /// <summary>Returns the node of a person of the encounter, or null.</summary>
    public Node2D? Figure(string name)
        => figures.GetValueOrDefault(name);

    /// <summary>Draws the encounter again for its current state.</summary>
    public void Rebuild()
    {
        Free();
        Version = state.Version;
        IEncounter rules = EncounterRegistry.Of(plan.Kind);
        EncounterPicture picture = rules.Draw(plan, state);
        Node2D parent = world.EntityParent(plan.Zone);
        foreach (EncounterSprite sprite in picture.Sprites)
        {
            Node2D holder = new() { Position = sprite.Foot, Name = $"Enc{plan.Index}{sprite.Name}" };
            holder.SetMeta(ZoneView.LookAtMeta, true);
            if (sprite.Shadow > 0)
            {
                holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(sprite.Shadow), Position = new Vector2(0, -2), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.8f) });
            }

            Texture2D texture = sprite.Canvas != null ? sprite.Canvas.ToTexture() : ArtLibrary.StreetProp(sprite.Prop, plan.Seed);
            holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight()), FlipH = sprite.Flip });
            if (world.City.Staged.PieceFrontOf(plan.Key, sprite.Name) is { } front)
            {
                ZoneView.SortAt(holder, front);
            }

            parent.AddChild(holder);
            nodes.Add(holder);
        }

        int person = 0;
        foreach (EncounterFigure figure in picture.Figures)
        {
            EncounterFigureNode node = new(world, plan.Zone, figure, NpcKeys.OfEncounter(plan.Zone, plan.Index, person++)) { Name = $"Enc{plan.Index}{figure.Name}" };
            parent.AddChild(node);
            node.Position = figure.Foot;
            nodes.Add(node);
            figures[figure.Name] = node;
        }

        if (picture.Light is { } lamp)
        {
            PointLight2D light = new() { Texture = LightTextures.Radial, TextureScale = lamp.Scale, Color = new Color(1f, 0.82f, 0.5f), Energy = 0.9f, Position = lamp.At, Name = $"Enc{plan.Index}Light" };
            parent.AddChild(light);
            nodes.Add(light);
        }

        EncounterEffect effect = new(world, rules, plan, state);
        parent.AddChild(effect);
        nodes.Add(effect);
    }

    /// <summary>Removes every node.</summary>
    public void Free()
    {
        foreach (Node2D node in nodes)
        {
            if (GodotObject.IsInstanceValid(node))
            {
                node.GetParent()?.RemoveChild(node);
                node.QueueFree();
            }
        }

        nodes.Clear();
        figures.Clear();
    }
}

/// <summary>Draws the moving parts of an encounter, such as sparks, gas and candle flames, over its pictures.</summary>
public sealed partial class EncounterEffect : Node2D
{
    private readonly GameWorld world;

    private readonly IEncounter rules;

    private readonly EncounterPlan plan;

    private readonly EncounterState state;

    public EncounterEffect(GameWorld world, IEncounter rules, EncounterPlan plan, EncounterState state)
    {
        this.world = world;
        this.rules = rules;
        this.plan = plan;
        this.state = state;
        ZIndex = 4;
        Name = $"Enc{plan.Index}Effect";
    }

    /// <summary>Gets what a color drawn here has to be multiplied by to shine through the dark as it would by day.</summary>
    public float Lift => 1f / Math.Max(0.25f, world.Lighting.Ambient.Luminance);

    public override void _Process(double delta)
        => QueueRedraw();

    public override void _Draw()
    {
        // Yesterday's picture stays until nobody looks, but a phone nothing calls any more does not go on ringing.
        if (rules is not DailyEncounter { MovesPastItsDay: false } || !DailyPlanner.IsPast(plan, world.StreetEncounters.Day))
        {
            rules.Animate(this, plan, state, world.EncounterClock);
        }
    }
}

/// <summary>A person standing in an encounter, idling or lying hurt.</summary>
public sealed partial class EncounterFigureNode : Node2D, IPostedFigure
{
    private readonly ActorSprite sprite = new();

    private readonly NpcLink link;

    public EncounterFigureNode(GameWorld world, int zone, EncounterFigure figure, int key)
    {
        AddChild(sprite);
        link = new NpcLink(world, this, sprite, key, figure.Clip);
        sprite.ShowSurvivor(figure.Look, WeaponStyle.None);
        sprite.FollowWeather(() => world.SkyOver(zone));
        sprite.Face(figure.FaceRight);
        sprite.Play(figure.Clip);
        sprite.Step(figure.Name.Length * 0.37f);
        ZIndex = world.ActorLayer(zone, figure.Foot);
    }

    /// <inheritdoc />
    public Vector2 FigureOffset => sprite.Position;

    /// <inheritdoc />
    public Vector2 FigureSpot => Position + link.Offset;

    public override void _Process(double delta)
    {
        sprite.Step((float)delta);
        link.Follow((float)delta);
    }
}
