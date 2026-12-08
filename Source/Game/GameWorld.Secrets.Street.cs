namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Returns whether a container of a zone has been searched.</summary>
    public bool IsSearched(int zone, int container)
        => searchedSet.Contains(ContainerKey(zone, container));

    private Interaction? StreetSearchInteraction(ZoneInfo zone, Vector2 position)
    {
        if (!zone.HasStreetProps || zone.Containers.Count == 0)
        {
            return null;
        }

        ContainerInfo? chosen = null;
        float bestScore = float.MaxValue;
        foreach (ContainerInfo container in zone.Containers)
        {
            float score = ContainerReach.Score(container.UsePoint, position);
            if (!IsSearched(zone.Id, container.Id) && StreetContainers.Reaches(zone, container, position) && score < bestScore)
            {
                chosen = container;
                bestScore = score;
            }
        }

        if (chosen == null)
        {
            return null;
        }

        ContainerInfo target = chosen;
        LockKind kind = LockOf(zone, target);
        if (kind == LockKind.None)
        {
            return new Interaction { Prompt = StreetContainers.Prompt(zone, target), Primary = () => BeginStreetSearch(zone, target), Icon = ActionIcon.Search, Anchor = ContainerAnchor(zone, target) };
        }

        ItemStack? held = Local.Bag.Equipped;
        LockMethod method = LockRules.MethodFor(kind, string.Empty, Local.Bag.CountOf, held?.Id);
        string prompt = LockRules.Prompt(kind, method, string.Empty, target.Name, held?.Def.Name);
        if (method == LockMethod.None)
        {
            return new Interaction { Prompt = prompt, Primary = () => PlaySound("click", Local.Position, Local.Zone, 0.6f), Icon = ActionIcon.Unlock, Anchor = ContainerAnchor(zone, target), IsRefused = true };
        }

        return new Interaction { Prompt = prompt, Primary = () => BeginHold(() => FinishLock(zone, target, kind, string.Empty, method), LockRules.SecondsOf(method)), Icon = ActionIcons.ForLock(method), Anchor = ContainerAnchor(zone, target) };
    }

    private void BeginStreetSearch(ZoneInfo zone, ContainerInfo container)
    {
        float seconds = StreetContainers.Seconds(zone, container) * Campaign.SearchMultiplier * SkillRules.SearchTime(Skills.Level(SkillKind.Scavenging));
        BeginHold(() => FinishStreetSearch(zone, container), seconds);
    }

    private void FinishStreetSearch(ZoneInfo zone, ContainerInfo container)
    {
        if (IsSearched(zone.Id, container.Id))
        {
            return;
        }

        if (container.Kind == ContainerKind.Vending)
        {
            PlaySound("break", Local.Position, Local.Zone, 0.8f);
        }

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

    /// <summary>Rolls and hands out the loot of a container of a street or tunnel on the host. A street container holds less than furniture and a locked one still gives the best of several rolls.</summary>
    private void HostStreetSearch(int peer, ZoneInfo zone, int containerId)
    {
        if (!zone.HasStreetProps || containerId < 0 || containerId >= zone.Containers.Count || !searchedSet.Add(ContainerKey(zone.Id, containerId)))
        {
            return;
        }

        ContainerInfo container = zone.Containers[containerId];
        SeededRandom random = SeededRandom.From(Seed, 500 + zone.Id, containerId);
        List<(string Id, int Count)> loot = LootTable.Roll(random, container.Kind, BuildingType.Manor, zone.District);
        if (LockOf(zone, container) != LockKind.None)
        {
            List<List<(string Id, int Count)>> rolls = [loot];
            for (int i = 1; i < LockRules.BetterRolls; i++)
            {
                rolls.Add(LootTable.Roll(random, container.Kind, BuildingType.Manor, zone.District));
            }

            loot = LockRules.Best(rolls);
        }

        SkillRules.ImproveLoot(loot, SkillsOf(peer).Level(SkillKind.Scavenging), random, () => LootTable.Roll(random, container.Kind, BuildingType.Manor, zone.District)[0]);
        loot = Difficulty.Loot(loot, random);
        BroadcastSearched(zone.Id, containerId);
        SendLoot(peer, loot);
    }

    private void SendLoot(int peer, List<(string Id, int Count)> loot)
    {
        string json = JsonSerializer.Serialize(loot.Select(l => new[] { l.Id, l.Count.ToString(System.Globalization.CultureInfo.InvariantCulture) }).ToList());
        if (peer == Multiplayer.GetUniqueId())
        {
            GrantLoot(json);
        }
        else
        {
            RpcId(peer, nameof(RpcLoot), json);
        }
    }

    private void RefreshSearchedLook(int zoneId, int containerId)
    {
        if (views.TryGetValue(zoneId, out ZoneView? view))
        {
            view.RefreshStreetContainer(containerId);
        }
    }
}
