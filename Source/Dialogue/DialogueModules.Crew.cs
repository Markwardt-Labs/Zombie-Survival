namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    private static readonly SurvivorTrade[] allTrades = Enum.GetValues<SurvivorTrade>();

    private static readonly (SurvivorRole Role, string Text)[] orderRoles =
    [
        (SurvivorRole.Party, "Come with me."),
        (SurvivorRole.Guard, "Guard the base."),
        (SurvivorRole.Crafter, "Work the workbench."),
        (SurvivorRole.Medic, "Tend the wounded."),
        (SurvivorRole.Farmer, "Work the garden."),
        (SurvivorRole.Engineer, "Keep the machines running."),
        (SurvivorRole.Idle, "Rest at the base."),
    ];

    /// <summary>Builds the tree of a recruited survivor at the base.</summary>
    internal static DialogueTree Member()
    {
        DialogueBuilder b = new("member");
        DialogueCondition rumors = Req.AnyRumor(RumorList(0, 1, 2, true));
        b.Node("start")
            .Say(Req.ZombiesNear, "Zombies. Close. Whatever you want to say, say it fast.", 5)
            .Say(Req.HasRole(SurvivorRole.Outpost), "{player}. Quiet enough at the post. What do you need?", 3)
            .Say(c => c.MemberSick, "Do not come too close, {player}. That water was foul and my stomach knows it.", 6)
            .Say(c => c.Missed >= 2, "{player}, I have missed two meals. I do not want to leave, but I cannot go hungry much longer.", 5)
            .Say(Req.Hungry, "I missed a meal. Not blaming anyone. Just saying.", 4)
            .Say(Req.All(Req.Night, Req.Tone(DialogueTone.Jumpy)), "It is night. Keep the lamp low. What do you need?", 3)
            .Voice(
                "{player}! Good to see you. How can I help?",
                "You. What is it?",
                "Oh! You startled me. What is it?",
                "Good, you are here. What do you need?",
                "Look who is back. Do I get a medal for staying alive?",
                "Welcome back. Is there something I can do?",
                null,
                2)
            .Choice("How are things?", "status")
            .Choice("About your work.", "orders")
            .Choice("What is it like out there?", "area")
            .Choice("Any advice?", "advice")
            .Choice("Goodbye.", "bye");
        b.Node("hub")
            .Say(Req.HasRole(SurvivorRole.Outpost), "Anything else? I should get back to watching the road.", 3)
            .Voice(
                "Anything else, {player}?",
                "What else.",
                "Something else?",
                "What next?",
                "Go on, I am not going anywhere. It is a base.",
                "Is there something else?")
            .Choice("How are things?", "status")
            .Choice("About your work.", "orders")
            .Choice("What is it like out there?", "area")
            .Choice("Any advice?", "advice")
            .Choice("Goodbye.", "bye");
        AddStory(b);
        AddCrewStatus(b, true);
        AddNeeds(b);
        AddOrders(b);
        AddCrewWork(b);
        AddArea(b, true, rumors);
        AddRumors(b, 0, 1, 2, true);
        AddAdvice(b);
        AddLore(b);
        AddOwnAdvice(b);
        AddChat(b);
        AddGift(b, allTrades);
        AddBye(b);
        return b.Build();
    }

    /// <summary>Builds the tree of a recruited survivor who travels with the player.</summary>
    internal static DialogueTree Party()
    {
        DialogueBuilder b = new("party");
        DialogueCondition rumors = Req.AnyRumor(RumorList(0, 1, 2, true));
        b.Node("start")
            .Say(Req.ZombiesNear, "Eyes up. Talk later.", 5)
            .Say(c => c.MemberHealth < 0.5f, "I am not at my best. If there is a bandage or a bed anywhere near, I would take it.", 4)
            .Voice(
                "Yes, {player}? Right behind you.",
                "Boss.",
                "Is it quiet? Is it safe? Okay. What is it?",
                "Yes? What is the plan?",
                "At your service. Tips are appreciated.",
                "Yes? I am listening.",
                null,
                2)
            .Choice("How are you holding up?", "status")
            .Choice("Orders.", "orders")
            .Choice("What is it like out there?", "area")
            .Choice("Any advice?", "advice")
            .Choice("Goodbye.", "bye");
        b.Node("hub")
            .Voice(
                "Anything else?",
                "What else.",
                "What now?",
                "What next?",
                "Go on, I am all ears. Mostly ears, honestly.",
                "Is there something else?")
            .Choice("How are you holding up?", "status")
            .Choice("Orders.", "orders")
            .Choice("What is it like out there?", "area")
            .Choice("Any advice?", "advice")
            .Choice("Goodbye.", "bye");
        AddStory(b);
        AddCrewStatus(b, false);
        AddNeeds(b);
        b.Node("fight")
            .Say(Req.Trade(SurvivorTrade.Soldier), "Fighting is the one thing I did not have to relearn. Just tell me which way to face.", 2)
            .Say(Req.Trade(SurvivorTrade.Nurse), "I fight when I must. Mostly I stand back and watch for the first sign of blood.", 2)
            .Say(Req.Trade(SurvivorTrade.Scout), "I would rather not meet them at all. But when it comes to it, I pick the narrow spot.", 2)
            .Say(Req.Trade(SurvivorTrade.Cook, SurvivorTrade.Farmer), "Pan or pitchfork, they all hit the same. Try not to get surrounded.", 2)
            .Say("I do my part. Do not worry about me. Worry about the one behind us.")
            .Choice("Good to know.", "status")
            .Choice("Back", "hub");
        b.Node("orders")
            .Voice(
                "Just say the word.",
                "Say it.",
                "Quietly, please. What is it?",
                "Give me the plan.",
                "I live to serve. Mostly.",
                "What would you like me to do?")
            .Choice("Hold this spot.", "orders.hold", when: Req.Not(Req.PartyHolding), effects: [Fx.Hold(true)])
            .Choice("Follow me again.", "orders.follow", when: Req.PartyHolding, effects: [Fx.Hold(false)])
            .Choice("Go back to the base.", "orders.home", when: Req.BaseSet, effects: [Fx.Role(SurvivorRole.Idle)])
            .Choice("Never mind.", "hub");
        b.Node("orders.hold")
            .Voice("I will hold here. Come and get me if you need me.", "Holding. I will deal with whatever comes.", "Holding. Do not take too long. Please.", "Position held.", "I will mind the spot. Like a very armed houseplant.", "I will wait here. Be careful.")
            .Choice("Thank you.", "hub");
        b.Node("orders.follow")
            .Voice("Back on your heels, then. Lead on.", "Moving.", "Right. Right behind you. Right behind you.", "Falling in.", "Off we go. Do not outrun me.", "I am coming.")
            .Choice("Thank you.", "hub");
        b.Node("orders.home")
            .Voice("Back to the base, then. Take care of yourself.", "Heading back. Do not get killed.", "Back to the base. Quick as I can.", "Understood. I will see you there.", "Home sweet barricade. See you there.", "I will keep the lamp lit until you return.")
            .Choice("Safe travels.", null);
        AddArea(b, true, rumors);
        AddRumors(b, 0, 1, 2, true);
        AddAdvice(b);
        AddLore(b);
        AddOwnAdvice(b);
        AddChat(b);
        AddGift(b, allTrades);
        AddBye(b);
        return b.Build();
    }

    /// <summary>Adds the topic about how the speaker is: mood, hunger, the base, and the things that lead from it.</summary>
    private static void AddCrewStatus(DialogueBuilder b, bool atBase)
    {
        NodeBuilder status = b.Node("status")
            .Say(c => c.MemberSick, "The water turned my stomach and nothing stayed down. A proper meal and clean water will put me right.", 6)
            .Say(c => c.Missed >= 2, "I have gone without food two meals in a row. Another and I will have to go. I would rather not.", 5)
            .Say(Req.Hungry, "I missed a meal. It is fine. It happens. But do not let it happen twice.", 4)
            .Say(c => atBase && c.StashFood == 0, "The stash is empty. I try not to look at it. Please find food.", 4)
            .Say(c => !atBase && c.MemberHealth < 0.5f, "I am hurt. Not dying, but hurt. A bandage and a quiet minute would help.", 4)
            .Voice(
                "I am well, thank you for asking. Being useful beats sitting still.",
                "Alive. Fed. That is more than most.",
                "I am fine. I am fine. Are you fine?",
                "Fit for duty. Rested enough. Fed enough.",
                "Never better, in the sense that I am still not dead.",
                "I am all right. The people here are good to me.");
        if (atBase)
        {
            status.Choice("What do you think of the base?", "opinion", when: Req.BaseSet);
            status.Choice("Is there work out there?", null, when: Req.Discovered(DiscoveryFlag.Jobs), effects: [Fx.OpenBoard()]);
        }
        else
        {
            status.Choice("How are you doing in a fight?", "fight");
        }

        status
            .Choice("Is there anything you need?", "needs.ask", when: Req.CanAskRequest)
            .Choice("Is there anything you need?", "needs", when: Req.Not(Req.CanAskRequest))
            .Choice("Tell me about your {story.thing}.", "story", when: Req.HasStory)
            .Choice("Just talking.", "chat")
            .Choice("I brought you something.", "gift", when: Req.All(Req.HasAny(GiftItems), c => c.Trust < DialogueState.MaxTrust))
            .Choice("Back", "hub");
        if (atBase)
        {
            b.Node("opinion")
                .Say(c => c.GuardStrength == 0, "Nobody is guarding the door. I sleep with one eye open, and I do not sleep much.", 4)
                .Say(c => c.StashFood == 0, "The stash is empty. Everyone pretends not to look.", 4)
                .Say(c => c.Projects >= 3, "It is starting to feel like a place. Walls, benches, a lamp that stays lit. I could live here.", 3)
                .Say(Req.Outposts(1), "The outposts make the world feel bigger. Somebody out there keeps a light on for us.", 2)
                .Say("It is a roof, a door and people I know. More than I had before.")
                .Choice("Good to hear.", "status")
                .Choice("Back", "hub");
        }
    }

    /// <summary>Adds the request topic: ask a recruited survivor what they need.</summary>
    private static void AddNeeds(DialogueBuilder b)
    {
        b.Node("needs.ask")
            .OnEnter(Fx.AskRequest())
            .Voice(
                "Now that you ask, there is something. I have written it down in your journal.",
                "Yes. There is. It is in your journal. Do not make me ask twice.",
                "Actually, yes, there is something. I wrote it down. Please read it.",
                "Yes, I have a list. The first item is in your journal.",
                "I thought you would never ask. It is all in your journal.",
                "If you do not mind, there is something. It is in your journal.")
            .Choice("I will see to it.", "hub")
            .Choice("Back", "status");
        b.Node("needs")
            .Say(Req.HasRequest, "{request} It is in your journal, with the time left.", 3)
            .Say(Req.Hungry, "Food, mostly. Bring something to the stash and I will be fine.", 2)
            .Say("Nothing right now. Ask me again later.")
            .Choice("I will keep it in mind.", "hub")
            .Choice("Back", "status");
    }

    /// <summary>Adds the orders topic: what a recruited survivor does at the base.</summary>
    private static void AddOrders(DialogueBuilder b)
    {
        NodeBuilder orders = b.Node("orders")
            .Say(Req.IsSpecialist, "My job is fixed, and it suits me. What would you like to know?", 3)
            .Voice(
                "Just say the word.",
                "Say it.",
                "Quietly, please. What do you want me to do?",
                "Give me the job.",
                "I live to serve. Mostly.",
                "What would you like me to do?");
        foreach ((SurvivorRole role, string text) in orderRoles)
        {
            orders.Choice(text, "orders.set", when: Req.All(Req.Not(Req.IsSpecialist), Req.Not(Req.HasRole(role)), role == SurvivorRole.Party ? Req.Always : Req.BaseSet), needs: Req.RoleOpen(role), why: "Not possible yet", known: Req.BaseSet, effects: [Fx.Role(role)]);
        }

        orders.Choice("What do you do now?", "work").Choice("Back", "hub");
        b.Node("orders.set")
            .Voice("Understood. I will do my best.", "Fine. I will see to it.", "Okay. Okay. On it.", "Understood. Consider it done.", "Yes, boss. I will pretend it was my idea.", "I will do what I can.")
            .Choice("Thank you.", "hub");
    }

    private static void AddCrewWork(DialogueBuilder b)
    {
        b.Node("work")
            .Say(Req.Specialist(Specialist.Scientist), "I run the labs. Samples, tests, notes. When the power is on and the labs are connected, I find out how to make the dead less dangerous.", 4)
            .Say(Req.Specialist(Specialist.Engineer), "I keep every machine running and build what we need: handcars, boats, whatever fits on a bench. I count for two engineers.", 4)
            .Say(Req.Specialist(Specialist.Demolitions), "I clear rubble. When you find a street the dead have buried, tell me where, and I will make a way through.", 4)
            .Say(Req.Specialist(Specialist.Scout), "I lead through the catacombs. You do not need to find the doors, I know where they are.", 4)
            .Say(Req.HasRole(SurvivorRole.Guard), "I watch the door and the walls. Nobody gets in without me noticing.", 3)
            .Say(Req.HasRole(SurvivorRole.Crafter), "I keep the workbench going. Planks, nails, tape, whatever you need.", 3)
            .Say(Req.HasRole(SurvivorRole.Medic), "I tend the wounded and keep the place clean. A clean bandage saves a life.", 3)
            .Say(Req.HasRole(SurvivorRole.Farmer), "I keep the garden going. Beans take care of themselves, mostly.", 3)
            .Say(Req.HasRole(SurvivorRole.Engineer), "I keep the machines running. They do not thank me, but they run.", 3)
            .Say(Req.HasRole(SurvivorRole.Outpost), "I keep the outpost lit and the road open. Somebody has to.", 3)
            .Say("Nothing yet. Give me something to do and I will do it.")
            .Choice("Good work.", "orders")
            .Choice("Back", "hub");
    }
}
