namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    // Lines that fit where and when someone speaks: the district they stand in, and for a trader the dark and the rain.
    private static readonly Dictionary<(BarkSituation, District), string[]> byDistrict = new()
    {
        [(BarkSituation.Idle, District.Suburbs)] = ["Somebody's sprinkler, still on its timer.", "All these fences, and not one dog.", "Check the garages. People hoard.", "Porch light two doors down. Left on.", "Bikes on every lawn. Nobody riding."],
        [(BarkSituation.Idle, District.Midtown)] = ["Every shop shutter half down.", "I used to get coffee round here.", "Parking meters. Still expired.", "Flats over shops. Look up, too.", "Bus is never coming, is it?"],
        [(BarkSituation.Idle, District.Downtown)] = ["Glass towers. Every window watching.", "Wind comes straight down these blocks.", "Paper all over. Somebody's whole job.", "Banks full of money. Useless.", "Sound bounces funny between towers."],
        [(BarkSituation.Idle, District.Medical)] = ["Smells of bleach, even now.", "So many beds left in the halls.", "Wear a mask if you have one.", "Ambulances with the doors open.", "Do not touch the yellow bags."],
        [(BarkSituation.Idle, District.Military)] = ["Wire on top of wire.", "They drew a line here. Did not hold.", "Check the lockers, soldiers pack extra.", "Too many empty boots.", "That siren pole gives me chills."],
        [(BarkSituation.Idle, District.Industrial)] = ["Everything tastes of rust.", "Oil underfoot. Walk, do not run.", "Machines left mid job.", "Good scrap, if your back is good.", "Something is still dripping in there."],
        [(BarkSituation.Idle, District.Waterfront)] = ["Gulls got fat. I do not ask why.", "Smell that? Low tide.", "Boats knocking all night.", "Rope everywhere, and not a boat that runs.", "Mind the edge, the planks are soft."],
        [(BarkSituation.Idle, District.OldTown)] = ["Cobbles. My ankles hate them.", "These walls are a metre thick.", "Someone still lights candles here.", "Every alley bends back on itself.", "The clock has the wrong time. Always."],
        [(BarkSituation.Loot, District.Suburbs)] = ["A pantry in that house, I bet."],
        [(BarkSituation.Loot, District.Midtown)] = ["Back of the shop, that is where it is."],
        [(BarkSituation.Loot, District.Downtown)] = ["Desk drawers. People hid snacks."],
        [(BarkSituation.Loot, District.Medical)] = ["That cabinet may have gauze."],
        [(BarkSituation.Loot, District.Military)] = ["Footlocker. Try it."],
        [(BarkSituation.Loot, District.Industrial)] = ["Parts bin over there."],
        [(BarkSituation.Loot, District.Waterfront)] = ["Crate off a boat, still shut."],
        [(BarkSituation.Loot, District.OldTown)] = ["Old chest. Worth a look."],
        [(BarkSituation.Taunt, District.Suburbs)] = ["Wrong lawn, neighbour.", "We took this house. And the next."],
        [(BarkSituation.Taunt, District.Midtown)] = ["Shop is closed. For you.", "Every till here is ours."],
        [(BarkSituation.Taunt, District.Downtown)] = ["We saw you from six floors up.", "Nowhere to run between the towers."],
        [(BarkSituation.Taunt, District.Medical)] = ["No doctor is coming for you.", "Leave the medicine and limp off."],
        [(BarkSituation.Taunt, District.Military)] = ["Army left. We stayed.", "Halt. That is as far as you go."],
        [(BarkSituation.Taunt, District.Industrial)] = ["Long way from the gate, scrapper.", "Everything here gets stripped. You too."],
        [(BarkSituation.Taunt, District.Waterfront)] = ["The water takes what we leave.", "Pay the dock fee."],
        [(BarkSituation.Taunt, District.OldTown)] = ["These alleys are ours.", "You will not find your way out."],
        [(BarkSituation.Greeting, District.Suburbs)] = ["Garden gloves, tins, a bit of everything!", "Lawn chair's free while you browse!", "Neighbour! I kept you the good tin.", "String, soap, a hoe with one tooth!"],
        [(BarkSituation.Greeting, District.Midtown)] = ["Shop's open, and it is on legs!", "Window shopping costs nothing. Mostly.", "Rent's gone down, prices haven't!", "Batteries! Some of them work!"],
        [(BarkSituation.Greeting, District.Downtown)] = ["No queue today, step right up!", "Everything under one sky, sir or madam!", "Briefcases traded, contents extra.", "Lift's out. I came to you."],
        [(BarkSituation.Greeting, District.Medical)] = ["Clean cloth, hardly bled on!", "Gauze by the yard!", "Boiled it myself. Twice.", "Pills with their labels still on!"],
        [(BarkSituation.Greeting, District.Military)] = ["Surplus, surplus! Do not salute.", "Boots, one careful owner!", "Rations older than the war. Chew well.", "I salute paying customers only."],
        [(BarkSituation.Greeting, District.Industrial)] = ["Scrap for supper, supper for scrap!", "Bolts by the fistful!", "Rust is only colour, friend.", "Gloves! You'll want your fingers."],
        [(BarkSituation.Greeting, District.Waterfront)] = ["Nothing damp, I promise. Nearly nothing.", "Rope, hooks and dry matches!", "Tide's out, prices are in.", "Smells of fish. Comes free."],
        [(BarkSituation.Greeting, District.OldTown)] = ["Old goods for an old town!", "My grandmother's thimbles! Hers was big.", "Candles, proper ones, no stubs!", "Mind the cobbles, mind your purse."],
    };

    private static readonly string[] nightCalls = ["Late trade, quiet voices.", "Buy now, I pack up soon.", "Lamp's on, stall's open.", "Hurry, I do not like this dark.", "Psst. Over here, by the lamp.", "Pay first, count it indoors.", "I'm only open because I can't sleep."];

    private static readonly string[] rainCalls = ["Come under the awning!", "Wet day, dry goods!", "Nobody shops in this. Prove me wrong.", "Quick, before the labels run.", "Rain washes the goods. No charge.", "One foot under the tarp counts as inside.", "My socks are for sale. Wet."];

    /// <summary>Returns the lines that fit a situation in a district, with the trader's calls for the dark and the rain. It is empty where nothing in particular fits.</summary>
    public static IReadOnlyList<string> Around(BarkSituation situation, District district, bool night, bool rain)
    {
        List<string> lines = [.. byDistrict.GetValueOrDefault((situation, district)) ?? []];
        if (situation == BarkSituation.Greeting)
        {
            if (night)
            {
                lines.AddRange(nightCalls);
            }

            if (rain)
            {
                lines.AddRange(rainCalls);
            }
        }

        return lines;
    }
}
