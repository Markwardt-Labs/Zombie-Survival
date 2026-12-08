namespace Markwardt.ZombieSurvival;

public static partial class SpecialCatalog
{
    // The places of the suburbs, midtown and downtown, which the players reach in the first hours.
    private static IEnumerable<SpecialLocation> Early()
    {
        yield return new SpecialLocation
        {
            Id = 0,
            Key = "kitchen",
            Name = "Odessa's Kitchen",
            District = District.Suburbs,
            Kinds = [BuildingType.Diner, BuildingType.Bakery, BuildingType.Supermarket],
            Rooms = [RoomType.Kitchen, RoomType.Dining],
            Service = SpecialService.Cook,
            Noun = "cook",
            Summary = "Cooks hot meals that keep you going for a while.",
            Character = new SpecialCharacter("Odessa", "Cook", "Feeds everyone who comes in, and counts the spoons afterwards.", DialogueTone.Friendly, Look(true, 5, 7, 0, 2, 1, accessory: 18, vest: 13), new PlaceVoice
            {
                First = "Come in, come in, wipe your boots. I am Odessa and this is my kitchen. Nobody leaves it hungry, and nobody leaves it for free.",
                Back = "{player}! Sit. I kept the pot warm, which in this economy is a kind of miracle.",
                About = "Thirty years behind a stove. When the lights went out I kept cooking, because what else do you do with a full pantry and a lot of scared people?",
                Past = "The diner was my husband's. He went out for flour on the second day and the street swallowed him. I stayed, and the stove stayed lit. That is all the story there is.",
                Work = "Bring me beans, soup, jerky or fruit and I will turn them into a proper meal. A meal puts back more than the pieces would and keeps your legs under you for a few minutes.",
                Chat = ["I salt everything twice. Old habit, and salt is the one thing the dead cannot take from me.", "My mother said a kitchen is the only honest room in a house. People tell the truth around food.", "Do you know what I miss? Complaints. A man sending back a steak. Lord, I would cook him another."],
                Rumors = "A cook hears everything. People talk with their mouths full and their guard down.",
                Bye = "Eat when you can, {player}. Heroes who skip meals make bad corpses.",
                Barks = ["Salt, salt, where is the salt.", "Something smells good. That is me.", "Soup is never ready until it is ready."],
                Gift = "Here, a jar I put by. Do not tell the others I have a soft spot.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 1,
            Key = "seeds",
            Name = "Reed's Seed and Feed",
            District = District.Suburbs,
            Kinds = [BuildingType.CornerShop, BuildingType.Supermarket, BuildingType.Bakery, BuildingType.House],
            Rooms = [RoomType.Shop, RoomType.Storage],
            Service = SpecialService.Farmer,
            Noun = "seed keeper",
            Summary = "Sells food and foraging gear and teaches what grows wild.",
            Character = new SpecialCharacter("Tobias", "Seed keeper", "Talks to plants more kindly than to people.", DialogueTone.Gentle, Look(false, 1, 1, 5, 11, 4, accessory: 7, vest: 17, pack: 5, beard: 4), new PlaceVoice
            {
                First = "Oh. Visitors. Mind the sacks, there are seeds in them and I have counted every one. I am Tobias Reed. What can I grow for you?",
                Back = "Back again, {player}. The beans came up, I will have you know. Against all odds.",
                About = "I kept the feed store on Marsh Road for twenty years. Now I keep what is left of it, and a window box that I defend with my life.",
                Past = "Everyone wanted gold in the first weeks. I wanted seed. A man who has seed has a spring to look forward to, and that is worth more than a tin of anything.",
                Work = "I sell food and what you need to catch more of it: snares and fishing rods. And I will tell you where to look for what grows by itself, if you are patient.",
                Chat = ["Rain is the only news I trust. It says what it will do and then it does it.", "People think the city is dead. It is not. Look at the cracks in the road. Everything wants to grow.", "I talk to the tomatoes. They are better company than most, and they never ask about the war."],
                Rumors = "I hear things from the people who come for seed. Farmers are gossips, mostly about weather.",
                Bye = "Go gently, {player}. Mind where you step. There may be something growing.",
                Barks = ["Come on, little ones.", "That is a good sign, that cloud.", "A bean is a promise."],
                Gift = "A little something for the road. Seeds are for planting, but food is for eating.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 2,
            Key = "round",
            Name = "The Last Round",
            District = District.Suburbs,
            Kinds = [BuildingType.Bar, BuildingType.Diner],
            Rooms = [RoomType.Bar, RoomType.Dining],
            Service = SpecialService.Barkeep,
            Noun = "barkeep",
            Summary = "Rumours, a cheap drink and dice that cost a tenth of the stake.",
            Character = new SpecialCharacter("Dutch", "Barkeep", "Laughs loudest when it is most dangerous.", DialogueTone.Funny, Look(false, 2, 8, 5, 4, 3, vest: 26, beard: 5), new PlaceVoice
            {
                First = "Well, look who walked in with a pulse. I am Dutch, this is the Last Round, and the last round is still on the house if you bring a story.",
                Back = "{player}! My favourite living customer. Pull up a stool, it is the only furniture I have not burned.",
                About = "Bartender. Confessor, referee, bouncer, in that order of importance. People tell a man with a rag and a bottle things they would not tell a priest.",
                Past = "I owned this place nineteen years. The night it started I had forty customers. By morning I had three, and I buried one of them out the back. Closing time is a lot more serious now.",
                Work = "I pour what I have, I trade what I hear, and on a slow evening I roll dice. The house wins a little. The house always wins a little. That is why it is a house.",
                Chat = ["I keep a tab for everyone who never came back. It is the only honest ledger in town.", "Somebody asked me for a martini once, last week. A martini! I nearly wept.", "A good bar has three rules: do not touch the bottles, do not touch the piano, do not touch me."],
                Rumors = "Every rumour in the district ends up on this bar sooner or later. You get the good ones if you tip.",
                Bye = "Mind the dark on your way out, {player}. The door sticks, kick it.",
                Barks = ["Anyone for a game of dice?", "The piano has not played in days, and neither have I.", "Last call, forever."],
                Gift = "A bottle I was saving for a special occasion. You will do.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 3,
            Key = "arms",
            Name = "Calloway Arms",
            District = District.Midtown,
            Kinds = [BuildingType.Hardware, BuildingType.Garage, BuildingType.Warehouse],
            Rooms = [RoomType.Workshop, RoomType.Shop, RoomType.Garage],
            Service = SpecialService.Gunsmith,
            Noun = "gunsmith",
            Summary = "Fits weapon mods without a base, repairs weapons, sells ammunition.",
            Character = new SpecialCharacter("Ines", "Gunsmith", "Never sits with their back to a door.", DialogueTone.Practical, Look(true, 3, 11, 0, 6, 3, accessory: 1, vest: 14, pack: 4), new PlaceVoice
            {
                First = "Hands where I can see them, and not on the stock. I am Ines Calloway. If it shoots, swings or breaks, I can fix it, fit it or tell you to throw it away.",
                Back = "{player}. Good. Put the weapon on the bench, not on the floor, and tell me what is wrong with it.",
                About = "Third generation. My grandfather built shotguns here. My father repaired them. I fit what is useful and I throw away what is not.",
                Past = "I had a licence, a shop and a waiting list. Now I have a shop. The waiting list walked out the door in pieces, and I do not like thinking about it.",
                Work = "I fit mods at the bench, no base needed, as long as you bring the parts and a little extra for my time. I repair what is worn. I sell ammunition at a price that makes both of us a little unhappy.",
                Chat = ["A weapon is honest. It does exactly what it is built for. People, now, are another matter.", "I clean every piece I sell, even if you will wreck it in an hour. Pride.", "Do not tell me you found it in a locker and it is probably fine. Nothing is probably fine."],
                Rumors = "Gunsmiths hear where the shooting was. You can learn a lot from where the shells ran out.",
                Bye = "Keep it clean, keep it loaded, keep your finger straight. Go.",
                Barks = ["Tolerances. Everything is about tolerances.", "That barrel needs a rest.", "Not a toy."],
                Gift = "Take this. It is what I give anyone who comes in with all their fingers.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 4,
            Key = "clinic",
            Name = "Okafor's Free Clinic",
            District = District.Midtown,
            Kinds = [BuildingType.Pharmacy, BuildingType.Clinic],
            Rooms = [RoomType.Medical, RoomType.Shop],
            Service = SpecialService.Doctor,
            Noun = "doctor",
            Summary = "Heals injuries, cures sickness, sells medicine.",
            Character = new SpecialCharacter("Dr. Okafor", "Street doctor", "Hasn't slept properly in weeks.", DialogueTone.Grim, Look(false, 6, 0, 0, 5, 3, accessory: 6, vest: 15, pack: 4, beard: 1), new PlaceVoice
            {
                First = "Sit down. No, there. Let me see the arm. I am Doctor Okafor and this clinic is free, which is a polite way of saying I have no way to charge you.",
                Back = "{player}. Good, you are upright. That is half my day's work done already. What hurts?",
                About = "General practice, nineteen years. I used to tell people to rest and drink water. Now I tell them to run and not look back. The medicine is the same, the advice is better.",
                Past = "The hospital sent everyone home when the wards filled. I walked here with a bag and a stethoscope. I have not had a full night's sleep since, and I do not expect one.",
                Work = "I patch bodies. A wound seen to, a fever broken, a bandage tied properly. Bring me clean cloth, antiseptic or anything useful, and I will give you better odds than you had walking in.",
                Chat = ["Wash your hands. I know. I know. Wash them anyway.", "Pain is information. Ignore it and you lose the message.", "There is no such thing as a minor wound out there. There are only wounds that have not had time yet."],
                Rumors = "Patients talk, especially when I am cleaning something that stings.",
                Bye = "Do not make me stitch you twice, {player}. I am running low on thread and patience.",
                Barks = ["Hold still. Hold still.", "Where is the clean gauze?", "Somebody always bleeds on the floor."],
                Gift = "Keep this in your pack. Using it is up to you, but I would be pleased if you did.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 5,
            Key = "seams",
            Name = "Marchetti Alterations",
            District = District.Midtown,
            Kinds = [BuildingType.Laundromat, BuildingType.CornerShop, BuildingType.Hotel],
            Rooms = [RoomType.Laundry, RoomType.Shop],
            Service = SpecialService.Tailor,
            Noun = "tailor",
            Summary = "Mends worn armor and sells light armor.",
            Character = new SpecialCharacter("Lucille", "Tailor", "Keeps a notebook of every street they have crossed.", DialogueTone.Practical, Look(true, 1, 12, 5, 12, 5, accessory: 17, vest: 25), new PlaceVoice
            {
                First = "Stand still, I need your shoulders. I am Lucille Marchetti, and I can see from here that your jacket has had a hard life.",
                Back = "{player}. Turn around. Hm. Somebody tried to bite you again. I will fix it.",
                About = "I made wedding dresses for forty years. Now I make jackets that stop teeth. The pay is worse and the clients are better behaved.",
                Past = "My shop was on Fifth, with a window full of silk. I carried the sewing machine here on my back, nine blocks. The window is gone. The machine is not.",
                Work = "I mend worn armor, stitch it, patch it, back it with whatever you can bring. And I make light pieces from the things I find: jackets, helmets, nothing heroic.",
                Chat = ["A seam is a promise. If it holds, nobody thinks about it.", "Everybody wants plate. Nobody wants the weight. Armor you cannot run in is a coffin that fits.", "I keep a pin in my sleeve. Old habit. Also a good weapon."],
                Rumors = "I hear things at the fitting. People will say anything with a tape measure on them.",
                Bye = "Do not snag it on anything, {player}. And stand up straight, it hangs better.",
                Barks = ["Hold still, hold still.", "One more stitch.", "That hem is crooked."],
                Gift = "A spare I had by me. It would be a shame to waste it on a rag.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 6,
            Key = "reading",
            Name = "The Reading Room",
            District = District.Midtown,
            Kinds = [BuildingType.Library, BuildingType.School],
            Rooms = [RoomType.Library, RoomType.Classroom],
            Service = SpecialService.Librarian,
            Noun = "librarian",
            Summary = "Gives lessons in the skills and lends books that explain the game.",
            Character = new SpecialCharacter("Edmund", "Professor", "Whistles old songs and gets shushed for it.", DialogueTone.Funny, Look(false, 3, 1, 5, 10, 1, accessory: 6, vest: 16, pack: 4, beard: 2), new PlaceVoice
            {
                First = "Ah, a reader! Or at least a person. I am Professor Edmund Hale, and this is the last functioning institution of learning within, oh, I would say a mile.",
                Back = "{player}, welcome back. I saved you the good chair. It has only one broken leg.",
                About = "I taught history for thirty-one years. Now I teach survival, which, if you think about it, is history with a shorter horizon.",
                Past = "When the university closed I took the key to the small library and the cat. The cat left. The books stayed. I consider that a good trade.",
                Work = "I give lessons: a little medicine, a little craft, a little of how to search a room without getting killed. A lesson is a morning of work for me and costs you materials. And I lend books, which are free, as books should be.",
                Chat = ["Every disaster in history has a library in it. The ones that survive are the ones who read the right books.", "I am writing a history of the last year. Nobody will read it. That is no reason not to write it.", "Do you know the Dewey decimal system? No? Neither does anyone who needs it. Excellent."],
                Rumors = "A professor listens to everything and forgets nothing. It is the greatest and worst of my talents.",
                Bye = "Keep reading, {player}. Even if it is only the labels on tins.",
                Barks = ["Shh. Quiet in the stacks.", "Where did I put that atlas?", "The index is the best part of a book."],
                Gift = "A pamphlet and a little something to read it by. Learning should never be done in the dark.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 7,
            Key = "sparks",
            Name = "Sparks Radio",
            District = District.Downtown,
            Kinds = [BuildingType.RadioTower, BuildingType.Highrise, BuildingType.Office],
            Rooms = [RoomType.Office, RoomType.Lobby],
            Service = SpecialService.Radio,
            Noun = "radio operator",
            Summary = "Sells intel: where the survivors, caches and sources are.",
            Rule = new SpecialRule(FromDay: 1, Trust: 0),
            Character = new SpecialCharacter("Sparks", "Radio operator", "Hums quietly when nervous.", DialogueTone.Jumpy, Look(true, 4, 10, 2, 8, 7, accessory: 10, vest: 40), new PlaceVoice
            {
                First = "Keep your voice down, the mic is hot. Sparks. That is the name on the frequency, anyway. I listen so you do not have to.",
                Back = "{player}, copy that. You came back. Channel four is quiet today, which means somebody is thinking.",
                About = "I used to read the weather for the city. Now I listen to everything on every band and write down what is useful. It is more of a hobby than a job. A scary hobby.",
                Past = "I was on air when the emergency alert came. I said the words they gave me, three times, and then the studio emptied. I stayed. Somebody had to hold the mic.",
                Work = "I sell intel. A rumour about where people hide, where the shelves are full, where the sources are. Each line I give you is a line you do not have to find the hard way.",
                Chat = ["There is a station on the low end that plays only a heartbeat. Nobody knows who runs it. I do not like it.", "People call me paranoid. The static does not.", "Every voice I hear is a person who is still alive. I write them all down."],
                Rumors = "I have heard it on the wire before it reaches the street. Ask, and I will tell you what is true.",
                Bye = "Stay off the open channel, {player}. The wrong people listen too.",
                Barks = ["Static. Always static.", "Is that a voice? No.", "Copy, copy."],
                Gift = "Spare parts from the rack. The batteries will go to waste otherwise.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 8,
            Key = "charts",
            Name = "The Chart House",
            District = District.Downtown,
            Kinds = [BuildingType.Hotel, BuildingType.Office, BuildingType.Theater],
            Rooms = [RoomType.Lobby, RoomType.Office],
            Service = SpecialService.Cartographer,
            Noun = "cartographer",
            Summary = "Sells hand drawn map fragments and points to rooms nobody searched.",
            Character = new SpecialCharacter("Yasmin", "Cartographer", "Keeps a notebook of every street they have crossed.", DialogueTone.Practical, Look(true, 3, 6, 1, 1, 0, vest: 24, pack: 4), new PlaceVoice
            {
                First = "Do not step on the floor, it is the Third Avenue block. I am Yasmin. I draw what is here, as it is now, not as it was on the tourist map.",
                Back = "{player}, you are back, and you are in one piece. Good. Your last route is on the wall, if you want to see how you looked from above.",
                About = "A surveyor. I walked every street of this city with a wheel and a clipboard. Now I walk the same streets with the wheel and a knife.",
                Past = "The city kept its secrets in the margins. I knew every alley, every cut-through, every wall someone had bricked up. When the dead came, I was the only one who knew where to go.",
                Work = "I sell fragments of my maps. Hold one and a building lights up in your mind: where the shelves are untouched, where the loot has not gone. I can also tell you who else has set up shop.",
                Chat = ["A map is an argument about what matters. Mine says: doors, windows, exits.", "I drew every alley in the old town twice. The second time they were different. I do not know why.", "Never trust a street that is too quiet. I have it in the margin of every map."],
                Rumors = "A cartographer knows who lives where. It is the main advantage of knowing where everything is.",
                Bye = "Stay on the paths I drew, {player}. The ones that are not on the map are not safe.",
                Barks = ["Wrong scale.", "That alley moved.", "North is where you left it."],
                Gift = "A rough sketch of the street. Better than nothing, and more than most have.",
            }),
        };
        yield return new SpecialLocation
        {
            Id = 9,
            Key = "backroom",
            Name = "The Back Room",
            District = District.Downtown,
            Kinds = [BuildingType.Bank, BuildingType.Theater, BuildingType.Bar],
            Rooms = [RoomType.Vault, RoomType.Lobby],
            Service = SpecialService.Fence,
            Noun = "fence",
            Summary = "Buys valuables and keeps a short stock of odd gear.",
            Rule = new SpecialRule(FromDay: 1, Trust: 0),
            Character = new SpecialCharacter("Slim", "Fence", "Distrusts strangers, but not for long.", DialogueTone.Grim, Look(false, 0, 4, 1, 6, 3, accessory: 16, vest: 21, pack: 3, beard: 1), new PlaceVoice
            {
                First = "Door. Shut it. Quietly. They call me Slim. I buy things people should not have found, and I sell things they should not need.",
                Back = "{player}. You are still breathing. That is good for business. Show me what you carry.",
                About = "I was a pawnbroker. A small shop, a good scale, a window full of watches. These days the watches do not matter. The rest of it, the rest of it matters.",
                Past = "I used to ask where things came from. I stopped when the answers got too long. Now I take things, and I put them where they will be useful to somebody. It is not a noble trade.",
                Work = "Valuables, relics and oddities: bring them. I give fair swaps, a little better than the trader, because I am cautious and you are rare. And once I trust you, I have a few things under the counter.",
                Chat = ["Everything is for sale. The trick is to know what it is worth to who.", "I never ask where a thing came from. It is rude, and more importantly, it is dangerous.", "People call me a thief. I call myself a middleman. The pay is about the same."],
                Rumors = "A man who buys everything hears everything. Where did that watch come from? That is a story.",
                Bye = "I did not see you, {player}. You did not see me. Go.",
                Barks = ["Mm. Cheap.", "Genuine. Probably.", "Quiet, quiet."],
                Gift = "A token. For keeping quiet about my little business.",
            }),
        };
    }
}
