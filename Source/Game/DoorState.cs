namespace Markwardt.ZombieSurvival;

/// <summary>One door between two zones: whether it is open or shut, its health and its barricades. Zombies must break a shut door to get through.</summary>
public sealed class DoorState
{
    public static readonly int MaxBarricade = 3;

    public DoorState(float baseHealth)
    {
        BaseHealth = baseHealth;
        Health = MaxHealth;
    }

    public float BaseHealth { get; }

    public bool Open { get; set; }

    public int Barricade { get; set; }

    public float Health { get; set; }

    public bool Broken => Health <= 0f;

    /// <summary>Gets whether anything can walk through without breaking the door first.</summary>
    public bool Passable => Open || Broken;

    public float MaxHealth => BaseHealth + (Barricade * 90f);

    /// <summary>Applies damage; returns true if the door just broke.</summary>
    public bool Hit(float damage)
    {
        if (Broken)
        {
            return false;
        }

        Health = Math.Max(0f, Health - damage);
        return Health <= 0f;
    }

    /// <summary>Adds a barricade level and some health.</summary>
    public bool AddBarricade()
    {
        if (Barricade >= MaxBarricade)
        {
            return false;
        }

        Barricade++;
        Health = Math.Min(MaxHealth, Math.Max(Health, 0f) + 90f);
        return true;
    }

    /// <summary>Takes a barricade level off an unbroken door and returns whether one was removed. The door loses the health the barricade added, so adding and removing one never mends a damaged door.</summary>
    public bool RemoveBarricade()
    {
        if (Barricade <= 0 || Broken)
        {
            return false;
        }

        Barricade--;
        Health = Math.Min(MaxHealth, Math.Max(1f, Health - 90f));
        return true;
    }

    /// <summary>Repairs a broken door to part health.</summary>
    public void Repair()
        => Health = Math.Max(Health, MaxHealth * 0.6f);

    /// <summary>Converts to the stored form.</summary>
    public DoorSave ToSave()
        => new() { Health = Health, Barricade = Barricade, Broken = Broken, Open = Open };

    /// <summary>Restores from the stored form.</summary>
    public void Load(DoorSave save)
    {
        Barricade = save.Barricade;
        Open = save.Open;
        Health = save.Broken ? 0f : Math.Min(save.Health, MaxHealth);
    }
}
