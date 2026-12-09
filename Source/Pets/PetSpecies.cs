namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of cosmetic pet. A pet only keeps the player company: it has no stats, loot, noise or effect on the game.</summary>
public enum PetSpecies : byte
{
    /// <summary>A cat in one of six coats.</summary>
    Cat,

    /// <summary>A kitten.</summary>
    Kitten,

    /// <summary>A pigeon.</summary>
    Pigeon,

    /// <summary>A sparrow.</summary>
    Sparrow,

    /// <summary>A canary.</summary>
    Canary,

    /// <summary>A parrot.</summary>
    Parrot,

    /// <summary>A crow.</summary>
    Crow,

    /// <summary>A rabbit.</summary>
    Rabbit,

    /// <summary>A hamster.</summary>
    Hamster,

    /// <summary>A guinea pig.</summary>
    GuineaPig,

    /// <summary>A turtle.</summary>
    Turtle,

    /// <summary>A ferret.</summary>
    Ferret,

    /// <summary>A chicken.</summary>
    Chicken,

    /// <summary>A duckling.</summary>
    Duckling,

    /// <summary>A hedgehog, found in gardens and on lawns.</summary>
    Hedgehog,

    /// <summary>A mouse, kept by someone in a room.</summary>
    Mouse,
}

/// <summary>The family a pet moves like.</summary>
public enum PetKind : byte
{
    /// <summary>Cats and kittens: trot, sit, groom and nap curled up.</summary>
    Feline,

    /// <summary>Birds: hop, flutter low and, the small ones, perch on a shoulder.</summary>
    Bird,

    /// <summary>Rabbits, rodents and ferrets: scurry and hop.</summary>
    Small,

    /// <summary>Turtles, chickens and ducklings: waddle along near the ground.</summary>
    Waddler,
}

/// <summary>What an animation of a pet shows.</summary>
public enum PetClip : byte
{
    /// <summary>Standing still, two frames that breathe or look about.</summary>
    Idle,

    /// <summary>Moving along.</summary>
    Walk,

    /// <summary>Sitting or grooming.</summary>
    Rest,

    /// <summary>Asleep.</summary>
    Nap,

    /// <summary>Wings beating, a bird in a low flutter.</summary>
    Flutter,
}
