namespace Markwardt.ZombieSurvival;

/// <summary>The befriended dogs of the game, who owns each and how they are fed. The host changes it and tells everyone; it is saved with the game.</summary>
public sealed class DogRoster
{
    private readonly List<DogMember> members = [];

    private readonly HashSet<int> adopted = [];

    /// <summary>Gets the dogs.</summary>
    public IReadOnlyList<DogMember> Members => members;

    /// <summary>Gets how many dogs have ever been befriended.</summary>
    public int EverAdopted => adopted.Count;

    /// <summary>Returns the dog with an id, or null.</summary>
    public DogMember? Find(int id)
        => members.FirstOrDefault(m => m.Id == id);

    /// <summary>Returns whether a stray has been befriended, and so is no longer a stray.</summary>
    public bool HasAdopted(int id)
        => adopted.Contains(id);

    /// <summary>Returns how many dogs walk with a player.</summary>
    public int CountFor(string owner)
        => members.Count(m => !m.AtBase && m.Owner == owner);

    /// <summary>Returns how many dogs guard the base.</summary>
    public int BaseCount
        => members.Count(m => m.AtBase);

    /// <summary>Returns how many dogs at the base can fight now: fed, and on their feet.</summary>
    public int Guards
        => members.Count(m => m.AtBase && !m.Hungry && m.Health > 0f);

    /// <summary>Befriends a stray. Returns null when the spot is taken or there is nowhere for the dog to go.</summary>
    public DogMember? Adopt(int id, DogBreed breed, string name, string owner, bool hasBase)
    {
        if (adopted.Contains(id))
        {
            return null;
        }

        DogJoin join = DogRules.Join(CountFor(owner), BaseCount, hasBase);
        if (join == DogJoin.Refused)
        {
            return null;
        }

        DogMember dog = new() { Id = id, Breed = breed, Name = name, Owner = join == DogJoin.Companion ? owner : string.Empty, AtBase = join == DogJoin.Base };
        members.Add(dog);
        adopted.Add(id);
        return dog;
    }

    /// <summary>Sends a dog to guard the gate. Returns whether it went.</summary>
    public bool SendToBase(int id, bool hasBase)
    {
        DogMember? dog = Find(id);
        if (dog == null || dog.AtBase || !DogRules.CanGuard(BaseCount, hasBase))
        {
            return false;
        }

        dog.AtBase = true;
        dog.Owner = string.Empty;
        dog.Command = DogCommand.Follow;
        return true;
    }

    /// <summary>Lets a player take a guard dog along. Returns whether it went.</summary>
    public bool TakeAlong(int id, string owner)
    {
        DogMember? dog = Find(id);
        if (dog == null || !dog.AtBase || !DogRules.CanTakeAlong(CountFor(owner)))
        {
            return false;
        }

        dog.AtBase = false;
        dog.Owner = owner;
        dog.Command = DogCommand.Follow;
        return true;
    }

    /// <summary>Gives the dog of a player a command. Returns whether it took it: only the owner may tell a dog that walks with them.</summary>
    public bool Command(int id, string owner, DogCommand command)
    {
        DogMember? dog = Find(id);
        if (dog == null || dog.AtBase || dog.Owner != owner || !Enum.IsDefined(command))
        {
            return false;
        }

        dog.Command = command;
        return true;
    }

    /// <summary>Gives a dog a meal by hand. Returns whether it was hungry enough to want one.</summary>
    public bool Feed(int id, bool kitchen)
    {
        DogMember? dog = Find(id);
        if (dog == null || dog.FedLeft > DogRules.MealInterval(kitchen) * 0.5f)
        {
            return false;
        }

        dog.FedLeft = DogRules.MealInterval(kitchen);
        dog.Retry = 0f;
        return true;
    }

    /// <summary>Counts every dog's meal down. A dog whose meal ran out asks for another from the stash through <paramref name="takeMeal"/>; with none it stays hungry and asks again every few seconds. Returns the dogs that just turned hungry.</summary>
    public List<DogMember> TickHunger(float dt, bool kitchen, Func<bool> takeMeal)
    {
        List<DogMember> turned = [];
        foreach (DogMember dog in members)
        {
            if (dog.FedLeft > 0f)
            {
                dog.FedLeft -= dt;
                if (dog.FedLeft > 0f)
                {
                    continue;
                }

                dog.Retry = 0f;
            }

            dog.Retry -= dt;
            if (dog.Retry > 0f)
            {
                continue;
            }

            if (takeMeal())
            {
                dog.FedLeft = DogRules.MealInterval(kitchen);
            }
            else
            {
                dog.FedLeft = 0f;
                dog.Retry = DogRules.RetrySeconds;
                turned.Add(dog);
            }
        }

        return turned;
    }

    /// <summary>Returns the saved form.</summary>
    public DogData ToData()
        => new()
        {
            Members = members.Select(m => new DogSave { Id = m.Id, Breed = m.Breed.ToString(), Name = m.Name, Owner = m.Owner, AtBase = m.AtBase, FedLeft = m.FedLeft, Health = m.Health, DownFor = m.DownFor, Command = m.Command.ToString() }).ToList(),
            Adopted = adopted.Order().ToList(),
        };

    /// <summary>Takes over saved or synced dogs, ignoring ones that do not make sense.</summary>
    public void Load(DogData data)
    {
        members.Clear();
        adopted.Clear();
        adopted.UnionWith(data.Adopted);
        foreach (DogSave save in data.Members)
        {
            if (members.Any(m => m.Id == save.Id) || string.IsNullOrWhiteSpace(save.Name) || (!save.AtBase && save.Owner.Length == 0))
            {
                continue;
            }

            DogBreed breed = Enum.TryParse(save.Breed, out DogBreed parsed) ? parsed : DogBreed.Mutt;
            members.Add(new DogMember { Id = save.Id, Breed = breed, Name = save.Name, Owner = save.AtBase ? string.Empty : save.Owner, AtBase = save.AtBase, FedLeft = Math.Min(save.FedLeft, DogRules.KitchenMealSeconds), Health = Math.Clamp(save.Health, 1f, DogRules.MaxHealth), DownFor = save.DownFor >= 0f ? Math.Min(save.DownFor, DogRules.DownSeconds) : -1f, Command = save.AtBase ? DogCommand.Follow : DogCommandRules.Parse(save.Command) });
            adopted.Add(save.Id);
        }
    }
}
