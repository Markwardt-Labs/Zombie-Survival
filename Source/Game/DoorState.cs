namespace Markwardt.ZombieSurvival;

/// <summary>One door between two zones: whether it is open or shut, its health and its barricades. Zombies must break a shut door to get through.</summary>
public sealed class DoorState
{
    public static readonly int MaxBarricade = 3;

    /// <summary>The health that furniture pushed against a door adds, more than two barricades.</summary>
    public static readonly float BraceHealth = 220f;

    public DoorState(float baseHealth)
    {
        BaseHealth = baseHealth;
        Health = MaxHealth;
    }

    public float BaseHealth { get; }

    public bool Open { get; set; }

    public int Barricade { get; set; }

    public float Health { get; set; }

    /// <summary>Gets or sets the index of the prop of the room that is pushed against the door, or minus one.</summary>
    public int BraceProp { get; set; } = -1;

    /// <summary>Gets or sets the side of the door the brace stands on, as minus one or one.</summary>
    public int BraceSide { get; set; }

    /// <summary>Gets or sets the index of a prop that was pushed against the door and smashed when the door broke, or minus one.</summary>
    public int WreckedProp { get; set; } = -1;

    /// <summary>Gets or sets the clock time in seconds of the last blow on the door, which is not saved: it drives the arms that reach through the planks, on every machine.</summary>
    public double PressedAt { get; set; } = -1000.0;

    /// <summary>Gets how many blows the door took since the dead began pressing at it.</summary>
    public int Presses { get; private set; }

    /// <summary>Notes a blow on the door at a clock time: a new press starts counting again once the last one is long past.</summary>
    public void Press(double now)
    {
        Presses = now - PressedAt > BarricadeArmRules.Hold ? 1 : Presses + 1;
        PressedAt = now;
    }

    /// <summary>Gets whether a heavy piece of furniture is pushed against the door.</summary>
    public bool Braced => BraceProp >= 0;

    public bool Broken => Health <= 0f;

    /// <summary>Gets whether anything can walk through without breaking the door first.</summary>
    public bool Passable => Open || Broken;

    public float MaxHealth => BaseHealth + (Barricade * 90f) + (Braced ? BraceHealth : 0f);

    /// <summary>Applies damage; returns true if the door just broke.</summary>
    public bool Hit(float damage)
    {
        if (Broken)
        {
            return false;
        }

        Health = Math.Max(0f, Health - damage);
        if (Health <= 0f && Braced)
        {
            WreckedProp = BraceProp;
            BraceProp = -1;
            BraceSide = 0;
        }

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

    /// <summary>Pushes a piece of furniture against the door, which shuts it and adds health.</summary>
    public bool AddBrace(int prop, int side)
    {
        if (Braced || Broken)
        {
            return false;
        }

        BraceProp = prop;
        BraceSide = side;
        Open = false;
        Health = Math.Min(MaxHealth, Health + BraceHealth);
        return true;
    }

    /// <summary>Pulls the furniture away again. The door loses the health the brace added, so it cannot mend a damaged door.</summary>
    public bool RemoveBrace()
    {
        if (!Braced)
        {
            return false;
        }

        BraceProp = -1;
        BraceSide = 0;
        Health = Math.Min(MaxHealth, Math.Max(1f, Health - BraceHealth));
        return true;
    }

    /// <summary>Repairs a broken door to part health.</summary>
    public void Repair()
        => Health = Math.Max(Health, MaxHealth * 0.6f);

    /// <summary>Converts to the stored form.</summary>
    public DoorSave ToSave()
        => new() { Health = Health, Barricade = Barricade, Broken = Broken, Open = Open, BraceProp = BraceProp, BraceSide = BraceSide, WreckedProp = WreckedProp };

    /// <summary>Restores from the stored form.</summary>
    public void Load(DoorSave save)
    {
        Barricade = save.Barricade;
        Open = save.Open;
        BraceProp = save.BraceProp;
        BraceSide = save.BraceSide;
        WreckedProp = save.WreckedProp;
        Health = save.Broken ? 0f : Math.Min(save.Health, MaxHealth);
    }
}
