namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of how a person of the crew or the party shows what ails them. All of it follows from the roster and the health, which every machine holds, so nothing more is sent.</summary>
public static class AilmentRules
{
    /// <summary>The health share below which a person shows as wounded.</summary>
    public static readonly float HurtBelow = 0.65f;

    /// <summary>The seconds from one bout of retching to the next.</summary>
    public static readonly float RetchEvery = 9f;

    /// <summary>The seconds one bout of retching lasts.</summary>
    public static readonly float RetchSeconds = 1.8f;

    /// <summary>The seconds a person who ails waits before saying so again.</summary>
    public static readonly float TalkEvery = 45f;

    /// <summary>The seconds between two growls of an empty stomach or two winces of a wound.</summary>
    public static readonly float SoundEvery = 14f;

    private static readonly string[] sickLines = ["That water was bad...", "My stomach is turning.", "Stand back. I might be sick.", "Boil the water next time. Please.", "Nothing will stay down."];

    private static readonly string[] hurtLines = ["It's only a scratch. Mostly.", "This arm needs a clean dressing.", "Careful, that side is tender.", "I'll mend. Give me a while."];

    private static readonly string[] hungryMore = ["My belly's been talking all day.", "There's nothing in this bowl."];

    /// <summary>Returns what ails a person with this many missed meals, whether the last one was lost to foul water, and this share of their health.</summary>
    public static PersonAilment Of(int missed, bool sick, float health)
        => (missed <= 0 ? PersonAilment.None : sick ? PersonAilment.Sick : PersonAilment.Hungry) | (health < HurtBelow ? PersonAilment.Hurt : PersonAilment.None);

    /// <summary>Returns the pose a calm person takes for what ails them, or null when well. Sickness goes before a wound and a wound before hunger.</summary>
    public static AilmentStance? StanceOf(PersonAilment ailment)
        => ailment.HasFlag(PersonAilment.Sick) ? AilmentStance.Clutch
            : ailment.HasFlag(PersonAilment.Hurt) ? AilmentStance.Nurse
            : ailment.HasFlag(PersonAilment.Hungry) ? AilmentStance.Peer : null;

    /// <summary>Returns how a posture changes for what ails the person: a sick one turns green and hunches, a wounded one favors a side.</summary>
    public static FigurePosture Posture(FigurePosture posture, PersonAilment ailment)
    {
        if (ailment.HasFlag(PersonAilment.Sick))
        {
            posture = posture with { Lean = posture.Lean + 0.09f, Squash = posture.Squash * 0.97f, Rate = posture.Rate * 0.8f, Tint = new Color(posture.Tint.R * 0.8f, posture.Tint.G, posture.Tint.B * 0.72f, posture.Tint.A) };
        }

        if (ailment.HasFlag(PersonAilment.Hurt))
        {
            posture = posture with { Lean = posture.Lean + 0.04f, Rate = posture.Rate * 0.85f };
        }

        return posture;
    }

    /// <summary>Returns whether a sick person is being sick at a time of the shared clock; people take their turns at different times.</summary>
    public static bool Retching(int id, double clock)
        => (clock + (Math.Abs(id % 1000) * 3.7)) % RetchEvery < RetchSeconds;

    /// <summary>Returns what an ailing person says, by a count of the lines said before, or null when well.</summary>
    public static string? Line(PersonAilment ailment, int missed, int turn)
    {
        string[] lines = ailment.HasFlag(PersonAilment.Sick) ? sickLines
            : ailment.HasFlag(PersonAilment.Hurt) ? hurtLines
            : ailment.HasFlag(PersonAilment.Hungry) ? [PartyRules.HungryLine(missed), .. hungryMore] : [];
        return lines.Length == 0 ? null : lines[Math.Abs(turn % lines.Length)];
    }

    /// <summary>Returns the sound a person makes now and then for what ails them, apart from retching, or null.</summary>
    public static string? SoundOf(PersonAilment ailment)
        => ailment.HasFlag(PersonAilment.Hurt) ? "wince" : ailment.HasFlag(PersonAilment.Hungry) ? "bellygrowl" : null;

    /// <summary>Returns the word the People panel puts by a survivor, or nothing.</summary>
    public static string Word(int missed, bool sick)
        => missed <= 0 ? string.Empty : sick ? "sick" : "hungry";
}
