namespace Markwardt.ZombieSurvival;

/// <summary>The hint of the errands, which waits until a survivor has asked for one.</summary>
internal static class HintPlanErrands
{
    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "errands", Title = "Done by hand", Text = "Some of what survivors ask is done out in a street: a grave, a notice, a lantern or a pump. Press Track on it in the journal ({journal}) and the compass points the way. Bring what it takes and hold {interact} on the spot.", When = c => c.ErrandOpen },
    ];
}
