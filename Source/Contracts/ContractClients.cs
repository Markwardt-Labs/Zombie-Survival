namespace Markwardt.ZombieSurvival;

/// <summary>Who pinned an offered job to the board and why, in a line of their own. It is flavour only: the job plays the same whatever the note says.</summary>
public static class ContractClients
{
    private static readonly Dictionary<ContractKind, string[]> notes = new()
    {
        [ContractKind.Clear] =
        [
            "My sister walks that way for water. - Ines",
            "I can't sleep for the shuffling. Please. - Room 4",
            "Thin them before they find the fence. - Gate watch",
            "There was a bakery there. I'd like to see it again. - Moss",
            "Too many for me. I counted from the roof. - R.",
            "Pay is in the box. I won't be going with you. - H.",
            "Every one down is one less at my window. - Old Pat",
        ],
        [ContractKind.Fetch] =
        [
            "We're down to the last shelf. - Kitchen",
            "I'd go myself, but my knee says no. - Bram",
            "No questions asked about where it came from. - D.",
            "For the little ones. Soon, if you can. - Auntie Noor",
            "I traded my last pair of boots to post this. - Cal",
            "Anything dented is fine. Anything at all. - Stores",
            "We keep a list. You'd be crossing off a bad line. - Quartermaster",
        ],
        [ContractKind.Deliver] =
        [
            "Don't open it. It isn't much, but it's theirs. - Mae",
            "They've been waiting on this since the snow. - Post",
            "Knock twice or they won't answer. - J.",
            "Tell them we're still here. - The east stairwell",
            "Keep it dry and keep it level. - Sparks",
            "My brother is at that outpost. He'll sign for it. - T.",
        ],
        [ContractKind.Escort] =
        [
            "I walk fast when I'm scared. I'm usually scared.",
            "I know a bed's waiting. I just can't cross alone.",
            "Don't leave me at a corner. That's all I ask.",
            "I've nothing to pay with but the board's share.",
            "Go slow past the cars. I don't like what's under them.",
        ],
        [ContractKind.Hunt] =
        [
            "It took my partner. I want it gone. - Lou",
            "Bigger than the rest. You'll know it. - Roof watch",
            "It keeps coming back to the same step. - Neighbour",
            "Three of us tried. Two of us wrote this. - V.",
            "Don't fight it in a doorway. - A friend",
            "I'll sleep when someone tells me it's down. - Greta",
        ],
        [ContractKind.Survey] =
        [
            "My map is a month old. I don't trust it. - Cartwright",
            "Just look and come back. No heroics. - Radio Room",
            "We want to send the cart that way. - Haulers",
            "I saw smoke. Or I wanted to. - Pim",
            "Chalk the corners if you have chalk. - Scouts",
            "Tell me what's still standing. - Miss Wren",
        ],
        [ContractKind.Hold] =
        [
            "I just need someone to stand there while I'm not. - M.",
            "Eyes open, mouth shut, back to a wall. - Watch captain",
            "Something moves there at the same hour. - Ada",
            "It's dull work. Dull is what I'm paying for. - Foss",
            "Bring something to chew. - Night shift",
            "If it stays quiet, we move in next week. - Settlers",
        ],
        [ContractKind.Recover] =
        [
            "I dropped it and I ran. I'm not proud. - Kit",
            "Whatever's in it, the board pays to have it back.",
            "I marked the spot as well as I could, shaking. - S.",
            "It's mine. I can describe the strap. - Beto",
            "We buried it for a worse day. This is that day.",
        ],
        [ContractKind.Salvage] =
        [
            "Good alternator in that one, if nobody got there. - Gus",
            "Take the hoses too. - Workshop",
            "It was my uncle's. Strip it kindly. - L.",
            "Wire, belts, anything that turns. - Sparks",
            "Mind the glass under it. - Someone who didn't",
        ],
        [ContractKind.Sweep] =
        [
            "I want that stairwell quiet before winter. - Tenant",
            "We're moving families in. Make it empty. - Quarters",
            "Check behind the doors. They stand behind the doors.",
            "I left it locked. Something's in there anyway. - W.",
            "Room by room. Don't rush the dark ones. - Old hand",
        ],
        [ContractKind.Rush] =
        [
            "Today. Not tomorrow. Today. - Kitchen",
            "I wrote this fast. Be faster. - Medic's runner",
            "The fire's lit and the pot's empty. - Cook",
            "I promised it by dusk. Save my face. - Jory",
        ],
        [ContractKind.Defend] =
        [
            "Everyone on the wall. That means you too. - Gate watch",
            "I can't hold a rifle. I can hold your coat. - Nan",
            "Be home when the horn goes. - All of us",
        ],
    };

    /// <summary>Returns the note of an offered job, the same for one job on every machine.</summary>
    public static string Note(Contract job)
    {
        string[] pool = notes.GetValueOrDefault(ContractRules.Mechanic(job.Kind)) ?? notes[ContractKind.Salvage];
        return pool[(int)((uint)DialogueText.Mix(job.Id, (int)job.Kind) % (uint)pool.Length)];
    }

    /// <summary>Returns every note that can be pinned, for checks.</summary>
    public static IEnumerable<string> All => notes.Values.SelectMany(n => n);
}
