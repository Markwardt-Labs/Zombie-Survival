namespace Markwardt.ZombieSurvival;

/// <summary>The personal stories of the people met in the city, and who has which. Everything follows from the world seed and the ids, so every peer and every loaded save agree and nothing is saved but the flag of a done favour. A city holds fewer waiting survivors than there are stories, so no two of them share one.</summary>
public static class SurvivorStories
{
    /// <summary>The experience a done favour gives in the skill of its story.</summary>
    public static readonly int FavourXp = 15;

    /// <summary>The trust a done favour raises.</summary>
    public static readonly int FavourTrust = 2;

    private static readonly Dictionary<SurvivorTrade, string[]> work = new()
    {
        [SurvivorTrade.Cook] =
        [
            "I cooked for a diner on the corner for eleven years. Give me a few beans and a pot and I will keep a crowd fed.",
            "School kitchen. Four hundred lunches a day on one working oven. Feeding a dozen is a holiday.",
            "I baked nights. Up at two, bread out at six. I still wake at two, with nothing to knead.",
            "I ran a noodle cart by the station. I can smell when a pot is about to catch from across a room.",
            "Ship's galley, three years. If it can be boiled on a floor that moves, I have boiled it.",
        ],
        [SurvivorTrade.Nurse] =
        [
            "I was a night nurse at the clinic. I can patch a bite, but I cannot do much about what comes after.",
            "I did home visits for old people. You learn to dress a wound on a kitchen table, with a cat watching.",
            "Ambulance, five years. I am calm when things bleed. It is the quiet that gets to me.",
            "School nurse. Scraped knees, mostly. I have had to learn the rest very quickly.",
            "I was two exams short of being a vet. People are easier. They usually tell you where it hurts.",
        ],
        [SurvivorTrade.Mechanic] =
        [
            "I kept engines running. Cars, generators, once a whole bakery oven. If it turns, I can fix it.",
            "Lift repair. Twenty floors of cables and nobody thinks about you until you are late.",
            "Bus depot, night shift. I could change a clutch half asleep, and often did.",
            "I fixed farm machinery. Out there you make the part yourself or you wait a month.",
            "Bicycles. Laugh if you like. Which of your machines still runs without fuel?",
        ],
        [SurvivorTrade.Carpenter] =
        [
            "Framing houses, mostly. Doors and walls are my business. A good wall buys you a good night.",
            "Cabinets and stairs. I like a joint that closes without a nail. These days I use all the nails.",
            "I built stage sets. Everything looked solid and none of it was. I have since changed my standards.",
            "Boat yard. If I can keep the sea out of a hull, I can keep a few of those things out of a hall.",
            "I made coffins with my uncle. Business is bad. Nobody stays put long enough.",
        ],
        [SurvivorTrade.Scout] =
        [
            "I ran deliveries on foot and on a bike. I know the back ways, the alleys and the roofs.",
            "Meter reader. Every yard, every cellar door, every dog on this side of town.",
            "I led walking tours. Old Town, ghost stories, two hours. I have stopped telling the ghost stories.",
            "Window cleaner. You see a lot from a ladder, and you learn which ledges hold.",
            "I surveyed for the water board. I know what runs under these streets, and some of it walks now.",
        ],
        [SurvivorTrade.Soldier] =
        [
            "Reserves. Two tours and a lot of drills. I can hold a door as long as anyone.",
            "Army cook for a year, then infantry. I can feed you or guard you. Not both at once.",
            "I drove supply trucks in a convoy. Mostly waiting, then ten very long seconds.",
            "Night guard at the docks. Not a soldier, strictly. I own the boots and I know the shift.",
            "Field engineer. Bridges up, bridges down. I would give a lot for one quiet bridge.",
        ],
        [SurvivorTrade.Farmer] =
        [
            "I farmed forty acres before this. Seeds are hard to find, but soil is soil.",
            "Allotment, not a farm. Nine metres of leeks and I defended them like a border.",
            "Orchard hand. Apples, pears, a ladder and a bad shoulder.",
            "Dairy. Up at four for twenty years. The dead are less stubborn than a cow.",
            "I grew mushrooms in a cellar. Dark, damp, quiet. I was ready for this before anyone.",
        ],
    };

