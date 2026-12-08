namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the variety gallery parts about surfaces: walls (every room type, all wall and floor variants of a group, and every weathering).</summary>
    private bool AddSurfaceItems(string part, List<(string Label, List<Image> Images)> items)
    {
        if (part != "walls")
        {
            return false;
        }

        SurfaceGroup group = Enum.Parse<SurfaceGroup>(arguments.GetValueOrDefault("group", "Home"));
        RoomType[] rooms = [.. Enum.GetValues<RoomType>().Where(r => r != RoomType.Manor)];
        foreach (RoomType room in rooms)
        {
            items.Add(($"{room} wall {group}", [.. Enumerable.Range(0, InteriorSurfaces.WallVariants).Select(v => ArtLibrary.Wall(room, new SurfaceLook(group, v, 0, SurfaceWear.None)).GetImage())]));
            items.Add(($"{room} floor", [.. Enumerable.Range(0, InteriorSurfaces.FloorVariants).Select(v => ArtLibrary.Floor(room, new SurfaceLook(group, 0, v, SurfaceWear.None)).GetImage())]));
        }

        foreach (SurfaceWear wear in Enum.GetValues<SurfaceWear>())
        {
            items.Add(($"wear {wear}", [.. new[] { RoomType.Living, RoomType.Kitchen, RoomType.Storage, RoomType.Bedroom }.SelectMany(room => new[] { ArtLibrary.Wall(room, new SurfaceLook(group, 3, 1, wear)).GetImage(), ArtLibrary.Floor(room, new SurfaceLook(group, 3, 1, wear)).GetImage() })]));
        }

        return true;
    }
}
