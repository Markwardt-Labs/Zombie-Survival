namespace Markwardt.ZombieSurvival;

// What the people of the base say about the things around them, and the words of those who have come home.
public partial class GameWorld
{
    private static readonly int bareStash = 8;

    private static readonly int fullStash = 60;

    private static readonly int returneeSpeakers = 40_000_000;

    /// <summary>Returns everything a person at a spot of a base zone could remark on now, each with where it is, so they can look at it.</summary>
    public IReadOnlyList<(IReadOnlyList<string> Lines, float X)> RemarksAt(int zone, Vector2 from)
    {
        List<(IReadOnlyList<string> Lines, float X)> found = [];
        foreach (BaseSpot spot in BaseSpotsIn(zone))
        {
            if (!BaseRemarks.Near(from, spot.Foot))
            {
                continue;
            }

            // An empty medal case is not worth a word.
            IReadOnlyList<string> lines = spot.Prop == BaseProp.MedalCase && Achievements.Count == 0 ? [] : BaseRemarks.About(spot.Prop);
            if (lines.Count > 0)
            {
                found.Add((lines, spot.Foot.X));
            }

            if (spot.Prop == BaseProp.MedalCase && Achievements.Count > 0)
            {
                found.Add((BaseRemarks.About(RemarkTopic.Medals), spot.Foot.X));
            }

            if (spot.Prop == BaseProp.Stash && (StashTotal < bareStash || StashTotal >= fullStash))
            {
                found.Add((BaseRemarks.About(StashTotal < bareStash ? RemarkTopic.BareStash : RemarkTopic.FullStash), spot.Foot.X));
            }
        }

        foreach (DogActor dog in DogFigures.Values.Where(d => d.Zone == zone && BaseRemarks.Near(from, d.Position)))
        {
            found.Add((BaseRemarks.About(RemarkTopic.Dog), dog.Position.X));
        }

        foreach (PetActor pet in PetFigures.Values.Where(p => p.Zone == zone && p.Visible && BaseRemarks.Near(from, p.Position)))
        {
            found.Add((BaseRemarks.About(RemarkTopic.Pet), pet.Position.X));
        }

        if (Campaign.Memorials.Count > 0)
        {
            found.Add((BaseRemarks.About(RemarkTopic.Fallen), from.X));
        }

        if (HomecomingStage > 1)
        {
            found.Add((BaseRemarks.About(RemarkTopic.Homecoming), from.X));
        }

        if (WorldEventPlan.Rains(eventKind))
        {
            found.Add((BaseRemarks.About(RemarkTopic.Rain), from.X));
        }

        return found;
    }

    private bool RemarkOn(CrewActor crew)
    {
        IReadOnlyList<(IReadOnlyList<string> Lines, float X)> found = RemarksAt(crew.Zone, crew.Position);
        if (found.Count == 0)
        {
            return false;
        }

        (IReadOnlyList<string> lines, float x) = found[(int)(GD.Randi() % (uint)found.Count)];
        if (BarkPlan.PickFresh(lines, (crew.MemberId * 7919) + barkCount, recentBarks) is not { } text || !Say(crew.MemberId, crew, text))
        {
            return false;
        }

        crew.LookAt(x, BarkPlan.BubbleSeconds);
        return true;
    }

    private void BarkReturnees(int zone)
    {
        if (HomecomingStage <= 0 || !views.TryGetValue(zone, out ZoneView? view))
        {
            return;
        }

        foreach (ReturneeActor returnee in view.Returnees)
        {
            if (returnee.Out && Math.Abs(returnee.Position.X - Local.Position.X) < 240f && Chance(0.05f))
            {
                Speak(returneeSpeakers + returnee.Building, returnee, BarkSituation.Homecoming, null, null);
            }
        }
    }
}
