namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Adds the area topic: danger, loot, people and safe places, each told from real data of this world.</summary>
    internal static void AddArea(DialogueBuilder b, bool knowsTheStreets, DialogueCondition rumors)
    {
        int trustLoot = knowsTheStreets ? 0 : 1;
        b.Node("area")
            .Voice(
                "What would you like to know about?",
                "Ask. I will tell you what I can.",
                "Keep your voice down. What do you want to know?",
                "Be specific. What about it?",
                "Ask away, I am a very well informed hermit.",
                "What would you like to know?")
            .Choice("Is it dangerous out there?", "area.danger")
            .Choice("Anywhere worth searching?", "area.loot", when: Req.Trust(trustLoot))
            .Choice("Seen anyone else?", "area.people")
            .Choice("Anywhere safe?", "area.safe")
            .Choice("Heard anything useful?", "rumor", when: rumors)
            .Choice("Back", "hub");
        b.Node("area.danger")
            .Say(Req.All(Req.ZombiesNear, Req.Night), "Right now? Very. It is dark and they are close. Do not stay out here.", 6)
            .Say(Req.ZombiesNear, "Right now? There are some close. Keep your voice down and your back to a wall.", 5)
            .Say(Req.Night, "After dark everything gets worse. Stay in, keep the light low, and do not run if you can walk.", 4)
            .Say(c => c.CanName("hostile"), "The worst is the {district.hostile}. People call them the Ashen. Walk into their camps and they will walk you right out. Feet first.", 3)
            .Say(Req.InDistrict(District.Downtown), "Downtown is bad for stalkers and screamers. You hear a scream and then they all come at once.", 2)
            .Say(Req.InDistrict(District.Medical), "The medical district is full of crawlers, bloaters, and burned ones. Watch the floor as well as the doors.", 2)
            .Say(Req.InDistrict(District.Military), "Soldiers who did not make it out, and worse in the water. They hit hard and they keep coming.", 2)
            .Say(Req.InDistrict(District.Industrial), "The foundries are full of brutes. Do not let one pin you against a wall.", 2)
            .Say(Req.InDistrict(District.Waterfront, District.OldTown), "Near the water and the old streets, things come up from below. Do not trust a quiet drain.", 2)
            .Say(Req.Group(2), "The slow ones are not the only ones now. Some of them run, and some of them hit like a truck. Plan an exit before you go in.", 2)
            .Say("Mostly slow, mostly loud. The quick ones are the real trouble. Do not let one corner you in a street.")
            .Choice("Anything else about the area?", "area")
            .Choice("Back", "hub");
        b.Node("area.loot")
            .Say(c => c.CanName("loot"), "{place.loot} looks untouched. If nobody got there first, there might be something worth taking.", 3)
            .Say(Req.Trade(SurvivorTrade.Cook, SurvivorTrade.Farmer), "Kitchens and shops with food in the back. People hoard in the strangest drawers.", 2)
            .Say(Req.Trade(SurvivorTrade.Nurse), "Clinics, pharmacies, even a bathroom cabinet. Bandages and antiseptic hide in the back rooms.", 2)
            .Say(Req.Trade(SurvivorTrade.Mechanic, SurvivorTrade.Carpenter), "Garages, hardware stores, workshops. Tools and parts keep better than anything else.", 2)
            .Say(Req.Trade(SurvivorTrade.Scout, SurvivorTrade.Soldier), "Offices and stairwells. Places people used to hurry through. They drop things when they run.", 2)
            .Say("Everything close has been picked over. Try buildings whose doors are still shut.")
            .Choice("Anything else about the area?", "area")
            .Choice("Back", "hub");
        b.Node("area.people")
            .Say(Req.All(Req.TraderHere, c => c.CanName("trader")), "A trader has set up on {street.trader}. Barter only, and they know the worth of everything.", 3)
            .Say(c => c.Trust >= 1 && c.CanName("survivor"), "I heard somebody is hiding in {place.survivor}. I cannot swear to it.", 2)
            .Say("Nobody I can vouch for. People keep their heads down and their doors shut.")
            .Choice("Anything else about the area?", "area")
            .Choice("Back", "hub");
        b.Node("area.safe")
            .Say(c => c.Trust >= trustLoot && c.CanName("safehouse"), "There is a safe bed in {place.safehouse}, with a stash of bandages beside it. Few people know.", 3)
            .Say(Req.BaseSet, "You have a base. Keep the doors braced and the stash full. That is half of staying alive.", 2)
            .Say("Pick a building with one door and a solid wall. Clear it, board it up, and sleep in the back.")
            .Choice("Anything else about the area?", "area")
            .Choice("Back", "hub");
    }

    /// <summary>Adds the rumours topic: real information from this world, each told once and written into the journal, and no more than <see cref="RumorCatalog.PlacesPerPerson"/> places from one person.</summary>
    internal static void AddRumors(DialogueBuilder b, int survivorTrust, int lootTrust, int safeTrust, bool includeTrader)
    {
        (string Key, int Trust)[] told = RumorList(survivorTrust, lootTrust, safeTrust, includeTrader);
        NodeBuilder hub = b.Node("rumor")
            .Voice(
                "Rumours? I always hear a few. What do you want to hear about?",
                "I hear things. What are you after?",
                "Quiet. Voices carry. What do you want to know?",
                "Facts, or rumours? I have both. What do you want?",
                "I have the best gossip in a hundred yards. Ask.",
                "People talk, even now. What would you like to hear?")
            .Say(c => c.ToldOut, "That is about as far as my knowledge goes. Ask somebody else for the rest.", 5);
        AddRumorChoice(hub, told, "survivor", "Is anyone hiding nearby?");
        AddRumorChoice(hub, told, "loot", "Anywhere nobody has searched?");
        AddRumorChoice(hub, told, "safehouse", "A safe place to rest?");
        AddRumorChoice(hub, told, "hostile", "Who holds the far districts?");
        AddRumorChoice(hub, told, "source", "Where could a base get supplies?");
        AddRumorChoice(hub, told, "special", "Is there anyone who offers a service?");
        AddRumorChoice(hub, told, "stash", "Did anyone hide something?");
        AddRumorChoice(hub, told, "dark", "Anything waiting in the dark?");
        AddRumorChoice(hub, told, "manor", "What about the big house?");
        if (includeTrader)
        {
            AddRumorChoice(hub, told, "trader", "Is there a trader about?");
        }

        hub.Choice("Back", "hub");
        AddRumorNode(b, "survivor", "Somebody is holed up in {place.survivor}. They were still moving last I heard. Do not expect a warm welcome.", "I will say it once: {place.survivor}. Someone is in there. Whether they are friendly is a different question.", "They say there is a survivor in {place.survivor}. Ask nicely and clear the building first.");
        AddRumorNode(b, "loot", "Try {place.loot}. As far as anyone knows, it has not been searched. I would go before somebody else does.", "{place.loot}. Nobody has touched it. Do not make me say it again.", "I have a lead on {place.loot}: shelves and drawers nobody has opened. Worth a look.");
        AddRumorNode(b, "safehouse", "There is a safe bed in {place.safehouse}. A real one, with a stash of bandages beside it. Few people know, so keep it that way.", "{place.safehouse}. A bed, a cache, a quiet room. Not a word to anyone.", "I have it on good authority: {place.safehouse} has a safe bed and some supplies. Sleep there and you will not wake in the same place.");
        AddRumorNode(b, "hostile", "The Ashen hold the {district.hostile}, and they are not friendly. If you must go, go with a plan and a good weapon.", "The {district.hostile} belong to the Ashen. Stay out unless you want a fight you cannot walk away from.", "Word is the Ashen have camps in the {district.hostile}. Armed, organised and not interested in company.");
        AddRumorNode(b, "source", "A {label.source} source is in {place.source}, so the story goes. If you can link it to a base, a lot of things get easier.", "{place.source}: that is the {label.source} place. Guarded, I would bet.", "{place.source} is where the {label.source} source is. Connect it and the base gets a real advantage.");
        AddRumorNode(b, "special", "There is {label.special} somewhere in the {district.special}. I have not been myself, but people speak well of the place. Ask around when you get there.", "Try {label.special}, in the {district.special}. Do not make me say it twice.", "I have heard of {label.special} in the {district.special}. Worth the walk if you need what they do.");
        AddRumorNode(b, "stash", "A traveler hid a stash behind the furniture of {place.stash}, ground floor. Stand where it looks wrong and look slowly.", "{place.stash}. Behind a piece of furniture, down low. I will not say more.", "Somebody told me about {place.stash}: a stash, ground floor, behind a heavy piece of furniture.");
        AddRumorNode(b, "dark", "The dark of {street.dark} is not empty. Things lie in wait down there, quiet until you pass. Take a light and do not go alone.", "{street.dark}. Down in the dark. Do not say I did not tell you.", "People who go into {street.dark} come back quieter. Something waits there.");
        AddRumorNode(b, "manor", "The big house at {place.manor} was locked up in a hurry. Whatever the family left behind is still there, and so is whatever keeps it.", "{place.manor}. Locked, quiet, rich. Think before you knock.", "The big house, {place.manor}: shut since the first week. Nobody I know has been through the door.");
        if (includeTrader)
        {
            AddRumorNode(b, "trader", "A trader has set up on {street.trader}, right now. Hurry before they pack up.", "Trader on {street.trader}. Do not take too long.", "There is a trader on {street.trader} at the moment. Bring things to swap.");
        }
    }

    /// <summary>Adds the advice topic: short lessons about the game, each listed only once the player has met what it is about, and each adding its hint to the journal.</summary>
    internal static void AddAdvice(DialogueBuilder b)
    {
        b.Node("advice")
            .Voice(
                "Happy to help. What would you like to know?",
                "Fine. What do you want to know?",
                "Okay. Quietly. What do you want to know?",
                "I can tell you what I have learned. What first?",
                "Free advice, worth every penny. Ask.",
                "I will share what I know. What would you like to hear?")
            .Choice("How do I search better?", "advice.search")
            .Choice("How do I stay unseen?", "advice.noise")
            .Choice("Where do I hide?", "advice.hide")
            .Choice("How do I heal?", "advice.heal", when: Req.Discovered(DiscoveryFlag.Heal))
            .Choice("How do I keep doors shut?", "advice.barricade", when: Req.Discovered(DiscoveryFlag.Barricade))
            .Choice("How do I start a base?", "advice.base", when: Req.All(Req.Discovered(DiscoveryFlag.Locations), Req.Not(Req.BaseSet)))
            .Choice("How do I use my base?", "advice.projects", when: Req.BaseSet)
            .Choice("What can survivors do for me?", "advice.people", when: Req.Discovered(DiscoveryFlag.People))
            .Choice("How does a party work?", "advice.party", when: Req.Discovered(DiscoveryFlag.Party))
            .Choice("What about their requests?", "advice.requests", when: Req.Discovered(DiscoveryFlag.Requests))
            .Choice("How do I trade?", "advice.trade", when: Req.Any(Req.TraderHere, Req.Flag("trader.met")))
            .Choice("Tell me about the horde.", "advice.horde", when: Req.FromDay(2))
            .Choice("What is your own trick?", "advice.own")
            .Choice("Back", "hub");
        AddAdviceNode(b, "advice.search", "Stand at a cabinet, crate or desk and search it. Searching takes time, so check the room first and leave the door open behind you. Practice makes you faster.", "search");
        AddAdviceNode(b, "advice.noise", "Running and fighting are loud. If you walk near a zombie that has not seen you, it will not notice. A zombie that loses you wanders off again.", "firstkill");
        AddAdviceNode(b, "advice.hide", "Wardrobes, lockers, beds and dumpsters hide you if you slip inside, as long as no zombie is already close. Wait until it passes before you come out.", "hide");
        AddAdviceNode(b, "advice.heal", "Food and medicine do you no good in the bag, and rummaging in a fight gets people bitten. Bandages mend a bite. Nobody ever regretted eating before the long walk.", null);
        AddAdviceNode(b, "advice.barricade", "From inside a shut door you can nail planks across it. Zombies take much longer to break it down. Pulling the planks off is quick, so a lived-in door is a good door.", "barricade");
        AddAdviceNode(b, "advice.base", "Pick a building you have cleared, open the Base page inside it and make it your base. Everything else, sources, outposts, projects, grows from that one place.", "survey");
        AddAdviceNode(b, "advice.projects", "Every connected source opens projects at the base, paid from the stash. They raise your defence. Keep the stash full and the doors braced.", "projects");
        AddAdviceNode(b, "advice.people", "Give survivors jobs from the People tab. Farmers grow food, crafters save materials, medics heal, guards defend. The right trade for the job counts double.", "people");
        AddAdviceNode(b, "advice.party", "Give a survivor the Party role and they follow you, fight beside you and make ambushes less likely. A party tends to need food, so mind the stash.", "party");
        AddAdviceNode(b, "advice.requests", "People who live with you ask for things now and then. Finish a request and they work harder. Check the journal, there is a time limit.", "journal");
        AddAdviceNode(b, "advice.trade", "A trader will not take coins, there are none. Every deal asks a little more than the goods are worth, but it is the only way to get some things.", null);
        AddAdviceNode(b, "advice.horde", "When you hear a chorus of roars, get inside, shut the door and wait it out. Hordes thin out if they cannot find you.", "horde");
    }

    /// <summary>Returns the rumours a speaker tells and the trust each needs.</summary>
    internal static (string Key, int Trust)[] RumorList(int survivorTrust, int lootTrust, int safeTrust, bool includeTrader)
        => includeTrader
            ? [("survivor", survivorTrust), ("loot", lootTrust), ("safehouse", safeTrust), ("hostile", 0), ("trader", 0), ("source", lootTrust), ("special", lootTrust), ("stash", lootTrust + 1), ("dark", safeTrust), ("manor", lootTrust)]
            : [("survivor", survivorTrust), ("loot", lootTrust), ("safehouse", safeTrust), ("hostile", 0), ("source", lootTrust), ("special", lootTrust), ("stash", lootTrust + 1), ("dark", safeTrust), ("manor", lootTrust)];

    private static void AddRumorChoice(NodeBuilder hub, (string Key, int Trust)[] told, string key, string text)
    {
        int trust = told.FirstOrDefault(t => t.Key == key).Trust;
        hub.Choice(text, $"rumor.{key}", when: Req.All(Req.Trust(trust), Req.CanTell(key)));
    }

    private static void AddRumorNode(DialogueBuilder b, string key, string warm, string edgy, string dry)
    {
        b.Node($"rumor.{key}")
            .OnEnter(Fx.Reveal(key))
            .Voice3(warm, edgy, dry)
            .Choice("Anything else I should know?", "rumor")
            .Choice("Thank you.", "hub");
    }

    private static void AddAdviceNode(DialogueBuilder b, string id, string text, string? hint)
    {
        NodeBuilder node = b.Node(id).Say(text);
        if (hint != null)
        {
            node.OnEnter(Fx.Hint(hint));
        }

        node.Choice("Anything else?", "advice").Choice("Back", "hub");
    }
}
