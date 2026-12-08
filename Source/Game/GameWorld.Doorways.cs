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
        bool occupied = DoorwayOccupied(Local.Zone, doorway);
        bool planks3 = Local.Bag.CountOf("planks") >= 3;
        string? prompt = null;
        Action action = static () => { };
        ActionIcon icon = ActionIcon.Open;
        bool refused = false;
        if (door.Broken)
        {
            if (planks3)
            {
                icon = ActionIcon.Repair;
                prompt = "E  Repair door (3 planks)";
                action = () => SpendPlanks(doorId, 3, DoorAction.Repair);
            }
        }
        else if (door.Braced)
        {
            prompt = "Blocked by furniture";
            refused = true;
        }
        else if (!door.Open)
        {
            prompt = door.Barricade > 0 ? "E  Open barricaded door" : "E  Open door";
            action = () => ToggleDoorway(doorId, DoorAction.Open);
        }
        else if (!occupied)
        {
            icon = ActionIcon.Close;
            prompt = "E  Close door";
            action = () => ToggleDoorway(doorId, DoorAction.Close);
        }

        string? second = null;
        Action? secondAction = null;
        ActionIcon secondIcon = ActionIcon.Barricade;
        if (!door.Broken && !occupied && door.Barricade < DoorState.MaxBarricade && Local.Bag.CountOf("planks") >= 2)
        {
            second = $"R  Barricade door (2 planks) [{door.Barricade}/{DoorState.MaxBarricade}]";
            secondAction = () => SpendPlanks(doorId, 2, DoorAction.Barricade);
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

        if (prompt == null)
        {
            if (second == null)
            {
                return null;
            }

            string[] parts = second.Split("    ");
            prompt = parts[0];
            second = parts.Length > 1 ? string.Join("    ", parts.Skip(1)) : null;
            icon = ActionIcons.ForToken(prompt[0], secondIcon);
        }

        return new Interaction
        {
            Prompt = prompt,
            Icon = icon,
            IsRefused = refused,
            SecondaryIcon = secondIcon,
            Anchor = ActionAnchor.ForDoorway(doorway),
            Primary = action,
            SecondaryPrompt = second,
            Secondary = secondAction,
            Brace = brace,
            Remove = removable ? () => RemoveDoorExtra(doorId) : null,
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
    }
}
