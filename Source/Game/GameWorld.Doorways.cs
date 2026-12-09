namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly float doorwayHealth = 70f;

    private static readonly float doorwayOpenShare = 0.55f;

    /// <summary>Returns whether the door of a doorway starts open: a seeded share of them, so a floor mixes open and shut doors.</summary>
    private bool StartsOpen(int doorId)
        => SeededRandom.From(Seed, 77, doorId).Chance(doorwayOpenShare);

    /// <summary>Returns the draw layer of something standing at a point of a zone. The door painted over a wall running front to back sits one layer up and covers the rows from its back post to a door height above its front post, so anyone from the back post to a door height in front of the front post is lifted above it and anyone behind it stays under.</summary>
    public int ActorLayer(int zone, Vector2 foot)
    {
        foreach (Doorway doorway in City.Zones[zone].Doorways)
        {
            if (doorway.Horizontal || Math.Abs(foot.X - doorway.X) >= DoorFace.Half + 14f)
            {
                continue;
            }

            if (foot.Y > doorway.Y - doorway.HalfWidth && foot.Y < doorway.Y + doorway.HalfWidth + DoorFace.DoorHeight)
            {
                return 2;
            }
        }

        return 0;
    }

    /// <summary>Moves everyone standing in the footprint of a doorway door that has just been shut to the face of the door they are nearer to (host only; <see cref="DoorPush"/>), players, party members, survivors, dogs, pets, hostiles and zombies alike. The one who shut it moves first and a nearer face is never taken from them: nobody is moved onto them. A peer's own player is moved by telling their game.</summary>
    private void PushFromDoorway(int doorId, PlayerActor? closer)
    {
        if (!IsHost || Door(doorId).Passable || City.DoorwayOf(doorId) is not { } found)
        {
            return;
        }

        ZoneInfo zone = found.Zone;
        Doorway doorway = found.Doorway;
        int tieSide = closer != null && closer.Zone == zone.Id && DoorPush.SideOf(doorway, closer.Position) != 0 ? -DoorPush.SideOf(doorway, closer.Position) : 1;
        Vector2? keepClear = null;
        bool Free(Vector2 spot)
            => zone.CanStandBody(spot) && (keepClear is not { } avoid || spot.DistanceTo(avoid) > 10f);

        int shoved = 0;
        void Move(Vector2 foot, Action<Vector2> set)
        {
            if (DoorPush.Inside(doorway, foot))
            {
                set(DoorPush.Destination(doorway, foot, Free, tieSide));
                shoved++;
                BroadcastFx(zone.Id, foot, FxKind.Dust);
            }
        }

        if (closer != null && closer.Zone == zone.Id && !closer.Dead)
        {
            MovePlayer(closer, zone.Id, Move);
            keepClear = closer.Position;
        }

        foreach (PlayerActor player in Players.Values)
        {
            if (player != closer && player.Zone == zone.Id && !player.Dead)
            {
                MovePlayer(player, zone.Id, Move);
            }
        }

        foreach (ZombieActor zombie in ZombiesInZone(zone.Id).ToList())
        {
            Move(zombie.Position, spot => zombie.Position = spot);
        }

        foreach (PartyActor member in PartyInZone(zone.Id).ToList())
        {
            Move(member.Position, spot => member.Position = spot);
        }

        foreach (SurvivorActor survivor in survivorActors.Values.Where(s => s.Zone == zone.Id))
        {
            Move(survivor.Position, spot => survivor.Position = spot);
        }

        foreach (HostileActor hostile in HostilesInZone(zone.Id).ToList())
        {
            Move(hostile.Position, spot => hostile.Position = spot);
        }

        foreach (DogActor dog in dogActors.Values.Concat(wildDogs.Values).Where(d => d.Zone == zone.Id))
        {
            Move(dog.Position, spot => dog.Position = spot);
        }

        foreach (PetActor pet in petActors.Values.Concat(wildPets.Values).Where(p => p.Zone == zone.Id))
        {
            Move(pet.Position, spot => pet.Position = spot);
        }

        // The door slams against whoever it shoves, with a puff of dust where they stood.
        if (shoved > 0)
        {
            BroadcastSound("thud", zone.Id, new Vector2(doorway.X, doorway.Y));
        }
    }

    private void MovePlayer(PlayerActor player, int zone, Action<Vector2, Action<Vector2>> move)
        => move(player.Position, spot =>
        {
            player.Position = spot;
            if (!player.IsLocal)
            {
                RpcId(player.PeerId, nameof(RpcShove), zone, spot);
            }
        });

    /// <summary>Returns the id of a shut door in a doorway that stands between a zombie and its goal and is right in front of the zombie, or minus one.</summary>
    public int ShutDoorBetween(int zone, Vector2 from, Vector2 goal)
    {
        foreach (Doorway doorway in City.Zones[zone].Doorways)
        {
            if (!Door(doorway.DoorId).Passable && doorway.Block.Grow(12f).HasPoint(from) && Across(doorway, from, goal))
            {
                float along = doorway.Horizontal ? from.X - doorway.X : from.Y - doorway.Y;
                if (Math.Abs(along) <= doorway.HalfWidth + 4f)
                {
                    return doorway.DoorId;
                }
            }
        }

        return -1;
    }

    private static bool Across(Doorway doorway, Vector2 from, Vector2 goal)
        => doorway.Horizontal
            ? Math.Sign(from.Y - doorway.Y) != Math.Sign(goal.Y - doorway.Y)
            : Math.Sign(from.X - doorway.X) != Math.Sign(goal.X - doorway.X);

    private Interaction? DoorwayInteraction(Doorway doorway)
    {
        int doorId = doorway.DoorId;
        DoorState door = Door(doorId);
        (string? bracePrompt, Action? brace) = BraceOption(doorId);
        if (DoorPrompts.Doorway(door, Local.Bag.CountOf("planks"), bracePrompt) is not { } prompt)
        {
            return null;
        }

        Action? toggle = prompt.Primary switch
        {
            DoorPrimary.Open => () => ToggleDoorway(doorId, DoorAction.Open),
            DoorPrimary.Close => () => ToggleDoorway(doorId, DoorAction.Close),
            _ => null,
        };
        return new Interaction
        {
            Prompt = prompt.Prompt,
            Icon = prompt.Icon,
            IsRefused = prompt.Refused,
            SecondaryIcon = prompt.SecondIcon,
            Anchor = ActionAnchor.ForDoorway(doorway),
            Primary = prompt.Primary == DoorPrimary.Repair ? () => SpendPlanks(doorId, 3, DoorAction.Repair) : toggle ?? (static () => { }),
            SecondaryPrompt = prompt.Second,
            Secondary = prompt.Extra == DoorExtra.Barricade ? () => SpendPlanks(doorId, 2, DoorAction.Barricade) : null,
            Toggle = toggle,
            Brace = brace,
            Remove = prompt.Removable ? () => RemoveDoorExtra(doorId) : null,
        };
    }

    private void ToggleDoorway(int doorId, DoorAction action)
    {
        if (InputBlocked || Local.Busy || searching)
        {
            return;
        }

        RequestDoor(doorId, action);
        PlaySound(action == DoorAction.Close ? "door_shut" : "door", Local.Position, Local.Zone);
        if (ambienceRandom.Range(0f, 1f) < 0.4f)
        {
            PlaySound(ambienceRandom.Range(0f, 1f) < 0.5f ? "creak_a" : "creak_b", Local.Position, Local.Zone, 0.5f);
        }
    }
}
