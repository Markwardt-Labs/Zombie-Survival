namespace Markwardt.ZombieSurvival;

/// <summary>One deal a place offers across the counter: goods for a payment of one other kind of item, as often as the daily cap allows. The payment is worked out from item values (<see cref="PlaceRules.Ask"/>), so a deal always keeps its margin.</summary>
/// <param name="Key">The key the daily cap is counted under.</param>
/// <param name="Give">The goods the player receives.</param>
/// <param name="GiveCount">How many.</param>
/// <param name="Pay">The item the player pays with.</param>
/// <param name="Cap">How many times a day the deal can be made at this place.</param>
/// <param name="MinTrust">The trust the character needs before they make the deal.</param>
public sealed record PlaceOffer(string Key, string Give, int GiveCount, string Pay, int Cap = 2, int MinTrust = 0)
{
    /// <summary>Returns how many of the payment the deal asks, at the standard price or the friend price.</summary>
    public int Ask(bool friend)
        => PlaceRules.Ask(Give, GiveCount, Pay, friend);
}

/// <summary>What each kind of place stocks and what it gives to a first visitor.</summary>
public static class PlaceOffers
{
    /// <summary>Gets the first gift of a service: an item and how many, or a hint when the item is empty.</summary>
    public static (string Item, int Count, string Hint) Gift(SpecialService service)
        => service switch
        {
            SpecialService.Cook => ("soup", 1, string.Empty),
            SpecialService.Farmer => ("fruit", 2, string.Empty),
            SpecialService.Barkeep => ("soda", 1, string.Empty),
            SpecialService.Gunsmith => ("tape", 2, string.Empty),
            SpecialService.Doctor => ("bandage", 2, string.Empty),
            SpecialService.Tailor => ("cloth", 3, string.Empty),
            SpecialService.Librarian => (string.Empty, 0, "search"),
            SpecialService.Radio => ("battery", 1, string.Empty),
            SpecialService.Cartographer => ("mapfragment", 1, string.Empty),
            SpecialService.Fence => ("scrap", 3, string.Empty),
            SpecialService.Vet => ("jerky", 2, string.Empty),
            SpecialService.Marshal => ("bandage", 1, string.Empty),
            SpecialService.Coach => ("bar", 2, string.Empty),
            SpecialService.Mechanic => ("scrap", 4, string.Empty),
            SpecialService.Smuggler => ("rope", 1, string.Empty),
            SpecialService.Chaplain => ("tea", 2, string.Empty),
            SpecialService.Bowyer => ("arrow", 3, string.Empty),
            SpecialService.Herbalist => ("willowtea", 1, string.Empty),
            SpecialService.Cutler => ("whetstone", 1, string.Empty),
            SpecialService.Brewer => ("hotcocoa", 1, string.Empty),
            SpecialService.Trapper => ("rope", 2, string.Empty),
            SpecialService.Quartermaster => ("rationpack", 1, string.Empty),
            SpecialService.Chandler => ("rope", 2, string.Empty),
            SpecialService.Locksmith => ("lockpick", 1, string.Empty),
            SpecialService.Lamplighter => ("kerosene", 1, string.Empty),
            SpecialService.Beekeeper => ("honey", 1, string.Empty),
            SpecialService.Cobbler => ("leather", 2, string.Empty),
            SpecialService.Miller => ("oatcake", 2, string.Empty),
            SpecialService.Tinsmith => ("bottle", 2, string.Empty),
            SpecialService.Weaver => ("woolcap", 1, string.Empty),
            SpecialService.Smoker => ("saltpork", 1, string.Empty),
            SpecialService.Cidermaker => ("mulledcider", 1, string.Empty),
            SpecialService.Apothecary => ("chamomile", 2, string.Empty),
            SpecialService.Armorer => ("scrap", 3, string.Empty),
            SpecialService.Farrier => ("cane", 1, string.Empty),
            SpecialService.Greengrocer => ("eggs", 2, string.Empty),
            SpecialService.Butcher => ("rawbacon", 1, string.Empty),
            SpecialService.Outfitter => ("feltsocks", 1, string.Empty),
            SpecialService.Healer => ("honeylozenge", 2, string.Empty),
            SpecialService.Cookhouse => ("pancakes", 1, string.Empty),
            SpecialService.Rider => ("bandana", 1, string.Empty),
            _ => (string.Empty, 0, "beacon"),
        };

