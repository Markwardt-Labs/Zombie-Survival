namespace Markwardt.ZombieSurvival;

public static partial class LootTable
{
    /// <summary>Returns the exact average number of each item one search of a container gives, notes left out, worked out from the same weights, roll counts and stack sizes as <see cref="Roll"/> with no random draw, so it does not depend on the order of the table.</summary>
    public static Dictionary<string, float> Expected(ContainerKind kind, BuildingType building, District district = District.Suburbs)
    {
        (string Id, float Weight)[] table = Table(kind);
        List<(string Id, float Weight)> weighted = Weighted(table, DistrictExtras(district, kind, table), building);
        float rolls = 1f + DoubleRollChance(kind) + (kind is ContainerKind.Safe or ContainerKind.Trunk ? 0.5f : 0f);
        float total = weighted.Sum(w => w.Weight);
        Dictionary<string, float> result = [];
        foreach ((string id, float weight) in weighted)
        {
            ItemDef def = ItemCatalog.Get(id);
            float mean = 0f;
            int cap = def.MaxStack > 1 ? StackCap(def) : 1;
            for (int count = 1; count <= cap; count++)
            {
                mean += def.Kind == ItemKind.Material && kind != ContainerKind.Crate ? Math.Max(1, count / 2) : count;
            }

            result[id] = result.GetValueOrDefault(id) + (rolls * weight / total * mean / cap);
        }

        return result;
    }

    /// <summary>Returns the exact average number of each item per roll of <see cref="Event"/> for a district, counting a stack that fills up at its largest size.</summary>
    public static Dictionary<string, float> ExpectedEvent(District district, int rolls)
    {
        List<(string Id, float Weight)> pool = [.. DistrictPool(district), .. general];
        float total = pool.Sum(p => p.Weight);
        Dictionary<string, float> result = [];
        foreach (IGrouping<string, (string Id, float Weight)> item in pool.GroupBy(p => p.Id))
        {
            ItemDef def = ItemCatalog.Get(item.Key);
            float chance = item.Sum(p => p.Weight) / total;
            if (def.MaxStack <= 1)
            {
                result[item.Key] = rolls * chance;
                continue;
            }

            int low = Math.Min(2, def.MaxStack);
            int high = Math.Min(def.MaxStack, 6);
            float[] sums = new float[def.MaxStack + 1];
            sums[0] = 1f;
            double expected = 0d;
            for (int k = 1; k <= rolls; k++)
            {
                float[] next = new float[def.MaxStack + 1];
                for (int have = 0; have < sums.Length; have++)
                {
                    for (int count = low; count <= high; count++)
                    {
                        next[Math.Min(def.MaxStack, have + count)] += sums[have] / (high - low + 1);
                    }
                }

                sums = next;
                double hits = Binomial(rolls, k) * Math.Pow(chance, k) * Math.Pow(1d - chance, rolls - k);
                double mean = 0d;
                for (int have = 0; have < sums.Length; have++)
                {
                    mean += have * sums[have];
                }

                expected += hits * mean;
            }

            result[item.Key] = (float)expected;
        }

        return result.ToDictionary(p => p.Key, p => p.Value / rolls);
    }

    private static double Binomial(int n, int k)
    {
        double value = 1d;
        for (int i = 1; i <= k; i++)
        {
            value = value * (n - k + i) / i;
        }

        return value;
    }
}
