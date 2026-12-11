namespace Markwardt.ZombieSurvival;

/// <summary>How a searched container shows that it was opened.</summary>
public enum ContainerOpening
{
    /// <summary>A door swung ajar over a dark inside: fridges, cabinets, lockers, wardrobes.</summary>
    Door,

    /// <summary>A heavy safe door swung wide.</summary>
    Safe,

    /// <summary>A drawer pulled out of the front: drawers, desks, shelves, counters.</summary>
    Drawer,

    /// <summary>A lid propped up over a dark gap: crates, trunks, dumpsters, luggage, vehicles.</summary>
    Lid,

    /// <summary>Goods taken off a shelf, leaving dark gaps among the rest: shelves and bookcases.</summary>
    Gap,

    /// <summary>The front smashed in and its glass broken: vending machines.</summary>
    Smash,
}

/// <summary>How the padlock of a locked container looks.</summary>
public enum PadlockState
{
    /// <summary>No padlock: an ordinary container, or a safe that has a door instead.</summary>
    None,

    /// <summary>A closed padlock on a container nobody has opened yet.</summary>
    Shut,

    /// <summary>The padlock hangs open on its hasp after the lock was picked, forced or keyed.</summary>
    Open,
}

/// <summary>What one searchable container looks like from the searched state every machine shares.</summary>
/// <param name="Opened">Whether its lid, door or drawer is open and the sprite dimmer.</param>
/// <param name="Padlock">The padlock on it.</param>
/// <param name="Full">Whether it shows the goods it still holds (the safehouse supply cache before it is emptied).</param>
public readonly record struct ContainerLook(bool Opened, PadlockState Padlock, bool Full)
{
    /// <summary>Gets a stable number for the look, so a view only repaints when it changes.</summary>
    public int Key => (Opened ? 1 : 0) | ((int)Padlock << 1) | (Full ? 8 : 0);
}

/// <summary>The pure rules for the look of a container: opened after a search, locked with a padlock until it is picked, a safe whose door swings after its key, and the safehouse cache full or empty.</summary>
public static class ContainerLooks
{
    /// <summary>The picture of the dim a searched container gets, as a multiplier of its colours.</summary>
    public static readonly Color SearchedTint = new(0.82f, 0.8f, 0.86f);

    /// <summary>Returns how a kind of container shows being opened.</summary>
    public static ContainerOpening OpeningOf(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Safe => ContainerOpening.Safe,
            ContainerKind.Vending => ContainerOpening.Smash,
            ContainerKind.Shelf or ContainerKind.Bookcase => ContainerOpening.Gap,
            ContainerKind.Drawers or ContainerKind.Desk or ContainerKind.Counter or ContainerKind.Register or ContainerKind.Tools or ContainerKind.Kiosk => ContainerOpening.Drawer,
            ContainerKind.Crate or ContainerKind.Trunk or ContainerKind.Dumpster or ContainerKind.Luggage or ContainerKind.Cargo or ContainerKind.MilitaryCrate or ContainerKind.Reliquary or ContainerKind.CrashCart => ContainerOpening.Lid,
            _ => ContainerOpening.Door,
        };

    /// <summary>Returns how one prop shows being opened: as its kind does, except where the thing itself has no such part. A clothes rack has no door, an open instrument cart pulls a drawer, and a footlocker or a toolbox lifts its lid.</summary>
    public static ContainerOpening OpeningOf(string propId, ContainerKind kind)
        => propId switch
        {
            "clothes_rack" => ContainerOpening.Gap,
            "instrument_cart" => ContainerOpening.Drawer,
            "footlocker" or "toolbox_st" => ContainerOpening.Lid,
            _ when VendingRules.IsMachine(propId) => ContainerOpening.Smash,
            _ => OpeningOf(kind),
        };

    /// <summary>Returns the prop id of an art key, which is the id and the look joined by a colon.</summary>
    public static string PropOf(string artKey)
        => artKey.IndexOf(':', StringComparison.Ordinal) is int split and >= 0 ? artKey[..split] : artKey;

    /// <summary>Returns the look of a container from how it is shut, whether it was searched and whether it is the safehouse supply cache.</summary>
    public static ContainerLook Of(ContainerKind kind, LockKind lockKind, bool searched, bool cache)
    {
        PadlockState padlock = lockKind == LockKind.Pick && kind != ContainerKind.Safe ? (searched ? PadlockState.Open : PadlockState.Shut) : PadlockState.None;
        return new ContainerLook(searched, padlock, cache && !searched);
    }

    /// <summary>Returns how many pixels above its sprite a container opening draws.</summary>
    public static int Lift(ContainerOpening opening)
        => opening == ContainerOpening.Lid ? 5 : 0;

    /// <summary>Returns how many pixels beside its sprite a container opening draws, for a door that swings out.</summary>
    public static int Pad(ContainerOpening opening)
        => opening is ContainerOpening.Door or ContainerOpening.Safe ? 5 : 0;
}
