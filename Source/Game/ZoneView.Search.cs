namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly Color searchedTint = new(0.62f, 0.6f, 0.68f);

    private Dictionary<StreetProp, ContainerInfo>? streetContainers;

    /// <summary>Names the node of a street prop that was just added to a chunk after its container and dims it once the container has been searched.</summary>
    private void TagStreetContainer(Node2D items, StreetProp prop)
    {
        streetContainers ??= Zone.Containers.ToDictionary(c => StreetContainers.PropOf(Zone, c), ReferenceEqualityComparer.Instance as IEqualityComparer<StreetProp>);
        if (!streetContainers.TryGetValue(prop, out ContainerInfo? container) || items.GetChild(items.GetChildCount() - 1) is not Node2D holder)
        {
            return;
        }

        holder.Name = $"sc{container.Id}";
        holder.Modulate = world.IsSearched(Zone.Id, container.Id) ? searchedTint : Colors.White;
    }

    /// <summary>Dims a searched container of a street or tunnel in every chunk that is built.</summary>
    public void RefreshStreetContainer(int containerId)
    {
        Color tint = world.IsSearched(Zone.Id, containerId) ? searchedTint : Colors.White;
        if (Zone.IsRoof && Entities.GetNodeOrNull<Node2D>($"sc{containerId}") is { } roofHolder)
        {
            roofHolder.Modulate = tint;
        }

        foreach (StreetChunk chunk in chunks.Values)
        {
            if (chunk.Items.GetNodeOrNull<Node2D>($"sc{containerId}") is { } holder)
            {
                holder.Modulate = tint;
            }
        }
    }
}
