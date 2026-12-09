namespace Markwardt.ZombieSurvival;

/// <summary>The extra residents of the special locations that are lived in by more than one person: who they are, where they stand and what they say. A place without an entry has only its keeper. They are fixed here, so every machine knows them, and they use new numbers (keys of <see cref="NpcKind.Hand"/>, speaker ids from <see cref="PlaceRules.HandSpeakerId"/>) that no earlier content used.</summary>
public static class PlaceHands
{
    private static readonly Lazy<IReadOnlyList<PlaceHand>> all = new(() => [.. Build()]);

    /// <summary>Gets every extra resident, in order of place and number.</summary>
    public static IReadOnlyList<PlaceHand> All => all.Value;

    /// <summary>Returns the extra residents of a place, in order of their number.</summary>
    public static IEnumerable<PlaceHand> Of(string key)
        => All.Where(h => h.Key == key);

    /// <summary>Returns the keys of the places that have more than one resident.</summary>
    public static IEnumerable<string> Places()
        => All.Select(h => h.Key).Distinct();

    /// <summary>Returns the extra resident with a speaker id, or null.</summary>
    public static PlaceHand? OfSpeaker(int speaker)
        => All.FirstOrDefault(h => h.SpeakerId == speaker);

    /// <summary>Returns the extra resident with the number of a place and a person, or null.</summary>
    public static PlaceHand? Get(int location, int index)
        => All.FirstOrDefault(h => h.Location.Id == location && h.Index == index);

