namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    private static readonly RoomType[] fifteenthThin = [RoomType.Vault, RoomType.Bathroom, RoomType.Laundry, RoomType.Sanctuary, RoomType.Cell, RoomType.Library, RoomType.Living];

    /// <summary>Returns the room types the round fifteen props are most likely to dress, the ones that had the fewest distinct props before.</summary>
    public static IReadOnlyList<RoomType> FifteenthThinRooms => fifteenthThin;

    // One round fifteen piece for the room types that had the fewest distinct props, from a stream of its own after every other piece of the room, so the searchable furniture and everything placed earlier stay as they were.
    private void FifteenthDress(Plan p)
    {
        if (p.Section.Row != 0)
        {
            return;
        }

        PropDef[] fitting = [.. PropCatalog.FifteenthIds.Select(id => PropCatalog.Get(id)).Where(d => d.Rooms.Contains(p.Section.Type))];
        if (fitting.Length == 0)
        {
            return;
        }

        SeededRandom main = random;
        random = SeededRandom.From(building.Seed, 27, p.Section.Seed);
        try
        {
            if (random.Chance(fifteenthThin.Contains(p.Section.Type) ? 0.5f : 0.15f))
            {
                PlaceUnlisted(p, random.Pick(fitting));
            }
        }
        finally
        {
            random = main;
        }
    }
}
