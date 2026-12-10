namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, BelongingView> survivorBelongings = [];

    private readonly Dictionary<int, BelongingView> strangerBelongings = [];

    private IReadOnlyDictionary<int, SurvivorStory> stories = new Dictionary<int, SurvivorStory>();

    /// <summary>Returns the story of a person who waits, joined or passes through.</summary>
    public SurvivorStory StoryOf(int id, SurvivorTrade trade)
        => stories.GetValueOrDefault(id) ?? SurvivorStories.Passing(Seed, id, trade);

    /// <summary>Returns whether the favour of a person was done.</summary>
    public bool FavourDone(int id)
        => Dialogue.Flags.Contains(SurvivorStory.DoneFlag(id));

    /// <summary>Returns what a waiting survivor asks before joining: nothing once their favour was done.</summary>
    public IReadOnlyList<SurvivorCost> RecruitCost(SurvivorEncounter encounter)
        => FavourDone(encounter.Id) ? [] : encounter.Cost;

    private BelongingView ShowBelonging(SurvivorStory story, int id, int zone, Vector2 post)
    {
        Vector2 foot = BelongingSpot.Find(City.Zones[zone], post, id);
        BelongingView view = new(story.Thing, foot, () => FavourDone(id)) { ZIndex = ActorLayer(zone, foot) };
        EntityParent(zone).AddChild(view);
        return view;
    }

    private static void RemoveBelonging(Dictionary<int, BelongingView> views, int id)
    {
        if (views.Remove(id, out BelongingView? view) && GodotObject.IsInstanceValid(view))
        {
            view.GetParent()?.RemoveChild(view);
            view.QueueFree();
        }
    }

    // A waiting survivor mutters about the thing beside them now and then.
    private bool BarkStory(SurvivorActor waiting)
    {
        SurvivorEncounter encounter = waiting.Encounter;
        if (FavourDone(encounter.Id) || BarkPlan.PickFresh(StoryOf(encounter.Id, encounter.Trade).Barks, barkCount + encounter.Id, recentBarks) is not { } line)
        {
            return false;
        }

        return Say(encounter.Id, waiting, line);
    }
}
