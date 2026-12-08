namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what the kitchen garden projects of the ninth wave put into the base storage with every harvest.</summary>
public static class NinthGoods
{
    /// <summary>The eggs of the hen house for each harvest.</summary>
    public static readonly float HenEggs = 0.25f;

    /// <summary>The potatoes of the potato bed for each harvest.</summary>
    public static readonly float BedPotatoes = 0.2f;

    /// <summary>The flour of the bake oven for each harvest.</summary>
    public static readonly float OvenFlour = 0.15f;

    /// <summary>Returns the eggs the hen house lays in a harvest.</summary>
    public static float Eggs(bool henHouse)
        => henHouse ? HenEggs : 0f;

    /// <summary>Returns the potatoes the potato bed gives in a harvest.</summary>
    public static float Potatoes(bool bed)
        => bed ? BedPotatoes : 0f;

    /// <summary>Returns the flour the bake oven makes in a harvest.</summary>
    public static float Flour(bool oven)
        => oven ? OvenFlour : 0f;

    /// <summary>Returns whether the base has something that keeps food cold: a generator for the cold box, the cold larder or an engineer's rig.</summary>
    public static bool ColdKeeping(bool generator, bool larder, bool engineer)
        => generator || larder || SpecialistEffects.RigsColdBox(engineer);
}
