namespace Markwardt.ZombieSurvival;

/// <summary>The further words of the people of the special places: more things they mutter by day, after dark and in the rain, more small talk and a greeting for a call after dark. They sit on top of <see cref="PlaceVoice"/> and <see cref="HandVoice"/>, so the words heard most often come round less.</summary>
public static partial class PlaceChatter
{
    /// <summary>The further words of one keeper. Bubble lines are short enough to read in a few seconds.</summary>
    /// <param name="Barks">Lines muttered at any time.</param>
    /// <param name="Night">A line muttered after dark.</param>
    /// <param name="Rain">A line muttered while it rains.</param>
    /// <param name="Talk">One more piece of small talk.</param>
    /// <param name="More">Another piece of small talk, after "Go on".</param>
    /// <param name="NightHello">The greeting of a known visitor after dark.</param>
    public sealed record Lines(string[] Barks, string Night, string Rain, string Talk, string More, string NightHello);

    /// <summary>Returns the further words of a place, or null.</summary>
    public static Lines? Of(string key)
        => keepers.GetValueOrDefault(key);

    /// <summary>Returns every line the keeper of a place may mutter now: their own lines and the further ones, with the one for the dark or the rain when it fits.</summary>
    public static IReadOnlyList<string> BarksOf(SpecialLocation location, bool night, bool rain)
    {
        List<string> lines = [.. location.Character.Voice.Barks];
        if (Of(location.Key) is { } more)
        {
            lines.AddRange(more.Barks);
            if (night)
            {
                lines.Add(more.Night);
            }

            if (rain)
            {
                lines.Add(more.Rain);
            }
        }

        return lines;
    }

    /// <summary>Returns every line an extra resident may mutter.</summary>
    public static IReadOnlyList<string> BarksOf(PlaceHand hand)
        => [.. hand.Voice.Barks, .. hands.GetValueOrDefault($"{hand.Key}.{hand.Index}") ?? []];

    private static readonly Dictionary<string, string[]> hands = new()
    {
        ["round.1"] = ["That is not burnt, that is smoked.", "One bowl each. I counted.", "Dutch, the pot is not a drum.", "Spoons come back, please.", "If it floats, it is a dumpling."],
        ["clinic.1"] = ["Fresh sheet, fresh start.", "Wash first, talk after.", "The cot is made up.", "Is that your blood?", "Water is hot, mind your hands."],
        ["seeds.1"] = ["Little drink for you.", "Crows. I can feel them.", "Do not lean on the trays.", "One for the soil, one for me.", "Did the door just move?"],
        ["arms.1"] = ["Brass goes in the left tin.", "I only filed it a little.", "Empty? Check again. Empty.", "Ines, is this the right spring?", "Oil, rag, oil, rag."],
        ["kitchen.1"] = ["Peel thin, waste nothing.", "Who finished the salt?", "Stir it, do not drown it.", "Bowls first, stories after.", "Smells right. Taste it anyway."],
        ["reading.1"] = ["That one goes on the top shelf.", "Pages out of order again.", "Glue first, then weight.", "Quiet helps the paste dry.", "Who dog-eared this?"],
        ["sanctuary.1"] = ["Wax on the floor again.", "Sit as long as you like.", "One candle for each name.", "Shut the door softly.", "There is water by the pew."],
        ["post.1"] = ["Street is clear to the corner.", "Hat on, eyes open.", "Same window, same nothing.", "Relieve me at dusk.", "I saw that. Nothing. Probably."],
        ["salvage.1"] = ["Who took my spanner?", "Righty tighty. Mostly.", "That bolt is older than me.", "Mabel, it is leaking again.", "Keep the screws in the lid."],
        ["hall.1"] = ["Water, then again.", "Feet under your hips!", "Rest is part of it.", "Mats back when you are done.", "Do not quit on the last one."],
        ["ferry.1"] = ["Dry side of the rope up.", "Water is higher today.", "I do not see anything. Yet.", "Crates off the wet floor.", "Mind the hook."],
        ["paws.1"] = ["Easy, girl, easy.", "Fresh water for the bowls.", "He ate. Good sign.", "Blankets are for patients.", "Slow hands, no teeth."],
        ["hall.2"] = ["Eyes on the street.", "Door holds. For now.", "Nobody in without a look.", "Change of watch soon."],
        ["arms.2"] = ["Wipe your feet. Hands out.", "Door is mine. Take a seat.", "Two on the street. Passing.", "Bolt is oiled.", "Ines, you eating today?"],
        ["seams.1"] = ["Ow. Needle won again.", "Which button was it?", "Straight seam, nearly.", "Do not move the pins.", "Is this blue or grey?"],
        ["sparks.1"] = ["Channel two is hiss.", "Writing it down. All of it.", "Wire, wire, who cut it?", "I heard a number twice.", "Battery is getting low."],
        ["cutlery.1"] = ["Papa, your thumb.", "Edge away from you.", "Wheel is wet, step back.", "That one needs the stone.", "I can do a finer edge."],
    };
}
