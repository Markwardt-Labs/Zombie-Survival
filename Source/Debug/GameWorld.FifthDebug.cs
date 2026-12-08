namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets how many contract markers stand in the local zone, for automated runs.</summary>
    public int DebugContractMarkers => contractNodes.Count(IsInstanceValid);

    /// <summary>Puts a job of a kind on the board, even when the day's plan would not have offered it, and returns it, for automated runs. Medevac and Chaperone borrow the first building of the city as their place.</summary>
    public Contract? DebugOffer(ContractKind kind)
    {
        int place = City.Buildings.FindIndex(b => !b.IsManor && b.Rooms.Count > 0 && b.Id != Campaign.Base);
        ContractContext context = ContractContextNow(Math.Max(0, Contracts.Day)) with { Group = Math.Max(3, ZombieGroup), Outposts = [place], Destinations = [place] };
        if (!ContractPlan.Available(context).Contains(kind))
        {
            return null;
        }

        Contract job = ContractPlan.Create(kind, context, SeededRandom.From(Seed, 5151, (int)kind));
        Contracts.NewBoard(Math.Max(0, Contracts.Day), [.. Contracts.Offers.Select(o => o.Copy()), job]);
        BroadcastContracts();
        return Contracts.Offers.Last();
    }

    /// <summary>Describes a dog for automated runs: its command, where it is and what it does.</summary>
    public string DebugDogState(int id)
        => Dogs.Find(id) is { } member && dogActors.TryGetValue(id, out DogActor? dog) ? $"{member.Name} command={member.Command} zone={dog.Zone} at=({dog.Position.X:0},{dog.Position.Y:0}) clip={dog.Clip} sniffing={dog.Sniffing}" : "none";

    /// <summary>Returns the position of a dog figure, or null, for automated runs.</summary>
    public Vector2? DebugDogPosition(int id)
        => dogActors.TryGetValue(id, out DogActor? dog) ? dog.Position : null;

    /// <summary>Gets the command of a dog, for automated runs.</summary>
    public DogCommand? DebugDogCommand(int id)
        => Dogs.Find(id)?.Command;

    /// <summary>Gives a dog a command as its owner would, for automated runs.</summary>
    public void DebugTellDog(int id, DogCommand command)
        => SendDogAction("command", id, command.ToString());

    /// <summary>Moves a dog figure to a spot of its zone at once, for automated runs.</summary>
    public void DebugMoveDog(int id, Vector2 position)
    {
        if (dogActors.TryGetValue(id, out DogActor? dog))
        {
            dog.Teleport(dog.Zone, position);
        }
    }

    /// <summary>Stops a far off bell or generator at once, for automated runs.</summary>
    public void DebugEndBeacon()
        => beaconLeft = 0f;

    /// <summary>Returns the health of the zombies of the local zone summed, for automated runs.</summary>
    public float DebugZombieHealth()
        => Zombies.Values.Where(z => z.Alive && z.Zone == Local.Zone).Sum(z => z.Health);
}
