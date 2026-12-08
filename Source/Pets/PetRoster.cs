namespace Markwardt.ZombieSurvival;

/// <summary>The befriended pets of the game and who each follows. The host changes it and tells everyone; it is saved with the game. It is separate from the <see cref="DogRoster"/>: pets have no hunger, health or commands, and a player's pets never count against their dog.</summary>
public sealed class PetRoster
{
    private readonly List<PetMember> members = [];

    private readonly HashSet<int> befriended = [];

    /// <summary>Gets the pets.</summary>
    public IReadOnlyList<PetMember> Members => members;

    /// <summary>Gets a number that changes whenever the roster does, so the figures in the world know when to look again.</summary>
    public int Version { get; private set; }

    /// <summary>Gets how many pets have ever been befriended, which the feats read.</summary>
    public int EverBefriended => befriended.Count;

    /// <summary>Returns the pet with an id, or null.</summary>
    public PetMember? Find(int id)
        => members.FirstOrDefault(m => m.Id == id);

    /// <summary>Returns whether a stray has been befriended, and so is no longer a stray.</summary>
    public bool HasBefriended(int id)
        => befriended.Contains(id);

    /// <summary>Returns how many pets follow a player.</summary>
    public int FollowingCount(string owner)
        => members.Count(m => !m.AtBase && m.Owner == owner);

    /// <summary>Returns how many pets are kept at the base.</summary>
    public int BaseCount
        => members.Count(m => m.AtBase);

    /// <summary>Returns the pets that follow a player, in the order they joined, which is the order of the trail.</summary>
    public IReadOnlyList<PetMember> Following(string owner)
        => members.Where(m => !m.AtBase && m.Owner == owner).ToList();

    /// <summary>Returns the pets a player may see in their journal: those that follow them and those they befriended and left at the base.</summary>
    public IReadOnlyList<PetMember> KeptBy(string player)
        => members.Where(m => m.Owner == player || (m.AtBase && m.Befriender == player)).ToList();

    /// <summary>Befriends a stray. Returns null when it was already befriended, when the species and look do not exist or when there is no room for it.</summary>
    public PetMember? Add(int id, PetSpecies species, int variant, string name, string player, bool hasBase)
    {
        if (befriended.Contains(id) || !PetCatalog.IsValid(species, variant) || string.IsNullOrWhiteSpace(name) || string.IsNullOrEmpty(player))
        {
            return null;
        }

        PetJoin join = PetRules.Join(FollowingCount(player), BaseCount, hasBase);
        if (join == PetJoin.Refused)
        {
            return null;
        }

        PetMember pet = new() { Id = id, Species = species, Variant = variant, Name = name, Owner = join == PetJoin.Follow ? player : string.Empty, Befriender = player, AtBase = join == PetJoin.Base };
        members.Add(pet);
        befriended.Add(id);
        Version++;
        return pet;
    }

    /// <summary>Sends a pet to stay at the base. Only the player it follows may. Returns whether it went.</summary>
    public bool SendHome(int id, string player, bool hasBase)
    {
        PetMember? pet = Find(id);
        if (pet == null || pet.AtBase || pet.Owner != player || !PetRules.CanSendHome(BaseCount, hasBase))
        {
            return false;
        }

        pet.AtBase = true;
        pet.Owner = string.Empty;
        Version++;
        return true;
    }

    /// <summary>Lets a player take a pet of the base along. Returns whether it went.</summary>
    public bool TakeAlong(int id, string player)
    {
        PetMember? pet = Find(id);
        if (pet == null || !pet.AtBase || !PetRules.CanTakeAlong(FollowingCount(player)))
        {
            return false;
        }

        pet.AtBase = false;
        pet.Owner = player;
        Version++;
        return true;
    }

    /// <summary>Returns the saved form.</summary>
    public PetData ToData()
        => new()
        {
            Members = members.Select(m => new PetSave { Id = m.Id, Species = m.Species.ToString(), Variant = m.Variant, Name = m.Name, Owner = m.Owner, Befriender = m.Befriender, AtBase = m.AtBase }).ToList(),
            Befriended = befriended.Order().ToList(),
        };

    /// <summary>Takes over saved or synced pets, ignoring ones that do not make sense and keeping every limit.</summary>
    public void Load(PetData? data)
    {
        members.Clear();
        befriended.Clear();
        Version++;
        if (data == null)
        {
            return;
        }

        befriended.UnionWith(data.Befriended);
        Dictionary<string, int> following = [];
        int atBase = 0;
        foreach (PetSave save in data.Members)
        {
            if (members.Any(m => m.Id == save.Id) || string.IsNullOrWhiteSpace(save.Name) || !Enum.TryParse(save.Species, out PetSpecies species) || !PetCatalog.IsValid(species, save.Variant))
            {
                continue;
            }

            bool home = save.AtBase || save.Owner.Length == 0;
            if (home ? atBase >= PetRules.MaxAtBase : following.GetValueOrDefault(save.Owner) >= PetRules.MaxFollowing)
            {
                continue;
            }

            if (home)
            {
                atBase++;
            }
            else
            {
                following[save.Owner] = following.GetValueOrDefault(save.Owner) + 1;
            }

            members.Add(new PetMember { Id = save.Id, Species = species, Variant = save.Variant, Name = save.Name, Owner = home ? string.Empty : save.Owner, Befriender = save.Befriender.Length > 0 ? save.Befriender : save.Owner, AtBase = home });
            befriended.Add(save.Id);
        }
    }
}
