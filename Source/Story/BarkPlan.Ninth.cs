namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    // Sixty lines, three for each of twenty situations, for the ninth wave: eggs and potatoes, hot dishes, remedies from the kitchen, packs of fast ones and gas. Thirty more cover the base events and the bonds between survivors.
    private static readonly Dictionary<BarkSituation, string[]> ninthGeneral = new()
    {
        [BarkSituation.Idle] = ["Someone left the egg basket on the stairs.", "I counted the potatoes twice. Still short.", "Bacon smell in the hall. Is it a dream?"],
        [BarkSituation.Zombie] = ["A whole pack of them, low and fast!", "Skillet up, here they come!", "Do not breathe that green stuff!"],
        [BarkSituation.Hurt] = ["Fever coming on, I can feel it!", "Something in me is burning!", "That one bit through the padding!"],
        [BarkSituation.LowHealth] = ["Where is the ointment?", "Nettle tea, anyone, please?", "I will never say no to a poppy cup again."],
        [BarkSituation.Loot] = ["Smells like flour in that barrel.", "A tent, left up. Somebody ran in a hurry.", "Crates with a butcher's mark. Come on."],
        [BarkSituation.Night] = ["Felt socks on. Quiet feet tonight.", "Hand warmers in every pocket, we are fine.", "Owls out there. Real ones, I hope."],
        [BarkSituation.Rain] = ["Umbrella up. The only luxury I kept.", "Wet socks again. I will boil some tea.", "Thunder shook the pantry shelves."],
        [BarkSituation.Raid] = ["Bring the cleaver and the lug wrench!", "Padded vest, everyone, go go go!", "A juggernaut at the gate. Brace it!"],
        [BarkSituation.Taunt] = ["Nice bandana. Did a corpse lend it?", "Turn around. Nobody feeds you here.", "My cudgel is hungry."],
        [BarkSituation.Greeting] = ["Eggs by the dozen, flour by the sack!", "Hot dishes, hot dishes, warm your hands!", "Remedies, ointments and tea! Step up!"],
        [BarkSituation.Cower] = ["Shh. The pack is right outside the door.", "Do not light the stove. They will smell it.", "Hold still. The gas is drifting by."],
        [BarkSituation.Fog] = ["Fog on the grass and fog in my head.", "I smell onions frying. Nobody is cooking.", "A bell rings somewhere. Do not follow it."],
        [BarkSituation.Heat] = ["Eggs would cook on the pavement today.", "Keep the bacon cold, and the cellar cooler.", "Padded vest in this heat? Never."],
        [BarkSituation.Outage] = ["No power, no fridge. Eat the eggs first.", "Candles and cold pancakes. It is fine.", "The cold box is warming. Count the dishes."],
        [BarkSituation.Morning] = ["Fried eggs and a hot cup. A good start.", "The hens did their part again.", "Somebody burnt the pancakes, bless them."],
        [BarkSituation.Meal] = ["Potato soup tonight. Salt it well.", "Baked beans, a thousand of them.", "Rabbit pie! Nobody ask where from."],
        [BarkSituation.Evening] = ["The stove is warm and the bench is full.", "Pass the hash browns, please.", "One song, then bed."],
        [BarkSituation.NightWatch] = ["A cart rolls, no horse. Do not look.", "The stove crackles. Peaceful, for now.", "The owl again. I am almost fond of it."],
        [BarkSituation.Deeds] = ["They say you cleared a swarm with one pan.", "Folk talk about your pantry runs.", "A farmer thanked you at the gate."],
        [BarkSituation.RaidSwarm] = ["They come in packs, so we hold in packs!", "Low and fast, watch your ankles!", "Hold the line, they cannot all get in!"],
        [BarkSituation.Feast] = ["Everyone, sit! This does not happen often!", "A toast to the cook and the cellar!", "Save me some of the pie!", "Pass the bread down the table!", "Eat. There will be more tomorrow."],
        [BarkSituation.Funeral] = ["We will remember them, and the way they hummed.", "A bell, a candle and a quiet hour.", "Rest easy. We have the watch.", "They were good company, in the end.", "Nobody speak. Let the bell ring."],
        [BarkSituation.Fight] = ["Not again! Break it up!", "Both of you, outside, and cool off!", "Every day a new quarrel.", "Hands down, both of you!", "Take it outside. The dead do not mind."],
        [BarkSituation.Wedding] = ["The happy pair! Rice for everyone!", "Who has the ring? The washer will do!", "A wedding in the end of the world. Good.", "Kiss already, the soup is getting cold!", "May the roof hold and the bread rise."],
        [BarkSituation.Friends] = ["Put me on a shift with my friend, we work well.", "Somebody saved me the good chair. Again.", "A long watch is shorter in good company.", "I trust that one with my back.", "We have a joke about the stove. Do not ask."],
        [BarkSituation.Rivals] = ["Do not put me on that one's shift.", "Hums while working. Every single time.", "Touch my bench again and I am moving it.", "Some people chew too loud. I am saying nothing.", "That one counts every bean I take."],
    };
}
