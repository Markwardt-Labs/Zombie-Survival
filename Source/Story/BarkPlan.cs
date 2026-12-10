namespace Markwardt.ZombieSurvival;

/// <summary>The short ambient lines survivors, enemies and traders say in a speech bubble without being talked to, and the rules for when one may show. Conversations are in <see cref="DialogueCatalog"/>.</summary>
public static partial class BarkPlan
{
    /// <summary>The seconds a bubble stays up.</summary>
    public static readonly float BubbleSeconds = 3f;

    /// <summary>The most bubbles shown at once.</summary>
    public static readonly int MaxBubbles = 2;

    /// <summary>The fewest seconds a speaker waits before speaking again.</summary>
    public static readonly float CooldownMin = 20f;

    /// <summary>The most seconds a speaker waits before speaking again.</summary>
    public static readonly float CooldownMax = 40f;

    private static readonly Dictionary<BarkSituation, string[]> general = new()
    {
        [BarkSituation.Idle] = ["Quiet today.", "Wonder what is on the radio.", "I could eat a whole horse.", "Keep the lamp lit.", "Another day, another door.", "Who has the next watch?", "Is that coffee? No. Never mind.", "I lost count of the days."],
        [BarkSituation.Zombie] = ["Zombie! Over there!", "They are coming!", "Heads up!", "Dead ahead, stay close!", "One of them, left side!", "Quiet, it saw us!"],
        [BarkSituation.Hurt] = ["Ow! That hurt!", "Agh, it bit me!", "I am hit!", "Watch my back!", "Ngh, that stings."],
        [BarkSituation.LowHealth] = ["I need a medic...", "Not feeling so good.", "I cannot take another one.", "Bandage, anyone?", "Seeing stars here."],
        [BarkSituation.Loot] = ["Something over there, look.", "That cabinet is worth a try.", "I smell supplies.", "Check those shelves.", "Might be something in that box."],
        [BarkSituation.Night] = ["Night is coming. Stay close.", "It is getting dark.", "Lights low, voices lower.", "The dark always brings them.", "Time to lock up."],
        [BarkSituation.Rain] = ["Rain again.", "Storm is rolling in.", "At least the rain hides the noise.", "My boots are soaked.", "Thunder. Just what we needed."],
        [BarkSituation.Raid] = ["Raiders! Man the walls!", "Horn! Everyone up!", "Here they come, hold the door!", "Weapons up!", "Stay behind the barricade!"],
        [BarkSituation.Taunt] = ["This street belongs to the Ashen.", "Turn around while you can.", "Voss sends his regards.", "Hand over the food.", "You are in the wrong place.", "Nobody leaves the ash.", "We have been watching you.", "Drop it and walk away."],
        [BarkSituation.Greeting] = ["Fresh goods, fair deals!", "Looking to trade? Come closer.", "Have a look, no charge for looking.", "Good prices for good company.", "Beans, bandages, bad luck.", "Step up, step up!"],
        [BarkSituation.Cower] = ["Shh! They are right outside.", "Please be quiet.", "Is it gone? Is it gone?", "Do not open that door.", "I heard them on the stairs."],
    };

