namespace Markwardt.ZombieSurvival;

public sealed partial class CampaignState
{
    /// <summary>The most memorials kept; the oldest goes first.</summary>
    public static readonly int MostMemorials = 32;

    private readonly List<MemorialData> memorials = [];

    /// <summary>Gets the places where crew and players died, oldest first.</summary>
    public IReadOnlyList<MemorialData> Memorials => memorials;

    /// <summary>Records where someone died.</summary>
    public void AddMemorial(MemorialData memorial)
    {
        memorials.Add(memorial);
        if (memorials.Count > MostMemorials)
        {
            memorials.RemoveAt(0);
        }
    }

    private void LoadMemorials(IEnumerable<MemorialData> saved)
    {
        memorials.Clear();
        memorials.AddRange(saved.TakeLast(MostMemorials));
    }
}
