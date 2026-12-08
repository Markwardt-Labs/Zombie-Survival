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

    /// <summary>Returns whether anyone stands in or beside a doorway, so its door cannot be shut without trapping them.</summary>
    public bool DoorwayOccupied(int zone, Doorway doorway)
    {
        Rect2 area = doorway.Block.Grow(12f);
        foreach (PlayerActor player in Players.Values)
        {
            if (player.Zone == zone && !player.Dead && area.HasPoint(player.Position))
            {
                return true;
            }
        }

        foreach (ZombieActor zombie in ZombiesInZone(zone))
        {
            if (zombie.Targetable && area.HasPoint(zombie.Position))
            {
                return true;
            }
        }

        return false;
    }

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
        if (DoorPrompts.Doorway(door, Local.Bag.CountOf("planks"), DoorwayOccupied(Local.Zone, doorway), bracePrompt) is not { } prompt)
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
        PlaySound("door", Local.Position, Local.Zone);
        if (ambienceRandom.Range(0f, 1f) < 0.4f)
        {
            PlaySound(ambienceRandom.Range(0f, 1f) < 0.5f ? "creak_a" : "creak_b", Local.Position, Local.Zone, 0.5f);
        }
    }
}
