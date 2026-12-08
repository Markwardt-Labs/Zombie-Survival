namespace Markwardt.ZombieSurvival;

/// <summary>Names one location: its kind and a number that depends on the kind (the source, the specialist, the special place, the encounter, nothing for the base, the building of an outpost or the id of a node).</summary>
/// <param name="Kind">What kind of location it is.</param>
/// <param name="Value">The number within the kind.</param>
public readonly record struct LocationId(LocationKind Kind, int Value)
{
    /// <summary>Gets the text form that is saved, such as <c>Source:Food</c> or <c>Place:12</c>.</summary>
    public string Key => Kind == LocationKind.Source ? $"Source:{(SourceKind)Value}" : Kind == LocationKind.Specialist ? $"Specialist:{(Specialist)Value}" : $"{Kind}:{Value}";

    /// <summary>Returns the id of a source.</summary>
    public static LocationId Of(SourceKind source)
        => new(LocationKind.Source, (int)source);

    /// <summary>Returns the id of a specialist.</summary>
    public static LocationId Of(Specialist specialist)
        => new(LocationKind.Specialist, (int)specialist);

    /// <summary>Returns the id of a special place.</summary>
    public static LocationId OfPlace(int location)
        => new(LocationKind.Place, location);

    /// <summary>Returns the id of a survivor in hiding, given the encounter id.</summary>
    public static LocationId OfSurvivor(int encounter)
        => new(LocationKind.Survivor, encounter);

    /// <summary>Returns the id of the base.</summary>
    public static LocationId BaseId { get; } = new(LocationKind.Base, 0);

    /// <summary>Reads a saved text form. Returns false for anything that is not one.</summary>
    public static bool TryParse(string? text, out LocationId id)
    {
        id = default;
        int cut = text?.IndexOf(':') ?? -1;
        if (text == null || cut <= 0 || !Enum.TryParse(text[..cut], out LocationKind kind))
        {
            return false;
        }

        string rest = text[(cut + 1)..];
        if (kind == LocationKind.Source && Enum.TryParse(rest, out SourceKind source))
        {
            id = Of(source);
            return true;
        }

        if (kind == LocationKind.Specialist && Enum.TryParse(rest, out Specialist specialist))
        {
            id = Of(specialist);
            return true;
        }

        if (kind is not (LocationKind.Source or LocationKind.Specialist) && int.TryParse(rest, out int value))
        {
            id = new LocationId(kind, value);
            return true;
        }

        return false;
    }
}
