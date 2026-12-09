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
        Vector2 foot = kind == WorldSceneKind.LootBag ? new Vector2(spot.X, spot.Y) : anchor == SceneAnchor.Roof ? RoofFoot(spot.X) : new Vector2(spot.X, WorldSceneRules.YOf(anchor));
        int seed = (int)MathF.Abs(spot.X) % 9973;
        (float Y, int Way)? run = kind == WorldSceneKind.RaidSmash ? WorldSceneRules.LooterRun(Zone.StreetProps, spot.X) : null;
        WorldScene scene = new(world, kind, foot, seed, target: target, run: run);

        if (anchor is SceneAnchor.Roof or SceneAnchor.Sky)
        {
            scene.ZIndex = 2;
        }

        Entities.AddChild(scene);
        scenes.Add(scene);
        return scene;
    }

    // Where the feet of a roof scene go for a noise at an x: on the nearest level stretch of the measured roof line of the building front there, one row into it, so a lamp, an owl or a puff stands on the roof and not in the air above a low part or in the middle of the wall.
    private Vector2 RoofFoot(float x)
    {
        BuildingInfo? building = world.City.Buildings.FirstOrDefault(b => b.Street == Zone.Id && !b.IsManor && Math.Abs(b.CenterX - x) <= b.Width / 2f);
        if (building != null)
        {
            ArtLibrary.Facade(building);
        }

        if (building?.RoofProfile is { } line && line.Find((int)MathF.Round(x - building.PictureLeft) - 1, 0, 2, 30, out int left, out int row))
        {
            return new Vector2(building.PictureLeft + left + 1, CityMap.BaseY - line.Height + row + 1);
        }

        return new Vector2(x, WorldSceneRules.YOf(SceneAnchor.Roof));
    }
}
