namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Arms a scuffle between two survivors of the roster for the next early morning, for automated runs.</summary>
    public void DebugScuffle(int a, int b)
    {
        scuffleOverride = (a, b);
        ArmScuffle();
        crewTimer = 0f;
        crewSignature = 0;
    }

    /// <summary>Makes a survivor miss this many meals, for automated runs.</summary>
    public void DebugMissed(int id, int missed)
    {
        if (Survivors.Find(id) is { } member)
        {
            member.Missed = missed;
            crewTimer = 0f;
            crewSignature = 0;
        }
    }

    /// <summary>Removes a survivor from the roster as if they left or were sent off, for automated runs.</summary>
    public void DebugDismiss(int id)
    {
        Survivors.Remove(id);
        BroadcastSurvivors();
        crewTimer = 0f;
    }

    /// <summary>Counts the survivors walking out of the base now, for automated runs.</summary>
    public int DebugDeparting
        => EntityParent(Local.Zone).GetChildren().OfType<CrewActor>().Count(c => c.Departing);

    /// <summary>Puts a worn bat in the hand of the local player and gives the scrap, sheet and tape for a repair and a mod, for automated runs.</summary>
    public void DebugBenchGear()
    {
        Local.Bag.Add("bat", 1);
        Local.Bag.Add("scrap", 4);
        Local.Bag.Add("sheet", 2);
        Local.Bag.Add("tape", 4);
        int slot = Array.FindIndex(Local.Bag.Slots, s => s != null && s.Id == "bat");
        Local.Bag.Equip(slot);
        Local.Bag.Slots[slot] = Local.Bag.Slots[slot]! with { Durability = 5 };
        BagChanged();
    }

    /// <summary>Repairs the held weapon at the bench as the player does, for automated runs.</summary>
    public void DebugRepairHeld()
        => RepairWeapon();

    /// <summary>Starves every dog so each asks for a meal from the stash at once, for automated runs.</summary>
    public void DebugStarveDogs()
    {
        foreach (DogMember dog in Dogs.Members)
        {
            dog.FedLeft = 0.5f;
        }
    }

    /// <summary>Sends up to a count of the recruited regulars out with the local player as their party, for automated runs.</summary>
    public int DebugPartyFromCrew(int count)
    {
        int joined = 0;
        foreach (SurvivorMember member in Survivors.Members.Where(m => m.Role != SurvivorRole.Party && m.Specialist == null).Take(count).ToList())
        {
            if (Survivors.TrySetRole(member.Id, SurvivorRole.Party, -1, Local.DisplayName))
            {
                joined++;
            }
        }

        BroadcastSurvivors();
        SyncPartyActors();
        return joined;
    }

    /// <summary>Takes the first dog on the roster along with the local player, so its figure walks beside them, for automated runs.</summary>
    public void DebugDogTakeAlong()
    {
        foreach (DogMember dog in Dogs.Members.ToList())
        {
            if (Dogs.TakeAlong(dog.Id, Local.DisplayName))
            {
                break;
            }
        }

        SyncDogActors();
        BroadcastDogs();
    }

    /// <summary>Returns whether a dog figure sits at its bowl, for automated runs.</summary>
    public bool DebugDogEating(int id)
        => dogActors.TryGetValue(id, out DogActor? dog) && dog.Eating;

    /// <summary>Gives the party members of the local player the order to hold or follow, for automated runs.</summary>
    public void DebugPartyHold(bool hold)
    {
        SetPartyHold(hold);
    }

    /// <summary>Uses the first item of an id in the bag as the player does, for automated runs.</summary>
    public void DebugUseItem(string id)
        => UseSlot(Array.FindIndex(Local.Bag.Slots, s => s != null && s.Id == id));

    /// <summary>Returns the zone a dog figure stands in, for automated runs.</summary>
    public int DebugDogZone(int id)
        => dogActors.TryGetValue(id, out DogActor? dog) ? dog.Zone : 0;
}
