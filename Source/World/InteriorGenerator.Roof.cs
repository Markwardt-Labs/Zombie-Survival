namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>The half width of the ladder gate between a street and a roof.</summary>
    public static readonly float LadderHalfWidth = 14f;

    /// <summary>How close a ladder may stand to another gate of the street, so two prompts never overlap.</summary>
    private static readonly float LadderGateSpacing = 72f;

    /// <summary>How far a ladder stays from the middle of the front door.</summary>
    private static readonly float LadderDoorSpacing = 60f;

    /// <summary>Builds the roof of the building when its kind and seed give it one: the zone, the stair hut gate on the top floor and a ladder to the street where there is one. Uses its own random so the floors are the same as without a roof, apart from keeping clear of the new gate.</summary>
    private void AddRoof(float footprint)
    {
        SeededRandom roofRandom = SeededRandom.From(building.Seed, 6);
        RoofAccess access = RoofPlan.Choose(building.Type, floorZones.Count, roofRandom.Float());
        bool extraLadder = access == RoofAccess.Stairs && RoofPlan.HasExtraLadder(roofRandom.Float());
        float? ladderX = access == RoofAccess.Ladder || extraLadder ? FindLadderX(roofRandom) : null;
        if (access == RoofAccess.None || (access == RoofAccess.Ladder && ladderX == null))
        {
            return;
        }

        int depth = RoofPlan.Depth(building.Type, roofRandom.Float());
        ZoneInfo roof = city.AddZone(ZoneKind.Roof, footprint, RoofLayout.Top + depth + RoofLayout.FrontStrip, new Rect2(RoofLayout.SideMargin, RoofLayout.Top, footprint - (2f * RoofLayout.SideMargin), depth), RoomType.Hall, building.Id, seed: roofRandom.Int(1, 1000000), name: $"{building.Name} Roof");
        roof.Level = floorZones.Count;
        if (access == RoofAccess.Stairs)
        {
            ZoneInfo top = floorZones[^1];
            float x = PickRoofStairs(top, roofRandom);
            city.ConnectStairs(top, x, roof, x, building.Id);
        }

        if (ladderX is { } streetX)
        {
            float relative = (streetX - (building.CenterX - (building.WallWidth / 2f))) / building.WallWidth;
            float roofX = MathF.Round(Math.Clamp(relative * footprint, 90f, footprint - 90f));
            city.Connect(city.Zones[building.Street], GateSide.North, streetX, roof, roofX, GateKind.RoofLadder, LadderHalfWidth, false, building.Id);
        }

        building.Roof = roof.Id;
        building.RoofAccess = access;
        RoofLayout.Furnish(roof, roofRandom, access, building.Type);
    }

    private float PickRoofStairs(ZoneInfo top, SeededRandom roofRandom)
    {
        float chosen = top.Width / 2f;
        for (int attempt = 0; attempt < 60; attempt++)
        {
            float x = MathF.Round(roofRandom.Range(90f, Math.Max(91f, top.Width - 90f)));
            chosen = x;
            if (top.Gates.All(g => g.Side != GateSide.North || Math.Abs(g.Position - x) > 110f) && NearPartition(x) > 50f)
            {
                break;
            }
        }

        return chosen;
    }

    /// <summary>Finds an x on the building's wall where a ladder can hang: clear of the front door and every other gate of the street, and not too near the corners where an alley opens. Returns null when the wall has no such place.</summary>
    private float? FindLadderX(SeededRandom roofRandom)
    {
        if (building.WallWidth < RoofPlan.MinLadderWall)
        {
            return null;
        }

        ZoneInfo street = city.Zones[building.Street];
        float left = building.CenterX - (building.WallWidth / 2f);
        float[] steps = [0.12f, 0.88f, 0.22f, 0.78f, 0.32f, 0.68f, 0.42f, 0.58f, 0.5f];
        int first = roofRandom.Int(0, 2);
        for (int i = 0; i < steps.Length; i++)
        {
            float step = steps[(i + first) % steps.Length];
            float x = MathF.Round(left + (step * building.WallWidth));
            bool clearOfGates = street.Gates.Where(g => g.Side == GateSide.North).All(g => Math.Abs(g.Position - x) >= LadderGateSpacing);
            bool clearOfDoor = Math.Abs(building.DoorX - x) >= (building.DoorWidth / 2f) + LadderDoorSpacing;
            if (clearOfGates && clearOfDoor && x > 150f && x < street.Width - 150f)
            {
                return x;
            }
        }

        return null;
    }
}
