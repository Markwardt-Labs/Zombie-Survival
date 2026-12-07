namespace Markwardt.ZombieSurvival;

/// <summary>The to do list of <see cref="ArtPrewarm"/>: pieces of art to have ready before they are needed. Each item first starts its background painting, and once that has finished its cheap main thread part runs, inside the frame's time budget; finished items are cleared before new ones start so the painting slots stay full. A few items paint at once so a slow one does not hold up the rest, and an item that is not ready never stalls the ones behind it.</summary>
public sealed class PrewarmQueue
{
    private readonly List<Item> items = [];

    /// <summary>Gets how many items are left.</summary>
    public int Remaining => items.Count;

    /// <summary>Gets how many items have started painting and are not finished.</summary>
    public int Painting => items.Count(i => i.Started);

    /// <summary>Adds an item. <paramref name="start"/> begins the background work, <paramref name="ready"/> says it has finished and <paramref name="finish"/> does the part that must run on the main thread.</summary>
    public void Add(Action start, Func<bool> ready, Action finish)
        => items.Add(new Item(start, ready, finish));

    /// <summary>Runs one frame: finishes ready items, nearest the front first, while the budget has time, then starts items until <paramref name="maxPainting"/> are painting. Returns how many items were finished.</summary>
    public int Tick(BuildBudget budget, int maxPainting)
    {
        int finished = 0;
        for (int i = 0; i < items.Count && budget.HasTime;)
        {
            Item item = items[i];
            if (item.Started && item.Ready())
            {
                items.RemoveAt(i);
                item.Finish();
                finished++;
            }
            else
            {
                i++;
            }
        }

        int painting = Painting;
        foreach (Item item in items)
        {
            if (painting >= maxPainting)
            {
                break;
            }

            if (!item.Started)
            {
                item.Started = true;
                item.Start();
                painting++;
            }
        }

        return finished;
    }

    private sealed class Item(Action start, Func<bool> ready, Action finish)
    {
        public bool Started { get; set; }

        public Action Start { get; } = start;

        public Func<bool> Ready { get; } = ready;

        public Action Finish { get; } = finish;
    }
}
