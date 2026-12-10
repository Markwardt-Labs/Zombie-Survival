namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly float braceHoldSeconds = 3.4f;

    private readonly Dictionary<(int Zone, int Prop), PropShift> propShifts = [];

    private readonly Dictionary<int, (int Zone, int Prop)> shiftedFor = [];

    private Action? holdAction;

    private float holdSeconds = 0.95f;

    /// <summary>Returns where a prop of a room stands now: its placed spot, the spot against a door it was pushed to, or null once it was smashed or, for a room scene, cleared away by moving into the building.</summary>
    public (float X, float FootY)? PropSpot(int zone, PlacedProp prop)
    {
        if (stowedBuilding >= 0 && City.Zones[zone].BuildingId == stowedBuilding && PropCatalog.IsScene(prop.Def.Id))
        {
            return null;
        }

        if (!propShifts.TryGetValue((zone, prop.Index), out PropShift? shift))
        {
            return (prop.X, prop.FootY);
        }

        return shift.Wrecked ? null : (shift.X, shift.FootY);
    }

    /// <summary>Returns the door a prop of a room is pushed against now, or null when it braces none.</summary>
    public DoorState? BracedDoor(int zone, int prop)
        => propShifts.TryGetValue((zone, prop), out PropShift? shift) && !shift.Wrecked ? Door(shift.DoorId) : null;

    /// <summary>Works out which furniture would be pushed against a door by someone standing at a point, or null when none can be or the door cannot take it. A stairwell door is never braced, because it has a room on each side.</summary>
    public BracePlan? PlanBrace(int doorId, Vector2 from)
    {
        if (!City.HasDoor(doorId))
        {
            return null;
        }

        DoorState door = Door(doorId);
        if (door.Broken || door.Braced || door.Open)
        {
            return null;
        }

        ZoneInfo zone;
        Doorway? doorway = null;
        GateInfo? gate = null;
        int side = 1;
        if (City.DoorwayOf(doorId) is { } found)
        {
            zone = found.Zone;
            doorway = found.Doorway;
            side = doorway.Horizontal ? (from.Y >= doorway.Y ? 1 : -1) : (from.X >= doorway.X ? 1 : -1);
        }
        else
        {
            GateInfo first = City.Gates[doorId];
            GateInfo second = City.Other(first);
            gate = first.IsStairs ? null : City.Zones[first.ZoneId].IsRoom ? first : City.Zones[second.ZoneId].IsRoom ? second : null;
            if (gate == null)
            {
                return null;
            }

            zone = City.Zones[gate.ZoneId];
        }

        RoomSection? section = zone.SectionAt(from.X, from.Y);
        PlacedProp? best = null;
        Vector2 bestSpot = default;
        float bestDistance = BraceGeometry.PushReach;
        foreach (PlacedProp prop in zone.Props)
        {
            if (!prop.Def.Pushable || propShifts.ContainsKey((zone.Id, prop.Index)) || zone.SectionAt(prop.X, prop.FootY) != section)
            {
                continue;
            }

            Vector2 spot = doorway != null ? BraceGeometry.AtDoorway(prop.Def, doorway, side) : BraceGeometry.AtGate(prop.Def, zone, gate!);
            float distance = new Vector2(prop.X, prop.FootY).DistanceTo(spot);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = prop;
                bestSpot = spot;
            }
        }

        return best == null ? null : new BracePlan(zone, best, side, bestSpot.X, bestSpot.Y);
    }

    /// <summary>Brings the furniture of every peer in line with a door: pushed against it, smashed by its breaking, or back where it was.</summary>
    private void SyncBrace(int doorId)
    {
        if (!City.HasDoor(doorId))
        {
            return;
        }

        DoorState door = Door(doorId);
        int wantProp = door.Braced ? door.BraceProp : door.WreckedProp;
        bool wantWreck = !door.Braced && door.WreckedProp >= 0;
        if (shiftedFor.TryGetValue(doorId, out (int Zone, int Prop) have))
        {
            PropShift current = propShifts[have];
            if (have.Prop == wantProp && current.Wrecked == wantWreck)
            {
                return;
            }

            RevertShift(doorId, have);
        }

        if (wantProp >= 0)
        {
            ApplyShift(doorId, door, wantProp, wantWreck);
        }
    }

    private ZoneInfo? DoorRoom(int doorId)
    {
        if (City.DoorwayOf(doorId) is { } found)
        {
            return found.Zone;
        }

        GateInfo first = City.Gates[doorId];
        GateInfo second = City.Other(first);
        return City.Zones[first.ZoneId].IsRoom ? City.Zones[first.ZoneId] : City.Zones[second.ZoneId].IsRoom ? City.Zones[second.ZoneId] : null;
    }

    private void ApplyShift(int doorId, DoorState door, int propIndex, bool wrecked)
    {
        ZoneInfo? zone = DoorRoom(doorId);
        if (zone == null || propIndex < 0 || propIndex >= zone.Props.Count)
        {
            return;
        }

        PlacedProp prop = zone.Props[propIndex];
        Rect2 home = BraceGeometry.Block(prop.Def, prop.X, prop.FootY);
        int index = zone.Blockers.FindIndex(b => b.Position.DistanceTo(home.Position) < 1.5f && b.Size.DistanceTo(home.Size) < 1.5f);
        if (index < 0)
        {
            index = zone.Blockers.FindIndex(b => b.HasPoint(home.GetCenter()) && b.Size.X < (prop.Def.Width * 1.2f));
        }

        Rect2 old = default;
        if (index >= 0)
        {
            old = zone.Blockers[index];
            zone.Blockers.RemoveAt(index);
        }

        Rect2 fresh = default;
        float x = prop.X;
        float footY = prop.FootY;
        if (!wrecked)
        {
            Vector2 spot = City.DoorwayOf(doorId) is { } found ? BraceGeometry.AtDoorway(prop.Def, found.Doorway, door.BraceSide) : BraceGeometry.AtGate(prop.Def, zone, City.Gates[doorId].ZoneId == zone.Id ? City.Gates[doorId] : City.Other(City.Gates[doorId]));
            x = spot.X;
            footY = spot.Y;
            fresh = BraceGeometry.Block(prop.Def, x, footY);
            zone.Blockers.Add(fresh);
        }

        propShifts[(zone.Id, propIndex)] = new PropShift(doorId, wrecked, x, footY, old, fresh);
        shiftedFor[doorId] = (zone.Id, propIndex);
        City.ResetNavigation(zone.Id);
        EjectFrom(zone, fresh);
        if (views.TryGetValue(zone.Id, out ZoneView? view))
        {
            view.RefreshProp(prop, !wrecked && Local != null && Local.Zone == zone.Id);
        }
    }

    private void RevertShift(int doorId, (int Zone, int Prop) have)
    {
        PropShift shift = propShifts[have];
        ZoneInfo zone = City.Zones[have.Zone];
        if (shift.NewRect.Size != Vector2.Zero)
        {
            zone.Blockers.Remove(shift.NewRect);
        }

        if (shift.OldRect.Size != Vector2.Zero)
        {
            zone.Blockers.Add(shift.OldRect);
        }

        propShifts.Remove(have);
        shiftedFor.Remove(doorId);
        City.ResetNavigation(zone.Id);
        PlacedProp prop = zone.Props[have.Prop];
        EjectFrom(zone, shift.OldRect);
        if (views.TryGetValue(zone.Id, out ZoneView? view))
        {
            view.RefreshProp(prop, Local != null && Local.Zone == zone.Id);
        }
    }

    private void EjectFrom(ZoneInfo zone, Rect2 rect)
    {
        if (rect.Size == Vector2.Zero)
        {
            return;
        }

        Rect2 area = rect.Grow(3f);
        if (Local != null && Local.Zone == zone.Id && area.HasPoint(Local.Position))
        {
            Local.Position = FreeSpotBeside(zone, Local.Position, area);
        }

        if (IsHost)
        {
            foreach (ZombieActor zombie in ZombiesInZone(zone.Id))
            {
                if (area.HasPoint(zombie.Position))
                {
                    zombie.Position = FreeSpotBeside(zone, zombie.Position, area);
                }
            }
        }
    }

    private static Vector2 FreeSpotBeside(ZoneInfo zone, Vector2 point, Rect2 area)
    {
        Vector2[] directions = [new(0, 1), new(0, -1), new(1, 0), new(-1, 0)];
        for (float distance = 6f; distance <= 90f; distance += 6f)
        {
            foreach (Vector2 direction in directions)
            {
                Vector2 candidate = point + (direction * distance);
                if (zone.CanStand(candidate) && !area.HasPoint(candidate))
                {
                    return candidate;
                }
            }
        }

        return point;
    }

    /// <summary>Starts a slow action that the player must hold still for, such as pushing furniture. Moving or being hurt cancels it. A tool shows in the hands of the figure to every peer while it lasts.</summary>
    private void BeginHold(Action done, float seconds, CrewTool tool = CrewTool.None, string sound = "search")
    {
        holdAction = done;
        holdSeconds = seconds;
        searching = true;
        searchProgress = 0;
        searchContainer = null;
        searchStart = Local.Position;
        Local.Busy = true;
        PlayOwn(sound, 0.7f);
        if (tool != CrewTool.None)
        {
            Local.StartWork(tool, seconds + 0.25f);
        }
    }

    private void HostBrace(int doorId, PlayerActor actor)
    {
        BracePlan? plan = PlanBrace(doorId, actor.Position);
        if (plan == null)
        {
            return;
        }

        // A brace only goes on a shut door, so nobody stands in the gap, and a zombie bashing the door from beside it must not stop the push; EjectFrom moves anyone the furniture lands on.
        Door(doorId).AddBrace(plan.Prop.Index, plan.Side);
        BroadcastSound("bash", plan.Zone.Id, new Vector2(plan.X, plan.FootY));
    }

    /// <summary>Returns the prompt and action for pushing furniture against a door, or nulls when nothing can be pushed.</summary>
    private (string? Prompt, Action? Action) BraceOption(int doorId)
    {
        BracePlan? plan = PlanBrace(doorId, Local.Position);
        if (plan == null)
        {
            return (null, null);
        }

        return ($"C  Hold to push the {plan.Prop.Def.Name.ToLowerInvariant()} against the door", () =>
        {
            if (InputBlocked || Local.Busy || searching)
            {
                return;
            }

            Discover(DiscoveryFlag.Brace);
            BeginHold(() => RequestDoor(doorId, DoorAction.Brace), braceHoldSeconds);
        }
        );
    }

    private void PullBraceAway(int doorId)
    {
        if (InputBlocked || Local.Busy || searching || !Door(doorId).Braced)
        {
            return;
        }

        // Dragging it back is as much work as pushing it there.
        BeginHold(() => FinishPullBrace(doorId), braceHoldSeconds);
    }

    private void FinishPullBrace(int doorId)
    {
        // The door may have broken, or someone else cleared it, during the pull.
        if (!Door(doorId).Braced)
        {
            return;
        }

        PlayOwn("bash", 0.6f);
        RequestDoor(doorId, DoorAction.Unbrace);
    }

    private sealed record PropShift(int DoorId, bool Wrecked, float X, float FootY, Rect2 OldRect, Rect2 NewRect);
}