    /// <summary>Returns the deals of the counter of a place: what it sells, or for the fence what it buys in the sell list.</summary>
    public static IReadOnlyList<PlaceOffer> Stock(SpecialService service)
        => service switch
        {
            SpecialService.Gunsmith => [new("ammo9", "ammo_9mm", 6, "scrap"), new("shell", "ammo_shell", 4, "scrap"), new("rifle", "ammo_rifle", 4, "scrap"), new("bolt", "bolt", 6, "planks")],
            SpecialService.Doctor => [new("bandage", "bandage", 2, "cloth", 3), new("pills", "painkillers", 1, "cloth", 2), new("antiseptic", "antiseptic", 1, "cloth", 2), new("splint", "splint", 1, "cloth", 1, 2), new("medkit", "medkit", 1, "cloth", 1, PlaceRules.FriendTrust)],
            SpecialService.Radio => [new("radiopart", "radiopart", 1, "scrap", 2), new("battery", "battery", 2, "scrap", 2)],
            SpecialService.Fence => [new("lockpick", "lockpick", 1, "scrap", 1, 1), new("flare", "flare", 2, "scrap", 2, 1), new("firecracker", "firecracker", 4, "scrap", 2, 1), new("adrenaline", "adrenaline", 1, "cloth", 1, 2)],
            SpecialService.Mechanic => [new("fuel", "fuel", 1, "planks", 2), new("gears", "gears", 3, "planks", 2), new("springs", "springs", 3, "planks", 2), new("fittings", "fittings", 3, "planks", 2), new("scrap", "scrap", 6, "planks", 2)],
            SpecialService.Barkeep => [new("tea", "tea", 2, "scrap", 3), new("soda", "soda", 2, "scrap", 3), new("jerky", "jerky", 2, "scrap", 3), new("spirits", "alcohol", 1, "scrap", 2)],
            SpecialService.Farmer => [new("fruit", "fruit", 2, "scrap", 3), new("beans", "beans", 3, "scrap", 3), new("snare", "snare", 1, "planks", 2), new("rod", "fishingrod", 1, "planks", 1), new("planter", "planterbox", 1, "planks", 3), new("seeds", "seed_tomato", 3, "scrap", 2)],
            SpecialService.Vet => [new("jerky", "jerky", 3, "scrap", 3), new("fruit", "fruit", 3, "scrap", 3), new("beans", "beans", 3, "scrap", 3)],
            SpecialService.Smuggler => [new("rope", "rope", 2, "scrap", 2, 1), new("flare", "flare", 2, "scrap", 2, 1), new("fuel", "fuel", 1, "planks", 2, 1), new("alcohol", "alcohol", 2, "scrap", 2, 1), new("adrenaline", "adrenaline", 1, "cloth", 1, 2)],
            SpecialService.Tailor => [new("helmet", "bikehelmet", 1, "cloth", 1), new("jacket", "leatherjacket", 1, "cloth", 1), new("moto", "motojacket", 1, "sheet", 1, PlaceRules.FriendTrust), new("cloth", "cloth", 4, "scrap", 3)],
            SpecialService.Cook => [new("meal", "meal", 1, "beans", 3), new("soup", "soup", 2, "scrap", 3), new("jerky", "jerky", 2, "scrap", 3)],
            SpecialService.Cartographer => [new("map", "mapfragment", 1, "scrap", 2)],
            SpecialService.Bowyer => [new("arrow", "arrow", 6, "scrap", 3), new("knife", "throwingknife", 2, "scrap", 2), new("bow", "bow", 1, "planks", 1, 1)],
            SpecialService.Herbalist => [new("willow", "willowtea", 2, "herbs", 3), new("ginger", "gingertea", 1, "herbs", 2), new("iodine", "iodine", 1, "herbs", 2), new("powder", "clottingpowder", 1, "herbs", 1, 2)],
            SpecialService.Cutler => [new("knife", "throwingknife", 3, "scrap", 3), new("boning", "boningknife", 1, "scrap", 1), new("whetstone", "whetstone", 1, "scrap", 2)],
            SpecialService.Brewer => [new("cocoa", "hotcocoa", 2, "scrap", 3), new("ginger", "gingertea", 2, "scrap", 3), new("soup", "chickensoup", 1, "beans", 2, 1)],
            SpecialService.Trapper => [new("bolas", "bolas", 2, "rope", 2), new("glass", "glasstrap", 1, "scrap", 2), new("snare", "snare", 1, "planks", 2), new("caltrops", "caltrops", 2, "scrap", 2, 1)],
            SpecialService.Quartermaster => [new("ration", "rationpack", 1, "scrap", 2), new("canteen", "canteen", 1, "scrap", 1), new("gloves", "workgloves", 1, "cloth", 1), new("boots", "boots", 1, "cloth", 1, 2)],
            SpecialService.Chandler => [new("rope", "rope", 3, "scrap", 2), new("tarp", "tarp", 1, "cloth", 1), new("lantern", "oillantern", 1, "scrap", 1), new("fuel", "fuel", 1, "planks", 2), new("waders", "waders", 1, "cloth", 1, 2)],
            SpecialService.Locksmith => [new("pick", "lockpick", 1, "scrap", 2), new("driver", "screwdriver", 1, "scrap", 1), new("wire", "wire", 3, "scrap", 2)],
            SpecialService.Lamplighter => [new("lantern", "oillantern", 1, "scrap", 1), new("oil", "kerosene", 2, "scrap", 2), new("bottle", "bottle", 2, "scrap", 2)],
            SpecialService.Beekeeper => [new("honey", "honey", 2, "scrap", 3), new("cake", "honeycake", 1, "cloth", 1), new("herbs", "herbs", 2, "scrap", 2), new("balm", "resinbalm", 1, "herbs", 2, 2)],
            SpecialService.Cobbler => [new("boots", "boots", 1, "cloth", 2), new("gloves", "workgloves", 1, "cloth", 1), new("apron", "leatherapron", 1, "scrap", 3, 1), new("leather", "leather", 2, "scrap", 2)],
            SpecialService.Miller => [new("oat", "oatcake", 3, "scrap", 3), new("bread", "bread", 2, "scrap", 2), new("porridge", "porridge", 2, "scrap", 3), new("hardtack", "hardtack", 3, "scrap", 2, 1)],
            SpecialService.Tinsmith => [new("canteen", "canteen", 1, "scrap", 2), new("bottle", "bottle", 3, "scrap", 2), new("pothelm", "pothelm", 1, "scrap", 3, 1), new("sheet", "sheet", 1, "planks", 2, 2)],
            SpecialService.Weaver => [new("cap", "woolcap", 1, "cloth", 2), new("sun", "sunhat", 1, "cloth", 2), new("coat", "woolcoat", 1, "cloth", 3, 1), new("cloth", "cloth", 4, "scrap", 3)],
            SpecialService.Smoker => [new("pemmican", "pemmican", 1, "scrap", 3), new("pork", "saltpork", 2, "scrap", 3), new("jerky", "jerky", 2, "scrap", 3), new("cornbread", "cornbread", 1, "scrap", 2, 1)],
            SpecialService.Cidermaker => [new("hard", "hardcider", 1, "scrap", 3), new("mulled", "mulledcider", 1, "scrap", 3), new("bottle", "bottle", 2, "scrap", 2), new("tea", "tea", 2, "scrap", 3)],
            SpecialService.Apothecary => [new("syrup", "coughsyrup", 1, "scrap", 3), new("ibu", "ibuprofen", 2, "scrap", 3), new("aloe", "aloegel", 1, "cloth", 2), new("chamomile", "chamomile", 2, "herbs", 2), new("salts", "smellingsalts", 1, "scrap", 3, 2)],
            SpecialService.Armorer => [new("sallet", "sallet", 1, "scrap", 4), new("tire", "tireplate", 1, "scrap", 4, 1), new("brig", "brigandine", 1, "sheet", 2, 2), new("scrap", "scrap", 4, "planks", 2)],
            SpecialService.Farrier => [new("fork", "pitchfork", 1, "planks", 3), new("mallet", "mallet", 1, "planks", 3), new("shears", "hedgeshears", 1, "scrap", 3, 1), new("cane", "cane", 1, "scrap", 2, 1), new("rolling", "rollingpin", 1, "scrap", 2)],
            SpecialService.Greengrocer => [new("eggs", "eggs", 3, "scrap", 3), new("potatoes", "potatoes", 4, "scrap", 3), new("herbs", "herbs", 2, "scrap", 2), new("flour", "flour", 3, "scrap", 3, 1)],
            SpecialService.Butcher => [new("bacon", "rawbacon", 2, "scrap", 3), new("pork", "saltpork", 1, "scrap", 3), new("hook", "meathook", 1, "scrap", 3, 1), new("bayonet", "bayonet", 1, "scrap", 3, 2)],
            SpecialService.Outfitter => [new("stove", "campstove", 1, "scrap", 4), new("pole", "tentpole", 1, "planks", 2), new("warmers", "handwarmers", 2, "scrap", 2, 1), new("umbrella", "umbrella", 1, "cloth", 2, 1), new("socks", "feltsocks", 1, "cloth", 2)],
            SpecialService.Healer => [new("ointment", "ointment", 1, "herbs", 2), new("lozenge", "honeylozenge", 3, "scrap", 3), new("nettle", "nettletea", 2, "herbs", 1), new("brew", "feverbrew", 1, "herbs", 2, 1), new("poppy", "poppytea", 1, "herbs", 3, 2)],
            SpecialService.Cookhouse => [new("skillet", "skillet", 1, "scrap", 4), new("cards", "recipecards", 1, "scrap", 3, 1), new("flour", "flour", 3, "scrap", 3), new("pancakes", "pancakes", 2, "scrap", 3), new("pie", "rabbitpie", 1, "scrap", 4, 2)],
            SpecialService.Rider => [new("helmet", "motohelmet", 1, "scrap", 4), new("wrench", "lugwrench", 1, "scrap", 3), new("jacket", "bomberjacket", 1, "cloth", 3, 1), new("wrap", "gripwrap", 1, "tape", 2, 1), new("bush", "bushknife", 1, "scrap", 5, 2)],
            _ => [],
        };

    /// <summary>Returns the deals in which a place buys valuables: each gives useful goods for valuables the players found.</summary>
    public static IReadOnlyList<PlaceOffer> Buys(SpecialService service)
        => service switch
        {
            SpecialService.Fence => [new("relic", "battery", 2, "relic", 2), new("sample", "bandage", 2, "labsample", 2), new("board", "battery", 1, "circuitboard", 2), new("parts", "scrap", 6, "electronics", 2)],
            SpecialService.Oracle => [new("relic", "bandage", 2, "relic", 1), new("bottle", "tea", 2, "bottle", 1), new("sample", "painkillers", 2, "labsample", 1)],
            _ => [],
        };

    /// <summary>Returns the items a deal of the place touches, to check them against the catalog.</summary>
    public static IEnumerable<string> Items()
    {
        foreach (SpecialService service in Enum.GetValues<SpecialService>())
        {
            foreach (PlaceOffer offer in Stock(service).Concat(Buys(service)))
            {
                yield return offer.Give;
                yield return offer.Pay;
            }

            if (Gift(service).Item.Length > 0)
            {
                yield return Gift(service).Item;
            }
        }
    }
}
