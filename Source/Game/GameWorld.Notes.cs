namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets the notes the local player has read.</summary>
    public NoteBook Journal { get; } = new();

    /// <summary>Returns the name of a building with its street, such as Corner Shop on Maple Street.</summary>
    public string PlaceName(int building)
        => building < 0 || building >= City.Buildings.Count ? "an unknown place" : $"{City.Buildings[building].Name} on {City.Zones[City.Buildings[building].Street].Name}";

    /// <summary>Reads the note in a bag slot: it leaves the bag, goes into the journal and the journal opens at it. A map note points at a building that holds a survivor who is not recruited yet.</summary>
    public void ReadNote(int slot)
    {
        ItemStack? stack = Local.Bag.Slots[slot];
        int index = stack == null ? -1 : NoteCatalog.IndexOf(stack.Id);
        if (index < 0)
        {
            return;
        }

        Local.Bag.TakeOne(slot);
        BagChanged();
        PlaySound("rustle", Local.Position, Local.Zone, 0.8f);
        NoteRead? previous = Journal.Find(index);
        int building = previous?.Building ?? -1;
        if (previous == null && NoteCatalog.Get(index).Kind == NoteKind.Map)
        {
            building = NoteRules.MapTarget(Seed, index, Encounters.Where(e => !Survivors.HasRecruited(e.Id)).Select(e => e.Home).ToList());
        }

        if (Journal.Add(index, building))
        {
            profileDirty = true;
        }

        if (NoteCatalog.Get(index).Kind == NoteKind.Map)
        {
            Hud.Banner2(building >= 0 ? NoteRules.MapBanner(City.Buildings[building].Name, City.Zones[City.Buildings[building].Street].Name) : "The map is too faded to make out", 6f);
        }

        Discover(DiscoveryFlag.Notes);
        Hud.OpenJournalNote(index);
    }
}
