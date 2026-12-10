namespace Markwardt.ZombieSurvival;

/// <summary>The things painted on a living figure that stand for numbers: the bag gear that helps its carrier, the marks of mastered skills, the marks of researched serum and the knot of a loyal survivor. The values are sent to other players, so they are only ever appended.</summary>
[Flags]
public enum FigureKit : uint
{
    /// <summary>Nothing extra.</summary>
    None = 0,

    /// <summary>Work gloves.</summary>
    Gloves = 1u << 0,

    /// <summary>Sturdy boots.</summary>
    Boots = 1u << 1,

    /// <summary>Felt socks rolled over the boot tops.</summary>
    FeltSocks = 1u << 2,

    /// <summary>Rubber waders up the thighs.</summary>
    Waders = 1u << 3,

    /// <summary>A medic's satchel with a red cross.</summary>
    MedBag = 1u << 4,

    /// <summary>A tool roll tied across the back.</summary>
    ToolRoll = 1u << 5,

    /// <summary>A whetstone in a loop on the belt.</summary>
    Whetstone = 1u << 6,

    /// <summary>Tape and leather wound round the wrist and grip.</summary>
    GripWrap = 1u << 7,

    /// <summary>Knitted wristlets with a hand warmer in each, in a cold snap.</summary>
    Warmers = 1u << 8,

    /// <summary>A black cooking pot slung low on the back.</summary>
    CookPot = 1u << 9,

    /// <summary>Melee: a leather bracer on the leading arm.</summary>
    Bracer = 1u << 10,

    /// <summary>Melee mastered: the bracer is plated in steel.</summary>
    SteelBracer = 1u << 11,

    /// <summary>Scavenging: a drawstring pouch at the hip.</summary>
    Pouch = 1u << 12,

    /// <summary>Scavenging mastered: the pouch is a full sack with a brass clasp.</summary>
    BigPouch = 1u << 13,

    /// <summary>Stealth: cloth bound round the boots to deaden the steps.</summary>
    Footwraps = 1u << 14,

    /// <summary>Stealth mastered: a dark cowl round the neck.</summary>
    Cowl = 1u << 15,

    /// <summary>Medicine: a rolled bandage hung on the belt.</summary>
    Bandages = 1u << 16,

    /// <summary>Medicine mastered: a white band with a red cross on the arm.</summary>
    CrossBand = 1u << 17,

    /// <summary>Crafting: a tool belt with a hammer.</summary>
    ToolBelt = 1u << 18,

    /// <summary>Crafting mastered: a canvas half apron below the belt.</summary>
    Apron = 1u << 19,

    /// <summary>Marksmanship: a bandolier across the chest.</summary>
    Bandolier = 1u << 20,

    /// <summary>Marksmanship mastered: a second bandolier crossing the first.</summary>
    CrossBandolier = 1u << 21,

    /// <summary>Mechanics: a coil of wire at the hip.</summary>
    WireCoil = 1u << 22,

    /// <summary>Mechanics mastered: goggles pushed up on a bare head.</summary>
    Goggles = 1u << 23,

    /// <summary>The low bit of the serum stage of researched zombie powers.</summary>
    Serum1 = 1u << 24,

    /// <summary>The high bit of the serum stage.</summary>
    Serum2 = 1u << 25,

    /// <summary>A loyal survivor's gold neckerchief.</summary>
    Kerchief = 1u << 26,

    /// <summary>The purple sash of someone who has taken a skill as far as it goes.</summary>
    Master = 1u << 27,

    /// <summary>A folding camp stove and its fuel tin strapped to the back.</summary>
    CampStove = 1u << 28,

    /// <summary>A bundle of recipe cards tucked into the chest pocket.</summary>
    RecipeCards = 1u << 29,

    /// <summary>A tactical lamp clipped to the shoulder strap.</summary>
    TacLamp = 1u << 30,

    /// <summary>Worn armor that is cracked or nearly broken: gashed padding on the body piece and a split shell on the helmet.</summary>
    Battered = 1u << 31,
}
