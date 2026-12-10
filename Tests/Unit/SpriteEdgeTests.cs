namespace Markwardt.ZombieSurvival;

/// <summary>Sprites are finished pictures: a street prop closes its outline where it reaches the edge of its sprite, and nothing painted hangs in the air above a prop.</summary>
public class SpriteEdgeTests(Node testScene) : TestClass(testScene)
{
    // Wires, leaves, litter, smoke and things hung from above are meant to leave air under them.
    private static readonly HashSet<string> loose = ["fence_chain", "smoke_plume", "roof_cables", "tank_trap", "tunnel_graffiti", "glass_shards", "paper_litter", "leaf_drift", "rubble_scatter", "planter_trees", "rose_trellis", "drip_pipe", "station_poster", "coat_rack", "kitchen_island", "radiator", "welding_cart", "tire_rack", "forklift", "overturned_chair", "steel_stock", "pipe_rack", "stamping_press", "key_cutting_bench"];

    private static bool Bright(Color color)
        => color.A >= 0.6f && color.Luminance > 0.35f;

    private static bool HasBrightEdge(PixelCanvas canvas)
    {
        for (int y = 0; y < canvas.Height; y++)
        {
            if (Bright(canvas.Get(0, y)) || Bright(canvas.Get(canvas.Width - 1, y)))
            {
                return true;
            }
        }

        for (int x = 0; x < canvas.Width; x++)
        {
            if (Bright(canvas.Get(x, 0)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Returns whether a group of at least eight painted pixels touches nothing that reaches the foot of the sprite.</summary>
    private static bool HasFloatingPart(PixelCanvas canvas)
    {
        bool[,] seen = new bool[canvas.Width, canvas.Height];
        Stack<Vector2I> open = new();
        for (int startY = 0; startY < canvas.Height; startY++)
        {
            for (int startX = 0; startX < canvas.Width; startX++)
            {
                if (seen[startX, startY] || canvas.Get(startX, startY).A < 0.5f)
                {
                    continue;
                }

                seen[startX, startY] = true;
                open.Push(new Vector2I(startX, startY));
                int count = 0;
                int lowest = startY;
                while (open.Count > 0)
                {
                    Vector2I at = open.Pop();
                    count++;
                    lowest = Math.Max(lowest, at.Y);
                    for (int y = Math.Max(0, at.Y - 1); y <= Math.Min(canvas.Height - 1, at.Y + 1); y++)
                    {
                        for (int x = Math.Max(0, at.X - 1); x <= Math.Min(canvas.Width - 1, at.X + 1); x++)
                        {
                            if (!seen[x, y] && canvas.Get(x, y).A >= 0.5f)
                            {
                                seen[x, y] = true;
                                open.Push(new Vector2I(x, y));
                            }
                        }
                    }
                }

                if (count >= 8 && lowest < canvas.Height - 4)
                {
                    return true;
                }
            }
        }

        return false;
    }

    [Test]
    public void StreetPropsCloseTheirOutlineAtTheSpriteEdges()
    {
        List<string> open = [.. StreetPropCatalog.All
            .Where(d => StreetArt.HasPainter(d.Id) && StreetArt.ClosesEdges(d.Id))
            .Where(d => Enumerable.Range(0, 3).Any(look => HasBrightEdge(StreetArt.Prop(d.Id, look))))
            .Select(d => d.Id)];

        open.Count.ShouldBe(0, string.Join(", ", open));
    }

    [Test]
    public void StandingPropsHaveNoPartHangingInTheAir()
    {
        IEnumerable<string> street = StreetPropCatalog.All
            .Where(d => StreetArt.HasPainter(d.Id) && !loose.Contains(d.Id) && HasFloatingPart(StreetArt.Prop(d.Id, 0)))
            .Select(d => d.Id);
        IEnumerable<string> room = PropCatalog.All
            .Where(p => p.Placement is PropPlacement.Back or PropPlacement.Floor && !p.Id.StartsWith("manor_", StringComparison.Ordinal))
            .Where(p => !loose.Contains(p.Id) && HasFloatingPart(InteriorArt.Prop(p.Id, 0)))
            .Select(p => p.Id);
        List<string> floating = [.. street, .. room];

        floating.Count.ShouldBe(0, string.Join(", ", floating));
    }
}
