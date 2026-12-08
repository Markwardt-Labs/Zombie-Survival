namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the commands that the owner gives a companion dog.</summary>
public static class DogCommandRules
{
    /// <summary>How far from its spot a guarding dog goes after a zombie.</summary>
    public static readonly float GuardRadius = 170f;

    /// <summary>How far from its spot a dog that was told to stay goes after a zombie: it only bites what is right next to it.</summary>
    public static readonly float StayRadius = 40f;

    /// <summary>The farthest from the owner a container may be for the dog to run to it.</summary>
    public static readonly float FetchRadius = 380f;

    /// <summary>A container closer than this to the owner is not worth sending the dog to.</summary>
    public static readonly float FetchMinimum = 70f;

    /// <summary>How close the owner comes to the spot before the dog is done.</summary>
    public static readonly float FetchArrive = 56f;

    /// <summary>The seconds after which a dog gives up and comes back.</summary>
    public static readonly float FetchSeconds = 30f;

    /// <summary>How close the owner must be to the dog to tell it something.</summary>
    public static readonly float Reach = 46f;

    /// <summary>Returns the command after this one: follow, stay, guard, fetch and follow again.</summary>
    public static DogCommand Next(DogCommand command)
        => command switch
        {
            DogCommand.Follow => DogCommand.Stay,
            DogCommand.Stay => DogCommand.Guard,
            DogCommand.Guard => DogCommand.Fetch,
            _ => DogCommand.Follow,
        };

    /// <summary>Reads a command from its name; anything unknown is following.</summary>
    public static DogCommand Parse(string? text)
        => Enum.TryParse(text, out DogCommand parsed) && Enum.IsDefined(parsed) ? parsed : DogCommand.Follow;

    /// <summary>Returns whether the dog waits at the spot where it was told to.</summary>
    public static bool HoldsSpot(DogCommand command)
        => command is DogCommand.Stay or DogCommand.Guard;

    /// <summary>Returns the distance from its spot within which a dog under this command goes after a zombie.</summary>
    public static float LeashFor(DogCommand command)
        => command == DogCommand.Stay ? StayRadius : GuardRadius;

    /// <summary>The bits of the dog snapshot flags that carry the command (stay, guard or fetch; follow is zero).</summary>
    public static readonly int FlagMask = 96;

    /// <summary>Returns the snapshot flag bits of a command, so every player sees the mark over a dog that was told to wait, guard or fetch.</summary>
    public static int ToFlags(DogCommand command)
        => command switch
        {
            DogCommand.Stay => 32,
            DogCommand.Guard => 64,
            DogCommand.Fetch => 96,
            _ => 0,
        };

    /// <summary>Returns the command in snapshot flags.</summary>
    public static DogCommand FromFlags(int flags)
        => (flags & FlagMask) switch
        {
            32 => DogCommand.Stay,
            64 => DogCommand.Guard,
            96 => DogCommand.Fetch,
            _ => DogCommand.Follow,
        };

    /// <summary>Returns the words of the action that gives a dog this command.</summary>
    public static string Prompt(string dog, DogCommand command)
        => command switch
        {
            DogCommand.Stay => $"E  Tell {dog} to stay",
            DogCommand.Guard => $"E  Tell {dog} to guard this spot",
            DogCommand.Fetch => $"E  Send {dog} to fetch",
            _ => $"E  Call {dog} to heel",
        };

    /// <summary>Returns the words of the same action when a hungry dog is fed first and the command moves to the second key.</summary>
    public static string SecondPrompt(string dog, DogCommand command)
        => "R" + Prompt(dog, command)[1..];

    /// <summary>Returns the sound of the dog taking a command: a short yip for heel and stay, a growl for guard and a bark for fetch.</summary>
    public static string Cue(DogCommand command)
        => command switch
        {
            DogCommand.Guard => "growl",
            DogCommand.Fetch => "bark",
            _ => "yip",
        };

    /// <summary>Returns the spot a dog runs to: the nearest of the spots to the owner that is at least <see cref="FetchMinimum"/> and at most <see cref="FetchRadius"/> away, or null.</summary>
    public static Vector2? FetchTarget(Vector2 owner, IEnumerable<Vector2> spots)
    {
        Vector2? best = null;
        float bestDistance = float.MaxValue;
        foreach (Vector2 spot in spots)
        {
            float distance = owner.DistanceTo(spot);
            if (distance >= FetchMinimum && distance <= FetchRadius && distance < bestDistance)
            {
                best = spot;
                bestDistance = distance;
            }
        }

        return best;
    }

    /// <summary>Returns whether a fetching dog is done: the time ran out, the owner came to the spot or the spot is no longer worth it.</summary>
    public static bool FetchDone(float secondsLeft, float ownerToSpot, bool stillWanted)
        => secondsLeft <= 0f || ownerToSpot <= FetchArrive || !stillWanted;
}
