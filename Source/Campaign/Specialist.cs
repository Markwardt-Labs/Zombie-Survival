namespace Markwardt.ZombieSurvival;

/// <summary>A specialist found through the Communications source; each does a job regular survivors cannot.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Specialist
{
    /// <summary>Runs the labs for zombie power research.</summary>
    Scientist,

    /// <summary>Builds and maintains advanced equipment, handcars and sewer boats.</summary>
    Engineer,

    /// <summary>Clears collapsed paths in the Medical District.</summary>
    Demolitions,

    /// <summary>Finds the catacomb entrances and leads parties through Old Town.</summary>
    Scout,
}
