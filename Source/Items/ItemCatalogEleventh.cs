namespace Markwardt.ZombieSurvival;

/// <summary>The eleventh wave of goods: six pantry foods, three small medicines, four sewing and craft scraps (kept as small finds for barter, since no recipe uses them), eight keepsakes, three pieces of small clothing and a spoon. They bring no new rule: the foods and medicines heal like their kind and the rest are kept and traded. Each takes its loot weight from an older minor entry of the same kind in the same table (<see cref="LootTable"/>), so a container's total weight and the economy stay as they were.</summary>
public static class ItemCatalogEleventh
{
    /// <summary>The ids of the foods of this wave.</summary>
    public static readonly string[] FoodIds = ["honeycomb", "driedapples", "pickledeggs", "hardcandy", "sardines", "almonds"];

    /// <summary>The ids of the medicines of this wave.</summary>
    public static readonly string[] MedicineIds = ["eyewash", "lipsalve", "mintoil"];

    /// <summary>The ids of the craft scraps of this wave, kept and traded rather than used.</summary>
    public static readonly string[] MaterialIds = ["twinespool", "beeswax", "buttons", "ribbon"];

    /// <summary>The ids of the keepsakes, trade goods and small clothes of this wave, kept and traded rather than used.</summary>
    public static readonly string[] KeepsakeIds = ["pocketwatch", "harmonica", "playingcards", "marbles", "thimble", "mailkey", "carfob", "keyring", "woolmittens", "leathergloves", "neckerchief", "silverspoon"];

