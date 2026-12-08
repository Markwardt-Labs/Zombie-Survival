namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Adds the lore topics reached from the advice node: weather, family, gossip, a tip for each skill, haggling, gear, food, the nights, base comforts and the final raid.</summary>
    internal static void AddLore(DialogueBuilder b)
    {
        b.Node("advice").Choice("Tell me something else.", "lore");
        b.Node("lore")
            .Voice(
                "Plenty. We have the time. What is on your mind?",
                "I know a few things. Ask.",
                "Quietly, then. What do you want to know?",
                "Pick a subject. I will keep it short.",
                "Oh, I have opinions on everything. Choose one.",
                "Of course. What would you like to hear about?")
            .Choice("The weather.", "lore.weather")
            .Choice("Your family.", "lore.family", when: Req.Trust(1))
            .Choice("News from the districts.", "lore.gossip")
            .Choice("Fighting.", "lore.melee", when: Req.Discovered(DiscoveryFlag.Skills))
            .Choice("Finding things.", "lore.scavenge", when: Req.Discovered(DiscoveryFlag.Skills))
            .Choice("Staying unseen.", "lore.stealth", when: Req.Discovered(DiscoveryFlag.Skills))
            .Choice("Looking after the hurt.", "lore.medicine", when: Req.Discovered(DiscoveryFlag.Skills))
            .Choice("Making things.", "lore.crafting", when: Req.Discovered(DiscoveryFlag.Crafting))
            .Choice("Haggling with traders.", "lore.haggle", when: Req.Any(Req.TraderHere, Req.Flag("trader.met")))
            .Choice("What to wear and carry.", "lore.gear")
            .Choice("Food and water.", "lore.food")
            .Choice("The nights.", "lore.night")
            .Choice("Making the base comfortable.", "lore.comforts", when: Req.BaseSet)
            .Choice("What is coming for the base.", "lore.raid", when: Req.All(Req.BaseSet, Req.Group(3)))
            .Choice("More subjects.", "lore.more")
            .Choice("Back", "advice");
        AddLoreNode(b, "lore.weather", "Fog hides you as well as them, a heatwave eats your stamina and in a thunderstorm the power goes and the rain hides the sound. A poncho, a winter coat and a canteen are not luxuries.", [
            (Req.Trade(SurvivorTrade.Farmer), "Rain after a dry week is the best thing there is. Put a rain barrel by the fence and the beds love it. Heat is the real enemy, and it comes with no warning."),
            (Req.Trade(SurvivorTrade.Scout), "Fog is the best cover a scout ever gets and the worst for sound. Everything arrives from nowhere. I walk slower in fog than at night.")]);
        AddLoreNode(b, "lore.family", "My sister kept a recipe card for every holiday. I still say them out loud when I cook. I do not know if she is alive, but the cards are.", [
            (Req.Trade(SurvivorTrade.Nurse), "My daughter wanted to be a nurse too. I told her it was a hard job. She said that is why it matters. I think of that every time I tie a bandage."),
            (Req.Trade(SurvivorTrade.Soldier), "I wrote my mother every week for six years. The last letter came back marked unknown address. I keep it in my boot."),
            (Req.Trade(SurvivorTrade.Farmer), "My granddad kept a garden on a fire escape. He said any dirt will do if you love it. The beans do not care, but I do."),
            (Req.Trade(SurvivorTrade.Mechanic), "My dad taught me to listen to engines on Sunday afternoons. The first thing I fixed here was his old radio. I kept the wire.")]);
        AddLoreNode(b, "lore.gossip", "Traders mutter about caravans that never arrived, and nobody agrees on anything except that the roads at night are bad. Ask around in each district. People always know one useful thing.", [
            (Req.InDistrict(District.Suburbs, District.Midtown), "People here keep the chimneys cold so the smoke does not give them away. Further in, they say the lights of Downtown come on by themselves at midnight. I do not go to check."),
            (Req.InDistrict(District.Downtown, District.Medical), "The clinics are the worst for rumours. Everyone swears the cure is in a freezer on the third floor. Nobody who went to get it has come back to disprove it."),
            (Req.InDistrict(District.Military, District.Industrial), "Soldiers left rations in places nobody remembers. Factories left tools and noise. Both are worth going for if you are quiet."),
            (Req.InDistrict(District.Waterfront, District.OldTown), "They say the bells ring when the tide is wrong. I say do not go near deep water with anything you cannot afford to lose.")]);
        AddLoreNode(b, "lore.melee", "A good weapon is a lie if you cannot swing it. Practice makes you hit harder, and perks at levels 3, 5, 8 and 10 save wear on the weapon and add to the swing. Do not use your best on a locked door.", [
            (Req.Skill(SkillKind.Melee, 5), "You have the grip already. Keep at it. The later perks make a real difference, and the last lets you hit more than the one in front of you.")]);
        AddLoreNode(b, "lore.scavenge", "Search the quiet places first. Anyone with trained eyes finds more, and gloves in your bag make a search faster. A safe or a locked crate is worth a lockpick.", [
            (Req.Skill(SkillKind.Scavenging, 5), "You search quicker than most already. Keep going and you will start to notice what other people leave behind.")]);
        AddLoreNode(b, "lore.stealth", "Walk near the unaware ones and learn what they hear. Boots on stone ring and grass hushes. The more you practice, the smaller the distance at which they notice you.", [
            (Req.Skill(SkillKind.Stealth, 5), "You have the knack. Do not rush it. If you must run, run on grass or wood, never metal.")]);
        AddLoreNode(b, "lore.medicine", "Healing is quiet work. Eat before a trip and mend after a fight. A person who tends the hurt gets better at it, and even dirty water bothers them less.", [
            (Req.Skill(SkillKind.Medicine, 5), "You are steady. Later, gas and poison bother you less, and a good meal heals you more than it should. It feels unfair. Take it.")]);
        AddLoreNode(b, "lore.crafting", "Every craft can spare a little if the hands are good. A tidy bench and a tool wall in the base both save materials. Keep your nails in one tin and your tape in another.", [
            (Req.Skill(SkillKind.Crafting, 5), "I can see you are practiced. The savings really show at the higher levels.")]);
        AddLoreNode(b, "lore.haggle", "Traders never take coins, so everything is a swap. Their deals ask a little more than the goods are worth. Do not insult them, just walk on. They never have the same stock twice.", [
            (Req.Reputation(3), "You have a name by now. Traders give a little more for a name, and the contracts pay better too. Keep it honest and they will remember.")]);
        AddLoreNode(b, "lore.gear", "Carry what changes the day. A winter coat for the cold, a poncho for thunder, a canteen for the heat, gloves for searching and boots for quiet. A helmet and a vest together are worth a good weapon.", [
            (Req.Has("hardhat"), "Nice hard hat. Ten percent does not sound like much until the ninth bite."),
            (Req.Has("poncho"), "A poncho in the bag? Smart. A thunderstorm will not cost you your wind.")]);
        AddLoreNode(b, "lore.food", "A bean tastes like a bean, but add herbs and a bit of jerky in a real kitchen and you get stew. Smoke your fish, keep your tins dry and never drink dirty water without a tablet in it.", [
            (Req.Trade(SurvivorTrade.Cook), "A kitchen changes everything. Stew for two, chili for four, and a mug of something hot for the one on watch."),
            (Req.Trade(SurvivorTrade.Farmer), "Herbs grow where beans will not. A greenhouse gives you both, with some left over for the pot.")]);
        AddLoreNode(b, "lore.night", "At night the dead are not stronger, you are only blind. Keep a lamp low, a fire small and a plan for the door. Stars are the one comfort the dark gives.", [
            (Req.Trade(SurvivorTrade.Soldier), "Two hour watches, never alone, never asleep. The only rules I ever followed and the only ones that mattered."),
            (Req.Night, "Do you hear that? That is the night. Rest if you can and watch if you cannot.")]);
        AddLoreNode(b, "lore.comforts", "A base is more than a wall. A rain collector for clean water, a smokehouse, a greenhouse, a lookout and a training yard all pay for themselves, and a recovery ward lets the medics heal half again as fast.", [
            (Req.Outposts(2), "With two outposts you want the lookout and the yard first. Raiders go for the ones with no one watching.")]);
        AddLoreNode(b, "lore.raid", "When the beacon sounds, the whole city turns toward the base. Bring every wall, every gun, every guard. Defense counts for more than loot at the end. Do not start it half ready.", [
            (Req.Beacon(BeaconPhase.Raid), "It has started. Do not stand in the open. Hold the doors and make them come to you.")]);
        AddLoreMore(b);
    }

    private static void AddLoreNode(DialogueBuilder b, string id, string text, (DialogueCondition When, string Text)[] extras)
    {
        NodeBuilder node = b.Node(id);
        foreach ((DialogueCondition when, string line) in extras)
        {
            node.Say(when, line, 3);
        }

        node.Say(text).Choice("Anything else?", "lore").Choice("Back", "hub");
    }
}
