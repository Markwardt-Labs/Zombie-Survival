namespace Markwardt.ZombieSurvival;

public static partial class SpecialCatalog
{
    // Six more places (ids 30 to 35) that sell the goods of the seventh wave: a weaver, a smokehouse, a cider house, an apothecary, an armorer and a farrier.
    private static IEnumerable<SpecialLocation> Seventh()
    {
        yield return new SpecialLocation
        {
            Id = 30,
            Key = "weaver",
            Name = "Calloway Loom Works",
            District = District.Suburbs,
            Kinds = [BuildingType.Laundromat, BuildingType.CornerShop, BuildingType.House, BuildingType.Cottage, BuildingType.Hardware],
            Rooms = [RoomType.Shop, RoomType.Workshop, RoomType.Storage],
            Service = SpecialService.Weaver,
            Noun = "weaver",
            Summary = "Sells wool caps, coats and sun hats and darns a coat so it keeps out the weather.",
            Character = new SpecialCharacter("Ines Calloway", "Weaver", "Measures a person with her eyes before she says hello.", DialogueTone.Gentle, Look(true, 3, 5, 2, 4, 3, vest: 8), new PlaceVoice
            {
                First = "Stand still a moment, I am taking your measure. Ines. Calloway. The loom is the loud one, the kettle is the quiet one.",
                Back = "{player}. The left sleeve is thin again. Sit, and I will do something about it.",
                About = "Three generations at the loom, and the only thing that ever changed was the thread. First wool, then blends, then whatever the mill sent.",
                Past = "When the street emptied the loom was still running. I let it finish the bolt. It seemed wrong to stop it halfway, and the cloth came out fine.",
                Work = "Wool caps, coats and sun hats, cloth by the length. A wool coat is the best thing for a cold snap and the worst for a heat wave, so choose by the weather, not by the looks.",
                Chat = ["A coat is a promise made by the person who sews it.", "Wool forgives a lot. Cotton forgives nothing.", "Dress for the next three hours, not for the last three."],
                Rumors = "Wool carries the smell of where it has been. Ask the people who come from the north what the wind brings.",
                Bye = "Button it up, {player}. The wind has opinions.",
                Barks = ["Mind the nap.", "Thread, thread, thread.", "One more row."],
                Gift = "A wool cap, still smelling of the dye bath.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 31,
            Key = "smokehouse",
            Name = "Dunmore's Smokehouse",
            District = District.Midtown,
            Kinds = [BuildingType.Warehouse, BuildingType.Diner, BuildingType.Bar, BuildingType.Garage, BuildingType.CornerShop],
            Rooms = [RoomType.Kitchen, RoomType.Storage],
            Service = SpecialService.Smoker,
            Noun = "smokehouse",
            Summary = "Sells pemmican, salt pork and jerky and cuts a warm strip off the rack.",
            Character = new SpecialCharacter("Gus Dunmore", "Smoker", "Smells of hickory and speaks only about food.", DialogueTone.Practical, Look(false, 2, 1, 1, 6, 2, beard: 2), new PlaceVoice
            {
                First = "Door shut behind you or the smoke gets out. Gus. The rack is the long one, the cat is not for sale.",
                Back = "{player}. You smell like river. Sit by the rack, it is warm.",
                About = "Smoked fish on the quay, thirty years, a mother who smoked before me. A good rack outlives its owner and knows it.",
                Past = "When the fishing boats stopped coming I smoked what I had in the cold room. It lasted. Nothing lasts like salt, smoke and patience.",
                Work = "Pemmican and salt pork for the road, jerky by the strip. Pemmican keeps a body going the longest, and the pork is heavier and cheaper. A strip off the rack is on the house, once a day.",
                Chat = ["Smoke is a slow way of saying no to rot.", "Salt, time and a good wind. The recipe is that short.", "Never smoke in the rain. Or do, and be wrong like me."],
                Rumors = "The gulls follow the fish and the fish follow the current. Follow the gulls and you will find where people used to eat.",
                Bye = "Eat before you are hungry, {player}. It is cheaper that way.",
                Barks = ["Hickory.", "Another hour.", "Salt, salt, salt."],
                Gift = "A strip of salt pork wrapped in cloth.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 32,
            Key = "cidery",
            Name = "Hollis Cider House",
            District = District.Midtown,
            Kinds = [BuildingType.Bar, BuildingType.Bakery, BuildingType.Hotel, BuildingType.Brownstone, BuildingType.Tenement],
            Rooms = [RoomType.Bar, RoomType.Kitchen, RoomType.Storage],
            Service = SpecialService.Cidermaker,
            Noun = "cider house",
            Summary = "Sells hard and mulled cider and bottles, and warms a cup for anyone who sits.",
            Character = new SpecialCharacter("Wren Hollis", "Cider maker", "Laughs before the joke arrives.", DialogueTone.Friendly, Look(true, 1, 6, 3, 2, 5, vest: 6), new PlaceVoice
            {
                First = "Sit, sit! Mind the barrel, it is shy. Wren. Cider, hot or cold, and no, the apples are not from here.",
                Back = "{player}! The mulling pot is on, and I think I know who it is for.",
                About = "Four orchards, one press and a husband who thought cider was a hobby. It turned out to be a living.",
                Past = "The first autumn after, the apples fell and nobody picked them. I picked them. It is not a choice if the apples are on the ground.",
                Work = "Hard cider for the strong, mulled for the cold, bottles to carry. Hard cider dulls a sting for a while, then makes you slow, so keep it for the evening. A warm cup is yours, once a day.",
                Chat = ["Apples are the only thing that got better since the dead came.", "A mulled cup and a closed door, that is a good night.", "Never trust a cider that does not argue."],
                Rumors = "Orchards are where people stopped on their way out of town. Go where the trees are in rows and look under them.",
                Bye = "Go gently, {player}. And bring the cup back.",
                Barks = ["Press, press.", "Cinnamon.", "The pot is on."],
                Gift = "A bottle of mulled cider, still warm.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 33,
            Key = "apothecary",
            Name = "Verrill and Daughter",
            District = District.Medical,
            Kinds = [BuildingType.Pharmacy, BuildingType.Clinic, BuildingType.CornerShop, BuildingType.Brownstone, BuildingType.Apartments],
            Rooms = [RoomType.Shop, RoomType.Medical, RoomType.Storage],
            Service = SpecialService.Apothecary,
            Noun = "apothecary",
            Summary = "Sells cough syrup, ibuprofen, aloe gel and smelling salts and mixes a tonic for a tired body.",
            Character = new SpecialCharacter("Dorothea Verrill", "Apothecary", "Labels everything, including the people.", DialogueTone.Practical, Look(true, 2, 3, 1, 1, 2, accessory: 1), new PlaceVoice
            {
                First = "Do not touch the blue bottles, they are not for you. Dorothea. Verrill. The labels are in my hand because the printing was bad.",
                Back = "{player}. You are pale about the eyes, and the left hand is shaking. Sit, I am mixing something.",
                About = "My mother kept this shop, and her mother. The labels are in three hands. I am the third.",
                Past = "The first month everybody wanted the strongest thing. I sold them the gentlest. Fewer of them died than you would think.",
                Work = "Cough syrup, ibuprofen for the sting, aloe gel for a wound that will not close, smelling salts for the ones who fade. Syrup dulls the senses and makes you slow, so take it only when you will be still. A tonic for the tired is on the house, once a day.",
                Chat = ["Every medicine is a poison with a good reference.", "Read the label. Then read it again, and then do not trust me.", "Rest is a medicine. Nobody believes it, and nobody tries it."],
                Rumors = "Pharmacies keep a back room. Everybody forgets the back room. Look for a door that says staff only.",
                Bye = "Take it slowly, {player}. Most things heal if you let them.",
                Barks = ["Shake before use.", "Two drops.", "Mind the blue ones."],
                Gift = "Two sprigs of chamomile in a twist of paper.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 34,
            Key = "armorer",
            Name = "Kessler's Plate Shop",
            District = District.Suburbs,
            Kinds = [BuildingType.Garage, BuildingType.Hardware, BuildingType.Warehouse, BuildingType.CornerShop],
            Rooms = [RoomType.Workshop, RoomType.Storage],
            Service = SpecialService.Armorer,
            Noun = "armorer",
            Summary = "Sells sallets, brigandines and tire plate and patches a weapon with sheet.",
            Character = new SpecialCharacter("Hanne Kessler", "Armorer", "Taps a helmet before she speaks about it.", DialogueTone.Grim, Look(true, 4, 2, 5, 3, 4, vest: 12), new PlaceVoice
            {
                First = "Hands off the anvil. Hanne. If you want a helmet, take off your hat and hold still while I look at the size of your head.",
                Back = "{player}. Your helmet has a dent in it that I can use as an argument.",
                About = "Blacksmith, then a welder, then both. A good plate is a good plate, and a bad one is a funeral.",
                Past = "After the plants closed, men came with orders for armor and nothing to pay with. I made it anyway. It was better to see it worn than rusting.",
                Work = "Sallets, brigandines and tire plate for the ones who fight close. Heavy plate rings on every step, so the dead hear you sooner, and it is hot work in summer. A sheet and a rivet will patch a weapon, twice a day.",
                Chat = ["Armor is the argument you do not have to win.", "Lighter than you think, worse than you hope.", "Everything rusts. Everything. Even you."],
                Rumors = "Scrap yards keep the best steel. Ask who has walked the foundry road lately and what they carried out.",
                Bye = "Wear it, {player}. Armor in a bag is a weight.",
                Barks = ["Clang.", "Mind the sparks.", "Hold still."],
                Gift = "Three pieces of scrap steel, clean and cut square.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 35,
            Key = "farrier",
            Name = "Pell's Farrier Yard",
            District = District.Military,
            Kinds = [BuildingType.Garage, BuildingType.Hardware, BuildingType.Warehouse],
            Rooms = [RoomType.Workshop, RoomType.Storage, RoomType.Garage],
            Service = SpecialService.Farrier,
            Noun = "farrier",
            Summary = "Sells pitchforks, mallets, hedge shears and walking canes and puts an edge back on a worn tool.",
            Character = new SpecialCharacter("Tobias Pell", "Farrier", "Holds out a hand to shake and checks the grip.", DialogueTone.Friendly, Look(false, 3, 2, 3, 5, 6, beard: 1), new PlaceVoice
            {
                First = "Mind the horse. There is no horse. Old habit. Tobias Pell. Pitchforks, shears, a good stick if you need one.",
                Back = "{player}. You walk like a man who needs a better stick. Come in.",
                About = "I shod horses until there were none left, then I mended the tools of the people who fed them.",
                Past = "The first spring someone brought me a rake and a fork and asked if I could make them sharper. I did. They did not come back, but the fork did, on the shoulder of a stranger.",
                Work = "Pitchforks with a long reach, mallets that stagger, hedge shears that cut deep and break easily, and a cane for the quiet ones. A whetstone and a bit of timber will put an edge back on what you carry, twice a day.",
                Chat = ["A fork is a spear that remembered its job.", "A heavy tool is a loud tool. Know when you want to be heard.", "Nothing a hand can hold is useless."],
                Rumors = "Farms keep their old tools in the barn. Ask the people who come from the fields what is still standing.",
                Bye = "Keep your grip dry, {player}. Wet hands drop everything.",
                Barks = ["Edge, edge.", "Hot iron.", "Hold the leg."],
                Gift = "A walking cane, weighted at the head.",
            }),
        };
    }
}
