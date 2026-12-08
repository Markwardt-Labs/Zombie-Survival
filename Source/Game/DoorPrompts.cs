namespace Markwardt.ZombieSurvival;

/// <summary>What the main key does at a door.</summary>
public enum DoorPrimary
{
    /// <summary>Nothing: the main key does nothing and the first of the other keys is shown in its place.</summary>
    None,

    /// <summary>Opens a shut doorway door.</summary>
    Open,

    /// <summary>Closes an open doorway door.</summary>
    Close,

    /// <summary>Mends a broken door.</summary>
    Repair,

    /// <summary>Opens a gate door if it is shut and goes through it.</summary>
    Go,

    /// <summary>Only says why the door cannot be used.</summary>
    Refused,
}

/// <summary>What the second key does at a door.</summary>
public enum DoorExtra
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>Mends a broken door.</summary>
    Repair,

    /// <summary>Nails planks over a door.</summary>
    Barricade,
}

/// <summary>The words and icons of the keys at a door, worked out from the state of the door alone.</summary>
/// <param name="Prompt">The main prompt.</param>
/// <param name="Icon">The icon of the main prompt.</param>
/// <param name="Primary">What the main key does.</param>
/// <param name="Second">The other prompts, separated by four spaces, or null.</param>
/// <param name="SecondIcon">The icon of the second key.</param>
/// <param name="Extra">What the second key does.</param>
/// <param name="Removable">Whether the remove key does anything.</param>
public sealed record DoorPrompt(string Prompt, ActionIcon Icon, DoorPrimary Primary, string? Second, ActionIcon SecondIcon, DoorExtra Extra, bool Removable)
{
    /// <summary>Gets whether the main prompt only says why the door cannot be used.</summary>
    public bool Refused => Primary == DoorPrimary.Refused;
}

/// <summary>Works out the prompts of the doors between zones and of the doorways between rooms. Going through is the travel icon and opening or closing without going through is the open or close icon, so no two icons of one door are alike.</summary>
public static class DoorPrompts
{
    private static readonly string separator = "    ";

    /// <summary>Returns the prompts of a door between two zones. Its main key opens a shut door and goes through, so it shows the icon of going through; only a door that is barricaded or has furniture against it shows the open icon, because the main key bashes it open and stays.</summary>
    public static DoorPrompt Gate(DoorState door, string verb, ActionIcon travel, int planks, string? bracePrompt)
    {
        string? second = null;
        ActionIcon secondIcon = ActionIcon.Repair;
        DoorExtra extra = DoorExtra.None;
        if (door.Broken)
        {
            if (planks >= 3)
            {
                second = "R  Repair door (3 planks)";
                extra = DoorExtra.Repair;
            }
        }
        else if (!door.Open && door.Barricade < DoorState.MaxBarricade && planks >= 2)
        {
            second = BarricadePrompt(door);
            secondIcon = ActionIcon.Barricade;
            extra = DoorExtra.Barricade;
        }

        second = Join(DoorToggle.Prompt(door), second);
        second = Join(second, bracePrompt);
        bool removable = Removable(door);
        if (removable)
        {
            second = Join(second, RemovePrompt(door));
        }

        string prompt = door.Passable ? $"E  {verb}" : door.Braced ? "Blocked by furniture" : door.Barricade > 0 ? "E  Open barricaded door" : $"E  {verb}";
        ActionIcon icon = door.Passable || (door.Barricade == 0 && !door.Braced) ? travel : ActionIcon.Open;
        return new DoorPrompt(prompt, icon, !door.Passable && door.Braced ? DoorPrimary.Refused : DoorPrimary.Go, second, secondIcon, extra, removable);
    }

    /// <summary>Returns the prompts of a doorway between two rooms, or null when nothing can be done. Its main key opens or closes the door, so it shows the open or close icon; someone standing in or beside the gap makes closing refused, shown crossed out, rather than hidden.</summary>
    public static DoorPrompt? Doorway(DoorState door, int planks, bool occupied, string? bracePrompt)
    {
        string? prompt = null;
        DoorPrimary primary = DoorPrimary.None;
        ActionIcon icon = ActionIcon.Open;
        if (door.Broken)
        {
            if (planks >= 3)
            {
                icon = ActionIcon.Repair;
                prompt = "E  Repair door (3 planks)";
                primary = DoorPrimary.Repair;
            }
        }
        else if (door.Braced)
        {
            prompt = "Blocked by furniture";
            primary = DoorPrimary.Refused;
        }
        else if (!door.Open)
        {
            prompt = door.Barricade > 0 ? "E  Open barricaded door" : "E  Open door";
            primary = DoorPrimary.Open;
        }
        else if (!occupied)
        {
            icon = ActionIcon.Close;
            prompt = "E  Close door";
            primary = DoorPrimary.Close;
        }
        else
        {
            icon = ActionIcon.Close;
            prompt = "Someone is in the doorway";
            primary = DoorPrimary.Refused;
        }

        string? second = null;
        DoorExtra extra = DoorExtra.None;
        ActionIcon secondIcon = ActionIcon.Barricade;
        if (!door.Broken && !(door.Open && occupied) && door.Barricade < DoorState.MaxBarricade && planks >= 2)
        {
            second = BarricadePrompt(door);
            extra = DoorExtra.Barricade;
        }

        second = Join(second, bracePrompt);
        bool removable = Removable(door);
        if (removable)
        {
            second = Join(second, RemovePrompt(door));
        }

        if (prompt == null)
        {
            if (second == null)
            {
                return null;
            }

            string[] parts = second.Split(separator);
            prompt = parts[0];
            second = parts.Length > 1 ? string.Join(separator, parts.Skip(1)) : null;
            icon = ActionIcons.ForToken(prompt[0], secondIcon);
        }

        return new DoorPrompt(prompt, icon, primary, second, secondIcon, extra, removable);
    }

    private static bool Removable(DoorState door)
        => (door.Barricade > 0 || door.Braced) && !door.Broken;

    private static string BarricadePrompt(DoorState door)
        => $"R  Barricade door (2 planks) [{door.Barricade}/{DoorState.MaxBarricade}]";

    private static string RemovePrompt(DoorState door)
        => door.Braced ? "X  Pull the furniture away" : $"X  Remove barricade (+{GameWorld.BarricadeRefund} planks)";

    private static string? Join(string? first, string? next)
        => first == null ? next : next == null ? first : $"{first}{separator}{next}";
}
