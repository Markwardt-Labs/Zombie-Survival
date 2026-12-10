namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what a figure wears for its numbers (<see cref="FigureKit"/>): bag gear, skill perks, researched serum and the work clothes of a survivor.</summary>
public static class FigureKitRules
{
    /// <summary>The skill level at which the first mark of a skill appears, with its first perk.</summary>
    public static readonly int MarkLevel = 3;

    /// <summary>The level at which the second mark of a skill appears, with its third perk.</summary>
    public static readonly int MasteryLevel = 8;

    private static readonly (string Item, FigureKit Kit)[] gear =
    [
        ("workgloves", FigureKit.Gloves),
        ("boots", FigureKit.Boots),
        ("feltsocks", FigureKit.FeltSocks),
        ("waders", FigureKit.Waders),
        ("medbag", FigureKit.MedBag),
        ("toolroll", FigureKit.ToolRoll),
        ("whetstone", FigureKit.Whetstone),
        ("gripwrap", FigureKit.GripWrap),
        ("cookpot", FigureKit.CookPot),
        ("campstove", FigureKit.CampStove),
        ("recipecards", FigureKit.RecipeCards),
    ];

    private static readonly (SkillKind Skill, FigureKit Mark, FigureKit Mastery)[] skills =
    [
        (SkillKind.Melee, FigureKit.Bracer, FigureKit.SteelBracer),
        (SkillKind.Scavenging, FigureKit.Pouch, FigureKit.BigPouch),
        (SkillKind.Stealth, FigureKit.Footwraps, FigureKit.Cowl),
        (SkillKind.Medicine, FigureKit.Bandages, FigureKit.CrossBand),
        (SkillKind.Crafting, FigureKit.ToolBelt, FigureKit.Apron),
        (SkillKind.Marksmanship, FigureKit.Bandolier, FigureKit.CrossBandolier),
        (SkillKind.Mechanics, FigureKit.WireCoil, FigureKit.Goggles),
    ];

    /// <summary>Returns what the bag shows on its carrier; the hand warmers only come out in a cold snap.</summary>
    public static FigureKit Gear(Func<string, int> have, bool cold)
    {
        FigureKit kit = cold && have("handwarmers") > 0 ? FigureKit.Warmers : FigureKit.None;
        foreach ((string item, FigureKit piece) in gear)
        {
            if (have(item) > 0)
            {
                kit |= piece;
            }
        }

        return kit;
    }

    /// <summary>Returns the marks of the skills at their levels: one from the first mark level, a second from the mastery level and the master's sash at the highest level.</summary>
    /// <summary>The stage of wear from which a worn armor piece shows on the figure as battered.</summary>
    public static readonly int BatteredStage = 2;

    /// <summary>Returns whether any worn armor piece is cracked badly enough to show on the figure.</summary>
    public static FigureKit Armor(IEnumerable<ItemStack?> worn)
        => worn.Any(piece => piece != null && FigureTellRules.WearStage(piece.Durability / (float)Math.Max(1, ArmorRules.StartDurability(piece.Id))) >= BatteredStage) ? FigureKit.Battered : FigureKit.None;

    public static FigureKit Skills(Func<SkillKind, int> level)
    {
        FigureKit kit = FigureKit.None;
        foreach ((SkillKind skill, FigureKit mark, FigureKit mastery) in skills)
        {
            int at = level(skill);
            if (at >= MarkLevel)
            {
                kit |= mark;
            }

            if (at >= MasteryLevel)
            {
                kit |= mastery;
            }

            if (at >= SkillRules.MaxLevel)
            {
                kit |= FigureKit.Master;
            }
        }

        return kit;
    }

    /// <summary>Returns the serum stage for the number of researched powers: none, a plaster where the needle went, dark veins on the neck and, with most of the powers, veins up the face and on the hands.</summary>
    public static int SerumStage(int powers)
        => powers <= 0 ? 0 : powers <= 2 ? 1 : powers <= 5 ? 2 : 3;

    /// <summary>Returns the kit bits of a serum stage.</summary>
    public static FigureKit Serum(int powers)
    {
        int stage = SerumStage(powers);
        return ((stage & 1) != 0 ? FigureKit.Serum1 : FigureKit.None) | ((stage & 2) != 0 ? FigureKit.Serum2 : FigureKit.None);
    }

    /// <summary>Returns the serum stage a kit carries.</summary>
    public static int SerumOf(FigureKit kit)
        => ((kit & FigureKit.Serum1) != 0 ? 1 : 0) | ((kit & FigureKit.Serum2) != 0 ? 2 : 0);

    /// <summary>Returns whether a survivor does double work now: the trade matches the job, or a soldier walks in a party.</summary>
    public static bool Skilled(SurvivorTrade trade, SurvivorRole role)
        => SurvivorRoster.Matches(trade, role) || (role == SurvivorRole.Party && PartyRules.GuardValue(trade) > 1f);

    /// <summary>Returns how a recruit looks at work: one whose trade matches the job wears the clothes of that trade, and a loyal one has a gold neckerchief. Specialists keep their own look.</summary>
    public static SurvivorLook AtWork(SurvivorLook look, SurvivorMember member, bool loyal)
    {
        if (member.Specialist != null)
        {
            return look;
        }

        if (loyal)
        {
            look = look with { Kit = look.Kit | FigureKit.Kerchief };
        }

        if (!Skilled(member.Trade, member.Role))
        {
            return look;
        }

        return member.Role switch
        {
            SurvivorRole.Farmer => look with { Accessory = 7, Headwear = 0, Vest = 13 },
            SurvivorRole.Medic => look with { Accessory = 15, Headwear = 0, Vest = 34 },
            SurvivorRole.Engineer => look with { Accessory = 1, Headwear = 0, Vest = 29 },
            SurvivorRole.Crafter => look with { Accessory = 14, Headwear = 0, Vest = 14 },
            SurvivorRole.Outpost => look with { Accessory = 9, Headwear = 0, Vest = 22 },
            _ => look with { Helmet = 15, Vest = 4 },
        };
    }
}
