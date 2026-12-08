namespace Markwardt.ZombieSurvival;

/// <summary>
/// Something painted on a roof (an air conditioner, a chimney, a tarp, a mansard and so on): the first column its feet cover, how many columns, the row of its feet and the row of its highest pixel. Its feet row stands within a pixel of the roof line under every column the feet cover.
/// <paramref name="Measured"/> tells whether it was placed against the measured base roof line (the variety passes) or against the roof as the painter had drawn it so far (the painters' own roof fittings, which then are part of the base roof line).
/// </summary>
public readonly record struct RoofItem(string Name, int X, int Width, int Bottom, int Top, bool Measured = true);
