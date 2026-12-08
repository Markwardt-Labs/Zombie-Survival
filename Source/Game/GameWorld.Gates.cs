namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly int BarricadeRefund = 2;

    private void UseGate(GateInfo gate)
    {
        GateInfo target = City.Other(gate);
        ZoneInfo zone = City.Zones[target.ZoneId];
        FadeThrough(() =>
        {
            EnsureView(zone.Id);
            MoveActor(Local, zone.Id, zone.Arrival(target));
            PlaySound("door", Local.Position, Local.Zone);
            if (zone.IsRoom)
            {
                if (IsHost)
                {
                    HostEnsureSpawned(City.Buildings[zone.BuildingId]);
                }
                else
                {
                    RpcId(1, nameof(RpcEntered), zone.Id);
                }
            }
            else if (zone.IsRoof)
            {
                if (IsHost)
                {
                    HostEnsureRoofSpawned(zone);
                }
                else
                {
                    RpcId(1, nameof(RpcEntered), zone.Id);
                }
            }
        });
    }

    private string GateVerb(GateInfo gate)
    {
        ZoneInfo zone = City.Zones[gate.ZoneId];
        string name = gate.BuildingId >= 0 ? City.Buildings[gate.BuildingId].Name : string.Empty;
        return gate.Kind switch
        {
            GateKind.FrontDoor when !zone.IsRoom => name.Length > 0 ? $"Enter {name}" : "Enter the building",
            GateKind.FrontDoor => "Go outside",
            GateKind.BackDoor when zone.IsRoom => "Go out the back door",
            GateKind.BackDoor => "Enter by the back door",
            GateKind.HouseDoor when !zone.IsRoom => "Enter the manor",
            GateKind.HouseDoor => "Go outside",
            GateKind.ManorGate => zone.Kind == ZoneKind.Yard ? "Leave the grounds" : "Enter the manor grounds",
            GateKind.Alley => "Take the alley",
            GateKind.StairsUp when City.Zones[City.Other(gate).ZoneId].IsRoof => "Climb to the roof",
            GateKind.StairsUp => "Climb the stairs",
            GateKind.StairsDown => "Go down the stairs",
            GateKind.RoofLadder when zone.IsRoof => "Go down to the street",
            GateKind.RoofLadder => "Climb the ladder",
            GateKind.SubwayEntrance when !zone.IsStreetLike || zone.Kind == ZoneKind.Street => "Go down into the subway",
            GateKind.SubwayEntrance => "Climb up to the street",
            GateKind.StationStairs when zone.Kind == ZoneKind.Tunnel => "Climb up to the station exit",
            GateKind.StationStairs => "Go down into the station",
            GateKind.RubbleEdge when City.Zones[gate.ZoneId].District == District.Downtown => "Cross into the Medical District",
            GateKind.RubbleEdge => "Go back toward Downtown",
            GateKind.Manhole when zone.Kind == ZoneKind.Street && gate.Side == GateSide.North => "Climb down the manhole",
            GateKind.Manhole => "Climb up the manhole",
            GateKind.LargeSewer when zone.Kind == ZoneKind.Street && gate.Side == GateSide.North => "Board the sewer boat",
            GateKind.LargeSewer => "Leave the sewer boat",
            GateKind.Catacomb when zone.Kind == ZoneKind.Street && gate.Side == GateSide.North => "Enter the hidden catacombs",
            GateKind.Catacomb => "Climb out of the catacombs",
            _ => "Go through the door",
        };
    }

    /// <summary>Goes through a gate if the player is free to act.</summary>
    private void TryUseGate(GateInfo gate)
    {
        if (!InputBlocked && !Local.Busy && !searching)
        {
            UseGate(gate);
        }
    }

    private Interaction? GateInteraction(GateInfo gate)
    {
        ZoneInfo gateZone = City.Zones[gate.ZoneId];
        ZoneKind zoneKind = gateZone.Kind;
        ActionAnchor anchor = ActionAnchor.ForGate(gateZone, gate);
        ActionIcon icon = ActionIcons.ForGate(gate.Kind, zoneKind, gate.Side);
        if (AccessBlocker(gate) is { } blocked)
        {
            return Interaction.Refused(blocked, ActionIcons.ForGate(gate.Kind, zoneKind, gate.Side), anchor);
        }

        string verb = GateVerb(gate);
        if (gate.Kind == GateKind.ManorGate)
        {
            bool repair = Manor.GateBroken && Local.Bag.CountOf("planks") >= 4;
            return new Interaction { Prompt = $"E  {verb}", Primary = () => TryUseGate(gate), SecondaryPrompt = repair ? "R  Repair gate (4 planks)" : null, Secondary = repair ? RepairGate : null, Icon = icon, SecondaryIcon = ActionIcon.Repair, Anchor = anchor };
        }

        if (!gate.HasDoor)
        {
            return new Interaction { Prompt = $"E  {verb}", Primary = () => TryUseGate(gate), Icon = icon, Anchor = anchor };
        }

        DoorState door = Door(gate.DoorId);
        int doorId = gate.DoorId;
        string? second = null;
        Action? secondAction = null;
        ActionIcon secondIcon = ActionIcon.Repair;
        if (door.Broken)
        {
            if (Local.Bag.CountOf("planks") >= 3)
            {
                second = "R  Repair door (3 planks)";
                secondAction = () => SpendPlanks(doorId, 3, DoorAction.Repair);
            }
        }
        else if (!door.Open && door.Barricade < DoorState.MaxBarricade && Local.Bag.CountOf("planks") >= 2)
        {
            second = $"R  Barricade door (2 planks) [{door.Barricade}/{DoorState.MaxBarricade}]";
            secondIcon = ActionIcon.Barricade;
            secondAction = () => SpendPlanks(doorId, 2, DoorAction.Barricade);
        }

        string? togglePrompt = DoorToggle.Prompt(door);
        if (togglePrompt != null)
        {
            second = second == null ? togglePrompt : $"{togglePrompt}    {second}";
        }

        (string? bracePrompt, Action? brace) = BraceOption(doorId);
        if (bracePrompt != null)
        {
            second = second == null ? bracePrompt : $"{second}    {bracePrompt}";
        }

        bool removable = (door.Barricade > 0 || door.Braced) && !door.Broken;
        if (removable)
        {
            string remove = door.Braced ? "X  Pull the furniture away" : $"X  Remove barricade (+{BarricadeRefund} planks)";
            second = second == null ? remove : $"{second}    {remove}";
        }

        string prompt = door.Passable ? $"E  {verb}" : door.Braced ? "Blocked by furniture" : door.Barricade > 0 ? "E  Open barricaded door" : $"E  {verb}";
        return new Interaction
        {
            Prompt = prompt,
            Icon = door.Passable ? icon : ActionIcon.Open,
            IsRefused = !door.Passable && door.Braced,
            SecondaryIcon = secondIcon,
            Anchor = anchor,
            Primary = () =>
            {
                if (InputBlocked || Local.Busy || searching)
                {
                    return;
                }

                if (!door.Passable)
                {
                    RequestDoor(doorId, DoorAction.Open);
                    PlaySound("door", Local.Position, Local.Zone);
                    if (door.Barricade > 0)
                    {
                        return;
                    }
                }

                UseGate(gate);
            },
            SecondaryPrompt = second,
            Secondary = secondAction,
            Toggle = DoorToggle.Available(door) ? () => ToggleDoor(doorId) : null,
            Brace = brace,
            Remove = removable ? () => RemoveDoorExtra(doorId) : null,
        };
    }

    /// <summary>Opens a shut door or closes an open one without going through it, with the same request and refusal as the open part of the main key.</summary>
    private void ToggleDoor(int doorId)
    {
        DoorState door = Door(doorId);
        if (InputBlocked || Local.Busy || searching || !DoorToggle.Available(door))
        {
            return;
        }

        RequestDoor(doorId, door.Open ? DoorAction.Close : DoorAction.Open);
        PlaySound("door", Local.Position, Local.Zone);
    }

    private void RemoveDoorExtra(int doorId)
    {
        if (Door(doorId).Braced)
        {
            PullBraceAway(doorId);
        }
        else
        {
            TakeOffBarricade(doorId);
        }
    }

    private void TakeOffBarricade(int doorId)
    {
        DoorState door = Door(doorId);
        if (InputBlocked || Local.Busy || searching || door.Barricade <= 0 || door.Broken)
        {
            return;
        }

        int left = Local.Bag.Add("planks", BarricadeRefund);
        if (left > 0)
        {
            Local.Bag.Remove("planks", BarricadeRefund - left);
            return;
        }

        BagChanged();
        PlaySound("hammer", Local.Position, Local.Zone);
        if (IsHost)
        {
            HostDoorAction(doorId, DoorAction.Unbarricade);
        }
        else
        {
            RpcId(1, nameof(RpcDoorAction), doorId, (int)DoorAction.Unbarricade);
        }
    }

    private void SpendPlanks(int doorId, int cost, DoorAction action)
    {
        if (!Local.Bag.Remove("planks", cost))
        {
            return;
        }

        BagChanged();
        PlaySound("hammer", Local.Position, Local.Zone);
        RequestDoor(doorId, action);
    }

    private void RequestDoor(int doorId, DoorAction action)
    {
        DoorState door = Door(doorId);
        if (action == DoorAction.Open)
        {
            door.Open = !door.Braced;
        }
        else if (action is DoorAction.Close or DoorAction.Barricade)
        {
            door.Open = false;
        }

        if (IsHost)
        {
            HostDoorAction(doorId, action);
        }
        else
        {
            RpcId(1, nameof(RpcDoorAction), doorId, (int)action);
        }
    }

    private void HostDoorAction(int doorId, DoorAction action, PlayerActor? actor = null)
    {
        DoorState door = Door(doorId);
        bool occupied = City.DoorwayOf(doorId) is { } doorway && DoorwayOccupied(doorway.Zone.Id, doorway.Doorway);
        switch (action)
        {
            case DoorAction.Open:
                door.Open = !door.Braced;
                break;
            case DoorAction.Close:
                door.Open = door.Open && occupied;
                break;
            case DoorAction.Barricade:
                door.Open = door.Open && occupied;
                door.AddBarricade();
                break;
            case DoorAction.Repair:
                door.Open = door.Open && occupied;
                door.Repair();
                break;
            case DoorAction.Unbarricade:
                door.RemoveBarricade();
                break;
            case DoorAction.Brace:
                HostBrace(doorId, actor ?? Local);
                break;
            case DoorAction.Unbrace:
                door.RemoveBrace();
                break;
        }

        SyncBrace(doorId);
        BroadcastDoor(doorId);
    }

    /// <summary>Moves a zombie through a gate to the paired gate in the next zone.</summary>
    public void ZombieCross(ZombieActor zombie, GateInfo gate, SeededRandom random)
    {
        GateInfo target = City.Other(gate);
        ZoneInfo zone = City.Zones[target.ZoneId];
        EnsureView(zone.Id);
        Vector2 arrival = zone.Arrival(target) + (target.Side.Inward * random.Range(0, 10)) + new Vector2(random.Range(-8, 8) * Math.Abs(target.Side.Inward.Y), random.Range(-8, 8) * Math.Abs(target.Side.Inward.X));
        if (!zone.CanStand(arrival))
        {
            arrival = zone.Arrival(target);
        }

        MoveActor(zombie, zone.Id, arrival);
        BroadcastSound("door", zone.Id, arrival);
        if (zone.IsRoom || zone.IsRoof)
        {
            zombie.HomeBuilding = -1;
        }
    }

    /// <summary>Returns where the spawns of zombies chasing someone in a zone should be centred: a street zone and a point in it.</summary>
    private (int Street, Vector2 Point) SpawnAnchor(PlayerActor player)
    {
        ZoneInfo zone = City.Zones[player.Zone];
        if (zone.IsStreetLike)
        {
            return (zone.Id, player.Position);
        }

        if ((zone.IsRoom || zone.IsRoof) && !City.Buildings[zone.BuildingId].IsManor)
        {
            BuildingInfo building = City.Buildings[zone.BuildingId];
            return (building.Street, new Vector2(building.DoorX, CityMap.LaneY));
        }

        return (City.Manor.StreetZone, new Vector2(City.Manor.StreetGateX, CityMap.LaneY));
    }
}