    /// <summary>Gets every story, in a fixed order. Add new ones at the end.</summary>
    public static IReadOnlyList<SurvivorStory> All { get; } =
    [
        new("radio", Belonging.Radio, "radio", SurvivorHabit.None,
            "I stayed for the broadcasts. Every evening at six, a voice. I did not want to walk out of range.",
            "That radio was my father's. It still hisses, and some nights I think there are words in it.", "It is dying, though. A couple of batteries would settle it.",
            "Listen. Hear that? Someone reading names. I thought I had imagined it.", "It plays at six. I sit by it and pretend I have somewhere to be after.", "battery", 2, "mapfragment", 1, SkillKind.Scavenging,
            ["Six o'clock yet? Come on, speak.", "Only hiss. Only ever hiss."]),
        new("photo", Belonging.Photograph, "photograph", SurvivorHabit.None,
            "We said we would meet here if the phones went. I am the one who came.",
            "That is my sister and her two. The glass broke when I climbed in.", "If you had a bit of tape, I would stop cutting my fingers on it.",
            "There. All in one piece again. As much as anything is.", "I still look at it. I just bleed less.", "tape", 1, "bandage", 2, SkillKind.Medicine,
            ["She will turn up. She is always late.", "You two would have grown by now."]),
        new("pot", Belonging.CookingPot, "pot", SurvivorHabit.Cook,
            "I followed the smell of somebody's gas ring. They had gone. The pot was still warm.",
            "Best pot I have ever owned. Heavy bottom. I carried it three streets and left my coat behind.", "It is empty, which is the whole problem. A tin of beans would do.",
            "Sit down a minute. No? Then take some with you, at least.", "Something is always simmering in it now, even if it is only water.", "beans", 1, "tea", 2, SkillKind.Crafting,
            ["Needs something. Needs everything.", "Watched pot. I know, I know."]),
        new("toolbox", Belonging.Toolbox, "toolbox", SurvivorHabit.Craft,
            "I came to fix a boiler, the week it started. Nobody has paid me yet.",
            "Thirty years of collecting those tools. Every one has a notch where my thumb goes.", "I am out of nails, and a tool without nails is a paperweight. Ten would do me.",
            "Now we are talking. Watch that stair, I am about to make it safe.", "I find something to fix every hour. It keeps my head quiet.", "nails", 10, "scrap", 6, SkillKind.Crafting,
            ["That hinge. It offends me.", "Where did the ten mil go?"]),
        new("drawing", Belonging.Drawing, "drawing", SurvivorHabit.None,
            "I was minding a neighbour's boy. His mother came for him. I stayed in case they come back.",
            "He drew that for me. The tall one with the square hands is supposed to be me.", "I promised him sweet things when it was over. If you have an energy bar, I will save it for him.",
            "He will pretend not to like it. Thank you.", "The bar is under the drawing. I am not allowed to eat it. I set that rule.", "bar", 1, "cloth", 4, SkillKind.Stealth,
            ["He had the sun wearing a hat.", "Not eating the bar. Not eating it."]),
        new("boots", Belonging.Boots, "boots", SurvivorHabit.Craft,
            "I walked in from the ring road. Four days. My feet gave out right at this door.",
            "Those boots did sixty miles. The left sole is talking back now.", "A strip of tape and they would manage sixty more.",
            "Good as new. Better, since I broke them in.", "I polish them with spit. A person has to have standards.", "tape", 2, "rope", 2, SkillKind.Stealth,
            ["My toes can see daylight.", "One more road in you two."]),
        new("guitar", Belonging.Guitar, "guitar", SurvivorHabit.None,
            "I was playing at a wedding two doors down. It did not end well. I kept the guitar.",
            "Five strings and a space where the sixth was. I only play it with my hand flat on it, so it makes no noise.", "A bit of wire would make a poor sixth string. Poor is fine.",
            "Listen to that, all six. Quietly. Very quietly.", "I play when the street is clear. You will not hear it unless you are close.", "wire", 1, "coffee", 2, SkillKind.Stealth,
            ["Hum it. Do not strum it.", "How did that second verse go?"]),
        new("birdcage", Belonging.Birdcage, "birdcage", SurvivorHabit.None,
            "I would not leave without the bird, and the bird would not travel. So here we are.",
            "His name is Admiral. He has stopped singing, which is sensible of him.", "He likes a bit of apple. I have not seen one in a week.",
            "Look at him. He is pretending he is not delighted.", "He chirps now. Once, in the morning. I tell him to hush and hope he does not.", "apple", 1, "battery", 2, SkillKind.Scavenging,
            ["Hush, Admiral.", "Eat your crumbs. That is all there is."]),
        new("suitcase", Belonging.Suitcase, "suitcase", SurvivorHabit.None,
            "I had a train ticket for that Monday. I am still packed.",
            "Everything I chose to keep is in there. I chose badly. Three scarves and no tin opener.", "The handle has come off. A length of rope would let me carry it again.",
            "That will do. If we leave, I can leave properly.", "Packed, strapped and by the door. One day.", "rope", 1, "fruit", 2, SkillKind.Scavenging,
            ["The nine fifteen will not be running.", "Why did I pack a bathing suit?"]),
        new("knitting", Belonging.Knitting, "knitting", SurvivorHabit.None,
            "I came up to borrow wool from the woman who lived here. She is not coming back for it.",
            "I knit so my hands have something to do besides shake. This is the same scarf, unpicked and started over.", "I need something new to work with. A few rags of cloth, torn into strips.",
            "Strips of three colours. This one gets finished.", "It is long enough for two necks now.", "cloth", 4, "bandage", 3, SkillKind.Medicine,
            ["Knit one, listen, knit one.", "Dropped a stitch. Dropped several."]),
        new("chess", Belonging.Chessboard, "chessboard", SurvivorHabit.Clerk,
            "My neighbour and I had a game going. I came over to make my move. He never made his.",
            "I play both sides. I am losing to myself, which takes talent.", "My eyes go at dusk. A cup of tea keeps me sharp.",
            "Ah. Now he is in trouble. Whoever he is.", "Mate in four. I have been saying that for a week.", "tea", 1, "painkillers", 1, SkillKind.Marksmanship,
            ["Bishop takes... no. No.", "Your move, old man."]),
        new("violin", Belonging.ViolinCase, "violin case", SurvivorHabit.None,
            "I had an audition across town. I got as far as this building.",
            "I have not opened the case since. If I open it, I will want to play, and playing is a dinner bell.", "The latch broke. A scrap of wire would hold it shut, and I could stop worrying.",
            "Shut tight. It will wait for a better year. So will I.", "I practise the fingering on my arm. Nobody has complained.", "wire", 1, "soda", 2, SkillKind.Stealth,
            ["Scales on my sleeve. Up and down.", "I would give a lot to hear one note."]),
        new("wheel", Belonging.BikeWheel, "bicycle wheel", SurvivorHabit.Craft,
            "Somebody stole the rest of my bike. In an apocalypse. I took what was left and came inside.",
            "Look at the true on that wheel. Not a wobble. A shame to waste it.", "If I had a bit of scrap I could rig it to charge something.",
            "Spin it and the little lamp glows. Do not tell me I wasted my youth.", "It hums when I turn it. Light for the price of a sore wrist.", "scrap", 5, "battery", 3, SkillKind.Mechanics,
            ["Spin. Count. Spin.", "Somewhere a thief has my saddle."]),
        new("seeds", Belonging.SeedTray, "seed tray", SurvivorHabit.None,
            "The garden centre was burning. I saved one tray and ran until I reached a south window.",
            "Tomatoes. Or possibly weeds. I will not know for a month and I am prepared to wait.", "They are dry. One bottle of water, and not for me.",
            "See that green? That is next summer. Take some of what I saved.", "Two new leaves since you left. I counted twice.", "water", 1, "fruit", 3, SkillKind.Scavenging,
            ["Grow, you stubborn things.", "Not too much sun. Not too little."]),
        new("recipes", Belonging.RecipeTin, "recipe tin", SurvivorHabit.Cook,
            "I came back for my grandmother's tin. By the time I had it, the street had filled.",
            "Every card in her hand. Half the quantities say 'enough'.", "I want to try one. Beans are close to what she meant, if you can spare two tins.",
            "That is it. That is her kitchen. I had forgotten the smell.", "I am copying the cards out, in case the tin gets lost.", "beans", 2, "jerky", 3, SkillKind.Crafting,
            ["A pinch. How big is a pinch, Nan?", "Card forty. Dumplings. I wish."]),
        new("docbag", Belonging.DoctorBag, "leather bag", SurvivorHabit.None,
            "The doctor on this floor went out to help someone. I was told to mind the bag.",
            "Her bag. Most of it is gone. I keep what is left clean.", "Antiseptic is what it misses most. One bottle.",
            "She would have thanked you properly. I will do my best.", "Stocked and shut. Ready for her, or for whoever needs it.", "antiseptic", 1, "splint", 2, SkillKind.Medicine,
            ["She said an hour. It was an hour.", "Clean hands, clean tools."]),
        new("typewriter", Belonging.Typewriter, "typewriter", SurvivorHabit.Clerk,
            "I wrote notices for the council. The last one said stay indoors. I am a rule follower.",
            "I am writing down what happened to this street. Somebody should, and it will not be anyone official.", "The ribbon is bone dry. Strange as it sounds, a little coffee will wet it brown.",
            "Brown ink. Historians will think it very tasteful.", "Page sixty. You are in it now. I was kind.", "coffee", 1, "mapfragment", 1, SkillKind.Scavenging,
            ["Chapter nine. The dog on the stairs.", "No, strike that. Too cheerful."]),
        new("camera", Belonging.Camera, "camera", SurvivorHabit.None,
            "I was taking pictures of the roadblocks. I stayed to get one more.",
            "Six frames left on the roll. I have been saving them for something that is not terrible.", "The meter wants a battery. One will do.",
            "Hold still. There. That is the first good one since spring.", "Five frames left. I am choosy.", "battery", 1, "flare", 1, SkillKind.Marksmanship,
            ["Good light. Nothing to point it at.", "Smile. No, do not."]),
        new("teapot", Belonging.Teapot, "teapot", SurvivorHabit.Cook,
            "I put the kettle on and the power went. I have been waiting it out ever since.",
            "Blue china. Two cups survived, which is one more than I need.", "If you had tea, I could use the second cup.",
            "Sit. Sip. That is the whole ceremony.", "The second cup stays out, for whoever comes next.", "tea", 2, "painkillers", 2, SkillKind.Medicine,
            ["Warm the pot first. Always.", "Milk. Do not think about milk."]),
        new("rod", Belonging.FishingRod, "fishing rod", SurvivorHabit.Craft,
            "I went to the water, saw what was floating in it and came uphill.",
            "A good rod. I will use it again when the river is only a river.", "The line snapped. A bit of wire would make a trace.",
            "Strung. One of these mornings I will bring back supper.", "I cast into the sink for practice. Nothing biting.", "wire", 1, "jerky", 3, SkillKind.Mechanics,
            ["That one got away. Years ago.", "Quiet. Fishing."]),
        new("buttons", Belonging.ButtonJar, "jar of buttons", SurvivorHabit.Clerk,
            "My shop was downstairs. I took the jar and the till stayed. Wrong way round, maybe.",
            "Four thousand buttons. I sort them when the scratching starts at the door.", "The lid cracked. Tape would save me crawling after them again.",
            "Sealed. You do not know what peace that is.", "Sorted by colour this week. Next week by size.", "tape", 1, "cloth", 6, SkillKind.Crafting,
            ["Horn, horn, brass, horn.", "One hundred and six greens."]),
        new("sewing", Belonging.SewingMachine, "sewing machine", SurvivorHabit.Craft,
            "I could not carry it down the stairs, so I live where it is.",
            "Treadle machine. No power needed. It has outlived two owners and it means to outlive me.", "Give me some cloth and I will show you what it can do.",
            "Hear that clatter? Here, I made more than I took.", "I run one seam a day, with a blanket over it to hush the noise.", "cloth", 6, "bandage", 4, SkillKind.Crafting,
            ["Easy on the treadle. Quiet.", "A stitch for every one of them."]),
        new("telescope", Belonging.Telescope, "telescope", SurvivorHabit.None,
            "I came to the highest window I could find that still had a lock.",
            "I watch the far roofs. Some have smoke. One had washing, for a week.", "The tripod leg is split. A plank to brace it, and I could look properly.",
            "Steady as a church. There, past the water tank. A light.", "Same light, same window. I wave. They cannot possibly see me.", "planks", 2, "mapfragment", 1, SkillKind.Marksmanship,
            ["Smoke to the north. Cooking, I hope.", "Hello, you. Still there."]),
        new("globe", Belonging.Globe, "globe", SurvivorHabit.None,
            "I taught geography. I was locking up the school and the buses never came.",
            "I spin it and put a finger down. Today I am in Peru, where I assume things are fine.", "The stand has come loose. A few nails and Peru stays upright.",
            "Solid. Now pick somewhere. Anywhere. We will go on paper.", "I have been to forty countries since Tuesday.", "nails", 6, "soda", 3, SkillKind.Scavenging,
            ["Iceland today. Brisk.", "Somewhere on there it is quiet."]),
        new("records", Belonging.RecordPlayer, "record player", SurvivorHabit.None,
            "My neighbours banged on the wall about it for years. I would welcome that now.",
            "Wind up, no mains. One record, one side. I know every scratch.", "The belt perished. A short bit of rope, thinned out, ought to drive it.",
            "Turning. I will put a sock in the horn, I am not daft.", "I play it with the sock in. It sounds far away, which is right.", "rope", 1, "coffee", 3, SkillKind.Mechanics,
            ["Side one again. Always side one.", "Needle down, ears open."]),
        new("plant", Belonging.PottedPlant, "plant", SurvivorHabit.None,
            "I only came to water it for a friend. That was a long time ago.",
            "It is not even mine. It is the one thing in here doing well.", "It could do with a drink. A bottle, if you have one to waste on a fern.",
            "Look at it lift. Tell my friend, if you meet them, that I kept my word.", "New frond. I have named it after you.", "water", 1, "bar", 2, SkillKind.Medicine,
            ["Drink up. Slowly.", "You are doing better than me."]),
        new("books", Belonging.Books, "stack of books", SurvivorHabit.Clerk,
            "The library van broke down outside. I helped myself and then could not leave them.",
            "I have read all of these but one. The one is missing its last chapter.", "I read at night. A battery for the little lamp would be a kindness.",
            "Light! Now, take this. It was marking my place.", "I am on the second reading. The ending is still missing.", "battery", 1, "lockpick", 1, SkillKind.Stealth,
            ["Do not tell me how it ends.", "Chapter twelve. Where was I?"]),
        new("clock", Belonging.MantelClock, "mantel clock", SurvivorHabit.Craft,
            "I wound this clock for an old couple every Sunday. I was doing it when the sirens started.",
            "While it ticks I know what day it is. That is more than most.", "A spring is going. Scrap, and I can cut a new one.",
            "Tick. Better than a heartbeat to fall asleep to.", "Right to the minute, as far as anyone can say.", "scrap", 4, "gears", 2, SkillKind.Mechanics,
            ["Sunday. It is Sunday. Probably.", "Wind it. Eight turns, no more."]),
        new("dog", Belonging.DogBowl, "dog bowl", SurvivorHabit.None,
            "My dog ran at the first shouting. I have stayed where she knows to find me.",
            "I keep the bowl full by the door. Some nights it has been licked clean, and I choose to believe.", "Whatever is in it goes off. A bit of jerky would keep.",
            "In it goes. If she comes, she will know I did not give up.", "I put my ear to the door at dusk. Claws on stairs. Maybe.", "jerky", 1, "rope", 2, SkillKind.Stealth,
            ["Here, girl. Quietly now.", "Bowl is full. Door is shut."]),
        new("bear", Belonging.ToyBear, "toy bear", SurvivorHabit.None,
            "We left in a hurry, in two groups. I took the bear. She was in the other group.",
            "My daughter cannot sleep without him. So someone is not sleeping.", "His arm is coming off. A rag of cloth and I can set it right before I find her.",
            "There. He looks brave again. So must I.", "He sits facing the door. We are both watching it.", "cloth", 2, "whistle", 1, SkillKind.Medicine,
            ["She calls you Captain, does she not?", "We will find her, old bear."]),
        new("pail", Belonging.LunchPail, "lunch pail", SurvivorHabit.Craft,
            "I was on the late shift at the works. The gates shut behind me and I never went home.",
            "My other half packed that pail every day. I have not washed out the last note.", "I have been eating out of it cold. A tin of fruit would feel like a proper day.",
            "Peaches. Sunday food. You are all right.", "I pack it every morning, out of habit. Then I eat it where I sit.", "fruit", 1, "nails", 10, SkillKind.Crafting,
            ["Half now, half at the whistle.", "The note says eat the crusts."]),
        new("easel", Belonging.Easel, "painting", SurvivorHabit.None,
            "I had rented this room to paint the street. The street changed.",
            "I am painting it as it was. Awnings, the fruit stall, the man with the bad hat.", "I have run out of red. Funny. Soda syrup stains like anything.",
            "Awnings. There they are. It nearly looks open for business.", "It is almost finished. I keep finding people to add.", "soda", 1, "flare", 2, SkillKind.Marksmanship,
            ["Was the door green or blue?", "More sky. There was more sky."]),
        new("maps", Belonging.MapRolls, "map case", SurvivorHabit.Clerk,
            "I filed plans at the town office. I took the old ones, which show the doors that were bricked up.",
            "Eighty years of this city, rolled. The new ones lie. The old ones remember cellars.", "They are splitting along the folds. Two strips of tape would save them.",
            "Whole again. Here, I traced you a piece.", "I add a cross wherever someone tells me the dead are.", "tape", 2, "mapfragment", 2, SkillKind.Scavenging,
            ["That alley was not always shut.", "North, then the old coal door."]),
        new("trophy", Belonging.Trophy, "trophy", SurvivorHabit.None,
            "I came back for it. Yes. I know. You do not have to say anything.",
            "County champion, darts, nineteen years running second. Then I won.", "It has tarnished. A bit of cloth and some pride would fix that.",
            "Look at that shine. Stand back, I could still hit a treble.", "I polish it before sleep. It helps more than it should.", "cloth", 1, "painkillers", 2, SkillKind.Marksmanship,
            ["One hundred and eighty.", "Second place never again."]),
        new("lantern", Belonging.Lantern, "lantern", SurvivorHabit.None,
            "I was a crossing keeper. When the trains stopped I walked the line until it got dark here.",
            "I swung that lamp for twenty years. It has not been lit since the last train.", "Two batteries would do it. I rigged it long ago.",
            "Red over green. That means come ahead, friend.", "I light it a moment at midnight. In case something is still running.", "battery", 2, "flare", 2, SkillKind.Stealth,
            ["Nothing on the line tonight.", "The twelve ten is very late."]),
        new("mailbag", Belonging.Mailbag, "mailbag", SurvivorHabit.Clerk,
            "Last round of my route. There were still letters in the bag, and they are not mine to throw away.",
            "Thirty one undelivered. I have not opened any. I have wanted to.", "The seam is going. Rope would lace it up.",
            "Laced. Neither rain nor the walking dead. Here, for your trouble.", "I will deliver them. I have started on the near ones.", "rope", 2, "mapfragment", 1, SkillKind.Scavenging,
            ["Number twelve. Moved away, I hope.", "Postage due. Very overdue."]),
    ];

