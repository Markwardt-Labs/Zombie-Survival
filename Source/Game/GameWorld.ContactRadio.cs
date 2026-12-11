namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private ContactRadioView? contactRadio;

    private float contactLeft;

    private int contactZone = -1;

    private float? contactX;

    /// <summary>Gets whether a radio contact is on the air on this machine.</summary>
    public bool RadioContactActive => contactLeft > 0f;

    /// <summary>Gets the contact radio of the base while the local player is in the room that holds it, for checks.</summary>
    public ContactRadioView? ContactRadio => contactRadio != null && IsInstanceValid(contactRadio) ? contactRadio : null;

    // The radio hangs on the wall of the first room of the base only.
    internal float? ContactRadioX(ZoneInfo zone)
    {
        if (Campaign.Base < 0 || City.Buildings[Campaign.Base].Rooms.Count == 0 || City.Buildings[Campaign.Base].Rooms[0] != zone.Id)
        {
            return null;
        }

        float? board = BoardX(zone);
        return new[] { 0.38f, 0.26f, 0.8f, 0.5f }.Select(share => ContractBoards.FindX(zone, zone.Width * share)).FirstOrDefault(x => x != null && (board == null || Math.Abs(x.Value - board.Value) > 70f));
    }

    // Marks a broadcast as on the air for as long as it takes to read.
    private void OpenContact(float seconds)
        => contactLeft = Math.Max(contactLeft, seconds);

    // Keeps the radio on the wall of the first room of the base, clear of the contract board, and shows whether anyone is talking.
    private void SyncContactRadio(float dt)
    {
        contactLeft = Math.Max(0f, contactLeft - dt);
        int room = Campaign.Base >= 0 && City.Buildings[Campaign.Base].Rooms.Count > 0 ? City.Buildings[Campaign.Base].Rooms[0] : -1;
        if (Local.Zone != contactZone || room != Local.Zone)
        {
            if (ContactRadio is { } old)
            {
                old.GetParent()?.RemoveChild(old);
                old.QueueFree();
            }

            contactRadio = null;
            contactZone = Local.Zone;
            contactX = null;
            if (room == Local.Zone)
            {
                contactX = ContactRadioX(City.Zones[room]);
            }
        }

        if (contactX is not { } at)
        {
            return;
        }

        if (ContactRadio == null)
        {
            contactRadio = new ContactRadioView { Position = new Vector2(at, City.Zones[Local.Zone].Floor.Position.Y + 3f) };
            EntityParent(Local.Zone).AddChild(contactRadio);
        }

        contactRadio!.Show(RadioContactActive);
    }
}
