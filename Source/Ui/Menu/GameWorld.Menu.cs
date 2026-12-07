namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets the day number shown in the menu: the first day is 1 and a new one starts at each dawn.</summary>
    public int DayNumber => Progress.Nights + 1;
}
