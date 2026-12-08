namespace Markwardt.ZombieSurvival;

/// <summary>The hand written notes hidden in containers across the city. A note is an item with its own id, <c>note01</c> to <c>note60</c>.</summary>
public static class NoteCatalog
{
    private static readonly string prefix = "note";

    private static readonly List<NoteDef> notes = NoteTexts.All.Select((n, i) => new NoteDef(i, IdOf(i), n.Title, n.Text, n.Kind)).ToList();

    /// <summary>Gets every note, in index order.</summary>
    public static IReadOnlyList<NoteDef> All => notes;

    /// <summary>Gets the number of notes.</summary>
    public static int Count => notes.Count;

    /// <summary>Returns the item id of a note by index.</summary>
    public static string IdOf(int index)
        => $"{prefix}{index + 1:00}";

    /// <summary>Returns whether an item id is one of the notes.</summary>
    public static bool IsNote(string id)
        => IndexOf(id) >= 0;

    /// <summary>Returns the index of a note item id, or minus one for anything else.</summary>
    public static int IndexOf(string id)
        => id.Length >= prefix.Length + 2 && id.Length <= prefix.Length + 3 && id.StartsWith(prefix, StringComparison.Ordinal) && int.TryParse(id.AsSpan(prefix.Length), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int number) && number >= 1 && number <= notes.Count ? number - 1 : -1;

    /// <summary>Returns the note with an index.</summary>
    public static NoteDef Get(int index)
        => notes[index];

    /// <summary>Returns the chance that a searched container also holds a note. Paper places hold the most; the chance stays small.</summary>
    public static float Chance(ContainerKind kind, BuildingType building)
    {
        float chance = kind switch
        {
            ContainerKind.Safe => 0.12f,
            ContainerKind.Bookcase => 0.1f,
            ContainerKind.Desk => 0.07f,
            ContainerKind.Drawers or ContainerKind.Lab => 0.06f,
            ContainerKind.Cabinet or ContainerKind.Wardrobe or ContainerKind.Locker or ContainerKind.Medical => 0.04f,
            ContainerKind.Counter or ContainerKind.Register or ContainerKind.Trunk => 0.03f,
            ContainerKind.None => 0f,
            _ => 0.02f,
        };
        float place = BuildingTypes.InteriorOf(building) switch
        {
            BuildingType.Library or BuildingType.Office or BuildingType.School or BuildingType.Church => 1.6f,
            BuildingType.Bank or BuildingType.PoliceStation => 1.3f,
            _ => 1f,
        };
        return Math.Min(0.2f, chance * place);
    }

    /// <summary>Returns the index of a note for a container: random, but the lowest unread one when the player already knows the one rolled.</summary>
    public static int Fresh(int rolled, NoteBook book)
    {
        for (int step = 0; step < notes.Count; step++)
        {
            int index = (rolled + step) % notes.Count;
            if (!book.Has(index))
            {
                return index;
            }
        }

        return rolled;
    }
}
