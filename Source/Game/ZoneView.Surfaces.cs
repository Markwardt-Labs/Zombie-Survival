namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<SurfaceDetail> surfaceDetails = [];

    /// <summary>Gets what is laid over the tiled floor and back wall of this floor of a building.</summary>
    public IReadOnlyList<SurfaceDetail> SurfaceDetails => surfaceDetails;

    // Planned after the fittings and floor marks, so damage can keep clear of them.
    private void PlanRoomSurfaces(IReadOnlyDictionary<int, Vector2> hung)
    {
        surfaces ??= InteriorSurfaces.ForZone(Zone, world.City);
        RoomSurfaceArt.Prepare();
        BuildingInfo? building = RoomBuilding();
        int ruin = building is { IsManor: false } ? building.Ruin : 0;
        float floorEnd = Zone.Floor.End.Y;
        float front = Zone.Height - ZoneInfo.FrontWall;
        Vector2[] doors =
        [
            .. Zone.Doorways.Select(d => new Vector2(d.X, d.Y)),
            .. Zone.Gates.Select(g => new Vector2(g.Position, g.Side == GateSide.South ? front : ZoneInfo.FloorTop)),
        ];
        Rect2[] lying =
        [
            .. roomFloorMarks.Select(m => m.Area),
            .. Zone.Props.Where(p => p.Def.Placement == PropPlacement.Flat).Select(p => new Rect2(p.X - (p.Def.Width / 2f), p.FootY - (p.Def.Height / 2f), p.Def.Width, p.Def.Height)),
        ];
        Rect2[] hanging =
        [
            .. roomFittings.Select(f => f.Area),
            .. Zone.Windows.Where(w => w.Side == GateSide.North).Select(w => new Rect2(w.Position - (w.Width / 2f), ZoneInfo.FloorTop - w.Sill - w.Height, w.Width, w.Height)),
            .. Zone.Gates.Where(g => g.Side == GateSide.North).Select(g => new Rect2(g.Position - 22f, ZoneInfo.FloorTop - 56f, 44f, 56f)),
            .. Zone.Props.Where(p => p.Def.Placement == PropPlacement.Wall).Select(p => new Rect2(new Vector2(p.X - (p.Def.Width / 2f), ZoneInfo.FloorTop - p.Def.Height - p.Def.WallHeight) + hung.GetValueOrDefault(p.Index), new Vector2(p.Def.Width, p.Def.Height))),
        ];

        surfaceDetails.Clear();
        for (int i = 0; i < Zone.Sections.Count; i++)
        {
            RoomSection section = Zone.Sections[i];
            bool manor = section.Type == RoomType.Manor;

            // The manor's parquet is its own tile, laid in blocks of 16.
            FloorSurface floor = manor ? new(FloorGrain.Blocks, 16) : InteriorFloorStyles.Surface(section.Type, surfaces[i]);
            surfaceDetails.AddRange(RoomSurfacePlan.Floor(RoomSurfacePlan.FloorArea(section, floorEnd), floor, section.Seed, ruin, doors, lying));
            if (section.Row == 0 && !manor)
            {
                bool damp = Zone.District == District.Waterfront || surfaces[i].Wear == SurfaceWear.Mould;
                surfaceDetails.AddRange(RoomSurfacePlan.Wall(section.X0, section.X1, InteriorWallStyles.Surface(section.Type, surfaces[i]), section.Seed, ruin, damp, hanging));
            }
        }
    }

    private void PaintRoomSurfaces(DrawLayer layer)
    {
        foreach (SurfaceDetail detail in surfaceDetails)
        {
            RoomSurfaceArt.Paint(layer, detail);
        }
    }
}
