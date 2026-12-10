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

    /// <summary>Butchers in stained aprons and hockey masks with cleavers and meat hooks: their blows are heavy and they seldom run.</summary>
    Butchers = 5,

    /// <summary>Wreckers from the docks in yellow oilskins and sou'westers with boat hooks and harpoons: they strike from further off.</summary>
    Wreckers = 6,

    /// <summary>A chain gang still in prison orange with shovels, picks and bicycle chains: quick and hard to knock back.</summary>
    Convicts = 7,

    /// <summary>Harvesters in sacking hoods and patched coats with pitchforks and sickles, who see a stranger from a long way off.</summary>
    Harvesters = 8,
}
