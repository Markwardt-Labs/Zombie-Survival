namespace Markwardt.ZombieSurvival;

/// <summary>The text keys encounters are stored under in the searched set, so saves and late joiners carry them without any extra message.</summary>
public static class EncounterKeys
{
    /// <summary>Gets the prefix every encounter key starts with.</summary>
    public static readonly string Prefix = "enc:";

    /// <summary>Returns the key of an encounter.</summary>
    public static string Of(int zone, int index)
        => $"{Prefix}{zone}:{index}";

    /// <summary>Returns the key of one flag of an encounter; the flag <c>done</c> is the key of the encounter itself.</summary>
    public static string Flag(string key, string flag)
        => flag == "done" ? key : $"{key}:{flag}";

    /// <summary>Returns whether a searched set entry belongs to an encounter.</summary>
    public static bool IsEncounter(string key)
        => key.StartsWith(Prefix, StringComparison.Ordinal);

    /// <summary>Splits a key into the encounter key and its flag (done for the encounter's own key), or returns false when it is not an encounter key.</summary>
    public static bool TryParse(string key, out string encounter, out string flag)
    {
        encounter = string.Empty;
        flag = string.Empty;
        if (!IsEncounter(key))
        {
            return false;
        }

        string[] parts = key[Prefix.Length..].Split(':');
        if (parts.Length is < 2 or > 3 || !int.TryParse(parts[0], out _) || !int.TryParse(parts[1], out _))
        {
            return false;
        }

        encounter = $"{Prefix}{parts[0]}:{parts[1]}";
        flag = parts.Length == 3 ? parts[2] : "done";
        return true;
    }
}