    private static readonly Dictionary<(BarkSituation, SurvivorTrade), string[]> byTrade = new()
    {
        [(BarkSituation.Idle, SurvivorTrade.Cook)] = ["Stew tonight, if we have beans.", "Salt is worth more than gold.", "Who wants seconds?"],
        [(BarkSituation.Idle, SurvivorTrade.Nurse)] = ["Wash your hands, everyone.", "Drink water, I mean it.", "Keep that wound clean."],
        [(BarkSituation.Idle, SurvivorTrade.Mechanic)] = ["That engine still has some life.", "Hand me the wrench.", "Everything breaks. I fix it."],
        [(BarkSituation.Idle, SurvivorTrade.Carpenter)] = ["A good plank outlasts a bad wall.", "Measure twice, hammer once.", "These hinges are rusted solid."],
        [(BarkSituation.Idle, SurvivorTrade.Scout)] = ["Roofs are safer than streets.", "I know a back way.", "Footprints in the dust. Fresh ones."],
        [(BarkSituation.Idle, SurvivorTrade.Soldier)] = ["Eyes on the street.", "Check your sectors.", "Sentries do not sleep."],
        [(BarkSituation.Idle, SurvivorTrade.Farmer)] = ["Beans grow in any soil.", "Rain is good for the beds.", "Could use more seeds."],
        [(BarkSituation.Zombie, SurvivorTrade.Cook)] = ["Get behind me, I have a pan!"],
        [(BarkSituation.Zombie, SurvivorTrade.Nurse)] = ["Keep back, I will patch you after!"],
        [(BarkSituation.Zombie, SurvivorTrade.Mechanic)] = ["I have a wrench and I will use it!"],
        [(BarkSituation.Zombie, SurvivorTrade.Carpenter)] = ["Plank in hand, come and get it!"],
        [(BarkSituation.Zombie, SurvivorTrade.Scout)] = ["Spotted, two o'clock!"],
        [(BarkSituation.Zombie, SurvivorTrade.Soldier)] = ["Contact, front!"],
        [(BarkSituation.Zombie, SurvivorTrade.Farmer)] = ["Not on my crops!"],
        [(BarkSituation.Loot, SurvivorTrade.Cook)] = ["A pantry, that way?"],
        [(BarkSituation.Loot, SurvivorTrade.Nurse)] = ["A medicine cabinet, maybe?"],
        [(BarkSituation.Loot, SurvivorTrade.Mechanic)] = ["Toolbox! I can smell it."],
        [(BarkSituation.Loot, SurvivorTrade.Carpenter)] = ["Timber and nails over there."],
        [(BarkSituation.Loot, SurvivorTrade.Scout)] = ["Tracks lead to a stash."],
        [(BarkSituation.Loot, SurvivorTrade.Soldier)] = ["Possible cache, cover me."],
        [(BarkSituation.Loot, SurvivorTrade.Farmer)] = ["Seeds, maybe, in that sack."],
    };

    private static readonly Dictionary<Specialist, string[]> jobs = new()
    {
        [Specialist.Scientist] = ["Samples do not label themselves.", "Give me a lab and a week.", "The cure is out there, I swear."],
        [Specialist.Engineer] = ["I can wire that. Probably.", "Give me parts and a quiet hour.", "Handcars are just trains with attitude."],
        [Specialist.Demolitions] = ["A little blast fixes any blocked road.", "Stand back. Further back.", "Counting fuses, do not talk to me."],
        [Specialist.Scout] = ["Catacombs are not that bad.", "Follow my chalk marks.", "I hear footsteps below."],
    };

    /// <summary>Returns every line a speaker can say in a situation: the general lines plus the ones of their trade, or for a specialist at work their job lines.</summary>
    public static IReadOnlyList<string> Lines(BarkSituation situation, SurvivorTrade? trade = null, Specialist? specialist = null)
    {
        List<string> lines = [];
        if (situation == BarkSituation.Job)
        {
            if (specialist is { } kind)
            {
                lines.AddRange(jobs[kind]);
            }

            return lines;
        }

        if (general.TryGetValue(situation, out string[]? common))
        {
            lines.AddRange(common);
        }

        if (moreGeneral.TryGetValue(situation, out string[]? later))
        {
            lines.AddRange(later);
        }

        if (fieldGeneral.TryGetValue(situation, out string[]? field))
        {
            lines.AddRange(field);
        }

        if (livingGeneral.TryGetValue(situation, out string[]? living))
        {
            lines.AddRange(living);
        }

        if (fourthGeneral.TryGetValue(situation, out string[]? fourth))
        {
            lines.AddRange(fourth);
        }

        if (fifthGeneral.TryGetValue(situation, out string[]? fifth))
        {
            lines.AddRange(fifth);
        }

        if (sixthGeneral.TryGetValue(situation, out string[]? sixth))
        {
            lines.AddRange(sixth);
        }

        if (seventhGeneral.TryGetValue(situation, out string[]? seventh))
        {
            lines.AddRange(seventh);
        }

        if (ninthGeneral.TryGetValue(situation, out string[]? ninth))
        {
            lines.AddRange(ninth);
        }

        if (tenthGeneral.TryGetValue(situation, out string[]? tenth))
        {
            lines.AddRange(tenth);
        }

        if (homecomingGeneral.TryGetValue(situation, out string[]? homecoming))
        {
            lines.AddRange(homecoming);
        }

        if (pressureGeneral.TryGetValue(situation, out string[]? pressure))
        {
            lines.AddRange(pressure);
        }

        if (trade is { } pressed && pressureByTrade.TryGetValue((situation, pressed), out string[]? pressedOwn))
        {
            lines.AddRange(pressedOwn);
        }

        if (trade is { } t && byTrade.TryGetValue((situation, t), out string[]? own))
        {
            lines.AddRange(own);
        }

        if (trade is { } more && moreByTrade.TryGetValue((situation, more), out string[]? laterOwn))
        {
            lines.AddRange(laterOwn);
        }

        return lines;
    }

