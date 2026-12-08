namespace Markwardt.ZombieSurvival;

public sealed partial class FoundEncounter
{
    /// <summary>Returns the eight kinds of the sixth round. Their loot is modest and never wire, fuel or planks, so the finds add no supply of what the campaign is paid with.</summary>
    public static IEnumerable<FoundEncounter> Sixth()
    {
        yield return new FoundEncounter(EncounterKind.ScrapperCart, "Scrapper's handcart", "cart_street", "barrels_st", 28, d => d switch { District.Industrial => 2.2f, District.Waterfront => 1.4f, District.Midtown => 0.9f, _ => 0.4f }, "Hold to sort through the handcart", 2.5f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("scrap", random.Int(3, 6)), ("gears", random.Int(1, 3))];
            if (random.Chance(0.25f))
            {
                found.Add(("boltcutters", 1));
            }

            return found;
        });
        yield return new FoundEncounter(EncounterKind.MedicBag, "Torn medic bag", "suitcase_st", "boxes_st", 22, d => d switch { District.Medical => 2.4f, District.Military or District.Midtown => 1.2f, _ => 0.5f }, "Hold to go through the torn bag", 2f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("bandage", random.Int(2, 5)), ("pressuredressing", 1)];
            if (random.Chance(0.2f))
            {
                found.Add(("medbag", 1));
            }
            else
            {
                found.Add(("yarrowpoultice", random.Int(1, 3)));
            }

            return found;
        });
        yield return new FoundEncounter(EncounterKind.DryingRack, "Drying rack", "awning_table", "barrels_st", 36, d => d switch { District.OldTown or District.Waterfront => 1.8f, District.Suburbs => 1.2f, _ => 0.4f }, "Hold to take down what is drying", 2.5f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("smokedsausage", random.Int(1, 4)), ("jerky", random.Int(1, 3)), ("rope", random.Int(1, 3))];
            return found;
        });
        yield return new FoundEncounter(EncounterKind.BeeBoxes, "Bee boxes", "boxes_st", "flower_pots", 30, d => d switch { District.Suburbs => 2.2f, District.OldTown => 1.2f, _ => 0.3f }, "Hold to lift the lids, slowly", 3f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("honey", random.Int(2, 5)), ("herbs", random.Int(1, 3))];
            if (random.Chance(0.3f))
            {
                found.Add(("honeycake", random.Int(1, 3)));
            }

            return found;
        });
        yield return new FoundEncounter(EncounterKind.GardenShed, "Garden shed", "toolbox_st", "ladder_st", 24, d => d switch { District.Suburbs => 2.4f, District.Midtown => 0.8f, _ => 0.3f }, "Hold to look through the shed", 2.5f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("nails", random.Int(3, 8)), ("rope", random.Int(1, 3)), ("herbs", random.Int(1, 3))];
            found.Add(random.Chance(0.3f) ? ("scythe", 1) : ("pickhandle", 1));
            return found;
        });
        yield return new FoundEncounter(EncounterKind.CoalBin, "Coal bin", "barrels_st", "tire_pile", 34, d => d switch { District.Industrial => 2f, District.OldTown => 1.4f, District.Waterfront => 1f, _ => 0.3f }, "Hold to dig through the coal bin", 2.5f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("charcoal", random.Int(2, 5)), ("leather", random.Int(1, 3)), ("cloth", random.Int(1, 3))];
            return found;
        });
        yield return new FoundEncounter(EncounterKind.RadioCrate, "Radio crate", "utility_box", "cable_spool", 24, d => d switch { District.Downtown or District.Military => 1.8f, District.Midtown => 1f, _ => 0.4f }, "Hold to open the radio crate", 3f, ["crowbar", "tireiron", "screwdriver", "hammer", "boltcutters", "halligan"], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("battery", random.Int(1, 3)), ("mapfragment", 1)];
            if (random.Chance(0.4f))
            {
                found.Add(("radiopart", 1));
            }

            return found;
        }, "click");
        yield return new FoundEncounter(EncounterKind.PicnicBlanket, "Picnic blanket", "mattress_st", "bench_wood", 40, d => d switch { District.Suburbs => 2f, District.Midtown or District.OldTown => 1f, _ => 0.3f }, "Hold to look through the picnic basket", 2f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("oatcake", random.Int(2, 5)), ("peppermint", random.Int(1, 3)), ("soda", random.Int(1, 3))];
            return found;
        });
    }
}
