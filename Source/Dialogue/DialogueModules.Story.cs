namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Adds the talk about what a person carried out with them, with the small favour they would be glad of. Doing it once raises trust, gets something back, teaches a little and makes a waiting survivor ask nothing to join.</summary>
    internal static void AddStory(DialogueBuilder b)
    {
        NodeBuilder story = b.Node("story")
            .Say(Req.StoryDone, "{story.after}", 3)
            .Say("{story.memory} {story.ask}");
        foreach (SurvivorStory s in SurvivorStories.All)
        {
            story.Choice(
                $"Give them {ItemCatalog.Get(s.Want).Name.ToLowerInvariant()}",
                "story.done",
                when: Req.All(Req.Story(s.Id), Req.Not(Req.StoryDone)),
                needs: Req.Has(s.Want, s.WantCount),
                why: "You need {story.want}",
                effects: [Fx.Take(s.Want, s.WantCount), Fx.Trust(SurvivorStories.FavourTrust), Fx.Flag("story.{id}"), Fx.Give(s.Gift, s.GiftCount), Fx.Xp(s.Skill, SurvivorStories.FavourXp)]);
        }

        story.Choice("Back", "hub");
        b.Node("story.done")
            .Say("{story.thanks}")
            .Choice("You are welcome.", "hub");
    }
}
