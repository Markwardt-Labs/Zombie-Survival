namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of world event that break up a quiet stretch of play.</summary>
public enum WorldEventKind : byte
{
    None = 0,
    SupplyDrop = 1,
    Distress = 2,
    Convoy = 3,
    Migration = 4,
    Storm = 5,
    Blackout = 6,
    ColdSnap = 7,

    /// <summary>A thick fog: dim grey light, and zombies notice less.</summary>
    Fog = 8,

    /// <summary>A hot spell: stamina comes back slowly in the sun.</summary>
    Heatwave = 9,

    /// <summary>A storm with lightning and a power cut: darker than a storm and it knocks out the generator.</summary>
    Thunderstorm = 10,

    /// <summary>A plane passes and drops a crate of one kind of supply.</summary>
    Airdrop = 11,

    /// <summary>A trail of belongings dropped by refugees running from the dead.</summary>
    Refugees = 12,

    /// <summary>A pack of hungry strays turns up in a street; food wins a dog over.</summary>
    DogPack = 13,

    /// <summary>The grid goes down for a while: the electric fence is dead unless the base has a generator.</summary>
    PowerOutage = 14,

    /// <summary>A trading caravan stops in a street for longer than a lone trader does.</summary>
    TradersCaravan = 15,

    /// <summary>A lightning bolt hits something in a street and leaves a fire burning.</summary>
    LightningStrike = 16,

    /// <summary>Looters pick over a wrecked vehicle and fight anyone who walks up.</summary>
    LooterBand = 17,

    /// <summary>A lone survivor or a scavenger party stands in a street for a while, ready to talk.</summary>
    Strangers = 18,
}
