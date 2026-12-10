namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private void AddIndoorHazards()
    {
        foreach (IndoorHazard hazard in world.IndoorHazardsOf(Zone.Id))
        {
            IndoorHazardNode node = new(world, hazard);
            Entities.AddChild(node);
            Entities.AddChild(node.Front);
            Bind(node, hazard.Position.X, hazard.Position.Y);
            Bind(node.Front, hazard.Position.X, hazard.Position.Y);
        }
    }
}
