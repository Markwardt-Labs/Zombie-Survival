namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    private static readonly string noItems = "You lack the items, or none is left today";

    /// <summary>Adds the nodes of the service of a place. Every service has its own words; the limits of a day, the price and the trust a deal needs come from the data of <see cref="PlaceOffers"/> and <see cref="PlaceRules"/>.</summary>
    private static void AddService(DialogueBuilder b, SpecialLocation location, DialogueCondition open)
    {
        switch (location.Service)
        {
            case SpecialService.Gunsmith:
                AddGunsmith(b, open);
                break;
            case SpecialService.Doctor:
                AddDoctor(b, open);
                break;
            case SpecialService.Radio:
                AddRadio(b, open);
                break;
            case SpecialService.Fence:
                AddFence(b, open);
                break;
            case SpecialService.Mechanic:
                AddMechanic(b, open);
                break;
            case SpecialService.Chaplain:
                AddChaplain(b, open);
                break;
            case SpecialService.Barkeep:
                AddBarkeep(b, open);
                break;
            case SpecialService.Librarian:
                AddLibrarian(b, open);
                break;
            case SpecialService.Coach:
                AddCoach(b, open);
                break;
            case SpecialService.Farmer:
                AddFarmer(b, open);
                break;
            case SpecialService.Cartographer:
                AddCartographer(b, open);
                break;
            case SpecialService.Vet:
                AddVet(b, open);
                break;
            case SpecialService.Smuggler:
                AddSmuggler(b, open);
                break;
            case SpecialService.Tailor:
                AddTailor(b, open);
                break;
            case SpecialService.Cook:
                AddCook(b, open);
                break;
            case SpecialService.Oracle:
                AddOracle(b, open);
                break;
            case SpecialService.Bowyer or SpecialService.Herbalist or SpecialService.Cutler or SpecialService.Brewer or SpecialService.Trapper:
                AddFourthService(b, location.Service, open);
                break;
            case SpecialService.Quartermaster or SpecialService.Chandler or SpecialService.Locksmith or SpecialService.Lamplighter:
                AddFifthService(b, location.Service, open);
                break;
            case SpecialService.Beekeeper or SpecialService.Cobbler or SpecialService.Miller or SpecialService.Tinsmith:
                AddSixthService(b, location.Service, open);
                break;
            case SpecialService.Weaver or SpecialService.Smoker or SpecialService.Cidermaker or SpecialService.Apothecary or SpecialService.Armorer or SpecialService.Farrier:
                AddSeventhService(b, location.Service, open);
                break;
            case SpecialService.Greengrocer or SpecialService.Butcher or SpecialService.Outfitter or SpecialService.Healer or SpecialService.Cookhouse or SpecialService.Rider:
                AddNinthService(b, location.Service, open);
                break;
            default:
                AddMarshal(b, open);
                break;
        }
    }

    /// <summary>Adds a node of deals: each deal is a choice that takes the payment, gives the goods and counts against the daily cap, at the friend price once the character trusts the players enough. A deal is only listed when the trust it needs is reached.</summary>
    private static void AddDeals(DialogueBuilder b, string id, string text, IReadOnlyList<PlaceOffer> offers, bool selling)
    {
        NodeBuilder node = b.Node(id).Say(text);
        foreach (PlaceOffer offer in offers)
        {
            foreach (bool friend in new[] { false, true })
            {
                int ask = offer.Ask(friend);
                DialogueCondition when = Req.All(friend ? Req.Friend : Req.Not(Req.Friend), Req.Trust(offer.MinTrust));
                string label = selling ? $"Sell {Stack(offer.Pay, ask)} for {Stack(offer.Give, offer.GiveCount)}" : $"{Stack(offer.Give, offer.GiveCount)} for {Stack(offer.Pay, ask)}";
                node.Choice(label, "svc.done", when, Req.All(Req.Has(offer.Pay, ask), Req.Left(offer.Key, offer.Cap)), noItems, null, [Fx.Use(offer.Key), Fx.Take(offer.Pay, ask), Fx.Give(offer.Give, offer.GiveCount)]);
            }
        }

        node.Choice("Back", "svc");
    }

    private static string CostText(IReadOnlyDictionary<string, int> cost)
        => string.Join(", ", cost.Select(c => Stack(c.Key, c.Value)));

    private static void AddRepair(DialogueBuilder b, string text, int scrap, string second, int secondCount, int cap)
    {
        b.Node("svc.repair")
            .Say(Req.Not(Req.HoldsWeapon), "Hold the weapon you want mended first. I cannot work on a promise.", 3)
            .Say(Req.All(Req.HoldsWeapon, Req.Not(Req.WeaponWorn(0.1f))), "That one is in good shape. Come back when it is not.", 2)
            .Say(text)
            .Choice($"Repair it ({Stack("scrap", scrap)}, {Stack(second, secondCount)})", "svc.done", when: Req.WeaponWorn(0.1f), needs: Req.All(Req.HasAll(("scrap", scrap), (second, secondCount)), Req.Left("repair", cap)), why: noItems, effects: [Fx.Use("repair"), Fx.Take("scrap", scrap), Fx.Take(second, secondCount), Fx.Repair(PlaceRules.RepairPercent)])
            .Choice("Back", "svc");
    }

    private static void AddGunsmith(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Fit a mod to my weapon", "svc.mod", when: open)
            .Choice("Repair my weapon", "svc.repair", when: open)
            .Choice("Buy ammunition", "svc.stock", when: open);
        NodeBuilder mod = b.Node("svc.mod")
            .Say(Req.Not(Req.HoldsWeapon), "Hold the weapon you want worked on first. I cannot fit a mod to a promise.", 3)
            .Say("Put it on the bench and tell me what you want. A mod needs its parts and two scrap for my time, no base required. Two jobs a day, no more.");
        foreach (WeaponMod fit in ModRules.All)
        {
            mod.Choice($"Fit {fit.Name} ({CostText(fit.Cost)}, 2 scrap)", "svc.done", when: Req.ModFits(fit.Id), needs: Req.All(Req.CanFit(fit.Id, ("scrap", 2)), Req.Left("mod", 2)), why: "You lack the parts, or I have done enough for today", effects: [Fx.Use("mod"), Fx.Take("scrap", 2), Fx.Mod(fit.Id)]);
        }

        mod.Choice("Back", "svc");
        AddRepair(b, "Let me see the edge, or the action. I can put it right for three scrap and a roll of tape. Three jobs a day.", 3, "tape", 1, 3);
        AddDeals(b, "svc.stock", "Ammunition by the handful. I do not give discounts, only fair weights. Friends get fairer weights.", PlaceOffers.Stock(SpecialService.Gunsmith), false);
    }

    private static void AddDoctor(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Patch me up", "svc.heal", when: open)
            .Choice("I feel sick", "svc.cure", when: open)
            .Choice("Buy medicine", "svc.stock", when: open);
        b.Node("svc.heal")
            .Say(Req.Not(Req.Wounded), "You look fine to me. Come back when something hurts.", 3)
            .Say("Sit. This will sting. Three clean cloths for the dressing. For a friend, nothing at all. Three patients a day is what my hands can do.")
            .Choice("Pay for the dressing (3 cloth)", "svc.done", when: Req.All(Req.Wounded, Req.Not(Req.Friend)), needs: Req.All(Req.Has("cloth", 3), Req.Left("heal", 3)), why: noItems, effects: [Fx.Use("heal"), Fx.Take("cloth", 3), Fx.Heal(100)])
            .Choice("Let them treat the wound", "svc.done", when: Req.All(Req.Wounded, Req.Friend), needs: Req.Left("heal", 3), why: "I have done enough for today", effects: [Fx.Use("heal"), Fx.Heal(100)])
            .Choice("Back", "svc");
        b.Node("svc.cure")
            .Say(Req.Not(Req.Sick), "No fever, no shakes. Your water is not dirty, or not yet. Come back if it is.", 3)
            .Say("Fever and shakes from the water. Two clean cloths and a drink I mix myself, and the shaking stops. Friends get it for free.")
            .Choice("Take the cure (2 cloth)", "svc.done", when: Req.All(Req.Sick, Req.Not(Req.Friend)), needs: Req.All(Req.Has("cloth", 2), Req.Left("cure", 2)), why: noItems, effects: [Fx.Use("cure"), Fx.Take("cloth", 2), Fx.Cure()])
            .Choice("Take the cure", "svc.done", when: Req.All(Req.Sick, Req.Friend), needs: Req.Left("cure", 2), why: "I have done enough for today", effects: [Fx.Use("cure"), Fx.Cure()])
            .Choice("Back", "svc");
        AddDeals(b, "svc.stock", "What is on the shelf is what I have. Cloth in payment, since it is the one thing I always run out of. The better kits go to people I trust.", PlaceOffers.Stock(SpecialService.Doctor), false);
    }

    private static void AddRadio(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Buy intel", "svc.intel", when: open)
            .Choice("Buy radio parts", "svc.stock", when: open);
        NodeBuilder intel = b.Node("svc.intel")
            .Say("One line of intel costs one battery. I write it into your journal, and I do not repeat myself. Three lines a day is all I have worth a battery.");
        (string Key, string Text)[] topics =
        [
            ("survivor", "Who is hiding nearby?"), ("loot", "Which rooms are untouched?"), ("safehouse", "Where is a safe bed?"), ("source", "Where could a base get supplies?"), ("hostile", "Who holds the far districts?"), ("trader", "Where is the trader?"), ("special", "Who offers a service?"),
        ];
        foreach ((string key, string text) in topics)
        {
            intel.Choice($"{text} (1 battery)", "svc.told", when: Req.CanTell(key), needs: Req.All(Req.Has("battery"), Req.Left("intel", 3)), why: "You need a battery, or I have said enough for today", effects: [Fx.Use("intel"), Fx.Take("battery"), Fx.Reveal(key)]);
        }

        intel.Choice("Back", "svc");
        b.Node("svc.told")
            .Say("Copy that. It is in your journal now. Anything else, say so, and mind the battery.")
            .Choice("More intel", "svc.intel")
            .Choice("Back", "svc");
        AddDeals(b, "svc.stock", "Radio parts from the rack and cells off the shelf. Pay in scrap, I solder it back into something useful.", PlaceOffers.Stock(SpecialService.Radio), false);
    }

    private static void AddFence(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Sell valuables", "svc.sell", when: open)
            .Choice("What is under the counter?", "svc.stock", when: Req.All(open, Req.Trust(1)));
        AddDeals(b, "svc.sell", "Relics, samples, boards, the odd electronic. Whatever it is, I will take it off your hands for goods that are of use, and a little less than it is worth. That is the business.", PlaceOffers.Buys(SpecialService.Fence), true);
        AddDeals(b, "svc.stock", "Things I do not show everyone. Do not ask where they came from. A friend gets a better price, and I do not forget a friend.", PlaceOffers.Stock(SpecialService.Fence), false);
    }

    private static void AddMechanic(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Repair my weapon", "svc.repair", when: open)
            .Choice("Buy parts and fuel", "svc.stock", when: open);
        AddRepair(b, "Hand it here. Two scrap and a couple of nails and it will cut like new. Three of those a day, I have other things to do.", 2, "nails", 2, 3);
        AddDeals(b, "svc.stock", "Fuel, gears, springs, fittings, scrap. I take planks, because planks burn and I am always cold. Handcar parts are in the lot. You work out what to build.", PlaceOffers.Stock(SpecialService.Mechanic), false);
    }

    private static void AddChaplain(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Rest a while", "svc.rest", when: open)
            .Choice("Ask for a blessing", "svc.bless", when: open)
            .Choice("I need to talk", "svc.confess", when: open)
            .Choice("Someone must be buried", "svc.bury", when: open);
        b.Node("svc.rest")
            .Say("There is a pew by the window. Lie down, close your eyes. I will watch the door while you sleep. You will feel better. Two rests a day, not more, or you will never leave.")
            .Choice("Rest", "svc.done", needs: Req.Left("rest", 2), why: "You have rested enough for today", effects: [Fx.Use("rest"), Fx.Rest()])
            .Choice("Back", "svc");
        NodeBuilder bless = b.Node("svc.bless")
            .Say("A blessing is not a trade. But the poor box is always glad of a small offering, food or medicine as you can spare. It steadies the body for a while. Once a day.");
        foreach (string item in new[] { "bandage", "beans", "bar", "water", "soda" })
        {
            bless.Choice($"Offer {ItemName(item)}", "svc.blessed", when: Req.Has(item), needs: Req.Left("bless", 1), why: "I blessed you already today", effects: [Fx.Use("bless"), Fx.Take(item), Fx.Buff(PlaceBuffKind.Steady)]);
        }

        bless.Choice("Back", "svc");
        b.Node("svc.blessed")
            .Say("Go with a steady heart. It will hold for a few minutes, no more. Use them well.")
            .Choice("Thank you.", "svc");
        b.Node("svc.confess")
            .Say("Say it, if you can. I have heard worse, and I have heard it kinder. Nothing you tell me leaves this room, and nobody here judges. The dead are far past judging.")
            .Choice("It helps to say it.", "svc")
            .Choice("Back", "hub");
        b.Node("svc.bury")
            .Say("Bring them, if you can carry them. If you cannot, tell me where, and I will say the words for them from here. A name said aloud is a grave of a kind, and I keep a list.")
            .Choice("I will remember them.", "svc")
            .Choice("Back", "hub");
    }

    private static void AddBarkeep(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("What are you pouring?", "svc.stock", when: open)
            .Choice("Roll the dice", "svc.dice", when: open);
        AddDeals(b, "svc.stock", "Tea, soda, jerky and something stronger. Pay in scrap, I melt it into whatever the place needs. No tab. The tab is full.", PlaceOffers.Stock(SpecialService.Barkeep), false);
        NodeBuilder dice = b.Node("svc.dice")
            .Say("Two dice and a cup. Call it fair: you win nearly half the time and you win double. The house keeps a little. Three rolls a night, I have a heart.");
        foreach ((string item, int count) in new[] { ("bar", 1), ("beans", 2), ("scrap", 4), ("cloth", 3) })
        {
            dice.Choice($"Bet {Stack(item, count)}", "svc.roll", when: Req.Has(item, count), needs: Req.Left("wager", 3), why: "The cup is dry for today", effects: [Fx.Use("wager"), Fx.Wager(item, count)]);
        }

        dice.Choice("Back", "svc");
        b.Node("svc.roll")
            .Say(Req.WagerWon, "A seven! Well, would you look at that. Take your winnings, and keep that grin off my bar.", 3)
            .Say("Snake eyes. The house thanks you for your generous contribution.")
            .Choice("Again", "svc.dice")
            .Choice("Back", "svc");
    }

    private static void AddLibrarian(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Take a lesson", "svc.study", when: open)
            .Choice("Borrow a book", "svc.books", when: open);
        (SkillKind Kind, string Item, int Count, string Subject)[] lessons =
        [
            (SkillKind.Medicine, "bandage", 1, "bodies and wounds"), (SkillKind.Crafting, "nails", 6, "tools and joinery"), (SkillKind.Scavenging, "bar", 2, "searching a room"), (SkillKind.Stealth, "cloth", 3, "moving without sound"),
        ];
        NodeBuilder study = b.Node("svc.study")
            .Say("A lesson is a morning of my life, and the materials of its demonstration. Pay what is asked and learn something that will keep you breathing. Two lessons a day, my voice gives out.");
        foreach ((SkillKind kind, string item, int count, string subject) in lessons)
        {
            study.Choice($"Learn {SkillRules.Name(kind).ToLowerInvariant()}: {subject} ({Stack(item, count)})", "svc.done", needs: Req.All(Req.Has(item, count), Req.Left("lesson", PlaceRules.LessonsPerDay)), why: "You lack the items, or my voice has gone for today", effects: [Fx.Use("lesson"), Fx.Take(item, count), Fx.Xp(kind, PlaceRules.LessonXp)]);
        }

        study.Choice("Back", "svc");
        NodeBuilder books = b.Node("svc.books")
            .Say("Books are free, as they should be. I ask only that you read them. Take one, it will appear in your journal, and bring me back what you learn.");
        (string Hint, string Title, DialogueCondition When)[] shelf =
        [
            ("search", "A book on searching rooms", Req.Always), ("hide", "A book on hiding", Req.Always), ("night", "A book on the dark hours", Req.FromDay(2)), ("craft", "A book on making things", Req.Discovered(DiscoveryFlag.Crafting)),
            ("skills", "A book on practice", Req.Discovered(DiscoveryFlag.Skills)), ("survey", "A book on bases", Req.All(Req.Discovered(DiscoveryFlag.Locations), Req.Not(Req.BaseSet))), ("projects", "A book on base projects", Req.BaseSet), ("people", "A book on people", Req.Discovered(DiscoveryFlag.People)),
        ];
        foreach ((string hint, string title, DialogueCondition when) in shelf)
        {
            books.Choice(title, "svc.book", when: Req.All(when, Req.HintNew(hint)), effects: [Fx.Hint(hint)]);
        }

        books.Choice("Back", "svc");
        b.Node("svc.book")
            .Say("There. It is in your journal under Hints. Read it by lamplight, and do not dog-ear the page.")
            .Choice("Another book", "svc.books")
            .Choice("Back", "svc");
    }

    private static void AddCoach(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Start a training session", "svc.train", when: open);
        b.Node("svc.train")
            .Say("Two sessions a day, no more, or you will not walk home. I take food for the fuel: a body needs it to learn. And once a day I run the endurance drill, which keeps your wind up for a few minutes.")
            .Choice("Melee drill (2 energy bars)", "svc.done", needs: Req.All(Req.Has("bar", 2), Req.Left("lesson", PlaceRules.LessonsPerDay)), why: "You lack the bars, or you are done for today", effects: [Fx.Use("lesson"), Fx.Take("bar", 2), Fx.Xp(SkillKind.Melee, PlaceRules.LessonXp)])
            .Choice("Sneaking drill (2 energy bars)", "svc.done", needs: Req.All(Req.Has("bar", 2), Req.Left("lesson", PlaceRules.LessonsPerDay)), why: "You lack the bars, or you are done for today", effects: [Fx.Use("lesson"), Fx.Take("bar", 2), Fx.Xp(SkillKind.Stealth, PlaceRules.LessonXp)])
            .Choice("Endurance drill (1 water bottle)", "svc.done", needs: Req.All(Req.Has("water"), Req.Left("drill", 1)), why: "You need a bottle, or you ran the drill today", effects: [Fx.Use("drill"), Fx.Take("water"), Fx.Buff(PlaceBuffKind.Hearty)])
            .Choice("Back", "svc");
    }

    private static void AddFarmer(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("What are you selling?", "svc.stock", when: open)
            .Choice("How do I find food outdoors?", "svc.tips", when: open);
        AddDeals(b, "svc.stock", "Food by the can and tools for catching more of it: a snare, a fishing rod. I take scrap and planks, they go back into the beds.", PlaceOffers.Stock(SpecialService.Farmer), false);
        b.Node("svc.tips")
            .Say("Berry bushes and herb patches grow along the sidewalks, and mushroom logs too, though an unknown mushroom will make you sick. Picked ground grows back in a day. Set a snare and leave it two minutes or more. Fish the Waterfront ponds with a rod. And when a storm comes, empty the rain barrels, the water is clean.")
            .Choice("Anything else?", "svc")
            .Choice("Back", "hub");
    }

    private static void AddCartographer(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Buy a map fragment", "svc.stock", when: open)
            .Choice("Consult the charts", "svc.charts", when: open);
        AddDeals(b, "svc.stock", "A fragment of my map, torn from the sheet and drawn by hand. Hold it and a room nobody has searched lights up in the mind. Two a day, my pencil gets tired.", PlaceOffers.Stock(SpecialService.Cartographer), false);
        b.Node("svc.charts")
            .Say("I mark what changed: rooms nobody has opened, doors that now stay shut, who has put up a sign. A line on the chart costs a roll of tape. I have walked far enough to vouch for three lines a day, no more.")
            .Choice("Which room nobody has searched? (1 duct tape)", "svc.drawn", when: Req.CanTell("loot"), needs: Req.All(Req.Has("tape"), Req.Left("chart", 3)), why: "You need tape, or I have drawn enough today", effects: [Fx.Use("chart"), Fx.Take("tape"), Fx.Reveal("loot")])
            .Choice("Who else has set up shop? (1 duct tape)", "svc.drawn", when: Req.CanTell("special"), needs: Req.All(Req.Has("tape"), Req.Left("chart", 3)), why: "You need tape, or I have drawn enough today", effects: [Fx.Use("chart"), Fx.Take("tape"), Fx.Reveal("special")])
            .Choice("Back", "svc");
        b.Node("svc.drawn")
            .Say("There. It is in your journal. A mark on the map is a promise that I looked.")
            .Choice("More lines", "svc.charts")
            .Choice("Back", "svc");
    }

    private static void AddVet(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Look at my dog", "svc.care", when: open)
            .Choice("Buy dog food", "svc.stock", when: open);
        b.Node("svc.care")
            .Say(Req.Not(Req.HasDog), "I see no dog with you. Bring one, and I will gladly look. A dog at the base is not the same, I need it here.", 3)
            .Say(Req.Not(Req.DogNeedsCare), "Bright eyes, wet nose, a full belly. Nothing to do. Do not make a fuss of me.", 2)
            .Say("Oh, come here. Easy. Easy. Let me look at the paw. There. I will see to the wounds and a meal as well. It costs nothing, I would be ashamed to charge. Twice a day, for the whole pack.")
            .Choice("Let them treat the dog", "svc.done", when: Req.All(Req.HasDog, Req.DogNeedsCare), needs: Req.Left("care", 2), why: "I have done enough for today", effects: [Fx.Use("care"), Fx.Care()])
            .Choice("Back", "svc");
        AddDeals(b, "svc.stock", "Meat, fruit and beans for a hungry dog, in payment for scrap. A dog fed from the stash is a dog that stays, but a handful from me will do on the road.", PlaceOffers.Stock(SpecialService.Vet), false);
    }

    private static void AddSmuggler(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("What do you have under the tarp?", "svc.stock", when: open)
            .Choice("Ask about the ways under the city", "svc.ways", when: open);
        AddDeals(b, "svc.stock", "What comes by water and does not go through customs. Rope, fuel, flares and a few better things for friends. I do not ask where you will use them.", PlaceOffers.Stock(SpecialService.Smuggler), false);
        b.Node("svc.ways")
            .Say("The city goes under and over. In Midtown a subway entrance leads down to Downtown. Past the rubble line the Medical District needs somebody who loves explosives. The manholes lead on to the Military and Industrial districts. A big sewer hatch opens on the Waterfront, but only a boat can take you there. And in Old Town the catacombs are hidden, and only a scout finds the door.")
            .Choice("Anything else?", "svc")
            .Choice("Back", "hub");
    }

    private static void AddTailor(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Mend my armor", "svc.mend", when: open)
            .Choice("Browse the racks", "svc.stock", when: open);
        b.Node("svc.mend")
            .Say(Req.Not(Req.ArmorWorn(0.05f)), "I see nothing worn, and I look at seams for a living. Come back when it has taken a hit.", 3)
            .Say("Take it off the hook, let me see. A few stitches, a patch of cloth, some tape. Three fittings a day, my fingers are not what they were.")
            .Choice($"Mend it ({Stack("cloth", 2)}, {Stack("tape", 1)})", "svc.done", when: Req.ArmorWorn(0.05f), needs: Req.All(Req.HasAll(("cloth", 2), ("tape", 1)), Req.Left("mend", 3)), why: noItems, effects: [Fx.Use("mend"), Fx.Take("cloth", 2), Fx.Take("tape", 1), Fx.Mend(PlaceRules.RepairPercent)])
            .Choice("Back", "svc");
        AddDeals(b, "svc.stock", "Nothing heroic, just what keeps a bite off the skin. I take cloth, it is always what I need most. The heavier jackets are for people I have measured twice.", PlaceOffers.Stock(SpecialService.Tailor), false);
    }

    private static void AddCook(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Cook me something", "svc.cook", when: open)
            .Choice("Meal kits to go", "svc.stock", when: open);
        b.Node("svc.cook")
            .Say("A hot plate, eaten here at the counter: soup and beans, with a little salt. It warms you, heals a little and keeps your legs under you for a few minutes. Two plates a day. Friends eat for one can of beans.")
            .Choice("A hot plate (1 canned soup, 1 canned beans)", "svc.done", when: Req.Not(Req.Friend), needs: Req.All(Req.HasAll(("soup", 1), ("beans", 1)), Req.Left("plate", 2)), why: "You lack the cans, or you have eaten enough today", effects: [Fx.Use("plate"), Fx.Take("soup"), Fx.Take("beans"), Fx.Heal(25), Fx.Buff(PlaceBuffKind.Hearty)])
            .Choice("A hot plate (1 canned beans)", "svc.done", when: Req.Friend, needs: Req.All(Req.Has("beans"), Req.Left("plate", 2)), why: "You lack the can, or you have eaten enough today", effects: [Fx.Use("plate"), Fx.Take("beans"), Fx.Heal(25), Fx.Buff(PlaceBuffKind.Hearty)])
            .Choice("Back", "svc");
        AddDeals(b, "svc.stock", "A cooked meal to go, or the cans to cook your own. I take scrap and beans: the pot does not care what shape the metal is in.", PlaceOffers.Stock(SpecialService.Cook), false);
    }

    private static void AddOracle(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("What is coming?", "svc.visions", when: open)
            .Choice("I found something odd", "svc.odd", when: open);
        b.Node("svc.visions")
            .Say(Req.Beacon(BeaconPhase.Won), "It is done. The bell has rung and the city has come, and you are still standing. The cats are asleep. That is as clear a sign as I need.", 4)
            .Say(Req.Beacon(BeaconPhase.Raid), "It is happening. The siren is calling and everything in the city is walking. Hold the door. Hold the door, child.", 4)
            .Say(Req.BaseSet, "You have chosen a place to stand. Good. Everything is going to come to that place, one day, all of it at once. Be ready.", 2)
            .Say("You have no place to stand yet. Find one. A building you can hold, with one door. The rest comes after.")
            .Choice("Tell me about the beacon.", "svc.beacon")
            .Choice("What about the last raid?", "svc.raid")
            .Choice("Back", "svc");
        b.Node("svc.beacon")
            .OnEnter(Fx.Hint("beacon"))
            .Say("A tower, a ring of sirens and a link to the power. When all three are built at the base the bell can be rung. It calls every dead thing in the city to that one place. You do not ring it until you are ready to be found.")
            .Choice("Go on.", "svc.visions")
            .Choice("Back", "svc");
        b.Node("svc.raid")
            .OnEnter(Fx.Hint("raids"))
            .Say("A raid is just a crowd that knows where you live. Walls and guards put them down. Hands count, and your own hands count most. The final one will be the whole city. Keep the stash full and the doors braced, and stay at the base. That is the whole secret.")
            .Choice("Go on.", "svc.visions")
            .Choice("Back", "svc");
        AddDeals(b, "svc.odd", "I do not sell. I swap, for odd things: relics, glass, strange bottles. What do I do with them? That is my business. Bring them, and I will see what I have.", PlaceOffers.Buys(SpecialService.Oracle), true);
    }

    private static void AddMarshal(DialogueBuilder b, DialogueCondition open)
    {
        b.Node("svc")
            .Choice("Show me the board", null, when: open, effects: [Fx.OpenBoard()])
            .Choice("I have evidence to turn in", "svc.report", when: open);
        b.Node("svc.report")
            .Say("Ashen radios, taken from the camps. Bring me two and I put in a word for you with the district, once a day, no more. It is not much, but a name is built from small words.")
            .Choice("Hand over two radio parts", "svc.done", needs: Req.All(Req.Has("radiopart", 2), Req.Left("report", 1)), why: "You need two radio parts, or I put in a word today", effects: [Fx.Use("report"), Fx.Take("radiopart", 2), Fx.Reputation(2)])
            .Choice("Hand over a field radio", "svc.done", when: Req.Has("fieldradio"), needs: Req.Left("report", 1), why: "I put in a word today already", effects: [Fx.Use("report"), Fx.Take("fieldradio", 1), Fx.Reputation(3)])
            .Choice("Back", "svc");
    }
}
