namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    private static bool HintSeen(DialogueContext c, string id)
        => c.HintsShown.Contains(id);

    /// <summary>Adds the second page of lore topics: what people say in each district, trader rivalries, cooking, how the dead behave (only once the player has fought), omens in the sky, dogs, repairs, jobs, caravans, power cuts and the old sirens.</summary>
    internal static void AddLoreMore(DialogueBuilder b)
    {
        b.Node("lore.more")
            .Voice(
                "A few more things, if you like.",
                "There is more. None of it is cheerful.",
                "More? Keep your voice down. Go on.",
                "More subjects. Pick one.",
                "I am a well of useless wisdom. Dip in.",
                "Of course. What else would you like to hear?")
            .Choice("What people say around here.", "lore.local")
            .Choice("The traders and their feuds.", "lore.rivals", when: Req.Any(Req.TraderHere, Req.Flag("trader.met")))
            .Choice("Cooking on the road.", "lore.cooking")
            .Choice("How the dead behave.", "lore.dead", when: Req.Discovered(DiscoveryFlag.Stats))
            .Choice("The ones that spit.", "lore.acid", when: c => HintSeen(c, "spitter"))
            .Choice("The ones that break doors.", "lore.doors", when: c => HintSeen(c, "sapper"))
            .Choice("Reading the sky.", "lore.omens")
            .Choice("Dogs.", "lore.dogs")
            .Choice("Keeping weapons and armor going.", "lore.repairs", when: Req.Discovered(DiscoveryFlag.Items))
            .Choice("The contract board.", "lore.jobs", when: Req.Discovered(DiscoveryFlag.Jobs))
            .Choice("Caravans.", "lore.caravan", when: Req.Group(3))
            .Choice("When the power goes.", "lore.power", when: Req.Group(2))
            .Choice("What keeps people going.", "lore.morale")
            .Choice("The tide and the water.", "lore.tide", when: Req.Group(2))
            .Choice("The old sirens.", "lore.sirens", when: Req.Group(2))
            .Choice("Still more.", "lore.life")
            .Choice("Back", "lore");
        AddLoreLife(b);
        AddLoreNode(b, "lore.local", "Every street has its habits. Learn which doors people leave unlocked and which they leave rigged. It is the same everywhere: the quiet blocks are quiet for a reason.", [
            (Req.InDistrict(District.Suburbs), "Out here they hang bedsheets in the windows to say the house is empty and taken. Do not trust a clean sheet. A dirty one is honest."),
            (Req.InDistrict(District.Midtown), "Midtown runs on swaps. Every second shop has a hand lettered sign and an owner who will not open the door until you whistle twice."),
            (Req.InDistrict(District.Downtown), "Downtown is all glass and echo. Someone says the towers still have a few lights on at the top. Nobody has found out why, and the people who looked did not tell."),
            (Req.InDistrict(District.Medical), "The hospital folk wrote the names of the wards on the pavement in chalk. Half have rubbed out. Take the ones that are still there as warnings, not directions."),
            (Req.InDistrict(District.Military), "The soldiers left in a hurry and in order, which is how you know it was bad. Their crates are still stacked in rows, with the best ones at the back."),
            (Req.InDistrict(District.Industrial), "The foremen set a whistle for shift change, and in the evenings you can still hear something that sounds like it. It is only the wind in the stacks. Mostly."),
            (Req.InDistrict(District.Waterfront), "Dockers say a boat never leaves without somebody left behind. They count heads twice. I have counted mine more than that."),
            (Req.InDistrict(District.OldTown), "In Old Town the stone keeps the cold and the stories. Every doorstep has a cup of oil and a candle in case somebody walks by in the dark.")]);
        AddLoreNode(b, "lore.rivals", "Two traders will tell you the other waters down the goods and cuts the weights. Both are right. I buy from whoever is nearest and say nothing, and it keeps everybody polite.", [
            (Req.Reputation(3), "A name on the board matters. A trader who hears yours gives the better price in front of a rival, just to show off."),
            (Req.InDistrict(District.Downtown, District.Midtown), "The Midtown stall and the Downtown stall will not trade in the same week. Each swears the other started it. Take advantage of the quarrel, not the side.")]);
        AddLoreNode(b, "lore.cooking", "Heat everything. Beans are fine cold, but stew is a meal and a meal keeps you steady. A pot in the bag makes anything you warm up heal a little more, and a thermos keeps the tea warm on a cold day.", [
            (Req.Trade(SurvivorTrade.Cook), "Salt last, always. Herbs in, then the jerky, then wait. If it smells like something your mother made, you have done it right."),
            (Req.Has("cookpot"), "That is a good pot. Keep the lid and the handle and it will outlast the pair of us."),
            (Req.Has("honey"), "Honey keeps forever and heals a little on its own. Save it for the day you cannot find anything sweet.")]);
        AddLoreNode(b, "lore.dead", "They notice the loudest thing and the nearest thing. A walker follows sound. A runner follows you. Anything slow and big breaks doors. Learn the sound of each and you will know what to throw first.", [
            (Req.Skill(SkillKind.Stealth, 3), "You already walk like you are being listened to. Good. The ones that hear best are the ones that hunt best. Keep to the soft ground."),
            (Req.Night, "At night they bunch up where the light is. A small fire gathers them from further than you think.")]);
        AddLoreNode(b, "lore.acid", "A spitter stays back and lobs. The puddle burns, so never stand in it. Close the gap, or break the line of sight with a car or a corner, and it will come to you instead.", [
            (Req.Trade(SurvivorTrade.Nurse), "Rinse it with clean water at once, then antiseptic. The burn is shallow and nasty. A mask helps a lot if you can get close."),
            (Req.InDistrict(District.Medical, District.Industrial), "They gather where the chemicals were. Do not shelter by a leaking tank when one of them is in range.")]);
        AddLoreNode(b, "lore.doors", "A sapper does not tire of a door. Barricades buy seconds, not minutes. Do not wait behind one. Use the time to move, set a trap for the corridor or leave by another way.", [
            (Req.Trade(SurvivorTrade.Carpenter), "I have braced doors with everything I owned and a sapper still goes through in a minute. A gate of sheet metal and a sandbag wall are the only things that slow them."),
            (Req.InDistrict(District.Military), "They dress like the demolition crews who cleared the yard. The yard is still mined in places. Do not follow one through it.")]);
        AddLoreNode(b, "lore.omens", "Birds go quiet before a storm and the pigeons come inside. Fog follows a cold night. A sky with a yellow edge means heat, and a green one means thunder. Do not trust the sky at dusk.", [
            (Req.Night, "Look at the stars. If they are bright you will have a clear day. If you cannot see them, bring the poncho."),
            (Req.Trade(SurvivorTrade.Farmer), "My knees know it a day ahead. When they ache, I cover the beds and bring in what I can.")]);
        AddLoreNode(b, "lore.dogs", "Strays follow the smell of food, nothing else. Offer a biscuit or a can and let them come. A dog will bark before you hear anything. Feed them every day and they will not leave.", [
            (Req.HasDog, "You have one. Good. Keep it fed and take it to a vet when it limps. They do more than you would think."),
            (Req.Has("dogbiscuit"), "Biscuits are the cheapest friends you can buy. Hand one over slowly, and do not stare.")]);
        AddLoreNode(b, "lore.repairs", "A weapon you cannot mend is a weapon you will lose. A kit in the bag will put some of the edge back in a pinch. At the base, a rack and a few scraps will do far better. Armor wears down too, and a patch kit is cheaper than a funeral.", [
            (Req.Has("repairkit"), "That kit will save a weapon, once. Use it before the thing breaks, not after."),
            (Req.Trade(SurvivorTrade.Mechanic), "Oil, a whetstone and a clean cloth. Do that and a good blade will last a month longer than it has any right to.")]);
        AddLoreNode(b, "lore.jobs", "Jobs on the board fall into kinds. Rush orders pay well and run out fast. Holding a corner is simply standing still while the street notices you. Sweeping is only for people who like stairs. Take what suits you.", [
            (Req.Reputation(4), "At your level the board gives you the longer jobs. The rushes are for people who still have to prove they can run."),
            (Req.Any(Req.Hurt, Req.Sick), "Look after yourself before you take a job that needs you standing in the street for a minute.")]);
        AddLoreNode(b, "lore.caravan", "A caravan is a few traders who have decided that safety in numbers beats prices. They stay longer and their noise brings the dead. Shop quickly and keep an eye on the ends of the street.", [
            (Req.Trade(SurvivorTrade.Scout), "I saw one pass through the market once, with a bell on the lead cart. It was the only time I heard anything cheerful out here."),
            (Req.Reputation(3), "They will know your name on the board. That usually means a better price and sometimes a free cup of tea.")]);
        AddLoreNode(b, "lore.power", "When the grid goes out, lights go, fences go quiet and the whole street feels bigger. A generator keeps the fence humming and the lamp lit. Without one, trust the turret and your own two hands.", [
            (Req.BaseSet, "If the base has a generator, keep it fueled. The first sign of a cut is the fence going dark."),
            (Req.Night, "A power cut at night is the worst kind. Keep to the walls and do not light anything you cannot put out.")]);
        AddLoreNode(b, "lore.morale", "Music helps. A hot meal helps more. Most people do not need a speech, only a reason to wake up. A song in the street and a game of cards at the base are worth a wall.", [
            (Req.Trade(SurvivorTrade.Cook), "I cooked a birthday cake out of porridge and honey once. Nobody was sad that evening. That is the only battle I won."),
            (Req.Trust(3), "You keep us going, you know. I do not say it. I want you to hear it once.")]);
        AddLoreNode(b, "lore.tide", "The water comes up in the old streets when it rains for days. Boats are stuck in places you would not guess, and every one has a part worth taking. A rope round your waist is not a joke.", [
            (Req.InDistrict(District.Waterfront), "The docks flood first. The boat hulls on the road are from the last surge. Strip them when the water is low."),
            (Req.Has("rope"), "Good rope. You can wade in on that and be pulled out if the floor drops away.")]);
        AddLoreNode(b, "lore.sirens", "There was a siren on every roof once, and a test on the first Friday of the month. The beacon the base can build is the same thing in a larger size. When it sounds, the whole city turns to look, and that is the idea.", [
            (Req.BaseSet, "The old tower by the river was the one they tested last. If you have heard it, you know the note. It carries further than it should."),
            (Req.Beacon(BeaconPhase.Raid), "That is the sound I was afraid of. Hold your ground.")]);
    }
}
