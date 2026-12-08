namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>
    /// The fourth round pools, keyed like <see cref="varietyPools"/>. A room draws a mood from its own seed (tidy, lived in or ransacked) that scales how much of the pool it takes, and the ruin of the building adds stains,
    /// mould, blood and scuffs to the walls and the floor, so two rooms of one type no longer share a look.
    /// </summary>
    private static readonly Dictionary<string, VarietyPool> fourthPools = new()
    {
        ["Living"] = Pool("kids_table rocking_horse potted_palm sewing_table folding_screen", "wall_pennants wall_water_stain", "", "play_mat floor_scuffs"),
        ["Kitchen"] = Pool("wine_rack butcher_block ice_machine", "wall_jars meat_hooks wall_water_stain", "", "floor_scuffs"),
        ["Bedroom"] = Pool("kids_table rocking_horse toy_kitchen sewing_table folding_screen", "wall_pennants wall_water_stain wall_mold", "", "play_mat floor_scuffs"),
        ["Bathroom"] = Pool("toilet_stalls cleaning_cart", "wall_mold wall_water_stain", "", "floor_scuffs"),
        ["Office"] = Pool("copier_machine potted_palm coat_rail", "fire_hose_cabinet wall_bullet_holes wall_water_stain", "", "floor_scuffs shell_casings"),
        ["Shop"] = Pool("cleaning_cart coat_rail", "wall_bullet_holes wall_pennants wall_jars", "", "floor_scuffs"),
        ["Dining"] = Pool("wine_rack potted_palm coat_rail kids_table", "wall_pennants wall_jars", "", "floor_scuffs"),
        ["Storage"] = Pool("weight_bench cleaning_cart wine_rack", "fire_hose_cabinet wall_mold wall_graffiti_tag meat_hooks", "", "floor_scuffs"),
        ["Medical"] = Pool("vital_monitor bedside_curtain lab_hood folding_screen cleaning_cart ice_machine", "wall_jars fire_hose_cabinet", "", "floor_scuffs"),
        ["Classroom"] = Pool("lectern kids_table rocking_horse toy_kitchen copier_machine coat_rail", "wall_pennants fire_hose_cabinet", "", "play_mat floor_scuffs"),
        ["Sanctuary"] = Pool("lectern potted_palm coat_rail", "wall_water_stain", "", "floor_scuffs"),
        ["Cell"] = Pool("cell_toilet weight_bench", "wall_graffiti_tag wall_mold wall_bullet_holes", "", "floor_scuffs"),
        ["Lobby"] = Pool("copier_machine potted_palm coat_rail cleaning_cart ice_machine", "fire_hose_cabinet wall_bullet_holes wall_pennants", "", "floor_scuffs shell_casings"),
        ["Workshop"] = Pool("weight_bench lab_hood cleaning_cart sewing_table", "wall_graffiti_tag fire_hose_cabinet", "", "floor_scuffs"),
        ["Laundry"] = Pool("cleaning_cart sewing_table", "wall_mold wall_water_stain", "", "floor_scuffs"),
        ["Library"] = Pool("copier_machine potted_palm lectern", "wall_water_stain wall_pennants", "", "floor_scuffs"),
        ["Bar"] = Pool("ice_machine wine_rack coat_rail potted_palm", "wall_pennants wall_graffiti_tag wall_bullet_holes", "", "floor_scuffs shell_casings"),
        ["Garage"] = Pool("weight_bench cleaning_cart", "wall_graffiti_tag fire_hose_cabinet wall_mold", "", "floor_scuffs"),
        ["Hall"] = Pool("toilet_stalls lectern coat_rail potted_palm cleaning_cart weight_bench", "fire_hose_cabinet wall_graffiti_tag wall_pennants", "", "floor_scuffs shell_casings"),
        ["Vault"] = Pool("cleaning_cart", "wall_bullet_holes", "", "floor_scuffs shell_casings"),

        ["Bakery:Kitchen"] = Pool("bakery_oven bakery_oven butcher_block", "wall_jars wall_water_stain", "", "floor_scuffs"),
        ["Bakery:Shop"] = Pool("bakery_oven deli_case", "wall_jars wall_pennants", "", "floor_scuffs"),
        ["CornerShop:Shop"] = Pool("deli_case ice_machine coat_rail", "wall_pennants wall_jars", "", "floor_scuffs"),
        ["Supermarket:Shop"] = Pool("deli_case butcher_block cleaning_cart", "meat_hooks wall_jars", "", "floor_scuffs"),
        ["Pharmacy:Shop"] = Pool("pharmacy_counter pharmacy_counter lab_hood", "wall_jars fire_hose_cabinet", "", "floor_scuffs"),
        ["Diner:Kitchen"] = Pool("butcher_block ice_machine wine_rack", "meat_hooks wall_jars", "", "floor_scuffs"),
        ["Clinic:Medical"] = Pool("vital_monitor bedside_curtain folding_screen", "wall_jars wall_blood_spray", "", "floor_scuffs"),
        ["Hospital:Medical"] = Pool("vital_monitor bedside_curtain bedside_curtain lab_hood", "wall_jars fire_hose_cabinet", "", "floor_scuffs"),
        ["School:Classroom"] = Pool("lectern kids_table kids_table copier_machine", "wall_pennants fire_hose_cabinet", "", "play_mat floor_scuffs"),
        ["School:Hall"] = Pool("lockers lockers coat_rail", "wall_pennants fire_hose_cabinet wall_graffiti_tag", "", "floor_scuffs"),
        ["Church:Sanctuary"] = Pool("lectern potted_palm", "wall_water_stain", "", "floor_scuffs"),
        ["Hotel:Lobby"] = Pool("potted_palm coat_rail copier_machine", "fire_hose_cabinet wall_pennants", "", "floor_scuffs"),
        ["Hotel:Bedroom"] = Pool("folding_screen potted_palm", "wall_water_stain", "", "floor_scuffs"),
        ["PoliceStation:Cell"] = Pool("cell_toilet cell_toilet", "wall_graffiti_tag wall_bullet_holes", "", "floor_scuffs"),
        ["PoliceStation:Office"] = Pool("copier_machine coat_rail weight_bench", "wall_bullet_holes fire_hose_cabinet", "", "floor_scuffs shell_casings"),
        ["Laundromat:Laundry"] = Pool("cleaning_cart sewing_table", "wall_mold wall_graffiti_tag", "", "floor_scuffs"),
        ["Warehouse:Storage"] = Pool("weight_bench cleaning_cart", "fire_hose_cabinet wall_graffiti_tag", "", "floor_scuffs"),
        ["Library:Library"] = Pool("copier_machine lectern potted_palm", "wall_water_stain", "", "floor_scuffs"),
        ["Bank:Lobby"] = Pool("copier_machine potted_palm coat_rail", "wall_bullet_holes fire_hose_cabinet", "", "floor_scuffs shell_casings"),
        ["Theater:Bar"] = Pool("ice_machine coat_rail wine_rack", "wall_pennants wall_graffiti_tag", "", "floor_scuffs"),
    };

    private static readonly string[] ruinWalls = ["wall_water_stain", "wall_mold", "wall_blood_spray", "wall_bullet_holes"];

    private static readonly string[] ruinFlats = ["floor_scuffs", "drag_marks", "floor_ash", "shell_casings"];

    /// <summary>Returns every prop id the fourth round pools and ruin decals use, so tests can check they exist.</summary>
    public static IEnumerable<string> FourthLayoutIds()
        => fourthPools.Values.SelectMany(p => p.Heavy.Concat(p.Wall).Concat(p.Flat)).Concat(ruinWalls).Concat(ruinFlats).Distinct();

    /// <summary>Returns the pool keys of the fourth round with the room type each is for, so tests can check each prop belongs in its room.</summary>
    public static IEnumerable<(string Key, RoomType Room, string[] Props)> FourthPoolRooms()
    {
        foreach ((string key, VarietyPool pool) in fourthPools)
        {
            string room = key[(key.IndexOf(':', StringComparison.Ordinal) + 1)..];
            yield return (key, Enum.Parse<RoomType>(room), [.. pool.Heavy, .. pool.Wall, .. pool.Flat]);
        }
    }

    // Adds a mood dependent share of fourth round furniture, wall dressing that follows the ruin of the building, and floor litter, from its own seeded random after every other piece of the room.
    private void FourthDress(Plan p)
    {
        if (!fourthPools.TryGetValue($"{building.Type}:{p.Section.Type}", out VarietyPool? pool) && !fourthPools.TryGetValue(p.Section.Type.ToString(), out pool))
        {
            return;
        }

        SeededRandom main = random;
        random = SeededRandom.From(building.Seed, 16, p.Section.Seed);
        try
        {
            // 0 tidy, 1 lived in, 2 ransacked.
            int mood = random.Int(0, 2);
            int ruin = building.Ruin;
            int heavy = (mood == 0 ? 0 : random.Int(0, 1)) + (random.Chance(0.55f) ? 1 : 0) + (p.Bonus / 2);
            for (int i = 0; i < heavy; i++)
            {
                PlaceVariety(p, random.Pick(pool.Heavy));
            }

            if (p.Section.Row != 0)
            {
                return;
            }

            int walls = random.Int(0, 1) + (p.WidthBonus / 2) + (mood == 2 ? 1 : 0);
            for (int i = 0; i < walls; i++)
            {
                PlaceDecal(p, random.Pick(pool.Wall));
            }

            if (ruin >= 2)
            {
                int stains = random.Int(1, 1 + ruin) + (p.WidthBonus / 2);
                for (int i = 0; i < stains; i++)
                {
                    PlaceDecal(p, random.Pick(ruinWalls.Take(ruin >= 3 ? 4 : 3).ToArray()));
                }
            }

            int flats = random.Int(0, 1) + (mood == 2 ? 1 : 0) + (ruin >= 1 ? 1 : 0);
            for (int i = 0; i < flats; i++)
            {
                string id = ruin >= 2 && random.Chance(0.5f) ? random.Pick(ruinFlats) : random.Pick(pool.Flat);
                if (PropCatalog.TryGet(id, out PropDef? flat))
                {
                    float x = Math.Clamp(AnchorX(p, "x"), p.Section.X0 + 30f + (flat.Width / 2f), Math.Max(p.Section.X0 + 31f + (flat.Width / 2f), p.Section.X1 - 30f - (flat.Width / 2f)));
                    AddProp(p.Room, flat, x, p.LowY + random.Range(6f, Math.Max(7f, p.HighY - p.LowY - 4f)), random.Chance(0.5f));
                }
            }
        }
        finally
        {
            random = main;
        }
    }

    private void PlaceDecal(Plan p, string id)
    {
        if (PropCatalog.TryGet(id, out PropDef? def) && def.Placement == PropPlacement.Wall)
        {
            PlaceWallAt(p, def, AnchorX(p, "x"));
        }
    }
}