    /// <summary>Returns the number of different lines there are in all.</summary>
    public static int Count
        => general.Values.Sum(l => l.Length) + byTrade.Values.Sum(l => l.Length) + jobs.Values.Sum(l => l.Length) + moreGeneral.Values.Sum(l => l.Length) + fieldGeneral.Values.Sum(l => l.Length) + livingGeneral.Values.Sum(l => l.Length) + fourthGeneral.Values.Sum(l => l.Length) + fifthGeneral.Values.Sum(l => l.Length) + sixthGeneral.Values.Sum(l => l.Length) + seventhGeneral.Values.Sum(l => l.Length) + ninthGeneral.Values.Sum(l => l.Length) + tenthGeneral.Values.Sum(l => l.Length) + homecomingGeneral.Values.Sum(l => l.Length) + moreByTrade.Values.Sum(l => l.Length) + pressureGeneral.Values.Sum(l => l.Length) + pressureByTrade.Values.Sum(l => l.Length);

    /// <summary>Picks a line for a situation, the same one for the same seed, or null when there is none.</summary>
    public static string? Pick(BarkSituation situation, SurvivorTrade? trade, Specialist? specialist, int seed)
    {
        IReadOnlyList<string> lines = Lines(situation, trade, specialist);
        return lines.Count == 0 ? null : lines[(int)((uint)Mix(seed) % (uint)lines.Count)];
    }

    /// <summary>The most lines remembered so they are not said again too soon.</summary>
    public static readonly int Remembered = 80;

    /// <summary>Picks a line that was not said lately; when every one was, the one said longest ago. The lines said lately are listed oldest first. Returns null when there are no lines.</summary>
    public static string? PickFresh(IReadOnlyList<string> lines, int seed, IReadOnlyList<string> recent)
    {
        if (lines.Count == 0)
        {
            return null;
        }

        Dictionary<string, int> said = [];
        for (int i = 0; i < recent.Count; i++)
        {
            said[recent[i]] = i;
        }

        List<string> fresh = [.. lines.Where(l => !said.ContainsKey(l))];
        return fresh.Count > 0 ? fresh[(int)((uint)Mix(seed) % (uint)fresh.Count)] : lines.MinBy(l => said[l]);
    }

    /// <summary>Returns how long a speaker stays quiet after speaking, between <see cref="CooldownMin"/> and <see cref="CooldownMax"/>, the same for the same seed.</summary>
    public static float Cooldown(int seed)
        => CooldownMin + (((uint)Mix(seed) % 1000u) / 1000f * (CooldownMax - CooldownMin));

    /// <summary>Returns whether a bubble may show now: barks are on, fewer than the most are up and the speaker is out of their cooldown.</summary>
    public static bool MayShow(bool enabled, int showing, double now, double readyAt)
        => enabled && showing < MaxBubbles && now >= readyAt;

    private static int Mix(int seed)
    {
        uint x = (uint)seed;
        x ^= x >> 16;
        x *= 0x7feb352d;
        x ^= x >> 15;
        x *= 0x846ca68b;
        x ^= x >> 16;
        return (int)x;
    }
}
