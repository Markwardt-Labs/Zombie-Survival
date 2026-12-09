namespace Markwardt.ZombieSurvival;

/// <summary>Pure rules of how making something at a base station looks: which tool the maker works with, how long the work takes, how long the finished piece lies out on the station and what the station shows meanwhile. Cosmetic only.</summary>
public static class CraftWork
{
    /// <summary>The seconds the maker works before the piece is done.</summary>
    public static readonly float WorkSeconds = 0.9f;

    /// <summary>The seconds a finished piece lies on its station before it is put away.</summary>
    public static readonly float LaidSeconds = 7f;

    /// <summary>Returns the tool the maker works with at a station: a ladle at the kitchen, a flask at the purifier and laboratory, a roll of cloth at the loom, a wrench for the radio and for work an engineer must do, a hammer everywhere else.</summary>
    public static CrewTool ToolFor(string? station, int engineers)
    {
        if (station == BaseProjects.Kitchen || station == BaseProjects.BakeOven || station == BaseProjects.Smokehouse)
        {
            return CrewTool.Ladle;
        }

        if (station == BaseProjects.Purifier || station == BaseProjects.Laboratory)
        {
            return CrewTool.Flask;
        }

        if (station == BaseProjects.Loom)
        {
            return CrewTool.Bandage;
        }

        if (station == BaseProjects.RadioRoom)
        {
            return CrewTool.Wrench;
        }

        return engineers > 0 ? CrewTool.Wrench : CrewTool.Hammer;
    }

    /// <summary>Returns whether the station breathes steam while the work goes on: cooking and distilling, not hammering.</summary>
    public static bool Steams(CrewTool tool)
        => tool is CrewTool.Ladle or CrewTool.Flask;

    /// <summary>Returns where on a station of a size the finished piece lies, from the top left of its sprite: on the bench top, a little in from the left.</summary>
    public static (float X, float Y) LaidAt(int width, int height)
        => (width * 0.32f, height * 0.62f);
}
