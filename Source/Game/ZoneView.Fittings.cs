namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private IReadOnlyList<RoomFitting> roomFittings = [];

    private IReadOnlyList<RoomFloorMark> roomFloorMarks = [];

    /// <summary>Gets what is fixed to the back walls of this floor.</summary>
    public IReadOnlyList<RoomFitting> Fittings => roomFittings;

    /// <summary>Gets the flat marks on the floor of this floor.</summary>
    public IReadOnlyList<RoomFloorMark> FloorMarks => roomFloorMarks;

    private BuildingInfo? RoomBuilding()
        => Zone.BuildingId >= 0 && Zone.BuildingId < world.City.Buildings.Count ? world.City.Buildings[Zone.BuildingId] : null;

    // Planned once the lamps and the places of the hung decorations are known; the pictures are made here too, so painting the room costs no frame later.
    private void PlanRoomDressing(IReadOnlyDictionary<int, Vector2> hung)
    {
        if (RoomBuilding() is not { IsManor: false } building)
        {
            return;
        }

        float[] lamps = [.. roomFixtures.Where(f => f.PropIndex < 0 && f.Wall).Select(f => f.X)];
        roomFittings = RoomFittings.Plan(Zone, building.Type, building.Ruin, hung, lamps);
        roomFloorMarks = RoomFloorMarks.Plan(Zone, building.Type, building.Ruin);
        foreach (RoomFitting fitting in roomFittings)
        {
            FittingArt.Get(fitting.Kind, fitting.Look);
        }
    }

    // Damage goes on first, so a fitting put up beside it is never crossed by a crack.
    private void PaintRoomDressing(DrawLayer layer)
    {
        foreach (RoomFloorMark mark in roomFloorMarks)
        {
            FloorMarkArt.Paint(layer, mark);
        }

        foreach (RoomFitting fitting in roomFittings.OrderByDescending(f => RoomFittings.IsDamage(f.Kind)))
        {
            Texture2D texture = FittingArt.Get(fitting.Kind, fitting.Look);
            if (!RoomFittings.IsDamage(fitting.Kind) && fitting.Kind != RoomFittingKind.Tallies)
            {
                // A thin shadow under it, so it reads as standing proud of the wall.
                layer.DrawTexture(texture, fitting.Area.Position + new Vector2(2f, 2f), new Color(0f, 0f, 0f, 0.28f));
            }

            layer.DrawTexture(texture, fitting.Area.Position);
        }
    }
}
