namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float blockedNoticeTimer;

    private void UpdateGates(float dt)
    {
        blockedNoticeTimer = Math.Max(0f, blockedNoticeTimer - dt);
        if (InputBlocked || Local.Busy || searching)
        {
            return;
        }

        Vector2 push = Input.GetVector(GameInput.Left, GameInput.Right, GameInput.Up, GameInput.Down);
        if (push.LengthSquared() < 0.1f)
        {
            return;
        }

        ZoneInfo zone = City.Zones[Local.Zone];
        foreach (GateInfo gate in zone.Gates)
        {
            if (!zone.AtGate(gate, Local.Position) || push.Normalized().Dot(-gate.Side.Inward) < 0.5f)
            {
                continue;
            }

            if (gate.HasDoor)
            {
                DoorState door = Door(gate.DoorId);
                if (!door.Passable)
                {
                    if (door.Barricade > 0)
                    {
                        if (blockedNoticeTimer <= 0f)
                        {
                            blockedNoticeTimer = 1.5f;
                            Notice("The door is barricaded. Press E to open it");
                        }

                        return;
                    }

                    RequestDoor(gate.DoorId, DoorAction.Open);
                }
            }

            UseGate(gate);
            return;
        }
    }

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

            Hud.SetLocation(zone.Name);
        });
    }

    private Interaction? GateInteraction(GateInfo gate)
    {
        if (gate.Kind == GateKind.ManorGate)
        {
            if (Manor.GateBroken && Local.Bag.CountOf("planks") >= 4)
            {
                return new Interaction { Prompt = "R  Repair gate (4 planks)", Primary = RepairGate, Secondary = RepairGate };
            }

            return null;
        }

        if (!gate.HasDoor)
        {
            return null;
        }

        DoorState door = Door(gate.DoorId);
        int doorId = gate.DoorId;
        string name = gate.Kind is GateKind.FrontDoor or GateKind.HouseDoor && gate.BuildingId >= 0 && !City.Zones[gate.ZoneId].IsRoom ? City.Buildings[gate.BuildingId].Name : "door";
        string? second = null;
        Action? secondAction = null;
        if (door.Broken)
        {
            if (Local.Bag.CountOf("planks") >= 3)
            {
                second = "R  Repair door (3 planks)";
                secondAction = () => SpendPlanks(doorId, 3, DoorAction.Repair);
            }

            return new Interaction { Prompt = "The door is broken", Primary = () => { }, SecondaryPrompt = second, Secondary = secondAction };
        }

        if (door.Barricade < DoorState.MaxBarricade && Local.Bag.CountOf("planks") >= 2)
        {
            second = $"R  Barricade door (2 planks) [{door.Barricade}/{DoorState.MaxBarricade}]";
            secondAction = () => SpendPlanks(doorId, 2, DoorAction.Barricade);
        }

        string prompt = door.Open ? "E  Close door" : $"E  Open {(name.Length > 0 ? name : "door")}";
        return new Interaction
        {
            Prompt = prompt,
            Primary = () =>
            {
                RequestDoor(doorId, door.Open ? DoorAction.Close : DoorAction.Open);
                PlaySound("door", Local.Position, Local.Zone);
            },
            SecondaryPrompt = second,
            Secondary = secondAction,
        };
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
            door.Open = true;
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

    private void HostDoorAction(int doorId, DoorAction action)
    {
        DoorState door = Door(doorId);
        switch (action)
        {
            case DoorAction.Open:
                door.Open = true;
                break;
            case DoorAction.Close:
                door.Open = false;
                break;
            case DoorAction.Barricade:
                door.Open = false;
                door.AddBarricade();
                break;
            case DoorAction.Repair:
                door.Open = false;
                door.Repair();
                break;
        }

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
        if (zone.IsRoom)
        {
            zombie.HomeBuilding = -1;
        }
    }

    /// <summary>Returns where the spawns of zombies chasing someone in a zone should be centred: a street zone and a point in it.</summary>
    private (int Street, Vector2 Point) SpawnAnchor(PlayerActor player)
    {
        ZoneInfo zone = City.Zones[player.Zone];
        if (zone.Kind == ZoneKind.Street)
        {
            return (zone.Id, player.Position);
        }

        if (zone.IsRoom && !City.Buildings[zone.BuildingId].IsManor)
        {
            BuildingInfo building = City.Buildings[zone.BuildingId];
            return (building.Street, new Vector2(building.DoorX, CityMap.LaneY));
        }

        return (City.Manor.StreetZone, new Vector2(City.Manor.StreetGateX, CityMap.LaneY));
    }

    private GateInfo? ShelterGate(ZoneInfo zone)
    {
        if (zone.Kind == ZoneKind.Yard)
        {
            return City.Gates[City.Manor.HouseGate];
        }

        if (zone.Kind != ZoneKind.Street)
        {
            return null;
        }

        IEnumerable<GateInfo> candidates = zone.Gates.Where(g => g.Kind == GateKind.FrontDoor || (g.Kind == GateKind.ManorGate && Manor.Reached));
        return candidates.OrderBy(g => Math.Abs(g.Position - Local.Position.X)).FirstOrDefault();
    }

    private void UpdateGuides()
    {
        ZoneInfo zone = City.Zones[Local.Zone];
        if (Phase is DirectorPhase.Warning or DirectorPhase.Horde)
        {
            GateInfo? shelter = ShelterGate(zone);
            if (shelter != null)
            {
                Hud.SetGuide(zone.Standing(shelter) - Local.Position, "SHELTER");
                return;
            }

            if (zone.IsRoom)
            {
                Hud.SetGuide(null, string.Empty);
                return;
            }
        }

        if (!Manor.Reached)
        {
            GateInfo? next = City.NextGate(zone.Id, City.Manor.YardZone);
            if (next != null)
            {
                Hud.SetGuide(zone.Standing(next) - Local.Position, "MANOR");
                return;
            }
        }

        Hud.SetGuide(null, string.Empty);
    }
}
