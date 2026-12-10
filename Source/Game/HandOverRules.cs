namespace Markwardt.ZombieSurvival;

/// <summary>The pure timing of a thing handed over or taken: how far the arm is out and whether the hand still has it.</summary>
public static class HandOverRules
{
    /// <summary>Returns the arm pose (0 part way, 1 full out) and whether the thing is in the hand at a share of the gesture. A thing given leaves the hand while the arm is out; a thing taken arrives there and is drawn in.</summary>
    public static (int Reach, bool Held) At(float share, bool receive)
        => receive
            ? (share is >= 0.15f and < 0.6f ? 1 : 0, share >= 0.2f)
            : (share is >= 0.18f and < 0.8f ? 1 : 0, share < 0.7f);
}
