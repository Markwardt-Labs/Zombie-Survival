namespace Markwardt.ZombieSurvival;

/// <summary>An interior wall between two rooms with a doorway gap, in floor depth coordinates.</summary>
public sealed record PartitionInfo
{
    public required float X { get; init; }

    public required float GapStart { get; init; }

    public required float GapEnd { get; init; }
}

/// <summary>Helpers for partitions.</summary>
public static class PartitionExtensions
{
    extension(PartitionInfo partition)
    {
        /// <summary>Returns a stable texture seed for the partition at an index.</summary>
        public int Seed(int index)
            => (index * 7919) + (int)partition.X;
    }
}
