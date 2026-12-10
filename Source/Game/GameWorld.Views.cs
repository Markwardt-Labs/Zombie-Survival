namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>How many views of rooms, roofs and tunnels stay built beside the one the local player is in. Older ones are dropped, so a long game does not keep every room it ever visited.</summary>
    public static readonly int KeptViews = 24;

    private readonly Dictionary<int, int> viewsShownAt = [];

    // The zones whose view was dropped. Whatever the world puts into one of them while it is dropped waits in a hidden node, running as before, until the view is built again.
    private readonly HashSet<int> dropped = [];

    private readonly Dictionary<int, Node2D> waiting = [];

    private int viewStamp;

    private void DropFarViews(int zone)
    {
        viewsShownAt[zone] = ++viewStamp;
        List<ZoneView> old = [.. views.Values.Where(v => v.Zone.Id != zone && v.Zone.Kind is ZoneKind.Room or ZoneKind.Roof or ZoneKind.Tunnel && !PlayersInZone(v.Zone.Id).Any())];
        int over = old.Count - KeptViews;
        if (over <= 0)
        {
            return;
        }

        foreach (ZoneView view in old.OrderBy(v => viewsShownAt.GetValueOrDefault(v.Zone.Id)))
        {
            if (over <= 0)
            {
                break;
            }

            if (view.CanDrop)
            {
                DropView(view);
                over--;
            }
        }
    }

    private void DropView(ZoneView view)
    {
        if (marker.GetParent() == view.Entities)
        {
            view.Entities.RemoveChild(marker);
        }

        dropped.Add(view.Zone.Id);
        List<Node> kept = [.. view.Entities.GetChildren().Where(n => n is ZombieActor or FootprintTrail or BurstEffect or ForageNode or PlanterNode or LostPack)];
        foreach (Node node in kept)
        {
            view.Entities.RemoveChild(node);
            Waiting(view.Zone.Id).AddChild(node);
        }

        views.Remove(view.Zone.Id);
        view.QueueFree();
    }

    private Node2D Waiting(int zone)
    {
        if (!waiting.TryGetValue(zone, out Node2D? holder))
        {
            holder = new Node2D { Visible = false, YSortEnabled = true };
            AddChild(holder);
            waiting[zone] = holder;
        }

        return holder;
    }

    private void BringBackWaiting(ZoneView view)
    {
        dropped.Remove(view.Zone.Id);
        if (!waiting.Remove(view.Zone.Id, out Node2D? holder))
        {
            return;
        }

        foreach (Node child in holder.GetChildren())
        {
            holder.RemoveChild(child);
            view.Entities.AddChild(child);
        }

        holder.QueueFree();
    }
}
