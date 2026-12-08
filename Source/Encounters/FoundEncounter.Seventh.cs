namespace Markwardt.ZombieSurvival;

/// <summary>What a find does differently after dark: the hold takes longer, one more stack is found and the dead of the street hear.</summary>
/// <param name="Warning">The few words added to the prompt.</param>
/// <param name="ExtraSeconds">The seconds the hold takes longer.</param>
/// <param name="Bonus">The one more stack found.</param>
/// <param name="Zombies">The dead that come at the sound, at least one.</param>
public sealed record FoundNight(string Warning, float ExtraSeconds, (string Id, int Count) Bonus, int Zombies);

public sealed partial class FoundEncounter
{
    private FoundEncounter WithNight(FoundNight rule)
    {
        night = rule;
        scale = 0.5f;
        return this;
    }

    /// <summary>Returns the ten kinds of the seventh round. Each has a night variant and half the weight of an older find, so the older finds still turn up, and their loot is modest and never wire, fuel or planks.</summary>
    public static IEnumerable<FoundEncounter> Seventh()
    {
        yield return new FoundEncounter(EncounterKind.WoolBale, "Wool bale", "mattress_st", "crate_pile", 34, d => d switch { District.Suburbs or District.OldTown => 2f, District.Midtown => 1f, _ => 0.3f }, "Hold to go through the bale", 2.5f, [], (plan, random) => [("cloth", random.Int(3, 7)), ("rope", random.Int(1, 3)), random.Chance(0.2f) ? ("woolcap", 1) : ("herbs", random.Int(1, 3))]).WithNight(new FoundNight("it is dark, and the dead hear", 1f, ("tea", 1), 1));
        yield return new FoundEncounter(EncounterKind.CiderCrate, "Cider crate", "boxes_st", "barrels_st", 28, d => d switch { District.OldTown => 2.2f, District.Suburbs => 1.2f, District.Waterfront => 0.8f, _ => 0.3f }, "Hold to lift out the bottles", 2f, [], (plan, random) => [("bottle", random.Int(2, 5)), ("hardcider", random.Int(1, 3)), ("fruit", random.Int(1, 3))], "pickup").WithNight(new FoundNight("glass clinks", 1f, ("hardcider", 1), 1));
        yield return new FoundEncounter(EncounterKind.PikeBundle, "Bundle of poles", "ladder_st", "crate_pile", 30, d => d switch { District.Industrial or District.Midtown => 1.6f, District.Suburbs => 1f, _ => 0.3f }, "Hold to pick through the poles", 2.5f, [], (plan, random) => [("scrap", random.Int(2, 5)), ("rope", random.Int(1, 3)), random.Chance(0.25f) ? ("pikepole", 1) : ("cane", 1)]).WithNight(new FoundNight("poles clatter", 1f, ("tape", 1), 1));
        yield return new FoundEncounter(EncounterKind.SaltBarrel, "Salt barrel", "barrels_st", "lobster_traps", 40, d => d switch { District.Waterfront => 2.4f, District.OldTown => 1.2f, District.Industrial => 0.6f, _ => 0.2f }, "Hold to dig through the salt", 3f, [], (plan, random) => [("saltpork", random.Int(1, 4)), ("rope", random.Int(1, 3)), ("tuna", random.Int(0, 2) + 1)]).WithNight(new FoundNight("it is dark, and the dead hear", 1f, ("jerky", 1), 1));
        yield return new FoundEncounter(EncounterKind.ApothecaryCrate, "Apothecary crate", "suitcase_st", "boxes_st", 24, d => d switch { District.Medical => 2.4f, District.OldTown or District.Midtown => 1.1f, _ => 0.3f }, "Hold to read the labels", 2.5f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("ibuprofen", random.Int(1, 3)), ("aloegel", 1)];
            found.Add(random.Chance(0.3f) ? ("coughsyrup", 1) : ("chamomile", random.Int(1, 3)));
            return found;
        }).WithNight(new FoundNight("the bottles chime", 1f, ("bandage", 2), 1));
        yield return new FoundEncounter(EncounterKind.PemmicanTin, "Pemmican tin", "toolbox_st", "barricade_sandbags", 22, d => d switch { District.Military => 2f, District.Downtown or District.Midtown => 1f, _ => 0.3f }, "Hold to pry off the lid", 2.5f, ["screwdriver", "crowbar", "knife"], (plan, random) => [("pemmican", random.Int(1, 3)), ("bar", random.Int(1, 4)), EncounterLoot.Flavor(plan.District, random)], "click").WithNight(new FoundNight("the lid shrieks", 1f, ("rationpack", 1), 1));
        yield return new FoundEncounter(EncounterKind.CloakRack, "Cloak rack", "awning_table", "fire_barrel", 36, d => d switch { District.OldTown => 2f, District.Suburbs or District.Waterfront => 1f, _ => 0.3f }, "Hold to go through the rack", 2.5f, [], (plan, random) => [("leather", random.Int(1, 4)), ("arrow", random.Int(3, 8)), random.Chance(0.15f) ? ("huntingcloak", 1) : ("cloth", random.Int(1, 4))]).WithNight(new FoundNight("it is dark, and the dead hear", 1f, ("herbs", 2), 1));
        yield return new FoundEncounter(EncounterKind.FarmhandWagon, "Farmhand's wagon", "cart_street", "flower_pots", 36, d => d switch { District.Suburbs => 2.4f, District.Midtown => 0.8f, _ => 0.3f }, "Hold to go through the wagon", 2.5f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("cornbread", random.Int(1, 3)), ("herbs", random.Int(1, 3))];
            found.Add(random.Chance(0.5f) ? ("pitchfork", 1) : ("hedgeshears", 1));
            return found;
        }).WithNight(new FoundNight("the wheels creak", 1f, ("fruit", 2), 1));
        yield return new FoundEncounter(EncounterKind.WardenCache, "Warden cache", "crate_pile", "barricade_sandbags", 26, d => d switch { District.Military => 2.2f, District.Downtown => 1f, _ => 0.2f }, "Hold to open the cache", 3f, [], (plan, random) => [("pressuredressing", 1), ("tape", random.Int(1, 3)), random.Chance(0.12f) ? ("sallet", 1) : ("bandage", random.Int(2, 4))], "click").WithNight(new FoundNight("it is dark, and the dead hear", 1f, ("flare", 1), 2));
        yield return new FoundEncounter(EncounterKind.CartwrightBench, "Cartwright's bench", "toolbox_st", "tire_pile", 34, d => d switch { District.Industrial => 2f, District.OldTown or District.Waterfront => 1.2f, _ => 0.3f }, "Hold to go through the bench", 2.5f, [], (plan, random) => [("nails", random.Int(3, 8)), ("tape", random.Int(1, 3)), random.Chance(0.25f) ? ("mallet", 1) : ("poker", 1)]).WithNight(new FoundNight("it is dark, and the dead hear", 1f, ("scrap", 3), 1));
    }
}
