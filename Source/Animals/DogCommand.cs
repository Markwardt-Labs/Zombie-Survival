namespace Markwardt.ZombieSurvival;

/// <summary>What a companion dog does while its owner walks on: trail them, wait where it sits, hold a spot and fight there, or run ahead to a container nobody has searched.</summary>
public enum DogCommand
{
    /// <summary>Trail the owner, the way a dog always did.</summary>
    Follow,

    /// <summary>Sit where the command was given and only bite what comes close.</summary>
    Stay,

    /// <summary>Hold the spot where the command was given, bark at zombies and fight those that come near it.</summary>
    Guard,

    /// <summary>Run to the nearest container nobody has searched, sit at it until the owner comes or the time is up, then follow again.</summary>
    Fetch,
}
