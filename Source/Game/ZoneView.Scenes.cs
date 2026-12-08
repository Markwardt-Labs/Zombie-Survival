namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly int maxScenes = 16;

    private readonly List<WorldScene> scenes = [];

    /// <summary>Gets how many prop reactions are alive in the street.</summary>
    public int SceneCount
    {
        get
        {
            scenes.RemoveAll(s => !IsInstanceValid(s) || s.IsQueuedForDeletion());
            return scenes.Count;
        }
    }

    /// <summary>Returns the scenes alive in the street.</summary>
    public IReadOnlyList<WorldScene> Scenes
        => scenes.Where(s => IsInstanceValid(s) && !s.IsQueuedForDeletion()).ToList();

    /// <summary>Shows a prop reaction at a spot of the street. A noise that repeats renews the scene that is already there; A loot bag flies to the target.</summary>
    public WorldScene? ShowScene(WorldSceneKind kind, Vector2 spot, Vector2 target = default)
    {
        if (kind == WorldSceneKind.None || Zone.Kind != ZoneKind.Street)
        {
            return null;
        }

        scenes.RemoveAll(s => !IsInstanceValid(s) || s.IsQueuedForDeletion());
        if (WorldSceneRules.Renewed(kind) && scenes.FirstOrDefault(s => s.Kind == kind && Math.Abs(s.Position.X - spot.X) < WorldSceneRules.SameSpot) is { } existing)
        {
            existing.Renew();
            return existing;
        }

        while (scenes.Count >= maxScenes)
        {
            scenes[0].QueueFree();
            scenes.RemoveAt(0);
        }

        SceneAnchor anchor = WorldSceneRules.AnchorOf(kind);
        float y = kind == WorldSceneKind.LootBag ? spot.Y : anchor == SceneAnchor.Roof ? RoofLine(spot.X) : WorldSceneRules.YOf(anchor);
        Vector2 foot = new(spot.X, y);
        int seed = (int)MathF.Abs(spot.X) % 9973;
        WorldScene scene = new(world, kind, foot, seed, target: target);

        if (anchor is SceneAnchor.Roof or SceneAnchor.Sky)
        {
            scene.ZIndex = 2;
        }

        Entities.AddChild(scene);
        scenes.Add(scene);
        return scene;
    }

    // The y of the roof line of the building front at an x, so a lamp, an owl or a puff stands on the top of the wall and not in the middle of it.
    private float RoofLine(float x)
    {
        BuildingInfo? building = world.City.Buildings.FirstOrDefault(b => b.Street == Zone.Id && !b.IsManor && Math.Abs(b.CenterX - x) <= b.Width / 2f);
        return building == null ? WorldSceneRules.YOf(SceneAnchor.Roof) : CityMap.BaseY - ArtLibrary.Facade(building).Height + 6f;
    }
}
