namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float containerLookTimer;

    // Keeps the opened lids, padlocks, the safehouse cache and the moved hiding piece of the local zone in step with the searched set every machine shares: nothing extra is sent, a client reads the same set the host does.
    private void UpdateWorldObjects(float dt)
    {
        containerLookTimer -= dt;
        if (containerLookTimer > 0f || Local == null || !views.TryGetValue(Local.Zone, out ZoneView? view))
        {
            return;
        }

        containerLookTimer = 0.25f;
        view.RefreshContainers();
    }

    /// <summary>Shows the opened and locked looks of the containers of the zone of the local player at once.</summary>
    public void RefreshContainerLooks()
    {
        if (Local != null && views.TryGetValue(Local.Zone, out ZoneView? view))
        {
            view.RefreshContainers();
        }
    }
}
