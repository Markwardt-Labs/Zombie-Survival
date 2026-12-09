namespace Markwardt.ZombieSurvival;

/// <summary>The crews the enemy survivors form in a district, each with its own gear and way of fighting. A gang rides in the high bits of the variant of a hostile, so it reaches every machine through the snapshot that already carries the variant.</summary>
public enum HostileGang : byte
{
    /// <summary>The ordinary raiders of the district.</summary>
    None = 0,

    /// <summary>A toll crew in orange vests and hard hats that holds a stretch of road and fights whoever comes near it.</summary>
    Toll = 1,

    /// <summary>Poachers in leather and bandanas with hunting packs: fast, fragile and quick to run.</summary>
    Poachers = 2,

    /// <summary>Burners in soot black with goggles and fuel satchels: tough and slow, and they never run.</summary>
    Burners = 3,

    /// <summary>Wardens gone bad: riot helmets and white quarantine vests, who hold their post and call every member of the band.</summary>
    Wardens = 4,
}
