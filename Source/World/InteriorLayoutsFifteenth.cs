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
                PropDef piece = random.Pick(fitting);
                if (piece.WallHeight > 0 && !piece.Blocks)
                {
                    if (!PlaceWallAt(p, piece, AnchorX(p, "x")))
                    {
                        PlaceInWallGap(p, piece);
                    }
                }
                else
                {
                    PlaceUnlisted(p, piece);
                }
            }
        }
        finally
        {
            random = main;
        }
    }

    // A wall piece that found the wall crowded by the generous spacing of the older passes goes into the first gap that is wide enough: as far from doors and windows as before, and clear by the real widths of what hangs on the wall or stands tall against it. It draws nothing.
    private void PlaceInWallGap(Plan p, PropDef def)
    {
        float half = def.Width / 2f;
        List<float> openings = [.. p.Room.Gates.Where(g => g.Side == GateSide.North).Select(g => g.Position), .. p.Room.Windows.Where(w => w.Side == GateSide.North).Select(w => w.Position), .. p.Room.Doorways.Where(d => !d.Horizontal).Select(d => d.X)];
        List<PlacedProp> against = [.. p.Room.Props.Where(o => o.FootY < p.BackBase + 40f && (o.Def.WallHeight > 0 || o.Def.Height + 4 > def.WallHeight))];
        for (float x = p.Section.X0 + 38f + half; x <= p.Section.X1 - 38f - half; x += 4f)
        {
            if (openings.Any(t => Math.Abs(t - x) < half + 30f) || against.Any(o => Math.Abs(o.X - x) < half + (o.Def.Width / 2f) + 4f))
            {
                continue;
            }

            p.Taken.Add(x);
            AddProp(p.Room, def, x, ZoneInfo.FloorTop, false);
            return;
        }
    }
}
