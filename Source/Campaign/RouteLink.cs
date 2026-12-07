namespace Markwardt.ZombieSurvival;

/// <summary>One link of a route: an outpost and the node nearer the base that it hangs on.</summary>
public sealed record RouteLink(int From, int To);
