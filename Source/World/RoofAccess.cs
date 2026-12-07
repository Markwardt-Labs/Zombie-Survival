namespace Markwardt.ZombieSurvival;

/// <summary>How the roof of a building is reached.</summary>
public enum RoofAccess
{
    /// <summary>The building has no usable roof.</summary>
    None,

    /// <summary>A stair hut leads up from the top floor; the roof may also have a ladder down to the street.</summary>
    Stairs,

    /// <summary>The roof can only be reached by a ladder up the facade.</summary>
    Ladder,
}
