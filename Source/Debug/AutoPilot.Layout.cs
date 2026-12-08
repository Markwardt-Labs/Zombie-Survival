namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Prints the size and minimum size of every scroll container and box under a node, to find what pushes a column wide.</summary>
    private static void DumpLayout(Node node, int depth = 0)
    {
        if (node is ScrollContainer or HBoxContainer or VBoxContainer or PanelContainer or MarginContainer)
        {
            Control control = (Control)node;
            GD.Print($"layout {new string(' ', depth)}{node.GetType().Name} {node.Name} size {control.Size} min {control.GetCombinedMinimumSize()}");
        }

        foreach (Node child in node.GetChildren())
        {
            DumpLayout(child, depth + 1);
        }
    }
}
