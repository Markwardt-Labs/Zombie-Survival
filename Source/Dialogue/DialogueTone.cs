namespace Markwardt.ZombieSurvival;

/// <summary>How a speaker sounds. It is worked out from their personality line and picks the wording of their lines.</summary>
public enum DialogueTone
{
    /// <summary>Warm and talkative.</summary>
    Friendly,

    /// <summary>Tired, blunt and slow to trust.</summary>
    Grim,

    /// <summary>On edge and listening for trouble.</summary>
    Jumpy,

    /// <summary>Plain spoken and busy with plans.</summary>
    Practical,

    /// <summary>Jokes in the face of it all.</summary>
    Funny,

    /// <summary>Soft spoken and kind.</summary>
    Gentle,
}

/// <summary>Maps personality lines to tones.</summary>
public static class DialogueTones
{
    private static readonly Dictionary<string, DialogueTone> byLine = new()
    {
        ["Hums quietly when nervous."] = DialogueTone.Jumpy,
        ["Counts every day survived on a scrap of paper."] = DialogueTone.Practical,
        ["Never sits with their back to a door."] = DialogueTone.Jumpy,
        ["Talks to a stuffed rabbit and pretends not to."] = DialogueTone.Gentle,
        ["Dry sense of humor, even now."] = DialogueTone.Funny,
        ["Hasn't slept properly in weeks."] = DialogueTone.Grim,
        ["Fiercely loyal to anyone who shares food."] = DialogueTone.Friendly,
        ["Keeps a notebook of every street they have crossed."] = DialogueTone.Practical,
        ["Too cheerful for the end of the world."] = DialogueTone.Friendly,
        ["Distrusts strangers, but not for long."] = DialogueTone.Grim,
        ["Used to coach a kids' football team."] = DialogueTone.Friendly,
        ["Whistles old songs and gets shushed for it."] = DialogueTone.Funny,
        ["Always the first to volunteer, the last to complain."] = DialogueTone.Practical,
        ["Collects odd bottle caps for luck."] = DialogueTone.Funny,
        ["Prays before every meal."] = DialogueTone.Gentle,
        ["Mutters plans under their breath."] = DialogueTone.Practical,
        ["Won't say where they came from."] = DialogueTone.Grim,
        ["Laughs loudest when it is most dangerous."] = DialogueTone.Funny,
        ["Keeps their boots laced at all times."] = DialogueTone.Jumpy,
        ["Misses coffee more than anything."] = DialogueTone.Friendly,
        ["Sharp eyed and quick to notice trouble."] = DialogueTone.Practical,
        ["Gentle with everyone, rough with doors."] = DialogueTone.Gentle,
        ["Remembers every name they hear."] = DialogueTone.Friendly,
        ["Hoards pencils for no reason at all."] = DialogueTone.Funny,
        ["Labels every sample, even the ones that bite."] = DialogueTone.Practical,
        ["Still takes notes on the dead between meals."] = DialogueTone.Grim,
        ["Believes there is a cure and says so often."] = DialogueTone.Friendly,
        ["Can fix anything and keeps a list of what cannot be."] = DialogueTone.Practical,
        ["Talks to machines more kindly than to people."] = DialogueTone.Gentle,
        ["Always has a wrench within reach."] = DialogueTone.Practical,
        ["Counts the seconds of every fuse out loud."] = DialogueTone.Jumpy,
        ["Loves a good collapse and misses the old quarry."] = DialogueTone.Funny,
        ["Steady hands and a very short temper."] = DialogueTone.Grim,
        ["Moves without a sound and never takes the main road."] = DialogueTone.Jumpy,
        ["Knows every alley, vent and cellar by heart."] = DialogueTone.Practical,
        ["Leaves chalk marks only they can read."] = DialogueTone.Funny,
    };

    /// <summary>Gets every personality line with a fixed tone.</summary>
    public static IReadOnlyCollection<string> Known => byLine.Keys;

    /// <summary>Returns the tone of a personality line. A line that is not known gets one picked from its text, the same every time.</summary>
    public static DialogueTone Of(string personality)
    {
        if (byLine.TryGetValue(personality, out DialogueTone tone))
        {
            return tone;
        }

        int sum = 0;
        foreach (char c in personality)
        {
            sum = (sum * 31) + c;
        }

        return (DialogueTone)(Math.Abs(sum % Enum.GetValues<DialogueTone>().Length));
    }
}
