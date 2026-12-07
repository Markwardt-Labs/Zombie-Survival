namespace Markwardt.ZombieSurvival;

/// <summary>How a secret stash is hidden, which decides the prompt, the art and what the stash looks like once found.</summary>
public enum SecretKind
{
    /// <summary>A bookcase or shelf that swings away from the wall.</summary>
    Bookcase,

    /// <summary>A trapdoor under a rug.</summary>
    Rug,

    /// <summary>A hollow behind furniture or a picture on the wall.</summary>
    Panel,

    /// <summary>A steel drawer of a Medical District morgue fridge.</summary>
    Morgue,

    /// <summary>A weapons locker behind a poster in the Military Reserve.</summary>
    Locker,

    /// <summary>The foreman's safe panel of an Industrial Zone building.</summary>
    Safe,

    /// <summary>A boat locker under a dock hatch on the Waterfront.</summary>
    Hatch,

    /// <summary>A reliquary behind the altar or a statue in Old Town.</summary>
    Reliquary,

    /// <summary>A server closet in a Downtown office.</summary>
    Server,
}
