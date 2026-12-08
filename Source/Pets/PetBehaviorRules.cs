namespace Markwardt.ZombieSurvival;

/// <summary>What a pet is doing.</summary>
public enum PetState : byte
{
    /// <summary>Trailing the owner along their path.</summary>
    Follow,

    /// <summary>Standing or sitting near the owner or its spot, now and then grooming or looking about.</summary>
    Idle,

    /// <summary>Asleep where it is.</summary>
    Nap,

    /// <summary>Taking a few steps to somewhere nearby.</summary>
    Wander,

    /// <summary>Sitting on the shoulder of the owner, which a small bird or hamster does.</summary>
    Perch,

    /// <summary>Gone from sight while a fight is near.</summary>
    Hide,
}

/// <summary>What a pet knows when it decides.</summary>
/// <param name="HasOwner">Whether the pet walks with a player. A stray or a pet at the base has none.</param>
/// <param name="OwnerMoving">Whether the owner is walking.</param>
/// <param name="OwnerStillSeconds">How long the owner has stood still.</param>
/// <param name="CanPerch">Whether the species sits on a shoulder.</param>
/// <param name="ShoulderFree">Whether no other pet sits on the shoulder of the owner.</param>
/// <param name="CanNap">Whether the species curls up to sleep.</param>
/// <param name="Danger">Whether a fight is near.</param>
/// <param name="Roll">A number from 0 to below 1 from the pet's own seeded stream.</param>
public readonly record struct PetSense(bool HasOwner, bool OwnerMoving, float OwnerStillSeconds, bool CanPerch, bool ShoulderFree, bool CanNap, bool Danger, float Roll);

/// <summary>The next state of a pet and the seconds it lasts. <paramref name="Fresh"/> is true when a new period starts, so the pet restarts its clock, and false when it simply goes on with the one it is in.</summary>
public readonly record struct PetStep(PetState State, float Seconds, bool Fresh = true);

/// <summary>The pure state machine of a pet: it picks the next state from what the pet senses and a roll, with no randomness of its own, so the same inputs always give the same answer.</summary>
public static class PetBehaviorRules
{
    /// <summary>The seconds an owner must stand still before a follower settles around them.</summary>
    public static readonly float SettleAfter = 1.1f;

    /// <summary>The fewest seconds a pet hides, so it does not flicker while a fight comes and goes.</summary>
    public static readonly float HideSeconds = 3.5f;

    /// <summary>Returns the first state of a pet: a stray or a pet at the base idles, a follower follows.</summary>
    public static PetStep Start(bool hasOwner, float roll)
        => hasOwner ? new PetStep(PetState.Follow, 0f) : new PetStep(PetState.Idle, Seconds(PetState.Idle, roll));

    /// <summary>Returns how long a state lasts, from a roll: idle 2 to 6 seconds, a nap 9 to 24, a wander 1 to 2.2, a perch 25 to 70, hiding at least <see cref="HideSeconds"/>. A follow lasts until the owner stops.</summary>
    public static float Seconds(PetState state, float roll)
        => state switch
        {
            PetState.Idle => 2f + (roll * 4f),
            PetState.Nap => 9f + (roll * 15f),
            PetState.Wander => 1f + (roll * 1.2f),
            PetState.Perch => 25f + (roll * 45f),
            PetState.Hide => HideSeconds,
            _ => 0f,
        };

    /// <summary>Decides what a pet does next. Call it when its state ran out, and every tick for the states that react to the owner or to danger.</summary>
    /// <param name="current">The state now.</param>
    /// <param name="seconds">The seconds it has lasted.</param>
    /// <param name="duration">The seconds it was meant to last.</param>
    /// <param name="sense">What the pet senses.</param>
    public static PetStep Next(PetState current, float seconds, float duration, PetSense sense)
    {
        if (sense.Danger)
        {
            return current == PetState.Hide ? Keep(current, HideSeconds) : new PetStep(PetState.Hide, HideSeconds);
        }

        if (current == PetState.Hide)
        {
            return seconds < HideSeconds ? Keep(current, HideSeconds - seconds) : Calm(sense);
        }

        if (!sense.HasOwner)
        {
            return seconds < duration ? Keep(current, duration - seconds) : Rest(current, sense);
        }

        if (sense.OwnerMoving)
        {
            // A bird on the shoulder rides along until its time is up.
            if (current == PetState.Perch && seconds < duration)
            {
                return Keep(current, duration - seconds);
            }

            return current == PetState.Follow ? Keep(current, 0f) : new PetStep(PetState.Follow, 0f);
        }

        if (current == PetState.Follow)
        {
            return sense.OwnerStillSeconds >= SettleAfter ? Settle(sense) : Keep(current, 0f);
        }

        return seconds < duration ? Keep(current, duration - seconds) : Rest(current, sense);
    }

    /// <summary>Returns the state a pet takes up when the owner has stood still for a while: a bird that can perch lands on the shoulder, the rest idle.</summary>
    public static PetStep Settle(PetSense sense)
        => sense.CanPerch && sense.ShoulderFree && sense.Roll < 0.55f ? new PetStep(PetState.Perch, Seconds(PetState.Perch, sense.Roll * 1.8f)) : new PetStep(PetState.Idle, Seconds(PetState.Idle, sense.Roll));

    /// <summary>Returns the clip a pet shows in a state, given whether it is moving and a roll for the small idle things.</summary>
    public static PetClip ClipFor(PetState state, bool moving, bool flies, float roll)
        => state switch
        {
            PetState.Nap => PetClip.Nap,
            PetState.Perch => PetClip.Rest,
            PetState.Hide => PetClip.Idle,
            _ when moving => flies && roll < 0.2f ? PetClip.Flutter : PetClip.Walk,
            PetState.Idle => roll < 0.4f ? PetClip.Rest : PetClip.Idle,
            _ => PetClip.Idle,
        };

    // After a rest: idle again, nap, wander or, for a follower, return to following when the owner walks.
    private static PetStep Rest(PetState from, PetSense sense)
    {
        if (from is PetState.Nap or PetState.Wander or PetState.Perch)
        {
            return new PetStep(PetState.Idle, Seconds(PetState.Idle, sense.Roll));
        }

        if (sense.CanNap && sense.Roll < 0.28f)
        {
            return new PetStep(PetState.Nap, Seconds(PetState.Nap, sense.Roll * 3.5f));
        }

        if (sense.Roll < 0.62f)
        {
            return new PetStep(PetState.Wander, Seconds(PetState.Wander, sense.Roll));
        }

        if (sense.HasOwner && sense.CanPerch && sense.ShoulderFree && sense.Roll > 0.85f)
        {
            return new PetStep(PetState.Perch, Seconds(PetState.Perch, sense.Roll));
        }

        return new PetStep(PetState.Idle, Seconds(PetState.Idle, sense.Roll));
    }

    private static PetStep Keep(PetState state, float remaining)
        => new(state, remaining, false);

    private static PetStep Calm(PetSense sense)
        => sense.HasOwner ? new PetStep(PetState.Follow, 0f) : new PetStep(PetState.Idle, Seconds(PetState.Idle, sense.Roll));
}
