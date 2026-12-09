namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Sets the seconds of fuel left in the tank of the car of the local player, for scenarios.</summary>
    public void DebugSetFuel(float seconds)
    {
        fuelLeft = seconds;
        carFueled = true;
    }

    /// <summary>Gets the seconds of fuel left in the tank of the car of the local player.</summary>
    public float DebugFuel => fuelLeft;
}
