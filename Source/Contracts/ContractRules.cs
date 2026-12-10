namespace Markwardt.ZombieSurvival;

/// <summary>The rules of reputation: levels, titles, perks and the better trader prices.</summary>
public static class ContractRules
{
    /// <summary>Gets how many jobs can be taken at once.</summary>
    public static readonly int MaxActive = 3;

    /// <summary>Returns how many pay crates stand at the board after some jobs were handed in: one for each, up to three.</summary>
    public static int PayoutCrates(int completed)
        => Math.Clamp(completed, 0, 3);

    /// <summary>Gets how many jobs the board lists a day.</summary>
    public static readonly int BoardSize = 3;

    /// <summary>Gets the reputation each level starts at; level one is the start.</summary>
    public static readonly int[] Thresholds = [0, 30, 80, 150, 240, 350, 480, 640, 830, 1050];

    /// <summary>Gets the title of each level.</summary>
    public static readonly string[] Titles = ["Drifter", "Errand Runner", "Courier", "Scavenger", "Fixer", "Trusted Hand", "Road Warden", "Pathfinder", "Veteran", "Legend of the Board"];

    /// <summary>Gets the share trader prices drop for every third level.</summary>
    public static readonly float DiscountPerStep = 0.05f;

    /// <summary>Gets the highest level.</summary>
    public static int MaxLevel => Thresholds.Length;

    /// <summary>Returns how many levels the titles list shows: the ones reached and the next.</summary>
    public static int ShownLevels(int level)
        => Math.Min(MaxLevel, Math.Max(1, level) + 1);

    /// <summary>Returns the older kind of job whose rules a kind plays by: the fifth round kinds Scout, Nest, Strip, Medevac and Chaperone reuse the survey, sweep, salvage, deliver and escort handling, and every older kind is its own.</summary>
    public static ContractKind Mechanic(ContractKind kind)
        => kind switch
        {
            ContractKind.Scout => ContractKind.Survey,
            ContractKind.Nest => ContractKind.Sweep,
            ContractKind.Strip => ContractKind.Salvage,
            ContractKind.Medevac => ContractKind.Deliver,
            ContractKind.Chaperone => ContractKind.Escort,
            ContractKind.Patrol => ContractKind.Survey,
            ContractKind.Bounty => ContractKind.Hunt,
            ContractKind.Resupply => ContractKind.Fetch,
            ContractKind.Stakeout => ContractKind.Hold,
            ContractKind.Cache => ContractKind.Recover,
            ContractKind.Canvass => ContractKind.Survey,
            ContractKind.Cull => ContractKind.Clear,
            ContractKind.Haul => ContractKind.Fetch,
            ContractKind.Vigil => ContractKind.Hold,
            ContractKind.Courier => ContractKind.Deliver,
            ContractKind.Reclaim => ContractKind.Recover,
            ContractKind.RationRun => ContractKind.Fetch,
            ContractKind.SupperRun => ContractKind.Deliver,
            ContractKind.PantryReclaim => ContractKind.Recover,
            ContractKind.QuietWatch => ContractKind.Hold,
            ContractKind.KitchenCanvass => ContractKind.Survey,
            ContractKind.SwarmBounty or ContractKind.GasBounty or ContractKind.PlateBounty => ContractKind.Hunt,
            _ => kind,
        };

    /// <summary>Returns whether a job of the kind is finished by handing items in from the bag (fetch and rush).</summary>
    public static bool CarriesItems(ContractKind kind)
        => Mechanic(kind) is ContractKind.Fetch or ContractKind.Rush;

    /// <summary>Returns whether the time of a taken job shows nowhere but the board: its kind has no marker standing at a site to redden as the time runs out.</summary>
    public static bool TimeOnlyOnBoard(Contract job)
        => job.Total > 0f && Mechanic(job.Kind) is not (ContractKind.Survey or ContractKind.Salvage or ContractKind.Recover or ContractKind.Hold);

    /// <summary>Returns the level of an amount of reputation.</summary>
    public static int LevelOf(int reputation)
    {
        int level = 1;
        for (int i = 1; i < Thresholds.Length; i++)
        {
            if (reputation >= Thresholds[i])
            {
                level = i + 1;
            }
        }

        return level;
    }

    /// <summary>Returns the title of a level.</summary>
    public static string TitleOf(int level)
        => Titles[Math.Clamp(level, 1, MaxLevel) - 1];

    /// <summary>Returns the reputation a level starts at.</summary>
    public static int StartOf(int level)
        => Thresholds[Math.Clamp(level, 1, MaxLevel) - 1];

    /// <summary>Returns the reputation of the next level, or the current amount at the top.</summary>
    public static int NextOf(int level)
        => level >= MaxLevel ? Thresholds[^1] : Thresholds[level];

    /// <summary>Returns how much cheaper traders are: 5 percent for every 3 levels.</summary>
    public static float TradeDiscount(int level)
        => (Math.Clamp(level, 1, MaxLevel) / 3) * DiscountPerStep;

    /// <summary>Returns how much more the jobs pay: 10 percent from level 5 and another 10 at level 10.</summary>
    public static float RewardBonus(int level)
        => (level >= 5 ? 0.1f : 0f) + (level >= MaxLevel ? 0.1f : 0f);

    /// <summary>Returns the text of the perk a level brings, or null when it brings none.</summary>
    public static string? PerkAt(int level)
        => level switch
        {
            3 or 6 or 9 => $"Traders ask {(level / 3) * 5} percent less in all",
            5 => "Jobs pay 10 percent more",
            10 => "Jobs pay 20 percent more in all",
            _ => null,
        };

    /// <summary>Returns the offers of a trader with every asked stack cut by a discount while the deal stays worth at least what is given. Counts are lowered one unit at a time, the dearest items first.</summary>
    public static List<TradeOffer> Discount(IEnumerable<TradeOffer> offers, int level)
    {
        float discount = TradeDiscount(level);
        List<TradeOffer> result = [];
        foreach (TradeOffer offer in offers)
        {
            if (discount <= 0f)
            {
                result.Add(offer);
                continue;
            }

            int given = ItemValues.Of(offer.Give.Item) * offer.Give.Count;
            int total = offer.Ask.Sum(a => ItemValues.Of(a.Item) * a.Count);
            int floor = Math.Max(given, (int)MathF.Ceiling(total * (1f - discount)));
            List<TradeStack> ask = offer.Ask.ToList();
            bool reduced = true;
            while (reduced)
            {
                reduced = false;
                foreach (int i in Enumerable.Range(0, ask.Count).OrderByDescending(i => ItemValues.Of(ask[i].Item)))
                {
                    int value = ItemValues.Of(ask[i].Item);
                    if (ask[i].Count > 1 && total - value >= floor)
                    {
                        ask[i] = ask[i] with { Count = ask[i].Count - 1 };
                        total -= value;
                        reduced = true;
                        break;
                    }
                }
            }

            result.Add(offer with { Ask = ask });
        }

        return result;
    }

    /// <summary>Returns a kept bag without the parcels lent for a delivery: as many of the item as it still holds, up to the number lent, from the last slot back.</summary>
    public static InventoryData WithoutParcels(InventoryData bag, string item, int count)
    {
        List<ItemStack?> slots = [.. bag.Slots];
        for (int i = slots.Count - 1; i >= 0 && count > 0; i--)
        {
            if (slots[i] is { } stack && stack.Id == item)
            {
                int taken = Math.Min(count, stack.Count);
                count -= taken;
                slots[i] = taken == stack.Count ? null : stack with { Count = stack.Count - taken };
            }
        }

        return bag with { Slots = slots };
    }
}
