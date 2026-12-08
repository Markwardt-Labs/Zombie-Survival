namespace Markwardt.ZombieSurvival;

public static partial class SpecialCatalog
{
    // The places of the later districts, one or two each, reached with a base and a plan.
    private static IEnumerable<SpecialLocation> Late()
    {
        yield return new SpecialLocation
        {
            Id = 10,
            Key = "paws",
            Name = "Nandakumar Animal Care",
            District = District.Medical,
            Kinds = [BuildingType.Clinic, BuildingType.Pharmacy, BuildingType.CornerShop],
            Rooms = [RoomType.Medical, RoomType.Shop],
            Service = SpecialService.Vet,
            Noun = "veterinarian",
            Summary = "Heals and feeds your dog and sells dog food.",
            Character = new SpecialCharacter("Dr. Priya", "Veterinarian", "Talks to a stuffed rabbit and pretends not to.", DialogueTone.Gentle, Look(true, 4, 3, 0, 8, 0, accessory: 18, vest: 15, pack: 4), new PlaceVoice
            {
                First = "Careful with the cages, there are no animals in them now. I am Doctor Priya Nandakumar. Do you have a dog? Dogs come first, I am sorry, it is the rule.",
                Back = "{player}. Is the dog with you? Dogs are always more honest than people about how they feel.",
                About = "A vet. Small animals, mostly. The animals I treated had one great advantage over people: they never asked for a second opinion.",
                Past = "On the first night the kennel doors were all open and they all came to the clinic. Forty dogs, scared and loud. Most ran. A few stayed. I think of them still.",
                Work = "I heal a dog that walks with you and I feed it, once a day, free of fuss. I also keep dog food, and I will sell some for a fair price.",
                Chat = ["A dog does not know the world ended. It knows only that its person is sad. That is why they are the best of us.", "I treated a parrot once that spoke only in sirens. It saw the end before we did.", "Do you think they will come back? The animals? I leave the door open every night in case."],
                Rumors = "Animals know what people forget: where the safe places are. I listen to them.",
                Bye = "Give the dog a pat for me, {player}. Two, if it is a good dog. They are all good dogs.",
                Barks = ["Good girl. Good boy.", "Easy, easy, it will not hurt.", "Who is a brave one?"],
                Gift = "Dog biscuits. Even if you do not have a dog, you will meet one.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 11,
            Key = "post",
            Name = "Cobb's Post",
            District = District.Military,
            Kinds = [BuildingType.PoliceStation, BuildingType.Office],
            Rooms = [RoomType.Lobby, RoomType.Office, RoomType.Cell],
            Service = SpecialService.Marshal,
            Noun = "marshal",
            Summary = "Opens the contract board and turns evidence into reputation.",
            Rule = new SpecialRule(FromDay: 1, Reputation: 1),
            Character = new SpecialCharacter("Marshal Cobb", "Marshal", "Always the first to volunteer, the last to complain.", DialogueTone.Practical, Look(false, 5, 8, 5, 6, 2, accessory: 8, vest: 19, beard: 3), new PlaceVoice
            {
                First = "State your business, and keep it short. I am Marshal Cobb, the nearest thing to a law in this district. There are rules here, and I enforce them.",
                Back = "{player}. Good. There is work and there are people who need it done. Read the board.",
                About = "County marshal, twenty-six years. I used to write tickets. Now I write names on a wall: those I could not save. I would like the wall to stop growing.",
                Past = "The Guard Post was the last place the line held. When the orders stopped, the soldiers left. I did not. A badge is a promise to a place, not to a boss.",
                Work = "I keep the contract board here: jobs that need doing, from people who cannot do them. And if you bring me evidence of the Ashen, or of anything that threatens the district, I will put in a word and add to your name.",
                Chat = ["Order is not the opposite of chaos. It is the habit of doing the next right thing.", "The Ashen think they are a government. A government has a plan for winter.", "I keep the cells open now. Nobody has been in them for months. I like it that way."],
                Rumors = "A marshal is told everything, because nobody else will listen.",
                Bye = "Stay lawful out there, {player}. It is harder than it sounds and worth more than it looks.",
                Barks = ["Perimeter is quiet.", "Another name on the wall.", "Order. Order."],
                Gift = "Supplies the post no longer needs. A good officer leaves things better than he found them.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 12,
            Key = "hall",
            Name = "Briggs Training Hall",
            District = District.Military,
            Kinds = [BuildingType.Barracks, BuildingType.School, BuildingType.Warehouse],
            Rooms = [RoomType.Hall, RoomType.Classroom],
            Service = SpecialService.Coach,
            Noun = "coach",
            Summary = "Trains melee and stealth and drills stamina.",
            Character = new SpecialCharacter("Coach Briggs", "Coach", "Used to coach a kids' football team.", DialogueTone.Friendly, Look(true, 6, 4, 1, 3, 3, headwear: 1, vest: 20), new PlaceVoice
            {
                First = "Down and give me five! Kidding. Mostly. I am Coach Briggs. If you want to stay alive out there, you have to train in here.",
                Back = "{player}! There they are. Stretch, breathe, and tell me what hurts. We start with what hurts.",
                About = "Gym teacher for twenty years, football coach for fifteen. They told me I would never need the skills. They told me a lot of things.",
                Past = "The soldiers left the hall in a hurry and the equipment stayed. I found dumbbells, a heavy bag and a list of drills pinned to the wall. I took that for a sign.",
                Work = "Two sessions a day, no more: melee, or sneaking. I take food for it, a body needs fuel to learn. And I will drill you on stamina, which will have you running longer for a few minutes.",
                Chat = ["Everyone says they will start tomorrow. Tomorrow I will be right here, and so will you.", "Breathing is ninety percent of fighting. The other ten is not getting hit.", "I used to say it is only a game. It is the best lie I ever told those kids."],
                Rumors = "I hear things from the people who come to train. A tired man is an honest man.",
                Bye = "Cool down, {player}. Stretch before you sleep, or you will feel it in the morning.",
                Barks = ["One more rep!", "Breathe, breathe!", "Form, form, form."],
                Gift = "Take a snack for the road. You will need it. Everyone does.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 13,
            Key = "salvage",
            Name = "Torres Salvage",
            District = District.Industrial,
            Kinds = [BuildingType.Garage, BuildingType.Foundry, BuildingType.Warehouse],
            Rooms = [RoomType.Garage, RoomType.Workshop],
            Service = SpecialService.Mechanic,
            Noun = "mechanic",
            Summary = "Repairs weapons and sells scrap, fuel and machine parts.",
            Character = new SpecialCharacter("Mabel", "Mechanic", "Dry sense of humor, even now.", DialogueTone.Funny, Look(true, 2, 3, 6, 1, 3, accessory: 2, vest: 17, pack: 4), new PlaceVoice
            {
                First = "Do not touch that, it is warm and I have no idea why. I am Mabel Torres. If it has a motor, a gear or a rust problem, you have come to the right oily woman.",
                Back = "{player}! Grab a rag, you are standing on a spring. What are we fixing today?",
                About = "Thirty years under cars, twenty of them for the foundry. I know machines the way a doctor knows bodies: by what hurts and why.",
                Past = "When the power went, the foundry started to scream and then stopped. I walked the whole floor with a wrench and shut off every valve I could find. The place is still standing. That is my proudest day.",
                Work = "Repairs, parts, fuel, scrap. Anything that clanks. I do not do magic, but I do do miracles, if you bring enough gears.",
                Chat = ["A machine only breaks when somebody stops listening to it.", "Nobody thanks the mechanic until the thing stops working. Then the line is round the block.", "I named every tool in the shop. The big wrench is Gerald. He has never let me down."],
                Rumors = "Everyone who needs a part comes through here. A part tells you where it was, if you ask nicely.",
                Bye = "Keep it greased, {player}. And if it makes a new noise, stop.",
                Barks = ["Gerald, hand me that.", "That is not supposed to rattle.", "Turn it off and on again. The old way."],
                Gift = "A handful of parts I do not need. I always find more.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 14,
            Key = "ferry",
            Name = "The Ferryman's Rest",
            District = District.Waterfront,
            Kinds = [BuildingType.Bar, BuildingType.Warehouse, BuildingType.Hotel],
            Rooms = [RoomType.Bar, RoomType.Storage],
            Service = SpecialService.Smuggler,
            Noun = "smuggler",
            Summary = "Knows the ways under the city and trades smuggled goods.",
            Rule = new SpecialRule(FromDay: 1, Trust: 1),
            Character = new SpecialCharacter("Quill", "Ferryman", "Won't say where they came from.", DialogueTone.Grim, Look(false, 7, 0, 5, 9, 7, accessory: 19, vest: 39, beard: 5), new PlaceVoice
            {
                First = "Tide is out. That means you walked, which means you are either brave or lost. They call me Quill. I move things the long way round.",
                Back = "{player}. You found me again. Few people do it twice. Sit, do not touch the lamp.",
                About = "I ran a boat before the water went wrong. I still do, in a way: I move people and cargo where the streets are closed. The sewers are the same as rivers, if you do not breathe.",
                Past = "I do not say where I came from. I say where I am going. Right now that is nowhere, which is the safest place to be.",
                Work = "Smuggled goods, district by district, for a fair swap. And once I trust you, a word about the ways under the city: where the hatches are, what is in them, who holds them.",
                Chat = ["The water always knows where it is going. People forget that.", "I have crossed the basin four hundred times. I never saw it twice the same.", "Do not ask whose cargo it is. It is yours now, if you can carry it."],
                Rumors = "The tunnels carry whispers. Down there a man hears what the street forgot.",
                Bye = "Mind the water, {player}. It remembers everything that falls in.",
                Barks = ["Tide is turning.", "Nothing here. Nothing at all.", "Lamp low, voices lower."],
                Gift = "Something that came ashore. It is yours. I never saw it.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 15,
            Key = "sanctuary",
            Name = "The Sanctuary",
            District = District.OldTown,
            Kinds = [BuildingType.Church, BuildingType.Cathedral, BuildingType.CivilDefense],
            Rooms = [RoomType.Sanctuary, RoomType.Hall],
            Service = SpecialService.Chaplain,
            Noun = "chaplain",
            Summary = "A quiet place to rest, a blessing and a listening ear.",
            Character = new SpecialCharacter("Sister Agnes", "Chaplain", "Prays before every meal.", DialogueTone.Gentle, Look(true, 1, 7, 5, 5, 3, accessory: 18, vest: 18), new PlaceVoice
            {
                First = "Peace be with you, child. Come in out of the dark. I am Sister Agnes, and this house is open to anyone who brings no violence into it.",
                Back = "{player}. Welcome back. I lit a candle. I always do, in case.",
                About = "I came to the Order at nineteen. Forty years of vespers and small kindnesses. Now the kindnesses are less small, and the vespers are quieter.",
                Past = "The cathedral doors were open when the bells stopped. The people came in from the street, hundreds, and I could not turn them away. Most are in the yard now. I tend the graves and the candles.",
                Work = "Rest here, as long as you need. I will bless anyone who asks, and the blessing, I find, makes a body a little steadier for a while. If you carry a burden, I will hear it.",
                Chat = ["Prayer is not asking. It is making room to listen.", "The bells are silent, but I ring them in my head at the hours. It keeps the day in order.", "I bury the ones I find. Name or no name. Someone should."],
                Rumors = "People confess more than sins here. Sometimes they confess maps.",
                Bye = "Go in peace, {player}. And come back in peace.",
                Barks = ["Lord, make me an instrument.", "Another candle.", "Peace."],
                Gift = "A small comfort. It was given to me, and now I give it to you.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 16,
            Key = "hollow",
            Name = "Maren's Hollow",
            District = District.OldTown,
            Kinds = [BuildingType.Brownstone, BuildingType.Tenement, BuildingType.Library],
            Rooms = [RoomType.Living, RoomType.Bedroom],
            Edge = true,
            Service = SpecialService.Oracle,
            Noun = "hermit",
            Summary = "Speaks cryptically about the beacon and the final raid, and swaps odd things.",
            Rule = new SpecialRule(FromDay: 2, Trust: 0),
            Character = new SpecialCharacter("Maren", "Hermit", "Mutters plans under their breath.", DialogueTone.Gentle, Look(true, 2, 5, 5, 10, 6, accessory: 20, vest: 23, pack: 5), new PlaceVoice
            {
                First = "Ah. You. I wondered when you would come up the stairs. I am Maren. Do not look at the cats, they will not look back.",
                Back = "{player}. The wind said you would come. The wind says many things, and some are even true.",
                About = "They call me the hermit. I call myself the last person on this street who still remembers its name. The rest is not worth the trouble.",
                Past = "I came to the top of the Old Town to be left alone. Then everyone else was left alone too, and I found I did not like it as much as I had thought.",
                Work = "I do not sell. I swap, for odd things: relics, glass, strange bottles. And I speak, when the mood is on me, about what is coming, and what you must have ready when it does.",
                Chat = ["The birds stopped singing three days before the first night. I noticed. Nobody asked.", "A beacon is a bell. It rings once, and everything that hears it comes to the door.", "Count your doors, child. Count them twice."],
                Rumors = "I do not gossip. I remember. It is a different thing.",
                Bye = "Go, then. The stairs are steep and the dark is full. Come back when you have more questions.",
                Barks = ["The tea is cold again.", "Mm. Mm. Yes.", "Thirteen cats. Or twelve."],
                Gift = "Take it. I have no use for such things, and I have a feeling you will.",
            }),
        };
    }
}
