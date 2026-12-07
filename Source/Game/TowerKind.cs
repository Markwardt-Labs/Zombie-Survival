namespace Markwardt.ZombieSurvival;

/// <summary>The kinds of hazy tower in the background skyline.</summary>
public enum TowerKind
{
    /// <summary>A plain slab with a rooftop crown.</summary>
    Slab,

    /// <summary>A tower whose upper tier is narrower.</summary>
    Setback,

    /// <summary>A stepped tower with ribs and a spire.</summary>
    Deco,

    /// <summary>A slab with a rooftop water tank.</summary>
    Tank,

    /// <summary>A slab with a lattice radio mast.</summary>
    Mast,

    /// <summary>A slab with a billboard on stilts.</summary>
    Billboard,

    /// <summary>A broken tower with a jagged top and rebar.</summary>
    Ruin,

    /// <summary>A low factory with a sawtooth roof and smoking chimneys.</summary>
    Factory,

    /// <summary>A narrow clock tower with a pyramid roof.</summary>
    Clock,
}
