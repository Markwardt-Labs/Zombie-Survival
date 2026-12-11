namespace Markwardt.ZombieSurvival;

/// <summary>Kinds of short visual bursts.</summary>
public enum FxKind : byte
{
    Blood = 0,
    Dust = 1,
    Wood = 2,
    Scare = 3,
    Spark = 4,

    /// <summary>A few slow grains of dust kicked up by a sprinting step; local only, never sent to peers.</summary>
    Puff = 5,

    /// <summary>Pale glass shards from a bottle, a glass trap or a window that fall to the ground and lie there a few seconds.</summary>
    Shards = 6,

    /// <summary>A few small grains of cold breath that drift ahead of a mouth and rise; local only, never sent to peers.</summary>
    Breath = 11,

    /// <summary>Kept for its number only; a wailing car is a parked one now and is told of with the street hazards.</summary>
    CarAlarm = 9,

    /// <summary>A pair of blinking lamps over an alarm trap.</summary>
    AlarmLamp = 10,

    /// <summary>A dark cough of exhaust from a car that is nearly out of fuel; local only, never sent to peers.</summary>
    Soot = 43,

    /// <summary>The first of the pairs of kinds, kept then lost, for each thrown weapon or stone of <see cref="StuckAmmo.Pieces"/> that comes to rest where it hit.</summary>
    PieceFirst = 55,

    /// <summary>A recoverable arrow, bolt or blade stuck where it hit, which lifts toward the shooter.</summary>
    AmmoKept = 41,

    /// <summary>A lost arrow, bolt or blade that snaps and fades where it hit.</summary>
    AmmoLost = 42,

    /// <summary>A thin arc of blood flung to the left by a blade.</summary>
    SlashLeft = 44,

    /// <summary>A thin arc of blood flung to the right by a blade.</summary>
    SlashRight = 45,

    /// <summary>Heavy gobs knocked out to the left by a blunt blow.</summary>
    BluntLeft = 46,

    /// <summary>Heavy gobs knocked out to the right by a blunt blow.</summary>
    BluntRight = 47,

    /// <summary>A fine fast spray out of a body to the left, behind a shot.</summary>
    ShotLeft = 48,

    /// <summary>A fine fast spray out of a body to the right, behind a shot.</summary>
    ShotRight = 49,

    /// <summary>Water thrown up by a step through standing water or over wet paving; local only, never sent to peers.</summary>
    Splash = 50,

    /// <summary>Small stones flicked by a step on gravel; local only, never sent to peers.</summary>
    Pebbles = 51,

    /// <summary>Rust shaken off iron plate by a step; local only, never sent to peers.</summary>
    Rust = 52,

    /// <summary>Dust and grit squeezed up from loose boards and tiles; local only, never sent to peers.</summary>
    Grit = 53,

    /// <summary>A few dull leathery scraps off a thick hide that took a light blow without giving.</summary>
    Hide = 54,
}
