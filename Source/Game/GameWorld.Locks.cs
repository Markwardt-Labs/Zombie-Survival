namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private Dictionary<(int Zone, int Container), string>? keyPlacements;

    /// <summary>Gets which safe key lies in which ordinary container, planned from the seed so every machine agrees.</summary>
    public IReadOnlyDictionary<(int Zone, int Container), string> KeyPlacements => keyPlacements ??= KeyPlan.PlanAll(City, Seed);

    /// <summary>Returns how a container is shut.</summary>
    public LockKind LockOf(ZoneInfo zone, ContainerInfo container)
        => LockPlan.KindOf(Seed, zone.Id, container.Id, zone.District, container.Kind);

    /// <summary>Returns the unsearched container whose search window holds a point and that is nearest to it, or null.</summary>
    private ContainerInfo? UnsearchedContainerAt(ZoneInfo zone, Vector2 position)
    {
        ContainerInfo? best = null;
        float bestScore = float.MaxValue;
        foreach (ContainerInfo container in zone.Containers)
        {
            if (searchedSet.Contains(ContainerKey(zone.Id, container.Id)) || !PointSeen(zone.Id, container.UsePoint))
            {
                continue;
            }

            float score = ContainerReach.Score(container.UsePoint, position);
            if (ContainerReach.Reaches(container.UsePoint, zone.Props[container.PropIndex].Def.Width, position) && score < bestScore)
            {
                best = container;
                bestScore = score;
            }
        }

        return best;
    }

    /// <summary>Returns whether furniture that can still be searched stands at a point where a staircase also is, in which case the furniture comes first.</summary>
    private bool ContainerBlocksStairs(ZoneInfo zone, Vector2 position)
        => zone.IsRoom && ContainerReach.BeatsStairs(UnsearchedContainerAt(zone, position) != null, false);

    private Interaction? ContainerInteraction(ZoneInfo zone, Vector2 position)
    {
        ContainerInfo? chosen = UnsearchedContainerAt(zone, position);
        if (chosen == null)
        {
            return null;
        }

        LockKind kind = LockOf(zone, chosen);
        if (kind == LockKind.None && VendingRules.IsMachine(VendingRules.PropIdOf(zone, chosen)))
        {
            return new Interaction { Prompt = VendingRules.Prompt, Primary = () => BeginSmash(zone, chosen), Icon = ActionIcon.Smash, Anchor = ContainerAnchor(zone, chosen) };
        }

        if (kind == LockKind.None)
        {
            return new Interaction { Prompt = $"E  Search {chosen.Name}", Primary = () => BeginSearch(zone, chosen), Icon = ActionIcon.Search, Anchor = ContainerAnchor(zone, chosen) };
        }

        string keyId = kind == LockKind.Key ? LockPlan.KeyFor(Seed, zone.Id, chosen.Id) : string.Empty;
        ItemStack? held = Local.Bag.Equipped;
        LockMethod method = LockRules.MethodFor(kind, keyId, Local.Bag.CountOf, held?.Id);
        string prompt = LockRules.Prompt(kind, method, keyId, chosen.Name, held?.Def.Name);
        if (method == LockMethod.None)
        {
            return new Interaction { Prompt = prompt, Primary = () => PlaySound("click", Local.Position, Local.Zone, 0.6f), Icon = ActionIcon.Unlock, Anchor = ContainerAnchor(zone, chosen), IsRefused = true };
        }

        return new Interaction { Prompt = prompt, Primary = () => BeginHold(() => FinishLock(zone, chosen, kind, keyId, method), LockRules.SecondsWith(method, held?.Id), FieldUseLook.ForLock(method)), Icon = ActionIcons.ForLock(method), Anchor = ContainerAnchor(zone, chosen) };
    }

    private void FinishLock(ZoneInfo zone, ContainerInfo container, LockKind kind, string keyId, LockMethod method)
    {
        if (searchedSet.Contains(ContainerKey(zone.Id, container.Id)))
        {
            return;
        }

        switch (method)
        {
            case LockMethod.Key:
                if (!Local.Bag.Remove(LockRules.ConsumedBy(method, keyId, kind == LockKind.Pick)!, 1))
                {
                    return;
                }

                break;
            case LockMethod.Lockpick:
                if (GD.Randf() < LockRules.PickBreakChance)
                {
                    Local.Bag.Remove("lockpick", 1);
                    Local.Pulse(TellPulse.PickSnap);
                    PlayOwn("break", 0.6f);
                }

                break;
            case LockMethod.Force:
                string? forcing = Local.Bag.Equipped?.Id;
                if (forcing == "boltcutters")
                {
                    PlayOwn("cuttersnap", 0.8f);
                }

                if (Local.Bag.Wear(LockRules.WearWith(forcing)))
                {
                    PlayOwn("break", 0.8f);
                }

                break;
        }

        BagChanged();
        PlayOwn("unlock", 0.8f);
        GrantXp(SkillKind.Scavenging, SkillRules.SearchXp);
        if (IsHost)
        {
            HostSearch(Local.PeerId, zone.Id, container.Id);
        }
        else
        {
            RpcId(1, nameof(RpcSearch), zone.Id, container.Id);
        }
    }

    /// <summary>Gives a locked container the best of several loot rolls and puts a planned safe key into the container that holds it (host only).</summary>
    private List<(string Id, int Count)> LockLoot(ZoneInfo zone, ContainerInfo container, BuildingInfo building, SeededRandom random, List<(string Id, int Count)> loot)
    {
        if (LockOf(zone, container) != LockKind.None)
        {
            List<List<(string Id, int Count)>> rolls = [loot];
            for (int i = 1; i < LockRules.BetterRolls; i++)
            {
                rolls.Add(LootTable.Roll(random, container.Kind, building.Type, zone.District));
            }

            loot = LockRules.Best(rolls);
        }

        if (KeyPlacements.TryGetValue((zone.Id, container.Id), out string? keyId))
        {
            loot.Add((keyId, 1));
        }

        return loot;
    }
}