    private static IEnumerable<PlaceHand> Build()
    {
        yield return new PlaceHand("round", 1, "Marnie", "Cook", "Burns the toast and blames the toaster, which is a pot.", DialogueTone.Funny, SpecialCatalog.Look(true, 3, 4, 2, 6, 1, accessory: 12, vest: 13), HandPose.Work, WeaponStyle.FryingPan, new HandVoice
        {
            First = "Hello! I am Marnie, I cook what Dutch pours over. Do not order the soup, it is a rumour.",
            Back = "Back again, {player}? Sit down before Dutch charges you for standing.",
            About = "I cooked for the late shift at the hospital canteen. Now I cook for the late shift at the end of the world. Same hours, worse tips.",
            Work = "Whatever the cellar gives me goes in a pot and onto a plate. Dutch pours, I stir, and nobody asks which came first.",
            Keeper = "Dutch laughs loudest when he is scared, and the bar has never been so loud. He sleeps with a bat under the counter and a bell on the door. Do not tell him I told you.",
            Advice = "Stay for one drink and go home before the dark. The street gets friendly after the sun goes, and not in a good way.",
            Chat = ["I keep the stove low so the smoke is thin. Smoke on this roof is an invitation.", "There is a rule here: anyone who breaks a glass washes ten. We have a lot of clean glasses."],
            Bye = "Mind the step, {player}. And the bell.",
            Barks = ["Hot pan, hot pan!", "Somebody taste this for me.", "Salt, where is the salt."],
        });
        yield return new PlaceHand("clinic", 1, "Tamsin", "Nurse", "Smiles with her eyes because her hands are always full.", DialogueTone.Gentle, SpecialCatalog.Look(true, 2, 6, 3, 7, 2, accessory: 4, vest: 16), HandPose.Work, WeaponStyle.None, new HandVoice
        {
            First = "Oh, hello. Sit, let me look at that. I am Tamsin, I hold the lamp while the doctor works.",
            Back = "{player}. Good, you are on your feet. Let me see the hands.",
            About = "I was a ward nurse before. The doctor found me on the second night, trying to wash a floor that did not need it. I have been useful since.",
            Work = "I boil the instruments, fold the sheets and sit with whoever the doctor cannot. The cot by the wall is always made, in case.",
            Keeper = "Dr. Okafor has not slept properly in weeks. If you want to do him a kindness, bring bandages and do not ask how he is.",
            Advice = "Wash your hands, even when there is no water to spare. Especially then.",
            Chat = ["We keep the lamp low at night so the street sees a shut house. It is not true, but it helps.", "I painted the cross on the flag myself. It is the only thing here nobody has had to ask the meaning of."],
            Bye = "Be careful out there, {player}. Come back in one piece, or at least in a few.",
            Barks = ["Hold still, please.", "Boil it again.", "Quiet, he is sleeping."],
        });
        yield return new PlaceHand("seeds", 1, "Jory", "Farmhand", "Eats one seed for every ten he plants and thinks nobody has noticed.", DialogueTone.Jumpy, SpecialCatalog.Look(false, 4, 3, 4, 3, 3, headwear: 6, accessory: 2, vest: 17, pack: 3), HandPose.Work, WeaponStyle.Pipe, new HandVoice
        {
            First = "Shh, there are sprouts on that tray. I am Jory. I water things. Mr. Reed does the talking.",
            Back = "{player}! The beans are up two fingers. Do not tell the crows.",
            About = "I came for a sack of feed on the first day and never went home. There was nothing to go home to, and the trays needed turning.",
            Work = "Seed trays by the lamp, water from the barrel, and a pipe in the corner for anything that tries the back door. Nothing has tried twice.",
            Keeper = "Mr. Reed talks to the plants more kindly than to people, but he fed me when I had nothing. I would hold the door against anything for him.",
            Advice = "If you see green in a crack in the road, it is worth stopping for. Things grow where people have stopped walking.",
            Chat = ["The trays sit in the window with one plank off, for the light. Mr. Reed says a plant that cannot see the sun will not try.", "I hear them at night, you know. The ones outside. They walk past and never stop here. I do not know why."],
            Bye = "Mind the trays, {player}. Please. Mind them.",
            Barks = ["Come on, little ones.", "Two fingers! Two!", "Not the sacks, not the sacks."],
        });
        yield return new PlaceHand("arms", 1, "Cass", "Apprentice", "Cleans every barrel twice and asks permission to do it a third time.", DialogueTone.Friendly, SpecialCatalog.Look(true, 5, 2, 1, 5, 4, headwear: 3, accessory: 9, vest: 4), HandPose.Work, WeaponStyle.None, new HandVoice
        {
            First = "Hi! I am Cass. Do not touch the left bench, it is loaded, and the right bench is also loaded. Ines says that is the point.",
            Back = "Back, {player}! Ines let me file a sear today. Only a little.",
            About = "I was fixing bicycles when this started. Ines said a gun is a bicycle that will not forgive you, and hired me on the spot.",
            Work = "I sort the brass, sweep the filings and hold the lamp while Ines works. Next year she says I can hold a file.",
            Keeper = "Ines never sits with her back to a door and never lets me either. She trusts exactly four people. I am working on being the fifth.",
            Advice = "If a gun jams, count to three before you look down. Everything you need to know happens in those three seconds.",
            Chat = ["The target on the wall is the only thing here Ines is allowed to hit. She has asked for a second.", "We keep the shutter bar across the front at night and the rifle on the pegs by the door. It has never needed more than that."],
            Bye = "Go safe, {player}. Bring the brass back if you can.",
            Barks = ["Count to three.", "Clean it again.", "Do not touch the left bench."],
        });
        yield return new PlaceHand("arms", 2, "Boone", "Door guard", "Looks out the window so often the glass has a groove.", DialogueTone.Grim, SpecialCatalog.Look(false, 6, 1, 0, 1, 0, headwear: 4, accessory: 5, vest: 8, beard: 3), HandPose.Guard, WeaponStyle.Rifle, new HandVoice
        {
            First = "Hands where I can see them. Good. I am Boone. I watch the street, Ines watches the bench.",
            Back = "{player}. Quiet out there today. That is never a good sign.",
            About = "I was a night watchman. Same job, better weapon and longer nights.",
            Work = "Window, door, window. If it moves twice I tell Ines. If it moves three times I stop telling anyone.",
            Keeper = "Ines pays in rounds and I would take them over money. She is the best shot I have seen, and she hates being told so.",
            Advice = "Never use the front door twice in a row at the same hour. Whoever is watching learns your habits faster than you do.",
            Chat = ["I sleep in the chair. The bed is for people who do not mind being surprised.", "Planks on the glass, all but the one I need. Do not touch the plank."],
            Bye = "Mind the street. It is watching back.",
            Barks = ["Movement, left.", "Nothing. Still nothing.", "Keep it low."],
        });
        yield return new PlaceHand("kitchen", 1, "Wilbur", "Kitchen hand", "Hums while he scrubs and stops when someone listens.", DialogueTone.Friendly, SpecialCatalog.Look(false, 3, 5, 1, 9, 2, accessory: 18, vest: 13, beard: 2), HandPose.Work, WeaponStyle.Cleaver, new HandVoice
        {
            First = "Oh! Hello. I am Wilbur. I wash. Odessa cooks. It is a good arrangement, nobody argues about it.",
            Back = "There you are, {player}. Odessa kept the heel of the loaf for you.",
            About = "I washed dishes in the diner for eleven years. When the street went quiet I kept washing. It is steadying work.",
            Work = "Dishes, onions, firewood and the door. The door is the hard one, it sticks, and Odessa does not like a stranger who has to knock twice.",
            Keeper = "Odessa lost her husband the second day and kept the stove lit. She will not say it, but the pot is always bigger than we need, in case he comes back.",
            Advice = "Never walk in with a full pack on your back and an empty belly. Eat first, loot second. Odessa's rule.",
            Chat = ["I scrub the same pot every morning. It is the most honest thing I own.", "There is a cleaver on the hook for the chickens. Nothing has asked for it, so far, but one of us checks it every night."],
            Bye = "Come hungry next time, {player}. That is the best sauce.",
            Barks = ["Plates, plates, plates.", "Who left the onion?", "Two minutes on that pot."],
        });
        yield return new PlaceHand("reading", 1, "Hattie", "Assistant", "Mends every spine she finds and shushes the mice.", DialogueTone.Practical, SpecialCatalog.Look(true, 1, 7, 5, 11, 2, accessory: 6, vest: 11), HandPose.Work, WeaponStyle.None, new HandVoice
        {
            First = "Voices down, please. I am Hattie. The Professor keeps the ideas, I keep the shelves.",
            Back = "{player}. Yes, I remember you. You returned the book with the page folded back, and I forgave it.",
            About = "A student, then a volunteer, then I stopped being able to tell the difference. Now I mend, shelve and stop the lamp from setting anything alight.",
            Work = "Catalogue, glue and lamp. There is a ledger by the window and everything that leaves the room is in it.",
            Keeper = "Edmund whistles when he thinks nobody can hear, and I have never told him I can. It is the only music left in the building and I would not be without it.",
            Advice = "If you are hunting for a place, check the ledger of old street names. Nobody guards a map as well as a good librarian does.",
            Chat = ["We keep the boards on every window but the one over the reading table. Edmund says a book deserves a view.", "A shelf that falls on a person is the only crime I have seen in here. I take it very seriously."],
            Bye = "Quietly out, please, {player}. And mind the hinges.",
            Barks = ["Shh.", "Not that shelf.", "Where is the glue."],
        });
        yield return new PlaceHand("sanctuary", 1, "Brother Tomas", "Assistant", "Keeps the candles lit as if each one were a person.", DialogueTone.Gentle, SpecialCatalog.Look(false, 2, 9, 4, 12, 4, accessory: 11, vest: 22), HandPose.Idle, WeaponStyle.None, new HandVoice
        {
            First = "Peace, friend. I am Tomas. Sister Agnes says the words, I light the way to them.",
            Back = "{player}. The lamp by the door was left lit for you. It is always left lit for someone.",
            About = "I rang the bell here for nine years. Now I tend the candles and the door. Both need a steady hand.",
            Work = "I carry the water, mend the pews and keep the little bell on the door. It rings for a friend and for the other kind, and we know which by the way it rings.",
            Keeper = "Sister Agnes prays before every meal and sometimes after, and she is the hardest person here to surprise. If you want to be trusted, be patient with her.",
            Advice = "Nothing will follow you through the door if you come in calm. I do not know why. We have stopped asking.",
            Chat = ["The candles never go out here. We have wondered about that too.", "The bell on the door is for us, not for them. Whoever rings it twice is a stranger and gets a lamp in the face."],
            Bye = "Go in peace, {player}. And in a hurry, if need be.",
            Barks = ["Light, then dark, then light.", "Mind the candle.", "Hush."],
        });
        yield return new PlaceHand("post", 1, "Reyes", "Deputy", "Salutes the marshal and never quite gets the time right.", DialogueTone.Practical, SpecialCatalog.Look(false, 5, 0, 0, 2, 0, headwear: 9, accessory: 3, vest: 6), HandPose.Guard, WeaponStyle.Rifle, new HandVoice
        {
            First = "Halt. State your business. ...Fine, I am the deputy, Reyes. State it anyway, the marshal likes a record.",
            Back = "{player}. On the board you are a friend. In my book you are a friend who did not wipe their boots.",
            About = "I was a patrol officer for two years. Now I am the only officer left who has a hat. It is a good hat.",
            Work = "I stand at the window and the door. The marshal does the paper, the radio and the deals. I do the part where nobody gets in.",
            Keeper = "Marshal Cobb is always first to volunteer and last to complain. He has not slept in the cell block since the first week. He says the cot is for visitors. It has never had one.",
            Advice = "Keep to the lit streets after dark. We hang a lamp at the post door for exactly that reason.",
            Chat = ["The sandbags by the door are mine. Do not lean on them.", "There is a rope on the bell that runs to the cell block. If it rings at night, the marshal comes out with a shotgun and a very bad temper."],
            Bye = "Move along, {player}. Safely.",
            Barks = ["Clear.", "Clear. Still clear.", "Hat, hat, where is my hat."],
        });
        yield return new PlaceHand("salvage", 1, "Teo", "Apprentice", "Cannot pass a broken engine without opening it.", DialogueTone.Friendly, SpecialCatalog.Look(false, 4, 8, 3, 8, 3, headwear: 5, accessory: 1, vest: 12), HandPose.Work, WeaponStyle.Crowbar, new HandVoice
        {
            First = "Hi, hi, careful of the jack. I am Teo. Mabel does the thinking, I do the lifting.",
            Back = "{player}! The truck made a noise today. A good one.",
            About = "I swept the yard for a summer and never stopped. Mabel says the best mechanics start by carrying things.",
            Work = "I hold the lamp, sort the bolts and feed the stove. I am allowed to turn exactly one wrench per day, and I have not decided which.",
            Keeper = "Mabel has a dry joke for every disaster, and a disaster for every joke. I think the jokes are how she stays steady.",
            Advice = "Never lean on anything with wheels. It will always roll the way you do not want it to.",
            Chat = ["We stack barrels by the gate. If anything leans on them, they fall, and Mabel hears it from the back.", "The engine on the stand is for show. Mostly. It runs, but we only start it when there is a reason."],
            Bye = "See you, {player}! If it makes a noise, bring it by.",
            Barks = ["Hand me the ten.", "Mind the jack!", "It is only a little oil."],
        });
        yield return new PlaceHand("hall", 1, "Dee", "Assistant coach", "Counts everyone in and everyone out, twice, out loud.", DialogueTone.Friendly, SpecialCatalog.Look(true, 6, 3, 2, 4, 1, headwear: 2, accessory: 13, vest: 2), HandPose.Work, WeaponStyle.None, new HandVoice
        {
            First = "One, two, and you make three! I am Dee. Coach does the shouting, I keep the roll.",
            Back = "{player}! Back again. Roll call, roll call.",
            About = "I was the one who handed out the bibs. Now I hand out the bedrolls, which is a promotion nobody asked for.",
            Work = "Mats, water, the roll and the lamp. Everyone who sleeps here signs the board and everyone who leaves signs out.",
            Keeper = "Coach Briggs coached a kids' football team once and still yells it, even in his sleep. He calls the street his opposing team. We have not lost yet.",
            Advice = "Train in the morning, sleep at dusk. The street only wakes up when the light goes.",
            Chat = ["Everyone here has a number and a bunk. Mine is the one nearest the door.", "We put a bell on the door and a rope across the mat. Nothing silent comes through here."],
            Bye = "Eyes up, {player}! Come back in one piece, that is an order.",
            Barks = ["Count off!", "Water break!", "One, two, three."],
        });
        yield return new PlaceHand("hall", 2, "Rufus", "Night watch", "Sits where the draught is, so he cannot fall asleep.", DialogueTone.Grim, SpecialCatalog.Look(false, 7, 1, 1, 10, 0, headwear: 7, accessory: 2, vest: 9, beard: 5), HandPose.Guard, WeaponStyle.Bat, new HandVoice
        {
            First = "Quiet. I am Rufus. If you came to fight, wait for Coach. If you came to sleep, take a mat.",
            Back = "{player}. Stay low by the window, will you. It is the one with the plank missing.",
            About = "I worked the door at a club before this. Same job, tougher crowd, no tips.",
            Work = "Window, door, window. I wake the coach if it moves, and the street if it does not.",
            Keeper = "Briggs yells because he is afraid, and he is afraid because he cares. It is the best reason I know to follow someone.",
            Advice = "Never stand in the doorway. Step through it, or stay out. The in-between is where you get grabbed.",
            Chat = ["The bat has a name. I will not tell you what it is.", "The sandbags are for the draught. And for the other reasons."],
            Bye = "Mind your back, {player}.",
            Barks = ["Quiet.", "Down.", "Still there."],
        });
        yield return new PlaceHand("ferry", 1, "Moll", "Deckhand", "Coils a rope when she is nervous and the floor is full of rope.", DialogueTone.Jumpy, SpecialCatalog.Look(true, 5, 6, 0, 2, 3, headwear: 8, accessory: 14, vest: 20), HandPose.Guard, WeaponStyle.Knife, new HandVoice
        {
            First = "You are not off the boat, are you? No. I am Moll. I keep the lantern lit and the ropes dry.",
            Back = "{player}. Quill was asking if you had gone under. I said no, you looked too stubborn.",
            About = "I crewed a ferry for two summers. When it stopped running I stayed with the captain. He is not a captain any more, but I forgot to stop.",
            Work = "I watch the water side and the street side. Quill takes the deals, I take the late visitors.",
            Keeper = "Quill will not say where he came from. I have never asked. Nobody here has. It is why we get along.",
            Advice = "If you hear a bell and it is not the door, it is the river. Go inside and shut the shutters.",
            Chat = ["We keep the crates by the door. Anything that wants in has to climb them first.", "The lantern on the sill is a signal. I will not say for whom."],
            Bye = "Fair wind, {player}. Or at least a quiet one.",
            Barks = ["Hold the line.", "Something on the water.", "Coil it, coil it."],
        });
        yield return new PlaceHand("seams", 1, "Anya", "Apprentice", "Pins her own sleeve to the bench when she is thinking.", DialogueTone.Gentle, SpecialCatalog.Look(true, 2, 10, 5, 12, 1, accessory: 8, vest: 3), HandPose.Work, WeaponStyle.None, new HandVoice
        {
            First = "Oh, mind the pins, please. I am Anya. Lucille measures, I cut, and the cat sleeps on the good wool.",
            Back = "{player}. The coat you brought is nearly done. Nearly. Lucille is frowning at it.",
            About = "I was a seamstress's daughter. When the shop closed I sewed through the dark and nobody told me to stop.",
            Work = "I cut the cloth, keep the thread and sit at the machine when the lights allow. When they do not, I stitch by hand and by candle.",
            Keeper = "Lucille keeps a notebook of every street she has crossed. I think she is mapping her way home and has not told herself.",
            Advice = "Wear something dull on the street. Bright cloth is a flag, and not the friendly kind.",
            Chat = ["We hung the washing on a line at the back. It is not for drying. It is for telling the street we are in.", "A sleeve should be loose at the elbow and tight at the wrist. It is the only thing I know for sure."],
            Bye = "Mind the hems, {player}. They catch.",
            Barks = ["Pins, pins.", "Hold the end, please.", "Nearly done."],
        });
        yield return new PlaceHand("sparks", 1, "Ozzie", "Relay operator", "Taps the desk to the rhythm of whatever he is hearing in the headset.", DialogueTone.Jumpy, SpecialCatalog.Look(false, 3, 2, 3, 6, 2, accessory: 15, vest: 14), HandPose.Work, WeaponStyle.None, new HandVoice
        {
            First = "Shh! Sorry. Shh. Hello. I am Ozzie. I listen while Sparks talks.",
            Back = "{player}. Good. The band was quiet all morning. I do not like quiet.",
            About = "I fixed phones before, then antennas. Now I fix the one thing that still carries a voice across the river.",
            Work = "Headset on, notebook open, hand on the dial. I log every voice on the band and Sparks tells me which ones to be afraid of.",
            Keeper = "Sparks hums when nervous, and the house has never been so musical. When the set goes quiet, Sparks stops humming. That is how I know.",
            Advice = "If you hear music on the band at night, do not follow it. That is not a rule, it is a lesson.",
            Chat = ["We run a cable out the back to the antenna on the roof. Do not step on it. Please.", "There is a voice that signs off with a number every night at nine. I have never found who it is."],
            Bye = "Go quietly, {player}. And switch the headset off if you borrow it.",
            Barks = ["Static, static.", "Did you hear that?", "Nine o'clock."],
        });
        yield return new PlaceHand("paws", 1, "Kit", "Kennel hand", "Smells of wet dog and apologises to the furniture.", DialogueTone.Friendly, SpecialCatalog.Look(true, 4, 5, 1, 3, 3, headwear: 1, accessory: 10, vest: 15), HandPose.Work, WeaponStyle.Pipe, new HandVoice
        {
            First = "Hi! Do not mind the fur, it is everywhere. I am Kit. I feed, brush and sing to the ones Dr. Priya fixes.",
            Back = "{player}! The dogs knew you were coming. They were right, they are always right.",
            About = "I walked dogs for pocket money. Now I walk them around the room, because the street is not for dogs anymore.",
            Work = "Water, bandages and blankets for the patients, and a lot of talking to the ones who cannot answer back.",
            Keeper = "Dr. Priya talks to a stuffed rabbit and pretends not to. I pretend not to notice. We have an arrangement.",
            Advice = "A dog that follows you is worth ten that fight for you. Share your food, and do not look away.",
            Chat = ["We keep the door barred and the bell on the latch. The dogs hear it before we do.", "Stray cats come to the back and sit. We feed them. I think they are what holds the house together."],
            Bye = "Bye, {player}! Pat a dog for me.",
            Barks = ["Good girl.", "Water, who has the water?", "Shh, he is sleeping."],
        });
        yield return new PlaceHand("cutlery", 1, "Rosa", "Daughter", "Hones a blade with her thumb while she talks and never loses a fingertip.", DialogueTone.Grim, SpecialCatalog.Look(true, 5, 0, 0, 1, 0, headwear: 3, accessory: 16, vest: 5), HandPose.Work, WeaponStyle.Cleaver, new HandVoice
        {
            First = "Do not touch anything on the rack. It is all sharp and my father has counted it. I am Rosa.",
            Back = "{player}. You came back. Most people stop at the door and think about it.",
            About = "The Daughter in Ferro and Daughter. I held the stone for six years before I held a blade. Now I hold both.",
            Work = "I grind, strop and test. Father tests the edge on his arm. I test it on a sheet of paper, like a person with sense.",
            Keeper = "Ferro says little and means more. He built the place with his own hands and he sleeps with the best knife we ever made under his pillow.",
            Advice = "A dull knife is more dangerous than a sharp one. It slips, and then it is not your friend.",
            Chat = ["The stone rings when it is right. You learn to listen.", "We hang the finished blades on the wall by the door. Anyone who comes through learns to keep their hands to themselves."],
            Bye = "Keep your edges clean, {player}.",
            Barks = ["Strop, strop.", "That one rings true.", "Do not touch the rack."],
        });
    }
}
