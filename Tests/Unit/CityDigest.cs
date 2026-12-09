namespace Markwardt.ZombieSurvival;

/// <summary>Writes everything a generated city is made of (zones, gates, buildings, rooms with their props, street props, set pieces, containers, windows, sources, encounters) into one text, so a change of the generator that must not change its output can be checked with one hash.</summary>
public static class CityDigest
{
    /// <summary>Returns the SHA-256 of the whole digest of a city, in hex.</summary>
    public static string Hash(CityMap city)
        => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Text(city))));

    /// <summary>Returns the SHA-256 of the digest of any object graph.</summary>
    public static string HashOf(object value)
    {
        System.Text.StringBuilder builder = new();
        Value(builder, value, new HashSet<object>(ReferenceEqualityComparer.Instance), 0);
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(builder.ToString())));
    }

    /// <summary>Returns the digest text of a city.</summary>
    public static string Text(CityMap city)
    {
        System.Text.StringBuilder builder = new();
        HashSet<object> seen = new(ReferenceEqualityComparer.Instance);
        Write(builder, "zones", city.Zones, seen, 0);
        Write(builder, "gates", city.Gates, seen, 0);
        Write(builder, "buildings", city.Buildings, seen, 0);
        Write(builder, "manor", city.Manor, seen, 0);
        Write(builder, "districts", city.Districts, seen, 0);
        Write(builder, "sources", city.Sources.OrderBy(s => (int)s.Key).ToList(), seen, 0);
        Write(builder, "doorways", city.DoorwaysById.OrderBy(d => d.Key).Select(d => (d.Key, d.Value.Zone.Id, d.Value.Doorway)).ToList(), seen, 0);
        Write(builder, "planned", city.PlannedEncounters, seen, 0);
        Write(builder, "encounters", EncounterPlanner.Plan(city), seen, 0);
        builder.Append("fallbacks=").Append(city.CoverageFallbacks);
        return builder.ToString();
    }

    private static void Write(System.Text.StringBuilder builder, string name, object? value, HashSet<object> seen, int depth)
    {
        builder.Append(name).Append('=');
        Value(builder, value, seen, depth);
        builder.Append('\n');
    }

    private static void Value(System.Text.StringBuilder builder, object? value, HashSet<object> seen, int depth)
    {
        switch (value)
        {
            case null:
                builder.Append("null");
                return;
            case string text:
                builder.Append('"').Append(text).Append('"');
                return;
            case float number:
                builder.Append(number.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
                return;
            case double number:
                builder.Append(number.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
                return;
            case Vector2 point:
                builder.Append('(').Append(point.X.ToString("R", System.Globalization.CultureInfo.InvariantCulture)).Append(',').Append(point.Y.ToString("R", System.Globalization.CultureInfo.InvariantCulture)).Append(')');
                return;
            case Rect2 rect:
                builder.Append('[');
                Value(builder, rect.Position, seen, depth);
                Value(builder, rect.Size, seen, depth);
                builder.Append(']');
                return;
            case PropDef def:
                builder.Append("def:").Append(def.Id);
                return;
            case Delegate:
                builder.Append("fn");
                return;
        }

        Type type = value.GetType();
        if (type.IsPrimitive || type.IsEnum || value is IFormattable && type.Namespace == "System")
        {
            builder.Append(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture));
            return;
        }

        if (type.Namespace?.StartsWith("Godot", StringComparison.Ordinal) == true)
        {
            builder.Append(value);
            return;
        }

        if (!type.IsValueType && !seen.Add(value))
        {
            builder.Append("<ref ").Append(type.Name).Append('>');
            return;
        }

        if (value is System.Collections.IDictionary dictionary)
        {
            builder.Append('{');
            foreach (System.Collections.DictionaryEntry entry in dictionary)
            {
                Value(builder, entry.Key, seen, depth + 1);
                builder.Append(':');
                Value(builder, entry.Value, seen, depth + 1);
                builder.Append(';');
            }

            builder.Append('}');
            return;
        }

        if (value is System.Collections.IEnumerable list)
        {
            builder.Append('[');
            foreach (object? item in list)
            {
                Value(builder, item, seen, depth + 1);
                builder.Append(';');
            }

            builder.Append(']');
            return;
        }

        builder.Append(type.Name).Append('{');
        foreach (System.Reflection.PropertyInfo property in type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Where(p => p.GetIndexParameters().Length == 0 && p.CanRead).OrderBy(p => p.Name, StringComparer.Ordinal))
        {
            builder.Append(property.Name).Append('=');
            object? inner;
            try
            {
                inner = property.GetValue(value);
            }
            catch (System.Reflection.TargetInvocationException)
            {
                inner = "throws";
            }

            Value(builder, inner, seen, depth + 1);
            builder.Append(',');
        }

        foreach (System.Reflection.FieldInfo field in type.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).OrderBy(f => f.Name, StringComparer.Ordinal))
        {
            builder.Append(field.Name).Append('=');
            Value(builder, field.GetValue(value), seen, depth + 1);
            builder.Append(',');
        }

        builder.Append('}');
    }
}
