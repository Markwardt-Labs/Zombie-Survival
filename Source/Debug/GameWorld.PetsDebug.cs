namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private int debugPetCount;

    /// <summary>Befriends a pet of a species and look for the local player at once, for automated runs. Returns its id, or minus one when there is no room.</summary>
    public int DebugBefriendPet(PetSpecies species, int variant)
    {
        int id = 1000000 + debugPetCount++;
        PetMember? pet = Pets.Add(id, species, variant, PetNames.For(species, id), Local.DisplayName, Campaign.Base >= 0);
        BroadcastPets();
        return pet == null ? -1 : id;
    }

    /// <summary>Sends every pet that follows the local player to stay at the base, for automated runs. Returns how many went.</summary>
    public int DebugSendPetsHome()
    {
        int sent = Pets.Following(Local.DisplayName).Select(p => p.Id).ToList().Count(id => Pets.SendHome(id, Local.DisplayName, Campaign.Base >= 0));
        BroadcastPets();
        return sent;
    }

    /// <summary>Returns the first stray of the city in a street or, when asked, in a room, for automated runs.</summary>
    public PetSpot? DebugFirstStray(bool indoor = false)
    {
        foreach (ZoneInfo zone in City.Zones.Where(z => indoor ? z.IsRoom : z.Kind == ZoneKind.Street))
        {
            if (StraysIn(zone.Id).FirstOrDefault() is { } spot)
            {
                return spot;
            }
        }

        return null;
    }

    /// <summary>Returns every stray of the city, planning each zone, for automated runs and tests.</summary>
    public List<PetSpot> DebugAllStrays()
        => City.Zones.SelectMany(z => StraysIn(z.Id)).ToList();

    /// <summary>Describes the pets and their figures, for automated runs.</summary>
    public string DebugPetSummary()
        => string.Join("; ", Pets.Members.Select(m => $"{m.Id} {m.Name} {m.Species}/{m.Variant} owner='{m.Owner}' base={m.AtBase} figure={(petActors.TryGetValue(m.Id, out PetActor? a) ? $"zone {a.Zone} at ({a.Position.X:0},{a.Position.Y:0}) state {a.State} clip {a.Clip} hidden={a.Unseen}" : "none")}")) + $" strays here={wildPets.Count}";
}
