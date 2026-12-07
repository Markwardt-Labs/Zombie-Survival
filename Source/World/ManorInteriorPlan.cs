namespace Markwardt.ZombieSurvival;

/// <summary>The hand designed floor plan of the manor.</summary>
public static class ManorInteriorPlan
{
    /// <summary>Builds the manor interior.</summary>
    public static InteriorLayout Build(BuildingInfo building)
    {
        SeededRandom random = SeededRandom.From(building.Seed, 6);
        float[] edges = [0, 380, 900, 1320, 1740, 2160, 2640];
        InteriorLayout layout = new() { Width = 2640, IsManor = true, DoorX = 190 };
        for (int i = 0; i < 6; i++)
        {
            layout.Rooms.Add(new RoomInfo { Type = RoomType.Manor, X0 = edges[i], X1 = edges[i + 1], Seed = random.Int(1, 100000) });
            if (i < 5)
            {
                layout.Partitions.Add(new PartitionInfo { X = edges[i + 1], GapStart = 22, GapEnd = 92 });
                layout.AddBlocker(new Rect2(edges[i + 1] - 5, InteriorLayout.FloorTop, 10, 22));
                layout.AddBlocker(new Rect2(edges[i + 1] - 5, InteriorLayout.FloorTop + 92, 10, InteriorLayout.FloorDepth - 92));
            }
        }

        void Add(string id, float x, float footY, ManorSpecial special = ManorSpecial.None, bool flip = false)
        {
            PropDef def = PropCatalog.Get(id);
            layout.Props.Add(new PlacedProp { Def = def, Index = layout.Props.Count, X = x, FootY = footY, Seed = random.Int(1, 100000), Flip = flip, Special = (int)special });
            if (def.Blocks)
            {
                layout.AddBlocker(new Rect2(x - (def.Width * 0.46f), footY - def.FootDepth, def.Width * 0.92f, def.FootDepth));
            }
        }

        float wall = InteriorLayout.FloorTop;
        Add("rug", 190, wall + 70);
        Add("manor_clock", 70, wall + 10);
        Add("manor_armchair", 310, wall + 14, flip: true);
        Add("picture", 120, wall);
        Add("window", 260, wall);
        Add("manor_fireplace", 640, wall + 12);
        Add("manor_table", 650, wall + 66);
        Add("manor_armchair", 770, wall + 20, flip: true);
        Add("manor_chest", 440, wall + 10, ManorSpecial.Stash);
        Add("picture", 500, wall);
        Add("picture", 800, wall);
        Add("rug", 650, wall + 100);
        Add("manor_range", 990, wall + 14, ManorSpecial.Kitchen);
        Add("manor_cupboard", 1080, wall + 12);
        Add("manor_cupboard", 1180, wall + 12);
        Add("kitchen_table", 1130, wall + 76);
        Add("window", 960, wall);
        Add("manor_workbench", 1420, wall + 14, ManorSpecial.Workbench);
        Add("crate_stack", 1600, wall + 70);
        Add("window", 1560, wall);
        Add("manor_map", 1880, wall + 14, ManorSpecial.Ledger);
        Add("manor_bookcase", 1780, wall + 12);
        Add("manor_bookcase", 2040, wall + 12);
        Add("picture", 1960, wall);
        Add("manor_bed", 2260, wall + 18, ManorSpecial.Bed);
        Add("manor_bed", 2440, wall + 18, ManorSpecial.Bed, flip: true);
        Add("manor_armchair", 2360, wall + 80);
        Add("window", 2360, wall);
        Add("rug", 2350, wall + 100);
        return layout;
    }
}
