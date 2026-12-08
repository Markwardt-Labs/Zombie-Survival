namespace Markwardt.ZombieSurvival;

public static partial class SpecialCatalog
{
    // Four more small places (ids 26 to 29) that reuse the interiors and the vests of the earlier rounds: a beekeeper, a cobbler, a miller and a tinsmith.
    private static IEnumerable<SpecialLocation> Sixth()
    {
        yield return new SpecialLocation
        {
            Id = 26,
            Key = "apiary",
            Name = "Rook's Apiary",
            District = District.Suburbs,
            Kinds = [BuildingType.Cottage, BuildingType.House, BuildingType.CornerShop],
            Rooms = [RoomType.Kitchen, RoomType.Living, RoomType.Storage],
            Service = SpecialService.Beekeeper,
            Noun = "beekeeper",
            Summary = "Sells honey, honey cake and herbs and gives a spoon of honey.",
            Character = new SpecialCharacter("Mabel Rook", "Beekeeper", "Hums to the hives and expects the visitors to be quiet about it.", DialogueTone.Gentle, Look(true, 2, 4, 5, 3, 5, headwear: 3, vest: 14), new PlaceVoice
            {
                First = "Slowly, please, they do not like quick hands. I am Mabel. The honey is on the table, the bees are in the garden, and everyone is in a good mood.",
                Back = "{player}. The hives were restless this morning, and now I see why. Come in, slowly.",
                About = "Forty years of bees and one husband, and the bees were easier. I kept hives behind the church and sold honey at the market on Saturdays.",
                Past = "The market stopped and the bees did not. They still go out every morning and come home every evening. It would have been rude to stop selling honey.",
                Work = "Honey by the jar, honey cake when I have flour, herbs from the border, and a balm of wax and resin once you are a friend. Sit and have a spoon of honey on the house, once a day.",
                Chat = ["Bees do not mind the dead. They only mind smoke and loud voices.", "A hive is a city that never argues about the weather.", "The clover came back this spring. I took it as an apology."],
                Rumors = "Bees know where the flowers are, and flowers grow where nobody walks. Follow them far enough and you find places people left.",
                Bye = "Walk calmly, {player}. Nothing out there is impressed by a hurry.",
                Barks = ["Hush, they are listening.", "Slow hands.", "A little smoke, a little patience."],
                Gift = "A jar of honey, still warm from the sun.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 27,
            Key = "cobbler",
            Name = "Tully's Boot Repair",
            District = District.OldTown,
            Kinds = [BuildingType.CornerShop, BuildingType.Laundromat, BuildingType.Hardware],
            Rooms = [RoomType.Shop, RoomType.Workshop, RoomType.Storage],
            Service = SpecialService.Cobbler,
            Noun = "cobbler",
            Summary = "Sells boots, gloves and leather aprons and resoles a worn pair.",
            Character = new SpecialCharacter("Tully", "Cobbler", "Reads a stranger by their soles and is usually right.", DialogueTone.Practical, Look(false, 3, 2, 2, 7, 3, vest: 16, beard: 1), new PlaceVoice
            {
                First = "Sit, sit, and put your feet up where I can see them. I am Tully. You have walked far on bad leather, that is what the heel says.",
                Back = "{player}. Let me see the boots. Mm. You went somewhere with gravel, and then somewhere with worse.",
                About = "Cobbler, thirty years, a father and a grandfather before that. We never made fashion. We made it so you could keep walking.",
                Past = "On the first day I had forty pairs on the shelf waiting for collection. By the third week every pair had been collected by someone else, in a hurry. I count it as a sale.",
                Work = "Boots, gloves, a stiff leather apron for the smith or the cook, and leather by the piece. Sit a minute while I resole, and your stamina will thank me for the next quarter hour. Once a day, the awl needs rest.",
                Chat = ["A good boot is a pair of promises. The left to the right and both to you.", "People think of armor. I think of blisters. Blisters kill more careless people than teeth do.", "I keep every lost sole I ever cut. Someone might come asking."],
                Rumors = "Footprints say more than faces. Ask the ones who walk the rail line what they stepped in.",
                Bye = "Mind your laces, {player}. More fall over a lace than a corpse.",
                Barks = ["Pull it tight.", "Waxed thread.", "Mind the welt."],
                Gift = "Two scraps of good leather, cut square. Make something that lasts.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 28,
            Key = "mill",
            Name = "Nell's Granary",
            District = District.Industrial,
            Kinds = [BuildingType.Warehouse, BuildingType.Foundry, BuildingType.ConstructionYard],
            Rooms = [RoomType.Storage, RoomType.Workshop, RoomType.Kitchen],
            Service = SpecialService.Miller,
            Noun = "miller",
            Summary = "Sells oat cakes, bread and porridge and serves a hot bowl.",
            Character = new SpecialCharacter("Nell Barrow", "Miller", "Dusted in flour to the elbows and not at all sorry about it.", DialogueTone.Funny, Look(true, 1, 3, 1, 1, 4, headwear: 2, vest: 18), new PlaceVoice
            {
                First = "Do not touch the sacks, they are counted. I am Nell. There is porridge on the stove and nothing on the shelves that I have not weighed.",
                Back = "{player}! You are the only one who stamps the flour off before coming in. Sit.",
                About = "The granary was a grain store, then a mill, then a very quiet hall. I kept the stones turning when the power failed. A mill does not need the grid, only a river and a fool.",
                Past = "The yard emptied around me. I had forty tons of oats and nowhere to send them, so I started baking. It turns out people who are cold will walk a long way for something warm.",
                Work = "Oat cakes by the bundle, bread when the oven behaves, porridge by the sack. A hot bowl of it by the stove, once a day, and your legs forget the walk for a while.",
                Chat = ["Everything is flour if you wait long enough.", "The river runs the same for the dead as for the living. It has no opinion.", "I weigh everything twice. It is not suspicion, it is love."],
                Rumors = "Grain goes where people go. Ask who bought oats and you will learn who is still alive.",
                Bye = "Take a bundle, {player}. A full pocket is a quiet pocket.",
                Barks = ["Mind the sacks.", "Another bowl?", "Sift it again."],
                Gift = "Two oat cakes, wrapped in a cloth. They keep better than promises.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 29,
            Key = "tinsmith",
            Name = "Tinsley's Tin Shop",
            District = District.Medical,
            Kinds = [BuildingType.Hardware, BuildingType.Warehouse, BuildingType.Garage],
            Rooms = [RoomType.Workshop, RoomType.Storage, RoomType.Shop],
            Service = SpecialService.Tinsmith,
            Noun = "tinsmith",
            Summary = "Mends weapons with cut sheet and sells canteens, bottles and pot helms.",
            Character = new SpecialCharacter("Brandt Tinsley", "Tinsmith", "Taps everything twice, listening for a flaw.", DialogueTone.Practical, Look(false, 4, 5, 3, 4, 2, headwear: 1, vest: 20), new PlaceVoice
            {
                First = "Do not lean on the bench, it rings. I am Brandt, and if it holds water or a point, I made it or I could.",
                Back = "{player}. Your canteen is dented, I can hear it from here. Put it on the bench.",
                About = "A tinsmith makes small things from large sheets. Cups, lamps, roofs, whatever the street needs. I have never been rich, but I have never been without work.",
                Past = "When the deliveries stopped, the shop stayed busy: everyone needed a pot, a bucket, a shield against something. I cut the metal and they did not ask what I thought of the rest.",
                Work = "Canteens, bottles, a pot helm that is more helm than pot. I will patch a weapon with a bit of cut sheet and scrap, twice a day, and sheets of tin to friends.",
                Chat = ["Tin is a modest metal. It does a lot and never asks for credit.", "I tap every seam twice. The first listens for water, the second for fear.", "A dented pot is a more honest pot than a new one."],
                Rumors = "A tinsmith hears everything from the other side of a roof. Ask what people say when they think they are alone.",
                Bye = "Keep it dry, {player}. Dry and sharp, in that order.",
                Barks = ["Tap, tap.", "Mind the edge.", "Seam looks good."],
                Gift = "Two empty bottles, rinsed and corked. Fill them with something better than regret.",
            }),
        };
    }
}