    /// <summary>The ids of every item of this wave.</summary>
    public static readonly string[] Ids = [.. FoodIds, .. MedicineIds, .. MaterialIds, .. KeepsakeIds];

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "honeycomb", Name = "Honeycomb", Kind = ItemKind.Food, MaxStack = 4, Description = "A wax frame of capped honey, wrapped in waxed paper. Restores 6 health and a lot of stamina.", Heal = 6, Stamina = 22 },
        new() { Id = "driedapples", Name = "Dried Apples", Kind = ItemKind.Food, MaxStack = 6, Description = "Leathery rings of apple on a string. Restores 5 health and some stamina.", Heal = 5, Stamina = 12 },
        new() { Id = "pickledeggs", Name = "Pickled Eggs", Kind = ItemKind.Food, MaxStack = 5, Description = "A jar of eggs gone pale in vinegar. Restores 8 health and a little stamina.", Heal = 8, Stamina = 8 },
        new() { Id = "hardcandy", Name = "Hard Candy", Kind = ItemKind.Food, MaxStack = 10, Description = "A twist of boiled sweets. Barely food, but a lot of breath. Restores 2 health and a lot of stamina.", Heal = 2, Stamina = 18 },
        new() { Id = "sardines", Name = "Tinned Sardines", Kind = ItemKind.Food, MaxStack = 5, Description = "Oily fish in a key-opened tin. Restores 9 health and a little stamina.", Heal = 9, Stamina = 6 },
        new() { Id = "almonds", Name = "Salted Almonds", Kind = ItemKind.Food, MaxStack = 6, Description = "A paper bag of roasted nuts. Restores 5 health and some stamina.", Heal = 5, Stamina = 14 },
        new() { Id = "eyewash", Name = "Eyewash Bottle", Kind = ItemKind.Medicine, MaxStack = 4, Description = "A squeeze bottle of sterile saline. Restores 6 health and a little stamina.", Heal = 6, Stamina = 4 },
        new() { Id = "lipsalve", Name = "Lip Salve", Kind = ItemKind.Medicine, MaxStack = 6, Description = "A tin of waxy balm for cracked skin. Restores 4 health.", Heal = 4, Stamina = 2 },
        new() { Id = "mintoil", Name = "Mint Oil", Kind = ItemKind.Medicine, MaxStack = 4, Description = "A brown dropper bottle that clears the head. Restores 5 health and some stamina.", Heal = 5, Stamina = 10 },
        new() { Id = "twinespool", Name = "Spool of Twine", Kind = ItemKind.Gadget, MaxStack = 8, Description = "Rough brown twine on a wooden spool." },
        new() { Id = "beeswax", Name = "Beeswax Block", Kind = ItemKind.Gadget, MaxStack = 6, Description = "A golden block of wax, good for candles and for sealing leather." },
        new() { Id = "buttons", Name = "Jar of Buttons", Kind = ItemKind.Gadget, MaxStack = 8, Description = "Odd buttons of bone, brass and plastic." },
        new() { Id = "ribbon", Name = "Reel of Ribbon", Kind = ItemKind.Gadget, MaxStack = 8, Description = "A reel of red satin ribbon, kept for tying things shut." },
        new() { Id = "pocketwatch", Name = "Pocket Watch", Kind = ItemKind.Gadget, MaxStack = 1, Description = "A brass watch on a chain. It stopped at twenty past four and a trader will pay for that." },
        new() { Id = "harmonica", Name = "Harmonica", Kind = ItemKind.Gadget, MaxStack = 1, Description = "A pocket harmonica with a dent in the cover. Best kept quiet, best traded." },
        new() { Id = "playingcards", Name = "Deck of Cards", Kind = ItemKind.Gadget, MaxStack = 2, Description = "A soft, greasy deck with the queen of hearts missing." },
        new() { Id = "marbles", Name = "Bag of Marbles", Kind = ItemKind.Gadget, MaxStack = 3, Description = "A drawstring bag of glass marbles that clack when you walk." },
        new() { Id = "thimble", Name = "Brass Thimble", Kind = ItemKind.Gadget, MaxStack = 3, Description = "A dented thimble. A tailor would pay more than it is worth." },
        new() { Id = "mailkey", Name = "Mailbox Key", Kind = ItemKind.Gadget, MaxStack = 4, Description = "A tiny flat key on a paper tag with an apartment number. The mailbox is long since empty." },
        new() { Id = "carfob", Name = "Car Key Fob", Kind = ItemKind.Gadget, MaxStack = 3, Description = "A dead fob with a cracked button. Somewhere a car is still waiting." },
        new() { Id = "keyring", Name = "Ring of Keys", Kind = ItemKind.Gadget, MaxStack = 1, Description = "A dozen keys on a janitor's ring, none of which you can place." },
        new() { Id = "woolmittens", Name = "Wool Mittens", Kind = ItemKind.Gadget, MaxStack = 2, Description = "A pair of red knitted mittens on a string." },
        new() { Id = "leathergloves", Name = "Leather Gloves", Kind = ItemKind.Gadget, MaxStack = 2, Description = "Stiff, cracked driving gloves. Worth more to a trader than to a hand." },
        new() { Id = "neckerchief", Name = "Neckerchief", Kind = ItemKind.Gadget, MaxStack = 3, Description = "A faded square of printed cotton." },
        new() { Id = "silverspoon", Name = "Silver Spoon", Kind = ItemKind.Gadget, MaxStack = 3, Description = "A tarnished spoon with a monogram. People still like silver." },
    ];

    /// <summary>Returns the extra loot of a kind of container: each entry takes its weight from an older minor entry of the same kind of item in the same table, so a container's total weight stays as it was.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> Swaps(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Fridge => [("pickledeggs", 0.1f, "soda"), ("honeycomb", 0.06f, "bar")],
            ContainerKind.Cabinet => [("sardines", 0.1f, "beans"), ("almonds", 0.08f, "beans"), ("driedapples", 0.08f, "soup")],
            ContainerKind.Shelf => [("hardcandy", 0.1f, "bar"), ("sardines", 0.08f, "soup"), ("driedapples", 0.08f, "fruit")],
            ContainerKind.Counter => [("almonds", 0.08f, "jerky"), ("hardcandy", 0.08f, "tea"), ("silverspoon", 0.04f, "tea")],
            ContainerKind.Medical => [("eyewash", 0.08f, "antiseptic"), ("lipsalve", 0.08f, "antiseptic"), ("mintoil", 0.06f, "painkillers")],
            ContainerKind.Locker => [("neckerchief", 0.06f, "tape"), ("woolmittens", 0.06f, "cloth"), ("playingcards", 0.05f, "whistle")],
            ContainerKind.Desk => [("pocketwatch", 0.03f, "mapfragment"), ("keyring", 0.03f, "lockpick"), ("mailkey", 0.06f, "tape"), ("harmonica", 0.03f, "mapfragment")],
            ContainerKind.Trunk => [("carfob", 0.05f, "hammer"), ("leathergloves", 0.05f, "wrench")],
            ContainerKind.Drawers => [("marbles", 0.05f, "cloth"), ("buttons", 0.08f, "cloth"), ("ribbon", 0.06f, "cloth"), ("thimble", 0.05f, "cloth"), ("woolmittens", 0.05f, "cloth")],
            ContainerKind.Wardrobe => [("leathergloves", 0.08f, "cloth"), ("neckerchief", 0.06f, "cloth")],
            ContainerKind.Tools => [("twinespool", 0.1f, "rope"), ("beeswax", 0.06f, "glue")],
            _ => [],
        };

    /// <summary>Returns the weights a district's own pool trades, like <see cref="Swaps"/>.</summary>
    public static IReadOnlyList<(string Id, float Weight, string Takes)> DistrictSwaps(District district)
        => [];
}
