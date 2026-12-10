namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly StringName daysName = "DayMarks";

    private int daysShown = -1;

    private int tierShown = -1;

    /// <summary>Gets how many building fronts of the street carry marks of the passing days right now.</summary>
    public int DayMarkedCount
        => facadeMarks.Values.Count(s => IsInstanceValid(s.Holder) && s.Holder.GetNodeOrNull(daysName.ToString()) is { } node && !node.IsQueuedForDeletion() && node.GetChildCount() > 0);

    /// <summary>Returns the number of marks (tally groups, poster, boards, soot) the front of a building carries, or zero when its chunk is not built.</summary>
    public int DayMarksOf(int building)
        => facadeMarks.TryGetValue(building, out FacadeMarkSlot? slot) && IsInstanceValid(slot.Holder) && slot.Holder.GetNodeOrNull(daysName.ToString()) is { } node && !node.IsQueuedForDeletion() ? node.GetChildCount() : 0;

    // The days leave their mark on the fronts: chalk tallies, pasted and then torn posters, boards over windows and soot above them. Each front is decided by a seeded roll so every machine draws the same, and fronts are only redone when the day or the escalation tier changes or a chunk is built.
    private void RefreshDayMarks()
    {
        int day = world.DayNumber;
        int tier = EscalationRules.Tier(day);
        bool changed = day != daysShown || tier != tierShown;
        daysShown = day;
        tierShown = tier;
        foreach (FacadeMarkSlot slot in facadeMarks.Values)
        {
            if (!IsInstanceValid(slot.Holder))
            {
                continue;
            }

            Node? existing = slot.Holder.GetNodeOrNull(daysName.ToString());
            FrontCare care = world.CareOf(slot.Building);
            if (existing != null && !existing.IsQueuedForDeletion() && !changed && care == slot.DaysCare)
            {
                continue;
            }

            slot.DaysCare = care;
            if (existing != null)
            {
                // Taken out at once, so the new marks can have the same name.
                slot.Holder.RemoveChild(existing);
                existing.QueueFree();
            }
            if (slot.Building.IsManor || world.IsPlaceBuilding(slot.Building.Id) || slot.Building.Id == world.Campaign.Base)
            {
                continue;
            }

            Node2D holder = new() { Name = daysName };
            slot.Holder.AddChild(holder);
            AddDayMarks(holder, slot.Building, slot.Facade, day, tier, CampaignLookRules.Tended(care));
        }
    }

    // Where people look after a front again the boards come down and the torn posters are taken off.
    private void AddDayMarks(Node2D holder, BuildingInfo building, FacadeInfo facade, int day, int tier, bool tended)
    {
        int seed = world.Seed;
        Rect2I door = facade.DoorOpening;
        bool right = (building.Seed & 1) == 0;
        int groups = SocialVisualRules.TallyGroups(seed, building.Id, day);
        if (groups > 0)
        {
            Texture2D tally = SocialArt.Texture(SocialArt.Tally(groups));
            int x = WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, tally.GetWidth(), !right);
            AddMark(holder, tally, WorldMarkRules.ClearOfPlate(new Vector2(x, door.Position.Y + 22), tally.GetSize(), facade.NumberPlate));
        }

        (bool posted, bool torn) = SocialVisualRules.PosterOf(seed, building.Id, day);
        if (posted && !(tended && torn))
        {
            Texture2D poster = SocialArt.Texture(SocialArt.Poster(building.Id, torn, day >= CampaignLookRules.FadeDay));
            int x = WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, poster.GetWidth(), right, 12);
            AddMark(holder, poster, WorldMarkRules.ClearOfPlate(new Vector2(x, door.Position.Y + 3 + (Math.Abs(building.Seed) % 4)), poster.GetSize(), facade.NumberPlate));
        }

        int boards = tended ? -1 : SocialVisualRules.BoardsOf(seed, building.Id, tier);
        if (boards >= 0 && PickWindow(facade, building.Seed + 5) is { } window)
        {
            Texture2D planks = SocialArt.Texture(SocialArt.Boards(boards));
            AddMark(holder, planks, new Vector2(window.CenterX - (planks.GetWidth() / 2), window.Top + Math.Max(0, (window.Height - planks.GetHeight()) / 2)));
        }

        int soot = SocialVisualRules.SootOf(seed, building.Id, tier);
        if (soot >= 0 && PickWindow(facade, building.Seed + 9) is { } burnt)
        {
            Texture2D smear = SocialArt.Texture(SocialArt.Soot(soot));
            AddMark(holder, smear, new Vector2(burnt.CenterX - (smear.GetWidth() / 2), Math.Max(0, burnt.Top - smear.GetHeight() + 3)));
        }
    }
}
