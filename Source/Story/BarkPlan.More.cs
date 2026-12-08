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

    private static readonly Dictionary<BarkSituation, string[]> fieldGeneral = new()
    {
        [BarkSituation.Idle] = ["Somebody was playing a guitar down the road.", "Found a recipe card in my coat. No idea whose.", "The dogs are getting bolder.", "Count the biscuits twice, they vanish.", "I miss the bus. The noise of it, I mean.", "Pass me the oil, this hinge sings.", "Wind changed. Smells like rain."],
        [BarkSituation.Zombie] = ["One that spits, take cover!", "Mind the puddle, it burns!", "That one is hitting the door, not us, yet!", "It is winding up, duck!", "Do not stand in the green, move!", "Break the line of sight, now!", "Get off the doorstep, it is a sapper!"],
        [BarkSituation.Hurt] = ["It burns! It burns!", "That splashed me!", "Acid, I got acid on my sleeve!", "Not the good jacket!", "Ow, my hand!"],
        [BarkSituation.LowHealth] = ["I need a kit, any kit.", "My ears are ringing.", "Somebody sit with me.", "Patch me up before I faint."],
        [BarkSituation.Loot] = ["That bus has been sitting for a while, look.", "A table with something on it, over there.", "Toolbox under the car, I bet.", "A duffel in the road, careful.", "Pantry door, left of us."],
        [BarkSituation.Night] = ["Keep the dogs close tonight.", "Hear the owl? That means calm.", "Dark enough to lose a hand.", "Everyone check your batteries."],
        [BarkSituation.Rain] = ["Roof is drumming like mad.", "Rain on the tarp is the best sound.", "The gutters are overflowing again.", "Wet dogs smell worse than dead ones."],
        [BarkSituation.Raid] = ["Check the fence, check the fence!", "They come with ladders, mind the wall!", "Everyone to their post, now!", "Stay down, then fire!"],
        [BarkSituation.Taunt] = ["Nice bag. I will carry it for you.", "The Ashen eat well tonight.", "Big talk from a walker.", "Whose dog is that, stranger?"],
        [BarkSituation.Greeting] = ["Trader's bell, listen!", "A caravan, a real one, come and see!", "Tea for a bandage, no lie!", "Come while the sun is up!", "Never the same stock twice!"],
        [BarkSituation.Cower] = ["Stay below the window, please.", "Hold your breath, it is passing.", "Do not cry, do not cry.", "It is only the wind. Only the wind."],
        [BarkSituation.Fog] = ["Fog on the water, fog in the streets.", "Even the dogs go quiet in this.", "I can hear them and not see them."],
        [BarkSituation.Heat] = ["The tar is soft, watch your feet.", "Drink before you are thirsty.", "No fighting in this sun."],
        [BarkSituation.Outage] = ["Lights are out. All of them.", "The fence is dead, watch the wall!", "Where is the generator key?", "Dark and quiet. I do not like it.", "Candles, now, before it gets worse.", "Nothing hums anymore. Listen.", "No power, no problem. Yes, a problem."],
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
