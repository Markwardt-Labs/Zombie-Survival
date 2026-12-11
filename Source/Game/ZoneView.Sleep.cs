namespace Markwardt.ZombieSurvival;

/// <summary>What a zone view does while nobody looks at it: the decor it built stops processing, and an indoor, roof or tunnel view that holds nothing of the world but zombies may be dropped and built again on the next visit.</summary>
public sealed partial class ZoneView
{
    private readonly HashSet<Node> built = [];

    private readonly Dictionary<Node, ProcessModeEnum> asleep = [];

    /// <summary>Gets whether dropping this view loses nothing: every node under it is decor it built itself (which it would build again), a zombie, footprints, blood stains, forage plants, planter boxes or a lost pack (which can wait elsewhere), an ambient animal or the action marker.</summary>
    internal bool CanDrop
        => Zone.Kind is ZoneKind.Room or ZoneKind.Roof or ZoneKind.Tunnel
            && GetChildren().All(built.Contains)
            && Entities.GetChildren().All(n => built.Contains(n) || n is ZombieActor or FootprintTrail or BurstEffect or ForageNode or PlanterNode or LostPack or DarkEyes or ActionMarker or AmbientRat or AmbientCritter or LoopNode);

    /// <summary>Shows or hides the view; the decor of a hidden view does not process, so the rooms a player has walked through cost nothing per frame. Actors and effects the world added keep running.</summary>
    public void SetShown(bool shown)
    {
        Visible = shown;

        // The view's own step only moves what lives in a room somebody can see.
        SetProcess(shown);
        if (!shown)
        {
            ResetOcclusion();
        }

        if (shown)
        {
            ambient?.Arrive();
            foreach ((Node node, ProcessModeEnum mode) in asleep)
            {
                if (IsInstanceValid(node))
                {
                    node.ProcessMode = mode;
                }
            }

            asleep.Clear();
            return;
        }

        foreach (Node node in built)
        {
            if (IsInstanceValid(node) && node != Entities && node.ProcessMode != ProcessModeEnum.Disabled)
            {
                asleep[node] = node.ProcessMode;
                node.ProcessMode = ProcessModeEnum.Disabled;
            }
        }
    }

    // Called when the view has just been built, before the world adds anything of its own to it.
    private void RememberBuilt()
    {
        built.UnionWith(GetChildren());
        built.UnionWith(Entities.GetChildren());
    }
}
