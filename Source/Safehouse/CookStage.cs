namespace Markwardt.ZombieSurvival;

/// <summary>How far a food on a campfire has got, which is what its picture shows.</summary>
public enum CookStage
{
    /// <summary>Just put on.</summary>
    Raw,

    /// <summary>Browning but not yet done.</summary>
    Browning,

    /// <summary>Done: golden and steaming.</summary>
    Done,

    /// <summary>Done but catching: it will burn soon if it is left.</summary>
    Catching,

    /// <summary>Burnt black.</summary>
    Burnt,
}