    /// <summary>Returns the story with an id, or null.</summary>
    public static SurvivorStory? Find(string id)
        => All.FirstOrDefault(s => s.Id == id);

    /// <summary>Returns the things people of a trade say about their old work.</summary>
    public static IReadOnlyList<string> WorkOf(SurvivorTrade trade)
        => work[trade];

    /// <summary>Gives the waiting people of a city their stories, by id: each gets a different one while there are enough, and people of one trade tell of different jobs.</summary>
    public static IReadOnlyDictionary<int, SurvivorStory> Assign(int seed, IEnumerable<(int Id, SurvivorTrade Trade)> people)
    {
        List<int> order = Order(seed);
        Dictionary<SurvivorTrade, int> counted = [];
        Dictionary<int, SurvivorStory> stories = [];
        int next = 0;
        foreach ((int id, SurvivorTrade trade) in people.OrderBy(p => p.Id))
        {
            int nth = counted.GetValueOrDefault(trade);
            counted[trade] = nth + 1;
            stories[id] = With(seed, All[order[next++ % order.Count]], trade, nth);
        }

        return stories;
    }

    /// <summary>Returns the story of someone outside the planned people, such as a stranger passing through: counted from the far end of the order so they seldom share one with someone waiting.</summary>
    public static SurvivorStory Passing(int seed, int id, SurvivorTrade trade)
    {
        List<int> order = Order(seed);
        int back = (int)((uint)id % (uint)order.Count);
        return With(seed, All[order[order.Count - 1 - back]], trade, back + 1);
    }

    private static SurvivorStory With(int seed, SurvivorStory story, SurvivorTrade trade, int nth)
    {
        string[] jobs = work[trade];
        int start = SeededRandom.From(seed, 741, (int)trade).Int(0, jobs.Length);
        return story with { Work = jobs[(start + nth) % jobs.Length] };
    }

    private static List<int> Order(int seed)
    {
        List<int> order = [.. Enumerable.Range(0, All.Count)];
        SeededRandom.From(seed, 742, 0).Shuffle(order);
        return order;
    }
}
