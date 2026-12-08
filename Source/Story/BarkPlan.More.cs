namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    private static readonly Dictionary<BarkSituation, string[]> moreGeneral = new()
    {
        [BarkSituation.Idle] = ["Heard a dog last night. Far off.", "Someone left a boot on the stairs.", "I miss the smell of toast.", "Count the cans again, will you?", "Who moved my knife?", "That bell rang by itself again.", "Sun is nice. Pity about the rest.", "Do we still have any matches?", "I keep dreaming of a hot shower.", "Did anyone check the back door?", "My feet have not been dry in days.", "Wonder who is still out there."],
        [BarkSituation.Zombie] = ["Off the roof, behind us!", "Do not let it touch the door!", "Slow one, aim for the head.", "Another! Fall back a step.", "They keep coming, stay tight.", "On my left, do not turn!"],
        [BarkSituation.Hurt] = ["Cut my arm, it is fine.", "Who threw that?", "Ow! My leg!", "It got my sleeve.", "Argh, that one was close."],
        [BarkSituation.LowHealth] = ["Please, a splint.", "I need to sit down.", "Gauze, quickly.", "My vision is going grey."],
        [BarkSituation.Loot] = ["Locker over there, look.", "Bet that drawer is full.", "A cache, I can feel it.", "That crate looks untouched.", "Something shiny under the bench."],
        [BarkSituation.Night] = ["Stars are out. Quiet ones.", "Keep the lamp low.", "Do not trust the dark.", "Cold tonight, grab a blanket.", "Take turns on watch."],
        [BarkSituation.Rain] = ["Thunder is close.", "Power flickered. Odd.", "That was lightning, was it not?", "Everything smells of wet dust.", "Dry socks are a luxury now.", "Hold the roof, the wind is strong."],
        [BarkSituation.Raid] = ["Torches up, here they come!", "Keep behind the sandbags!", "Brace the door, now!", "Hold the line, hold it!"],
        [BarkSituation.Taunt] = ["Nice boots. They will fit me.", "You walk loud, stranger.", "The Ashen see everything.", "Drop the pack, keep the teeth.", "Voss pays for fresh faces."],
        [BarkSituation.Greeting] = ["Spices, rope and rumours!", "Take a look, I will not bite.", "Honest swaps, honest hands.", "Dry socks for sale, almost new!", "I have what you did not know you needed."],
        [BarkSituation.Cower] = ["Do not move, do not breathe.", "They are at the window.", "I hear scratching.", "Stay under the table."],
        [BarkSituation.Fog] = ["Cannot see my own boots.", "Fog is thick. Stay close.", "Keep a hand on the wall.", "Everything looks the same.", "Listen. Do not shout.", "Fog hides us, and them."],
        [BarkSituation.Heat] = ["It is sweltering out here.", "Drink water, not soda.", "My shirt is soaked through.", "Shade. Find shade.", "Too hot to run today.", "Even the dead look tired."],
    };

    private static readonly Dictionary<(BarkSituation, SurvivorTrade), string[]> moreByTrade = new()
    {
        [(BarkSituation.Idle, SurvivorTrade.Cook)] = ["Needs more salt. Always more salt.", "I could do wonders with an onion."],
        [(BarkSituation.Idle, SurvivorTrade.Nurse)] = ["Rest is half of medicine.", "Boil it first, always."],
        [(BarkSituation.Idle, SurvivorTrade.Mechanic)] = ["Grease fixes everything. Almost.", "That bolt is stripped, as usual."],
        [(BarkSituation.Idle, SurvivorTrade.Carpenter)] = ["Pine bends, oak breaks, usually.", "That joint will not last the winter."],
        [(BarkSituation.Idle, SurvivorTrade.Scout)] = ["Smoke over the east side.", "Tracks go in. None come out."],
        [(BarkSituation.Idle, SurvivorTrade.Soldier)] = ["Lights out by ten.", "Rotate the watch every two hours."],
        [(BarkSituation.Idle, SurvivorTrade.Farmer)] = ["Beans like mornings.", "Herbs need less water than you think."],
        [(BarkSituation.Zombie, SurvivorTrade.Cook)] = ["Back, or I carve you!"],
        [(BarkSituation.Zombie, SurvivorTrade.Nurse)] = ["I am not done with that wound!"],
        [(BarkSituation.Zombie, SurvivorTrade.Mechanic)] = ["Not the engine, you animal!"],
        [(BarkSituation.Zombie, SurvivorTrade.Carpenter)] = ["Mind the new door!"],
        [(BarkSituation.Zombie, SurvivorTrade.Scout)] = ["Told you, a few more of them."],
        [(BarkSituation.Zombie, SurvivorTrade.Soldier)] = ["Engaging, left flank!"],
        [(BarkSituation.Zombie, SurvivorTrade.Farmer)] = ["Away from the beds!"],
        [(BarkSituation.Loot, SurvivorTrade.Cook)] = ["Tins, I smell tins."],
        [(BarkSituation.Loot, SurvivorTrade.Nurse)] = ["A first aid box, maybe."],
        [(BarkSituation.Loot, SurvivorTrade.Mechanic)] = ["Spare parts, that way."],
        [(BarkSituation.Loot, SurvivorTrade.Carpenter)] = ["A decent stack of lumber."],
        [(BarkSituation.Loot, SurvivorTrade.Scout)] = ["A drop spot, look sharp."],
        [(BarkSituation.Loot, SurvivorTrade.Soldier)] = ["Crate, secure the perimeter."],
        [(BarkSituation.Loot, SurvivorTrade.Farmer)] = ["Seed packets, if we are lucky."],
    };
}
