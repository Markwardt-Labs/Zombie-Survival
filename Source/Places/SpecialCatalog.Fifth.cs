namespace Markwardt.ZombieSurvival;

public static partial class SpecialCatalog
{
    // Four more small places (ids 22 to 25) that reuse the interiors and the vests of the earlier rounds: each has a counter and one small service of its own.
    private static IEnumerable<SpecialLocation> Fifth()
    {
        yield return new SpecialLocation
        {
            Id = 22,
            Key = "surplus",
            Name = "Dunn's Surplus",
            District = District.Military,
            Kinds = [BuildingType.Warehouse, BuildingType.Office, BuildingType.Garage],
            Rooms = [RoomType.Storage, RoomType.Workshop],
            Service = SpecialService.Quartermaster,
            Noun = "quartermaster",
            Summary = "Sells field rations and plain gear and serves a hot ration.",
            Character = new SpecialCharacter("Sergeant Dunn", "Quartermaster", "Counts everything twice and signs for nothing.", DialogueTone.Practical, Look(false, 5, 8, 2, 6, 2, headwear: 1, vest: 12, beard: 2), new PlaceVoice
            {
                First = "Stand easy. I am Dunn. Everything on these shelves is accounted for, which is more than I can say for the army.",
                Back = "{player}. Good, you walk like someone who carries their own weight. Come in.",
                About = "Quartermaster, twenty-two years. I issued boots to boys who are now somebody's grandfathers, or were. I still sign for every crate.",
                Past = "The depot emptied in an afternoon, trucks one way, orders the other. I stayed to guard the stock because nobody told me to stop. Nobody has told me to stop since.",
                Work = "Rations, canteens, gloves, boots. Plain gear for people who go out and come back. I also heat a field ration for a can of beans, twice a day, and it keeps your wind a while.",
                Chat = ["Comfort is a supply problem. Everything else is paperwork.", "Boots first. A soldier with good boots can fix the rest.", "There was a crate marked for the tower. It never left the dock. I did not sign for it."],
                Rumors = "Supply lines leave tracks. Follow the empty crates and you will find where the army went.",
                Bye = "Carry your own water, {player}. And bring the canteen back if you do not need it.",
                Barks = ["Count it again.", "Sign here.", "Eyes on the shelf."],
                Gift = "A ration pack, sealed. Do not tell me where you eat it.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 23,
            Key = "chandlery",
            Name = "Harlow Chandlery",
            District = District.Waterfront,
            Kinds = [BuildingType.Hardware, BuildingType.Warehouse, BuildingType.Garage],
            Rooms = [RoomType.Storage, RoomType.Workshop],
            Service = SpecialService.Chandler,
            Noun = "chandler",
            Summary = "Sells rope, lamps, tarps and waders for a life by the water.",
            Character = new SpecialCharacter("Harlow", "Chandler", "Ties a knot while thinking and never remembers doing it.", DialogueTone.Gentle, Look(true, 3, 2, 4, 9, 6, headwear: 3, vest: 22), new PlaceVoice
            {
                First = "Careful, the coils are damp. I am Harlow. Anything a boat needs I can sell you, and anything a person needs, too.",
                Back = "{player}, there you are. The tide table in your face says you slept little.",
                About = "My father kept this chandlery, and his father before him. We sold rope to people who trusted it with their lives. I still feel responsible for every knot that failed.",
                Past = "When the harbor emptied I sat on the dock for a week. Then people started coming for rope, for lamps, for anything that kept a person off the ground. I never closed.",
                Work = "Rope by the length, an oil lantern, fuel, an oiled tarp, and waders for a friend. Pay in scrap and planks, I am always repairing something.",
                Chat = ["A good knot does not care who ties it. That is its entire virtue.", "Water is patient. It only needs one weak seam.", "My father used to say the sea is a customer you never see twice."],
                Rumors = "Everything that floats leaves a rumour behind. Ask where the boats used to go.",
                Bye = "Keep to the high ground, {player}, and a long line in your bag.",
                Barks = ["Coil it right.", "Check the seam.", "Slack tide."],
                Gift = "Two lengths of rope, coiled. Never tie anything you cannot untie.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 24,
            Key = "locksmith",
            Name = "Pim's Keys and Locks",
            District = District.Midtown,
            Kinds = [BuildingType.Hardware, BuildingType.CornerShop, BuildingType.Office],
            Rooms = [RoomType.Shop, RoomType.Workshop, RoomType.Office],
            Service = SpecialService.Locksmith,
            Noun = "locksmith",
            Summary = "Sells picks and small tools and files burrs off weapons.",
            Character = new SpecialCharacter("Pim", "Locksmith", "Can open anything and has never been asked to.", DialogueTone.Funny, Look(false, 2, 6, 3, 2, 4, accessory: 6, vest: 27), new PlaceVoice
            {
                First = "Do not mind the jingling, it is not a trap. Probably. I am Pim, and I open things, mostly doors, sometimes people.",
                Back = "{player}! The door opened itself when it saw you. I am only kidding, it was me.",
                About = "Third generation of keys. My grandmother said a lock only keeps out people who were never going to try. She was a great pessimist.",
                Past = "On the first night every alarm in the block went off, and I got the calls: someone locked in, someone locked out. I opened forty doors before dawn. Then the calls stopped and I stayed.",
                Work = "Lockpicks, screwdrivers, wire. For a bit of scrap and wire I will file the burrs off a weapon so it works like new, twice a day. I do not break into anything. I help things open.",
                Chat = ["Every lock tells you what it is afraid of. You just have to listen.", "I keep one key I cannot match to any door. It bothers me more than the dead do.", "A tidy lock is a quiet one. A noisy lock is lying."],
                Rumors = "A locksmith knows which doors people do not want opened. I am not saying which.",
                Bye = "Mind the doors, {player}. Some of them open from the other side.",
                Barks = ["Click, click.", "One pin to go.", "Hold the tension."],
                Gift = "A lockpick set, slightly used. It has seen more doors than your boots.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 25,
            Key = "lamps",
            Name = "Marrow Lamp and Oil",
            District = District.OldTown,
            Kinds = [BuildingType.Theater, BuildingType.Brownstone, BuildingType.Tenement],
            Rooms = [RoomType.Shop, RoomType.Hall, RoomType.Living],
            Service = SpecialService.Lamplighter,
            Noun = "lamplighter",
            Summary = "Sells lamps and lamp oil and keeps a chair by the light.",
            Character = new SpecialCharacter("Verity Marrow", "Lamplighter", "Talks softly to the flame and apologises when it flickers.", DialogueTone.Gentle, Look(true, 1, 5, 5, 4, 3, headwear: 2, vest: 30), new PlaceVoice
            {
                First = "Oh, mind the light, it is a small one. I am Verity. Come and sit, the lamp does not mind company.",
                Back = "{player}. The lamp brightened when the door opened. I will say it was the draft.",
                About = "I lit the street lamps of the old quarter, every dusk, for thirty years. When the power failed I lit them by hand, and then I stopped being the only one who noticed.",
                Past = "The old quarter was dark by the second night. People came to the one lit window. I put a lamp in every one of them after that, so no one would have to look for the light.",
                Work = "Lamps, lamp oil, and a chair by the flame. Sit a while, once a day, and I will not ask for anything. It steadies a person, I find.",
                Chat = ["Flames are honest. They only ever do what they are fed.", "A lit window is a promise to a stranger. I keep it.", "At dusk I still check the lamp posts. Habit, or hope. I have not decided."],
                Rumors = "People gather where there is light. Ask the ones who walk in the dark where they have been.",
                Bye = "Keep a flame close, {player}. Even a little one.",
                Barks = ["Trim the wick.", "Steady now.", "A little more oil."],
                Gift = "A little lamp oil, in a bottle. Use it before you need it.",
            }),
        };
    }
}
