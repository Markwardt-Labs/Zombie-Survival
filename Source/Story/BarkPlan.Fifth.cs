namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    // Sixty lines, three for each of twenty situations, for the fifth wave: slings and spears, the forge and the loom, packs, fire, hammered doors, prowlers and sludge, and the new jobs.
    private static readonly Dictionary<BarkSituation, string[]> fifthGeneral = new()
    {
        [BarkSituation.Idle] = ["The forge is warm. First time in a month.", "Rolled thread all morning. Fingers hurt.", "Who took the good whetstone?"],
        [BarkSituation.Zombie] = ["More behind it, they follow each other!", "Prowler, low and quick, watch the dark!", "Slow one on the left. Do not let it burst!"],
        [BarkSituation.Hurt] = ["It clipped me and now I smell like a wound.", "That one stung and kept stinging.", "Not the poison again, please."],
        [BarkSituation.LowHealth] = ["They can smell it on me. Cover me!", "I am a trail they can follow. Get me out!", "Tie it off, quickly, before the others come."],
        [BarkSituation.Loot] = ["A sling in that drawer, I am sure of it.", "Smells of iron and coal behind that door.", "A trunk full of cloth, bless somebody."],
        [BarkSituation.Night] = ["Keep the light low. The dark is cover tonight.", "Nobody use the flashlight outside. I mean it.", "Something is moving out there at night, listen."],
        [BarkSituation.Rain] = ["Wet cloth weighs a ton.", "The anvil sings in rain. I hate it.", "Even the sludge slows in this."],
        [BarkSituation.Raid] = ["Spears forward, short blades behind!", "Nets and dirks, keep them tangled!", "Hold the door, they are hammering it!"],
        [BarkSituation.Job] = ["The board has a medicine run up. Fast legs only.", "Someone wants a route scouted, quietly.", "Strip that wreck clean, bring the parts home."],
        [BarkSituation.Taunt] = ["Nice coat. Does it come off the body easy?", "That sling is a toy. I like toys.", "Bring a bigger weapon, stranger."],
        [BarkSituation.Greeting] = ["Quilted coats, warm and cheap!", "Stones for your sling, a handful for a bar!", "Nets, good ones, rope that holds!"],
        [BarkSituation.Cower] = ["It is hammering the door. It will not stop.", "Do not light anything, they will see.", "Something is following the others, stay low."],
        [BarkSituation.Fog] = ["Smoke in the fog, or fog in the smoke.", "I can barely see my sling hand.", "Keep the net ready, anything could walk out."],
        [BarkSituation.Heat] = ["Too hot for a forge, too hot for anything.", "The coat stays in the bag today.", "Bring water for the smith."],
        [BarkSituation.Outage] = ["Dark as a mine. Stay off the lights.", "A generator would draw the street. Keep it off.", "Candles only, and keep them low."],
        [BarkSituation.Morning] = ["Ash in my hair, charcoal in my coat.", "The loom was clacking all night in my head.", "Anyone seen my billhook? I left it on the bench."],
        [BarkSituation.Meal] = ["Fish and rope, a fisherman's dinner.", "Eat first, forge after.", "Tea and sling stones, a simple meal."],
        [BarkSituation.Evening] = ["Banking the forge for the night.", "One more row on the loom.", "Count the stones, then count them again."],
        [BarkSituation.NightWatch] = ["Heard a bell, a long way off.", "Wind is up, I cannot hear a thing past the wall.", "A generator hums somewhere. Do not go and look."],
        [BarkSituation.Deeds] = ["You put down a nest, did you? Good.", "They say you walk strangers home.", "Folk say you can sling a stone through a window."],
    };
}
