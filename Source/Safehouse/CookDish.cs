namespace Markwardt.ZombieSurvival;

/// <summary>A dish that can be made over a campfire.</summary>
/// <param name="Output">The item the dish gives, which also names it in the save and over the network.</param>
/// <param name="Style">How it is cooked.</param>
/// <param name="Raw">The main raw food, the one whose number key puts it on.</param>
/// <param name="Need">How many of the raw food it takes.</param>
/// <param name="Count">How many of the dish it gives.</param>
/// <param name="Extras">What else it takes besides the raw food.</param>
public sealed record CookDish(string Output, CookStyle Style, string Raw, int Need = 1, int Count = 1, params (string Item, int Count)[] Extras)
{
    /// <summary>Gets everything taken from the bag to start the dish, the raw food first.</summary>
    public IEnumerable<(string Item, int Count)> Inputs => Extras.Prepend((Raw, Need));
}
