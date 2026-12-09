namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    // Making something is work: the maker bends to it with the tool of the station, the station breathes steam or throws sparks, and the finished piece then lies out on the station for a few seconds.
    private void ShowCrafted(Recipe recipe)
    {
        CrewTool tool = CraftWork.ToolFor(recipe.Station, recipe.Engineers);
        Local.StartWork(tool, CraftWork.WorkSeconds);
        if (recipe.Station != null && views.TryGetValue(Local.Zone, out ZoneView? view))
        {
            view.ShowMade(recipe.Station, recipe.Output, tool);
        }
    }
}
