namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    private static readonly Dictionary<BarkSituation, string[]> fourthGeneral = new()
    {
        [BarkSituation.Idle] = ["Sharpened the knives. All of them. Twice.", "Anyone have spare string for a bow?", "Practiced throws. Missed the shed twice.", "Boiled willow bark. Tastes like a wet fence.", "Keep a tourniquet where you can reach it.", "Broken glass in the alley. A trap, I hope."],
        [BarkSituation.Zombie] = ["Howler on the left! It will call the street!", "Kill the one that howls first!", "Hooks, that one has hooks, mind the arms!", "Ripper, fast one, do not turn your back!", "Walker on the glass, listen to it crunch.", "Tangled in the bolas, now!"],
        [BarkSituation.Hurt] = ["It cut me, I am bleeding!", "Somebody tie this off!", "That is running down my arm.", "Tourniquet, anyone? Please!", "It is not stopping, it is not stopping."],
        [BarkSituation.LowHealth] = ["I am leaking, find a dressing.", "Pressure, press on it!", "Hold my arm, hold it tight.", "I can feel it running out.", "Iodine, any, the brown stuff."],
        [BarkSituation.Loot] = ["Smells like cocoa behind that counter.", "A can with no label, who is brave?", "Looks like a quiver in that locker.", "Wire and a jar. Somebody built a trap.", "A tailor's table, there might be thread."],
        [BarkSituation.Night] = ["Quiet is good. Howling is not.", "No howlers tonight, please.", "Keep the knives close, the dark likes hands.", "Warm cup, cold night, good watch.", "Wind in the wires. Just wind."],
        [BarkSituation.Rain] = ["Fires will not last in this.", "Rain on the bow string. Wrap it, wrap it.", "Gunfire carries less in the wet. Small mercies.", "Wet wood, wet tape, wet boots.", "Even the howlers keep quiet in a storm."],
        [BarkSituation.Raid] = ["Throw the knives, do not wait!", "Bows up, quiet ones first!", "Mind the hooks, rippers in the line!", "Howler at the back, shoot it!", "Glass on the step, let them walk in it!"],
        [BarkSituation.Taunt] = ["I like a bleeder. Slow and loud.", "You carry a nice knife. I will cut it from you.", "Throw that thing and see what I do.", "Wrap your arm, stranger, you will want to.", "A few cuts and you walk home. Maybe."],
        [BarkSituation.Greeting] = ["Cocoa, hot cocoa, real cocoa!", "Fresh arrows, straight ones!", "Dressings, tourniquets, clean bandages!", "Ginger tea for a hard stomach!", "Chicken soup, the cure for everything."],
        [BarkSituation.Cower] = ["It is howling, it is howling, do not breathe.", "Something with hooks on the stairs.", "Hold the door, do not let it hear us.", "Stay low, it follows the howl.", "Do not scream, it brings the rest."],
        [BarkSituation.Morning] = ["The tea is hot and the bandages are boiled.", "Counting arrows before breakfast.", "Who has the willow bark this morning?", "Mended my coat. Mostly."],
        [BarkSituation.Meal] = ["Hardtack and tea, eat slowly.", "Chicken soup, enough for the table.", "Dented can, anyone brave?", "Cocoa for the watch."],
        [BarkSituation.Evening] = ["Wind the string down, rest the bow.", "Whet the blades and count the dressings.", "A cup of ginger tea before bed.", "Who is on the glass traps tonight?"],
        [BarkSituation.NightWatch] = ["Heard a howl in the east. Faint.", "Check the traps at dawn.", "Cocoa on the stove if you want it.", "Keep your knives in reach, not in the drawer."],
        [BarkSituation.Deeds] = ["They say you can throw a knife across a street.", "You put down a howler. Good night's work.", "A name for traps and a name for knives.", "Folk say the base never bleeds."],
        [BarkSituation.Fog] = ["Fog is when the howlers are bold.", "Cannot see the glass at my feet.", "Keep a tight hand on the string."],
        [BarkSituation.Heat] = ["Salt tablets and water, both.", "Sweat in my eyes, string slipping.", "Cocoa in this? No, thank you."],
        [BarkSituation.Outage] = ["No power, no fence. Throwing knives, then.", "Put a glass trap on the gate, dark is dark.", "Keep the bows strung."],
    };
}
