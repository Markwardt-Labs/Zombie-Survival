namespace Markwardt.ZombieSurvival;

public static partial class SpecialCatalog
{
    // Five more small places, one in each of five districts, each with a counter of goods and one small service.
    private static IEnumerable<SpecialLocation> Fourth()
    {
        yield return new SpecialLocation
        {
            Id = 17,
            Key = "fletcher",
            Name = "Wren's Fletching Shed",
            District = District.Suburbs,
            Kinds = [BuildingType.Cottage, BuildingType.House, BuildingType.Hardware],
            Rooms = [RoomType.Workshop, RoomType.Living],
            Service = SpecialService.Bowyer,
            Noun = "bowyer",
            Summary = "Sells arrows and throwing knives and mends bows.",
            Character = new SpecialCharacter("Wren", "Bowyer", "Speaks softly and hits what they look at.", DialogueTone.Gentle, Look(false, 2, 2, 3, 4, 2, vest: 9), new PlaceVoice
            {
                First = "Easy on the floor, there are shafts everywhere. I am Wren. I make arrows, and I make them quiet.",
                Back = "{player}. Good. A string has been waiting for you, which is a thing I say to everyone.",
                About = "Archery club, then a shed, then everything I have left. A bow is the only weapon that apologises before it hurts you.",
                Past = "The club had twenty members. On the first night eleven came to the shed with their bows because they did not trust the doors. We held the lane for three days. I still count arrows at night.",
                Work = "I sell arrows by the half dozen and a knife or two for throwing, and I mend a bow when the string goes. A friend can buy a bow. A bow is not a toy.",
                Chat = ["A shot you take once is a shot you never take back. Breathe out first.", "Guns are loud. The dead have always been good at listening.", "Marta was the best of us. She went out through the back with the compound and I never asked where."],
                Rumors = "People who shoot from far away see more than they say. Ask the ones who still have a quiver.",
                Bye = "Breathe out, {player}. Then let go.",
                Barks = ["Straighten that shaft.", "Wax the string.", "Count them again."],
                Gift = "Three arrows, good ones. Do not shoot at anything you would not be sorry to lose them in.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 18,
            Key = "bitterleaf",
            Name = "Odalys Bitterleaf Apothecary",
            District = District.Medical,
            Kinds = [BuildingType.Pharmacy, BuildingType.Clinic, BuildingType.House],
            Rooms = [RoomType.Medical, RoomType.Shop],
            Service = SpecialService.Herbalist,
            Noun = "herbalist",
            Summary = "Brews bitter teas against sickness and sells remedies.",
            Character = new SpecialCharacter("Odalys", "Herbalist", "Smells of crushed leaves and never says what is in the cup.", DialogueTone.Practical, Look(true, 3, 5, 4, 7, 1, vest: 6), new PlaceVoice
            {
                First = "Wipe your feet, the floor is drying. I am Odalys. If you are sick, I can help. If you are not, buy something and become less sick later.",
                Back = "{player}. Hold still, let me look at your eyes. Hm. Eat something green.",
                About = "I ran the herb counter at the pharmacy. When the shelves emptied I walked the hill behind the clinic and found out what I already knew.",
                Past = "The antibiotics went in week one and iodine in week two. After that it was willow bark, honey and keeping the cut clean. I buried fewer people than the doctors did, and I have no idea why.",
                Work = "Bring herbs and I will brew you a cup that helps against a sickness, once a day. I also sell teas, iodine and a styptic powder for people I trust.",
                Chat = ["Do not trust anything that tastes good and says it is medicine.", "Ginger for the stomach, willow for the fever, patience for everything else.", "I once treated a man for a cough and he left me his boots. They were good boots."],
                Rumors = "Sick people say the truest things. They have nothing left to be proud about.",
                Bye = "Wash that cut, {player}, and keep drinking. Water, not the other thing.",
                Barks = ["More willow.", "Dry them in the sun.", "Do not lick that."],
                Gift = "A cup of willow tea. Drink it slowly, it tastes of regret.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 19,
            Key = "cutlery",
            Name = "Ferro and Daughter Cutlery",
            District = District.Industrial,
            Kinds = [BuildingType.Warehouse, BuildingType.Garage, BuildingType.Hardware],
            Rooms = [RoomType.Workshop, RoomType.Garage],
            Service = SpecialService.Cutler,
            Noun = "cutler",
            Summary = "Sharpens weapons and sells knives and a stone to keep them honest.",
            Character = new SpecialCharacter("Ferro", "Cutler", "Tests every edge on a hair from their own arm.", DialogueTone.Grim, Look(false, 5, 1, 1, 5, 3, vest: 11), new PlaceVoice
            {
                First = "Mind the wheel. I am Ferro. If it cuts, it came through me. If it does not, bring it back.",
                Back = "{player}. Your last blade is chipped, I can tell by the way you stand. Give it here.",
                About = "Third generation. My grandfather ground knives for the slaughterhouse. I grind them for what the slaughterhouse became.",
                Past = "The factory floor had four hundred people on the first morning. By dusk it had ten. I kept the wheel turning and every one of those ten left with an edge.",
                Work = "I sharpen and mend a weapon with two scrap and a rag, three a day. I sell knives balanced for throwing and a boning knife for close work.",
                Chat = ["A dull knife is a lie you tell yourself. A sharp one is the truth in a small space.", "My daughter used to hold the lamp. She is out there now, somewhere, with a lamp of her own.", "Never throw a blade you are not ready to lose."],
                Rumors = "A cutler hears what a blade has done. It is mostly a quiet kind of news.",
                Bye = "Keep it clean, {player}. Oil it, wrap it, and do not be clever with it.",
                Barks = ["Spark and stone.", "Again. One more pass.", "That edge is a promise."],
                Gift = "A whetstone, worn but good. It has seen more edges than you have.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 20,
            Key = "teahouse",
            Name = "The Warm Cup",
            District = District.Midtown,
            Kinds = [BuildingType.Bakery, BuildingType.Diner, BuildingType.CornerShop],
            Rooms = [RoomType.Kitchen, RoomType.Dining],
            Service = SpecialService.Brewer,
            Noun = "tea seller",
            Summary = "Pours a hot cup that warms and steadies, and sells hot drinks.",
            Character = new SpecialCharacter("Juno", "Tea seller", "Fills every cup to the brim and apologises for the spills.", DialogueTone.Friendly, Look(true, 1, 4, 2, 3, 0, vest: 3), new PlaceVoice
            {
                First = "Oh, hello! Come in out of the cold. I am Juno and the kettle is always on, in case anyone ever comes in.",
                Back = "{player}! The kettle remembered you. Sit, sit, the corner table is warm.",
                About = "I ran this café for six years. When the sirens started I put the kettle on, and I never found a reason to turn it off.",
                Past = "A man came in on the first night, shaking, and I made him a cup and he stopped shaking. After that people kept coming, and I could not think of anything better to do with my hands.",
                Work = "I pour a hot cup for a bottle of water, twice a day: it warms you and steadies the hands for a few minutes. I also sell cocoa, ginger tea and soup to go.",
                Chat = ["A hot cup does not fix anything. It just makes the next hour feel possible.", "I like the rain. It lets me tell people to stay a little longer.", "I save the last of the cocoa for whoever is on the roof."],
                Rumors = "People talk over tea. Mostly about nothing, and then a little about everything.",
                Bye = "Keep warm, {player}. Come back when your hands are cold.",
                Barks = ["Mind the saucer.", "One more cup.", "Warm hands, warm heart."],
                Gift = "A cup of cocoa, to go. Drink it before it turns.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 21,
            Key = "netloft",
            Name = "The Net Loft",
            District = District.Waterfront,
            Kinds = [BuildingType.Warehouse, BuildingType.Garage, BuildingType.CornerShop],
            Rooms = [RoomType.Storage, RoomType.Workshop],
            Service = SpecialService.Trapper,
            Noun = "trapper",
            Summary = "Sells traps, bolas and snares meant to slow the dead down.",
            Character = new SpecialCharacter("Old Tam", "Trapper", "Checks every knot twice and every stranger three times.", DialogueTone.Funny, Look(false, 4, 6, 6, 1, 2, vest: 14), new PlaceVoice
            {
                First = "Do not step there, that is a line. I am Tam. I sell the kind of things that slow a thing down.",
                Back = "{player}. You walk lighter than most. Good. It is the loud ones that get caught.",
                About = "Netmaker, once. When the fish stopped coming I started catching other things.",
                Past = "The harbor went quiet in a week. Nets are useful for a hundred things, and one of them is that a thing tangled in a net is a thing you do not have to fight.",
                Work = "Bolas for the legs, glass on a string for the feet, snares for the small ones. For a friend, caltrops. Everything is meant to slow something down.",
                Chat = ["A trap is a conversation you have with a thing that is not there yet.", "A loop of wire, a lid of glass. It is not about being clever, it is about being patient.", "I never set one where I walk. That is the whole art."],
                Rumors = "A trapper knows where things pass. Listen for what is missing from the street.",
                Bye = "Watch where you put your feet, {player}. I do.",
                Barks = ["Check the knot.", "Slack, then tight.", "Quiet, quiet."],
                Gift = "Two lengths of rope, tarred. Make something worth catching.",
            }),
        };
    }
}
