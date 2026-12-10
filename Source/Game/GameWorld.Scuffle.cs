namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private double scuffleUntil;

    private (int A, int B)? scuffleOverride;

    /// <summary>Arms the scuffle of a fight day: at the next dawn two rivals of the base close in, trade blows and part again. Every machine arms it from the same cue.</summary>
    private void ArmScuffle()
        => scuffleUntil = playTime + DayCycle.DayLength;

    // The two rivals of the scuffle, or nothing when no fight day is armed or the roster has no rivals.
    private (int A, int B)? ScuffleRivals()
    {
        if (scuffleOverride is { } forced)
        {
            return forced;
        }

        if (playTime >= scuffleUntil || Survivors.Members.Count < 2)
        {
            return null;
        }

        BondsOf(Survivors.Members.First());
        foreach ((int a, int b, Bond bond) in bondPairs)
        {
            if (bond == Bond.Rivals && Survivors.Find(a) is { } first && LivesAtBase(first) && Survivors.Find(b) is { } second && LivesAtBase(second))
            {
                return (a, b);
            }
        }

        return null;
    }

    // Whether a survivor is one of the rivals the scuffle gathers in the mess in the early morning.
    private bool ScuffleHolds(int id, float hour)
        => hour is >= 5.5f and < 7f && ScuffleRivals() is { } pair && (pair.A == id || pair.B == id);

    // Tells the two rivals in a room of the base to find each other: the pair is only drawn when both are in the room.
    private void StartScuffle(Dictionary<int, CrewActor> here)
    {
        if (ScuffleRivals() is { } pair && here.TryGetValue(pair.A, out CrewActor? first) && here.TryGetValue(pair.B, out CrewActor? second) && first.Pose == CrewPose.Stand && second.Pose == CrewPose.Stand)
        {
            first.SetRival(second, true);
            second.SetRival(first, false);
        }
    }
}
