namespace Markwardt.ZombieSurvival;

/// <summary>How a survivor of the base holds themselves toward the others.</summary>
public enum CrewMood : byte
{
    /// <summary>No lean either way.</summary>
    Plain = 0,

    /// <summary>Stands close to a friend, faces them and leans in.</summary>
    Friendly = 1,

    /// <summary>Keeps away from a rival, faces away and leans back.</summary>
    Cold = 2,

    /// <summary>A loner: apart from the group, facing away from it.</summary>
    Apart = 3,
}

/// <summary>The pure rules of body language at the base: where friends stand, which way rivals and loners face and how each leans, so the bonds and temperaments of the survivors can be seen in the rooms.</summary>
public static class SocialStanceRules
{
    /// <summary>The distance in pixels a friend stands from their friend.</summary>
    public static readonly float FriendGap = 22f;

    /// <summary>The distance in pixels rivals keep between them at least.</summary>
    public static readonly float RivalGap = 80f;

    /// <summary>Returns the mood of a survivor from their strongest bond and their temperament: a friend or a rival first, then a loner.</summary>
    public static CrewMood MoodOf(Bond bond, Temperament temperament)
        => bond == Bond.Friends ? CrewMood.Friendly : bond == Bond.Rivals ? CrewMood.Cold : temperament == Temperament.Loner ? CrewMood.Apart : CrewMood.Plain;

    /// <summary>Returns the lean toward the facing in radians: in for friends, back for rivals and loners.</summary>
    public static float Lean(CrewMood mood)
        => mood switch
        {
            CrewMood.Friendly => 0.07f,
            CrewMood.Cold => -0.08f,
            CrewMood.Apart => -0.05f,
            _ => 0f,
        };

    /// <summary>Returns whether an activity is spent sitting down.</summary>
    public static bool Sits(RoutineActivity activity)
        => activity == RoutineActivity.Resting;

    /// <summary>Returns whether friends stand together for an activity: only the idle ones, never work or a post.</summary>
    public static bool MayGather(RoutineActivity activity)
        => activity is RoutineActivity.Chatting or RoutineActivity.Resting or RoutineActivity.Eating;

    /// <summary>Returns whether a survivor faces right: toward the other for a friend, away from them otherwise.</summary>
    public static bool FacesRight(CrewMood mood, float myX, float otherX)
        => mood == CrewMood.Friendly ? otherX >= myX : otherX < myX;

    /// <summary>Returns where a friend stands next to their friend: on the side of their id, a gap away.</summary>
    public static Vector2 FriendSpot(Vector2 friend, int id)
        => new(friend.X + (id % 2 == 0 ? FriendGap : -FriendGap), friend.Y);

    /// <summary>Returns where a rival stands to keep clear of the other: pushed away along the floor to the rival gap, or where they are when already clear.</summary>
    public static Vector2 RivalSpot(Vector2 mine, Vector2 other)
    {
        float apart = Math.Abs(mine.X - other.X);
        if (apart >= RivalGap)
        {
            return mine;
        }

        float side = mine.X >= other.X ? 1f : -1f;
        return new Vector2(other.X + (side * RivalGap), mine.Y);
    }
}
