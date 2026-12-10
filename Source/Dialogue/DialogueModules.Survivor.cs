namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Builds the tree of a waiting survivor of a trade.</summary>
    internal static DialogueTree Survivor(SurvivorTrade trade)
    {
        DialogueBuilder b = new($"survivor.{trade.ToString().ToLowerInvariant()}");
        AddWaiting(b, trade);
        return b.Build();
    }

    /// <summary>Builds the tree of a waiting specialist of a kind.</summary>
    internal static DialogueTree SpecialistTree(Specialist kind)
    {
        DialogueBuilder b = new($"specialist.{kind.ToString().ToLowerInvariant()}");
        AddWaiting(b, SpecialistCatalog.Trade(kind));
        return b.Build();
    }

    /// <summary>Adds the part of the advice topic about the speaker's own work, which every tree with a person of a trade has.</summary>
    internal static void AddOwnAdvice(DialogueBuilder b)
    {
        b.Node("advice.own")
            .Say(Req.Specialist(Specialist.Scientist), "I run the labs. Give me a lab with power and a spare hour and I can work out ways to make the dead less dangerous for everyone.", 3)
            .Say(Req.Specialist(Specialist.Engineer), "I count as an engineer of the second level, and I am the one you need for handcars and sewer boats. Bring parts and I will do the rest.", 3)
            .Say(Req.Specialist(Specialist.Demolitions), "I clear rubble. Where the street collapsed and nothing else gets through, I will make a way. Loudly.", 3)
            .Say(Req.Specialist(Specialist.Scout), "I lead through the catacombs. Old Town has more underneath than on top, and I know which doors stay shut.", 3)
            .Say(Req.Trade(SurvivorTrade.Cook), "Put me on the garden and I stretch the harvest as well as a farmer would. A fed survivor is a loyal one, and an unfed one leaves after three missed meals.", 2)
            .Say(Req.Trade(SurvivorTrade.Nurse), "A nurse heals twice as well as a medic would. Give me the infirmary and nobody bleeds out in the base.", 2)
            .Say(Req.Trade(SurvivorTrade.Mechanic), "As an engineer I do twice the work. Parts, tools and a quiet corner and I will keep everything running.", 2)
            .Say(Req.Trade(SurvivorTrade.Carpenter), "A carpenter on the crafting bench is worth two. Walls, doors, shelves, if you need it built, I will build it.", 2)
            .Say(Req.Trade(SurvivorTrade.Scout), "Put me at an outpost and I watch it twice as well as anyone. I see them coming before they see the lamp.", 2)
            .Say(Req.Trade(SurvivorTrade.Soldier), "As a guard I count for two. Put me at the door and let the raiders try it.", 2)
            .Say(Req.Trade(SurvivorTrade.Farmer), "On the farm I bring in twice the beans. Seeds, soil and a bit of rain, that is all I need.", 2)
            .Say("Everyone has a trick. Mine is knowing when to keep quiet.")
            .Choice("Anything else?", "advice")
            .Choice("Back", "hub");
    }

    private static void AddWaiting(DialogueBuilder b, SurvivorTrade trade)
    {
        AddWaitingStart(b);
        AddAbout(b);
        AddStory(b);
        AddJoin(b);
        AddArea(b, false, Req.AnyRumor(RumorList(1, 1, 2, true)));
        AddRumors(b, 1, 1, 2, true);
        AddAdvice(b);
        AddLore(b);
        AddOwnAdvice(b);
        AddGift(b, trade);
        AddBye(b);
    }

    private static void AddWaitingStart(DialogueBuilder b)
    {
        b.Node("start")
            .Say(Req.ZombiesNear, "Shh. Not so loud. They are still out there.", 4)
            .Say(Req.All(Req.Met, Req.Hurt), "You are bleeding. Sit for a moment before you go on. What do you need?", 3)
            .Say("Hello. I am {name}. What do you need?")
            .Voice(
                "Oh, thank goodness, a face! I am {name}. I have been holed up in this {place} for ages. What brings you in?",
                "Keep your hands where I can see them. I am {name}. What do you want?",
                "Wha, who...? Oh. Quiet, please! I am {name}. Did anything follow you?",
                "{name}. I have been counting what is left in this {place}. You look like you can walk. What is your business?",
                "Well, look what the dead dragged in. Not you, I mean. Hi. I am {name}. Mind the mess, it is the {place} at its best.",
                "Hello. You are brave to come in here. I am {name}. Are you hurt?",
                Req.FirstMeeting,
                2)
            .Voice(
                "{player}! You came back. Come, sit. What can I do for you?",
                "You again. Still alive, then. Say what you want.",
                "Oh! It is you. Okay. Okay. Did you close the door behind you?",
                "Back already. Good. Let us not waste the daylight. What do you need?",
                "The famous {player}. Tell me you brought coffee. No? Fine. Go on.",
                "I am glad you are well. Is there something I can help with?",
                Req.Met,
                2)
            .Choice("Who are you?", "about")
            .Choice("That {story.thing}?", "story", when: Req.All(Req.HasStory, Req.Not(Req.StoryDone)))
            .Choice("Will you join us?", "join", when: Req.Not(Req.Blocked(DialogueBlock.Gone)))
            .Choice("What is it like around here?", "area")
            .Choice("Any advice for me?", "advice")
            .Choice("Goodbye.", "bye");
        b.Node("hub")
            .Voice(
                "Anything else on your mind?",
                "What else.",
                "Okay. Something else?",
                "What next?",
                "Go on, I have all the time in the world. Literally.",
                "Is there more you wanted to ask?")
            .Say(Req.ZombiesNear, "Keep it low. Is there something else?", 3)
            .Choice("Who are you?", "about")
            .Choice("That {story.thing}?", "story", when: Req.All(Req.HasStory, Req.Not(Req.StoryDone)))
            .Choice("Will you join us?", "join", when: Req.Not(Req.Blocked(DialogueBlock.Gone)))
            .Choice("What is it like around here?", "area")
            .Choice("Any advice for me?", "advice")
            .Choice("Goodbye.", "bye");
    }

    private static void AddAbout(DialogueBuilder b)
    {
        b.Node("about")
            .Say(Req.All(Req.HasStory, Req.Not(Req.IsSpecialist)), "{story.work}", 3)
            .Say(Req.Specialist(Specialist.Scientist), "I am a researcher. Virology, mostly, before the lab went dark. I still take samples whenever I can. Somebody has to understand them.", 3)
            .Say(Req.Specialist(Specialist.Engineer), "I build and fix. Handcars, boats, generators, whatever you can bolt together. Bring me parts and a quiet hour and I will bring you results.", 3)
            .Say(Req.Specialist(Specialist.Demolitions), "Demolitions. Controlled collapse, mostly, and a few uncontrolled ones. Rubble is just a puzzle with fireworks.", 3)
            .Say(Req.Specialist(Specialist.Scout), "I scout. Roofs, vents, sewers, catacombs. If there is a way through, I have probably already been through it.", 3)
            .Say(Req.Trade(SurvivorTrade.Cook), "I cooked for a diner on the corner for eleven years. Give me a few beans and a pot and I will keep a crowd fed.", 2)
            .Say(Req.Trade(SurvivorTrade.Nurse), "I was a night nurse at the clinic. I can patch a bite, but I cannot do much about what comes after.", 2)
            .Say(Req.Trade(SurvivorTrade.Mechanic), "I kept engines running. Cars, generators, once a whole bakery oven. If it turns, I can fix it.", 2)
            .Say(Req.Trade(SurvivorTrade.Carpenter), "Framing houses, mostly. Doors and walls are my business. A good wall buys you a good night.", 2)
            .Say(Req.Trade(SurvivorTrade.Scout), "I ran deliveries on foot and on a bike. I know the back ways, the alleys and the roofs.", 2)
            .Say(Req.Trade(SurvivorTrade.Soldier), "Reserves. Two tours and a lot of drills. I can hold a door as long as anyone.", 2)
            .Say(Req.Trade(SurvivorTrade.Farmer), "I farmed forty acres before this. Seeds are hard to find, but soil is soil.", 2)
            .Say("I am just someone trying to see the next morning.")
            .Choice("How did you end up here?", "about.past")
            .Choice("Tell me about the {story.thing}.", "story", when: Req.HasStory)
            .Choice("Just talking for a while.", "chat")
            .Choice("Back", "hub");
        b.Node("about.past")
            .Say(Req.HasStory, "{story.past}", 2)
            .Voice(
                "I came to the {place} when the street went quiet. Honestly, I would have kept knocking on doors until somebody answered.",
                "I came here because it had a lock. Do not ask what I left behind.",
                "I ran. I ran until I found a door that closed. That was the {place}. I have not gone out since. Not far, anyway.",
                "I took stock: one door, one stair, a pantry. The {place} made sense. I made a plan around it.",
                "The plan was to find a quiet place and wait out the apocalypse. The {place} seemed fine. Bad plan, nice wallpaper.",
                "I was frightened and the {place} was open. I think someone prayed for me that day.")
            .Choice("I see.", "about")
            .Choice("Back", "hub");
        AddChat(b);
    }

    private static void AddJoin(DialogueBuilder b)
    {
        b.Node("join")
            .OnEnter(Fx.Hint("recruit"))
            .Say(Req.Blocked(DialogueBlock.Held), "I cannot leave while those things are in the house. Clear the building first, then we talk.", 5)
            .Say(Req.Blocked(DialogueBlock.Full), "I would love to, but you cannot feed the people you already have. Grow your food first, or claim an outpost, then ask me again.", 5)
            .Say(Req.Blocked(DialogueBlock.Locked), "I would come, but nobody could find me out here. Get the radio working first.", 5)
            .Say(Req.Blocked(DialogueBlock.Gone), "I am already with you.", 5)
            .Say(Req.All(Req.StoryDone, Req.Blocked(DialogueBlock.None)), "After what you did for me? No price. I will come.", 4)
            .Say(Req.All(Req.AsksFor, Req.Tone(DialogueTone.Friendly)), "Join you? I would be glad to, if you can spare {cost}. Nothing personal, a person has to eat.", 3)
            .Say(Req.All(Req.AsksFor, Req.Tone(DialogueTone.Grim)), "Join you? It will cost {cost}. I do not work for free.", 3)
            .Say(Req.All(Req.AsksFor, Req.Tone(DialogueTone.Jumpy)), "With you? Outside? ...Okay. If you give me {cost}. Please.", 3)
            .Say(Req.All(Req.AsksFor, Req.Tone(DialogueTone.Practical)), "Joining you is fair. My price is {cost}. Then I do my share.", 3)
            .Say(Req.All(Req.AsksFor, Req.Tone(DialogueTone.Funny)), "Run away with you? How romantic. It will cost {cost} for the honeymoon.", 3)
            .Say(Req.All(Req.AsksFor, Req.Tone(DialogueTone.Gentle)), "I would like that. If you can spare {cost}, I will come and be useful.", 3)
            .Say(Req.Not(Req.AsksFor), "I have no price. You look decent enough, and I am tired of hiding. I will come.", 3)
            .Say("Join you? I will think about it.")
            .Choice("Pay {cost} and ask them to join", "join.done", when: Req.All(Req.Blocked(DialogueBlock.None), Req.AsksFor), needs: Req.CanAfford, why: "You need {cost}", effects: [Fx.Recruit()])
            .Choice("Ask them to join", "join.done", when: Req.All(Req.Blocked(DialogueBlock.None), Req.Not(Req.AsksFor)), effects: [Fx.Recruit()])
            .Choice("I brought something for you.", "gift", when: Req.All(Req.HasAny(GiftItems), c => c.Trust < DialogueState.MaxTrust))
            .Choice("Not now.", "hub");
        b.Node("join.done")
            .Voice(
                "Thank you, {player}. Truly. Lead the way.",
                "Fine. I will carry my weight. Let us go.",
                "Okay. Okay. Yes. Let us go before I change my mind.",
                "Good. I will fall in. Tell me what needs doing.",
                "Finally, a change of scenery. Do I get a window seat?",
                "Thank you for asking. I will do my best by you.")
            .Choice("Let us go.", null);
    }
}
