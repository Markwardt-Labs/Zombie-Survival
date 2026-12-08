namespace Markwardt.ZombieSurvival;

public static partial class SpecialCatalog
{
    // Six more places (ids 36 to 41) that sell the goods of the ninth wave: a greengrocer, a butcher, an outfitter, a healer, a cookhouse and a rider's garage.
    private static IEnumerable<SpecialLocation> Ninth()
    {
        yield return new SpecialLocation
        {
            Id = 36,
            Key = "greengrocer",
            Name = "Marta's Green Stall",
            District = District.Suburbs,
            Kinds = [BuildingType.CornerShop, BuildingType.House, BuildingType.Cottage, BuildingType.Bakery, BuildingType.Laundromat],
            Rooms = [RoomType.Shop, RoomType.Kitchen, RoomType.Storage],
            Service = SpecialService.Greengrocer,
            Noun = "greengrocer",
            Summary = "Sells eggs, potatoes, herbs and flour and fries an egg for anyone who sits.",
            Character = new SpecialCharacter("Marta Quill", "Greengrocer", "Counts the eggs twice and the change three times.", DialogueTone.Friendly, Look(true, 2, 4, 2, 6, 3, vest: 5), new PlaceVoice
            {
                First = "Mind the crates, the eggs are on the bottom. Marta. Everything on the front is fresh, everything on the back is a story.",
                Back = "{player}. You have the look of someone who forgot to eat. Sit, the pan is hot.",
                About = "A stall, then a shop, then a stall again. I learned that the customers are the same, only the prices change.",
                Past = "When the delivery trucks stopped I kept the hens in the yard. They did not know anything had happened. I envied them.",
                Work = "Eggs, potatoes, herbs, a little flour. Eggs and potatoes make people sick when raw, so cook them at a kitchen or on a camp stove, and keep them cool, because they turn in a few days. A fried egg is on the house, once a day.",
                Chat = ["A potato is the most patient thing in the world.", "Never carry eggs and a heavy bag in the same hand.", "If it smells wrong, it is wrong."],
                Rumors = "Gardens run wild in the first year. Look behind the fences of the houses with the long yards and see what is growing.",
                Bye = "Eat something warm, {player}. It is the cheapest medicine.",
                Barks = ["Fresh eggs.", "Potatoes by the sack.", "Mind the crates."],
                Gift = "A pair of eggs in a twist of straw.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 37,
            Key = "butcher",
            Name = "Dale's Block",
            District = District.Midtown,
            Kinds = [BuildingType.CornerShop, BuildingType.Diner, BuildingType.Bar, BuildingType.Warehouse, BuildingType.Hardware],
            Rooms = [RoomType.Shop, RoomType.Kitchen, RoomType.Storage],
            Service = SpecialService.Butcher,
            Noun = "butcher",
            Summary = "Sells bacon, salt pork, meat hooks and bayonets and fries a rasher off the block.",
            Character = new SpecialCharacter("Dale Murrow", "Butcher", "Talks about meat the way other people talk about family.", DialogueTone.Practical, Look(false, 3, 1, 4, 5, 2, beard: 3), new PlaceVoice
            {
                First = "Wipe your feet. Dale. Everything on the block is today, everything on the hook is yesterday and still good.",
                Back = "{player}. You walk like someone who has not had bacon in a week. Sit.",
                About = "Four generations on one block. We never owned the building, only the knives.",
                Past = "When the supply stopped I made what I had last. Salt, smoke, time. A butcher is half a chemist and half a patient man.",
                Work = "Raw bacon for the pan, salt pork for the road, hooks that tear and long knives that reach a little further. Raw bacon makes you very sick, so fry it, and it goes off faster than anything else. A rasher is on the house, once a day.",
                Chat = ["A sharp knife is a kind knife.", "Nobody respects meat like the person who cut it.", "The best cut is the one you can afford."],
                Rumors = "Cold rooms keep what the street loses. Look for a door with a heavy latch behind the shops.",
                Bye = "Keep it cold and keep it moving, {player}.",
                Barks = ["Chop.", "Hang it.", "Salt it."],
                Gift = "A packet of raw bacon in waxed paper.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 38,
            Key = "outfitter",
            Name = "Jonah's Camp Supplies",
            District = District.Suburbs,
            Kinds = [BuildingType.Hardware, BuildingType.Warehouse, BuildingType.Garage, BuildingType.CornerShop],
            Rooms = [RoomType.Shop, RoomType.Storage, RoomType.Workshop],
            Service = SpecialService.Outfitter,
            Noun = "outfitter",
            Summary = "Sells camp stoves, tent poles, hand warmers, umbrellas and felt socks and warms a body at the stove.",
            Character = new SpecialCharacter("Jonah Teague", "Outfitter", "Tests every tent pole by leaning on it.", DialogueTone.Gentle, Look(false, 2, 3, 3, 4, 5, vest: 9), new PlaceVoice
            {
                First = "Tent poles in the barrel, stoves on the shelf. Jonah. Do not ask what is in the tin, it is fuel.",
                Back = "{player}. You have been out in the rain, and you did not take the umbrella I offered.",
                About = "Thirty years of fishing trips, my own and everyone else's. I sold the tents. They told me the stories.",
                Past = "The first winter everyone came for stoves. I had eleven. I gave them out by need, which is not a system.",
                Work = "A camp stove for a hot meal anywhere, and hot food heals a little more with it in the bag. Tent poles for reach, warmers for a cold snap, an umbrella for the rain and felt socks that deaden a heel. A warm at the stove is on the house, once a day.",
                Chat = ["Every trip is the same trip. Pack less.", "A dry sock is worth a dry joke.", "The stove does not care who lit it."],
                Rumors = "Campsites keep what people leave in a hurry. Look at the edge of the water for a flat place with a ring of stones.",
                Bye = "Keep dry, {player}. Everything else is optional.",
                Barks = ["Poles.", "Stoves.", "Mind the guy ropes."],
                Gift = "A pair of felt socks, still folded.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 39,
            Key = "healer",
            Name = "Hesper's Herb Room",
            District = District.Suburbs,
            Kinds = [BuildingType.Brownstone, BuildingType.Apartments, BuildingType.Tenement, BuildingType.Bakery, BuildingType.Pharmacy],
            Rooms = [RoomType.Shop, RoomType.Medical, RoomType.Kitchen],
            Service = SpecialService.Healer,
            Noun = "healer",
            Summary = "Sells ointment, honey lozenges, nettle tea, fever brew and poppy tea and pours a cup of nettles.",
            Character = new SpecialCharacter("Hesper Lund", "Healer", "Smells every jar twice before she answers.", DialogueTone.Gentle, Look(true, 1, 5, 1, 1, 6, accessory: 2), new PlaceVoice
            {
                First = "Smell the jar before you open it. Hesper. Nothing here will cure you, but most of it will help.",
                Back = "{player}. You look tired. Sit, I will put the kettle on for nettles.",
                About = "A herb room is what a pharmacy looks like when it has to grow its own stock.",
                Past = "The first winter everyone came for the strong things. I gave them tea. Nobody forgave me, and nobody died of it.",
                Work = "An ointment that keeps a bound wound from opening again, lozenges for the nerves, nettle and fever brews for the cold, and a poppy tea that dulls every blow and leaves you drowsy, so take it at the base. A cup of nettles is on the house, once a day.",
                Chat = ["A remedy is a promise and a smell.", "Honey is the only thing that never learned to rot.", "Most pain is the day after."],
                Rumors = "Gardens of old houses keep the herbs. Look for a wall of mint and a door that does not shut.",
                Bye = "Be gentle, {player}. It is cheaper than medicine.",
                Barks = ["Steep.", "Honey.", "Mind the poppies."],
                Gift = "Two honey lozenges in a twist of paper.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 40,
            Key = "cookhouse",
            Name = "Odette's Cookhouse",
            District = District.Midtown,
            Kinds = [BuildingType.Diner, BuildingType.Bakery, BuildingType.Hotel, BuildingType.Bar, BuildingType.Brownstone],
            Rooms = [RoomType.Kitchen, RoomType.Shop, RoomType.Storage],
            Service = SpecialService.Cookhouse,
            Noun = "cookhouse",
            Summary = "Sells skillets, recipe cards, flour, pancakes and pies and sets a stack of pancakes in front of anyone who sits.",
            Character = new SpecialCharacter("Odette Varga", "Cook", "Tastes the air before she tastes the food.", DialogueTone.Friendly, Look(true, 3, 2, 2, 3, 1, vest: 3), new PlaceVoice
            {
                First = "Skillets on the left, secrets on the right. Odette. If you are hungry, sit. If you are in a hurry, sit anyway.",
                Back = "{player}. The pan is hot and the batter is ready. Do not tell me you are not hungry.",
                About = "Twenty years of lunches and nothing written down. The cards are for you, not for me.",
                Past = "When the street went quiet I kept cooking. People smelled it from three blocks away. That was the first time I understood what a kitchen is for.",
                Work = "A cast iron skillet you can swing and almost never break, recipe cards that save a few of the materials, flour and the odd pancake or pie. A stack of pancakes is on the house, once a day.",
                Chat = ["A pan remembers every meal.", "The best sauce is hunger.", "Never apologise for butter."],
                Rumors = "Restaurants keep their best in the dry store. Everyone forgets the dry store.",
                Bye = "Eat, {player}. The rest is rumour.",
                Barks = ["Flip.", "Salt.", "Hot pan."],
                Gift = "A plate of pancakes, one still warm.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 41,
            Key = "rider",
            Name = "Rafe's Garage",
            District = District.Midtown,
            Kinds = [BuildingType.Garage, BuildingType.Warehouse, BuildingType.Hardware],
            Rooms = [RoomType.Garage, RoomType.Workshop, RoomType.Storage],
            Service = SpecialService.Rider,
            Noun = "rider",
            Summary = "Sells motorcycle helmets, lug wrenches, bomber jackets, grip wraps and bush knives and tightens a worn kit.",
            Character = new SpecialCharacter("Rafe Okafor", "Rider", "Rolls a wheel across the floor to make a point.", DialogueTone.Grim, Look(false, 4, 1, 6, 2, 4, vest: 11), new PlaceVoice
            {
                First = "Do not lean on the bike. Rafe. The helmet is the black one, and yes, it is heavier than it looks.",
                Back = "{player}. You walk like someone who does not trust their own legs. Come and look at something with wheels.",
                About = "I fixed bikes for the couriers, and then I fixed the couriers. It is the same job.",
                Past = "When the roads emptied I kept riding. There was nothing on them, and it was the best I have ever felt, and the worst.",
                Work = "A full face helmet that stops a good deal and rings a little, a lug wrench that is quick, a bomber jacket for the cold, a grip wrap for the tools and a long bush knife. A spanner and a few minutes will tighten a worn kit, twice a day.",
                Chat = ["A helmet is the cheapest thing you will ever own.", "Never trust a bike you have not fallen off.", "The road is honest. You are the one who lies."],
                Rumors = "Garages keep the stock nobody sold. Look for a roller door with a padlock that is newer than the door.",
                Bye = "Ride safe, {player}. Or walk safe, which is the same.",
                Barks = ["Torque.", "Wheels.", "Mind the chain."],
                Gift = "A black bandana, folded square.",
            }),
        };
    }
}
