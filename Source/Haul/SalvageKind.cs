namespace Markwardt.ZombieSurvival;

/// <summary>The bulky goods that lie in the streets, too big for any bag. Saved and sent by number, so new ones are only ever added at the end.</summary>
public enum SalvageKind : byte
{
    /// <summary>A bound stack of boards.</summary>
    Lumber = 0,

    /// <summary>Bricks and sandbags.</summary>
    Masonry = 1,

    /// <summary>Bent sheet, pipe and fittings.</summary>
    ScrapIron = 2,

    /// <summary>Cartons of tins and jugs of water.</summary>
    Provisions = 3,

    /// <summary>A white chest of dressings.</summary>
    MedicalStores = 4,

    /// <summary>An engine block and loose gears.</summary>
    Machinery = 5,
}
