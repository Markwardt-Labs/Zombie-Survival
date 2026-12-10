namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, PlaceEntry> placeEntries = [];

    private readonly Dictionary<int, int> placeStay = [];

    private float placeGuardTimer;

    /// <summary>Returns whether anyone lives in a special place building: its keeper or one of the extra residents is alive. Such a building takes no zombies of its own and only lets in the ones that follow a player (<see cref="PlaceRules.MayEnter"/>).</summary>
    public bool PlaceLives(int building)
    {
        if (!placeByBuilding.TryGetValue(building, out SpecialPlan? plan))
        {
            return false;
        }

        return !NpcDead(NpcKeys.Of(NpcKind.Resident, plan.Location.Id)) || plan.Hands.Any(h => !NpcDead(h.Hand.NpcKey));
    }

    /// <summary>Returns whether a zombie may go through a gate on its way to the player it hunts (host only). Into a lived-in place building it only goes when it hunts a player who went in after it was near them (<see cref="PlaceRules.MayEnter"/>); everywhere else it may. The sanctuary is closed to every zombie, and a guardian on the starting street never leaves its building, so a new player can back out of it.</summary>
    public bool MayCross(ZombieActor zombie, GateInfo gate)
    {
        ZoneInfo into = City.Zones[City.Other(gate).ZoneId];
        if (zombie.Elite && zombie.HomeBuilding >= 0 && City.Buildings[zombie.HomeBuilding].Street == City.StartZone && !((into.IsRoom || into.IsRoof) && into.BuildingId == zombie.HomeBuilding))
        {
            return false;
        }

        if (!(into.IsRoom || into.IsRoof) || !placeByBuilding.ContainsKey(into.BuildingId))
        {
            return true;
        }

        ZoneInfo from = City.Zones[zombie.Zone];
        bool inside = (from.IsRoom || from.IsRoof) && from.BuildingId == into.BuildingId;
        if (IsSanctuary(into.BuildingId))
        {
            return inside;
        }

        bool huntsPlayer = zombie.TargetPeer >= 0 && GetPlayer(zombie.TargetPeer) != null;
        float distance = float.MaxValue;
        float seconds = float.MaxValue;
        if (huntsPlayer && placeEntries.TryGetValue(zombie.TargetPeer, out PlaceEntry? entry) && entry.Building == into.BuildingId && entry.Followers.TryGetValue(zombie.Id, out float near))
        {
            distance = near;
            seconds = (float)(PlayedSeconds - entry.At);
        }

        return PlaceRules.MayEnter(PlaceLives(into.BuildingId), inside, huntsPlayer, distance, seconds);
    }

    /// <summary>Returns how many zombies are in the rooms and on the roof of a building, for automated runs and tests.</summary>
    public int ZombiesInside(int building)
        => Zombies.Values.Count(z => City.Zones[z.Zone] is { } zone && (zone.IsRoom || zone.IsRoof) && zone.BuildingId == building);

    // No zombie is put down in the street in front of the door of a place where someone lives.
    private Vector2 KeepFrontageClear(int zone, Vector2 position)
    {
        if (placeByBuilding.Count == 0 || !City.Zones[zone].IsStreetLike)
        {
            return position;
        }

        foreach (SpecialPlan plan in Places)
        {
            BuildingInfo home = City.Buildings[plan.Building];
            if (home.Street == zone && Math.Abs(position.X - home.DoorX) < PlaceRules.FrontageClear && PlaceLives(plan.Building))
            {
                position.X = PlaceRules.ClearFrontage(position.X, home.DoorX);
            }
        }

        return position;
    }

    // Notes when a player goes into a lived-in place: the zombies of the street that hunt them and are within reach of the door at that moment are the ones that may follow, for a few seconds.
    private void NotePlaceEntry(PlayerActor player, int zone)
    {
        if (!IsHost || player.PeerId < 0)
        {
            return;
        }

        ZoneInfo info = City.Zones[zone];
        int building = (info.IsRoom || info.IsRoof) && placeByBuilding.ContainsKey(info.BuildingId) ? info.BuildingId : -1;
        int before = placeStay.GetValueOrDefault(player.PeerId, -1);
        if (building == before)
        {
            return;
        }

        placeStay[player.PeerId] = building;
        if (building < 0)
        {
            placeEntries.Remove(player.PeerId);
            return;
        }

        BuildingInfo home = City.Buildings[building];
        Dictionary<int, float> followers = [];
        Vector2 door = new(home.DoorX, CityMap.LaneY);
        foreach (ZombieActor zombie in ZombieList(home.Street))
        {
            float distance = zombie.Position.DistanceTo(door);
            if (zombie.TargetPeer == player.PeerId && zombie.Alive && distance <= PlaceRules.FollowRange)
            {
                followers[zombie.Id] = distance;
            }
        }

        placeEntries[player.PeerId] = new PlaceEntry(building, PlayedSeconds, followers);
    }

    // Zombies that followed a player into a lived-in place stay while a player is inside. When none is left in the building they are taken away, as the ones that thin out are, so a place that was attacked is clear again.
    private void TickPlaceGuard(float dt)
    {
        placeGuardTimer -= dt;
        if (placeGuardTimer > 0f)
        {
            return;
        }

        placeGuardTimer = 2f;
        if (placeByBuilding.Count == 0)
        {
            return;
        }

        HashSet<int> occupied = [.. Players.Values.Where(p => !p.Dead).Select(p => City.Zones[p.Zone]).Where(z => z.IsRoom || z.IsRoof).Select(z => z.BuildingId)];
        foreach (ZombieActor zombie in Zombies.Values.ToList())
        {
            ZoneInfo zone = City.Zones[zombie.Zone];
            if ((zone.IsRoom || zone.IsRoof) && placeByBuilding.ContainsKey(zone.BuildingId) && !occupied.Contains(zone.BuildingId) && PlaceLives(zone.BuildingId))
            {
                RemoveZombie(zombie);
            }
        }
    }

    /// <summary>The zombies that were after a player and near the door when the player went into a place, and when it happened.</summary>
    private sealed record PlaceEntry(int Building, double At, Dictionary<int, float> Followers);
}
