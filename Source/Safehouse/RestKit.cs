namespace Markwardt.ZombieSurvival;

/// <summary>One player's place to wake: the building of their safehouse bed, or <see cref="BedrollRules.RespawnMarker"/> for their bedroll.</summary>
/// <param name="Peer">The network id of the player.</param>
/// <param name="Building">The building, or the bedroll marker.</param>
public readonly record struct RestMark(int Peer, int Building);

/// <summary>The pure rules of the belongings a player keeps by the bed or bedroll where they will wake: where each player's things lie and how the marks travel.</summary>
public static class RestKitRules
{
    private static readonly Vector2[] bedOffsets = [new(42f, 3f), new(-42f, 3f), new(62f, 13f), new(-62f, 13f)];

    private static readonly Vector2[] rollOffsets = [new(30f, 2f)];

    /// <summary>Returns where the things of one of the players of a bed lie, from the foot of the bed: beside it on either side in turn, then further out.</summary>
    public static Vector2 BedOffset(int index)
        => bedOffsets[Math.Abs(index) % bedOffsets.Length];

    /// <summary>Returns where the things lie beside a bedroll.</summary>
    public static Vector2 BedrollOffset
        => rollOffsets[0];

    /// <summary>Returns the marks as pairs of peer and building, in the order of the peers, for the wire.</summary>
    public static int[] Encode(IEnumerable<RestMark> marks)
        => [.. marks.OrderBy(m => m.Peer).SelectMany(m => new[] { m.Peer, m.Building })];

    /// <summary>Reads the marks of the wire; an odd tail is dropped.</summary>
    public static List<RestMark> Decode(int[] data)
    {
        List<RestMark> marks = [];
        for (int i = 0; i + 1 < data.Length; i += 2)
        {
            marks.Add(new RestMark(data[i], data[i + 1]));
        }

        return marks;
    }
}

/// <summary>The belongings of one player set down where they sleep: a rucksack in the colour of their shirt, their boots, a framed photograph and a tin lantern.</summary>
public sealed partial class RestKit : Node2D
{
    public RestKit(int peer, int shirt)
    {
        Peer = peer;
        Shirt = shirt;
        Name = $"RestKit{peer}";
        Texture2D texture = RestKitArt.Texture(shirt);
        AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight() + 2f) });
    }

    /// <summary>Gets the player whose things these are.</summary>
    public int Peer { get; }

    /// <summary>Gets the shirt colour the rucksack is cut from.</summary>
    public int Shirt { get; }
}
