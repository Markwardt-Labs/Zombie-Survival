namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    // Lays the picture of the water over a piece that holds some. The piece's index is among the props of a room, or the street props of anything else.
    private void AddWater(int propIndex, Sprite2D piece)
    {
        if (world.WaterAt(Zone.Id, propIndex) is { } spot && piece.GetParent() is Node2D holder)
        {
            // Added right after the piece, so it draws on it and under whatever is added later.
            holder.AddChild(new WaterSpoutNode(world, spot, piece));
        }
    }
}
