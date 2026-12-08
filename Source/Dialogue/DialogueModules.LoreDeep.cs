namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>The ids of the topics of the fourth page of lore: things thrown, bows, wounds that bleed, blades with an edge, the stagger, the howlers and the rippers, the two traps, the repair ladder, hot cups, soup, rain, cans and salt.</summary>
    internal static readonly string[] DeepTopics = ["throwing", "bows", "bleeding", "edges", "staggering", "howlers", "rippers", "glasstrap", "firetrap", "kits", "cups", "soup", "rain", "cans", "salt"];

    /// <summary>Adds the fourth page of lore topics. Each waits for something the speaker could see: an item in your bag, a kind of the dead met, the weather.</summary>
    internal static void AddLoreDeep(DialogueBuilder b)
    {
        b.Node("lore.deep")
            .Voice(
                "More? You have the patience of a saint.",
                "There is always one more thing. Which?",
                "Last few. Choose.",
                "Pick one. I will see what I remember.",
                "Hands first, talk after. Which topic?",
                "All right. What would you like to hear?")
            .Choice("Things you throw.", "lore.throwing", when: Req.Any(Req.HasAny("throwingknife", "throwingaxe", "javelin", "bolas"), Req.Group(3)))
            .Choice("Bows.", "lore.bows", when: Req.Any(Req.HasAny("bow", "compoundbow", "arrow"), Req.Group(3)))
            .Choice("A wound that bleeds.", "lore.bleeding", when: Req.Any(c => HintSeen(c, "bleeding"), Req.Group(3)))
            .Choice("Blades with an edge.", "lore.edges", when: Req.Any(Req.HasAny("boningknife", "bicyclechain", "cleaver", "machete", "sickle"), Req.Group(3)))
            .Choice("Knocking them back.", "lore.staggering", when: Req.Any(Req.HasAny("quarterstaff", "ironmace", "riotshield", "sledge"), Req.Group(3)))
            .Choice("The ones that howl.", "lore.howlers", when: Req.Any(c => HintSeen(c, "howler"), Req.Group(3)))
            .Choice("The ones with hooks.", "lore.rippers", when: Req.Any(c => HintSeen(c, "ripper"), Req.Group(3)))
            .Choice("A rack of glass.", "lore.glasstrap", when: Req.Any(Req.Any(Req.Has("glasstrap"), Req.Has("glass")), Req.Group(3)))
            .Choice("A jar on a wire.", "lore.firetrap", when: Req.Any(Req.Any(Req.Has("firetrap"), Req.Has("kerosene")), Req.Group(3)))
            .Choice("Patching what you carry.", "lore.kits", when: Req.Discovered(DiscoveryFlag.Items))
            .Choice("Hot cups.", "lore.cups", when: Req.Any(Req.HasAny("hotcocoa", "willowtea", "gingertea", "tea", "coffee"), Req.Night, Req.Group(3)))
            .Choice("Soup for a bad day.", "lore.soup", when: Req.Any(Req.HasAny("chickensoup", "soup", "moonshine"), Req.Hurt, Req.Group(3)))
            .Choice("What the rain changes.", "lore.rain", when: Req.Group(2))
            .Choice("Cans with no labels.", "lore.cans", when: Req.Any(Req.Has("dentedcan"), Req.Sick, Req.Group(3)))
            .Choice("Salt and sugar.", "lore.salt", when: Req.Discovered(DiscoveryFlag.Stats))
            .Choice("Beyond that.", "lore.wild", when: Req.Group(2))
            .Choice("Back", "lore.life");
        AddLoreNode(b, "lore.throwing", "A thrown blade is a courtesy from a distance. It flies down your lane at the first one ahead and it is gone when it leaves your hand. A knife bleeds them, an axe knocks them back, a javelin goes through the first and into the next, and bolas tie legs. Spend them on the ones that matter.", [
            (Req.Skill(SkillKind.Melee, 3), "You hold a blade like someone who has used one. Throwing is the same wrist, with letting go."),
            (Req.Trade(SurvivorTrade.Scout), "Practice on a fence post. If you hit the post you have a feel. If you hit the dog, apologize.")]);
        AddLoreNode(b, "lore.bows", "A bow is quiet and a gun is not. A shot from a gun calls everything within a long way, and an arrow calls nothing. Stand where they have to come at you one at a time, and when the second one reaches you, step back and nock another. Keep the string dry in the rain.", [
            (Req.HasAny("compoundbow"), "A compound bow is nicer. It goes through the first and into the second, and your arm does not shake as much."),
            (Req.Night, "You can fire in the dark if you listen. Do not fire at anything you cannot hear.")]);
        AddLoreNode(b, "lore.bleeding", "Some of the dead leave a cut that does not close. A bandage stops it, so do gauze and a pressure dressing, and a tourniquet stops it faster than any of them. Clotting powder keeps it from starting again for a while. A trained hand binds a wound sooner, and nobody dies of a cut that someone binds.", [
            (Req.Trade(SurvivorTrade.Nurse), "Pressure first, always. Then clean it, then wrap it. If you are doing it the other way round, stop."),
            (Req.Hurt, "You look pale. If you are bleeding, stop talking and tie it off.")]);
        AddLoreNode(b, "lore.edges", "A boning knife cuts, a bicycle chain lashes, a cleaver chops deep. Each can leave a wound that keeps bleeding after you have moved on, and a bleeding zombie sometimes goes down on its own. Armor and thick hides take less from a blade, and a staff or a mace does better there.", [
            (Req.Trade(SurvivorTrade.Cook), "A sharp knife is a safe knife. A dull one is a hand on the end of a string."),
            (Req.Skill(SkillKind.Crafting, 3), "Grind it yourself if you can. A good edge makes a hard job shorter.")]);
        AddLoreNode(b, "lore.staggering", "A quarterstaff, a mace, a riot shield and a sledge rock the dead on their heels. The big ones shrug it off more often than the small, and a guardian only reels half as long. The pause is a gift. Step back, hit twice, or put another zombie between you and the one that fell.", [
            (Req.Trade(SurvivorTrade.Soldier), "Shield first, blade second. The shield is the thing that lets you use the blade."),
            (Req.Skill(SkillKind.Melee, 5), "You hit like a man who means it. The stagger comes with the hit. Learn to read it.")]);
        AddLoreNode(b, "lore.howlers", "A howler keeps its distance and cries out again and again. Each cry calls every zombie within a long way, and it will not stop until it loses you or is dead. Take it with an arrow or a thrown knife, or break its sight with a car or a corner and leave the street.", [
            (Req.InDistrict(District.Downtown, District.OldTown), "They like the echo. A hollow street is a bell to them."),
            (Req.Night, "At night you hear it first. Do not go toward the sound.")]);
        AddLoreNode(b, "lore.rippers", "A ripper is quick and its blows leave you bleeding. It wears an old butcher's apron, or something like it, and does not stop. Wear armor, keep a dressing in the bag and put your back to a wall before it arrives. Do not try to outrun one in the open.", [
            (Req.InDistrict(District.Waterfront, District.OldTown), "The old butchers and the dock fishers had hooks. The dead are using what they have."),
            (Req.Hurt, "You are bleeding or you look it. Tie it off before the next one arrives.")]);
        AddLoreNode(b, "lore.glasstrap", "Glass on a wire rack bleeds whatever steps on it. Set it in an alley and run through, not around. The dead follow and they bleed, and a bleeding zombie is slower and sometimes does not arrive. It breaks when it goes off, so spend it where it matters.", [
            (Req.Trade(SurvivorTrade.Carpenter), "A good rack is thin wood and a lot of patience. The glass does the rest."),
            (Req.Night, "Do not set one in the dark unless you can find it again.")]);
        AddLoreNode(b, "lore.firetrap", "A jar of fuel, a spring and a wire. Set it once and step away. When a zombie trips it the jar breaks, the flames follow and anything near goes up with it. It burns shorter in rain. Do not set one in a doorway you need, and never in the manor yard.", [
            (Req.Trade(SurvivorTrade.Mechanic), "The spring is the thing. Too loose and it never fires, too tight and it fires in the wind."),
            (Req.Night, "The light draws the dead. Be somewhere else when it goes.")]);
        AddLoreNode(b, "lore.kits", "A tape patch gives a fifth of a weapon's condition back and will see you through a fight. A repair kit gives nearly half, and an armorer's kit most of it. A tailor's kit does the same for the armor you wear. Do not spend the best kit on a weapon you will replace tomorrow.", [
            (Req.Trade(SurvivorTrade.Mechanic), "I keep three of the cheap ones for every good one. That is the right mix."),
            (Req.WeaponWorn(0.5f), "That weapon is worn. Patch it before it fails you at the wrong moment.")]);
        AddLoreNode(b, "lore.cups", "A hot cup keeps the cold off for a few minutes and tea mends a little too. Cocoa is the best for it, willow bark tea is slow and sure, and ginger tea settles a sour stomach. Drink before you go out, not after you are cold. A thermos keeps the next one warm.", [
            (Req.Trade(SurvivorTrade.Cook), "Warm water, a little sugar, a little cocoa. It is not food but it feels like it."),
            (Req.Night, "Night shift is easier with something hot in your hands.")]);
        AddLoreNode(b, "lore.soup", "A bowl of chicken soup is the oldest medicine. It heals a little, cures a sour stomach and steadies the nerves for a minute and a half. Moonshine steadies them for two, but it is not always clean. Neither is a good idea in the middle of a fight, and both are a good idea before one.", [
            (Req.Trade(SurvivorTrade.Nurse), "Soup, tea, sleep. In that order. The rest is detail."),
            (Req.Hurt, "Sit down. Have the soup. The street will be there after.")]);
        AddLoreNode(b, "lore.rain", "In the rain the dead notice you less and the fires die sooner. A campfire burns half again as fast, a molotov goes out sooner and the sound of a shot does not carry as far. Water is worth a third more in a heatwave and hot food a quarter more in a cold snap.", [
            (Req.Trade(SurvivorTrade.Farmer), "The beds love it. The rest of us, less so."),
            (Req.Night, "Rain at night is a blanket. A cold one.")]);
        AddLoreNode(b, "lore.cans", "A can with a swollen seam is a gamble. About a third of them make you sick, and a sick body heals half as much. Eat them when you are well, with ginger tea or iodine in the bag. If it hisses when you open it, bury it.", [
            (Req.Sick, "You look like you ate one. Ginger tea, iodine or soup, any of them will do."),
            (Req.Trade(SurvivorTrade.Cook), "I check every seam with my thumb. If it gives, it goes in the bin.")]);
        AddLoreNode(b, "lore.salt", "On a long day the breath will not come back fast enough. Salt tablets and glucose give it back sooner, and a hardtack biscuit and a cup of tea give a little more. None of it is food. All of it buys the minute you need to get inside before the dark.", [
            (Req.Trade(SurvivorTrade.Scout), "Salt in a pocket and a rock in a boot. That is how you walk all day."),
            (Req.Skill(SkillKind.Medicine, 3), "Do not let anyone tell you salt is a cure. It is a help.")]);
    }
}
