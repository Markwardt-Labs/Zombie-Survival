namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what the figure does with its hands when it uses an item: a kit is worked with a tool, a medicine is wound on, a drink is tipped to the mouth, a tin is eaten from, a map or note is held up to read, binoculars and the compass are lifted. Cosmetic only; the tool travels to peers as the work byte.</summary>
public static class FieldUseLook
{
    private static readonly HashSet<string> drinks =
    [
        "water", "cleanwater", "purified", "treatedwater", "soda", "energydrink", "tea", "coffee", "willowtea", "hotcocoa", "gingertea", "moonshine", "broth", "bonebroth", "campcoffee", "elderberrycordial", "cordial",
        "mulledcider", "hardcider", "poppytea", "feverbrew", "nettletea", "chamomile", "ginsengtea", "eyewash", "tonic", "coughsyrup", "mintoil", "rehydration", "antiseptic", "iodine", "springwater", "fizzcola", "gingerale",
    ];

    private static readonly HashSet<string> pills =
    [
        "painkillers", "vitamins", "salttabs", "charcoaltabs", "caffeinepills", "ibuprofen", "peppermint", "honeylozenge", "valerianroot", "glucose", "aspirin",
    ];

    private static readonly HashSet<string> syringes = ["adrenaline", "antibiotics"];

    private static readonly HashSet<string> tins =
    [
        "beans", "soup", "fruit", "sardines", "tuna", "dentedcan", "stew", "chili", "chickensoup", "jamjar", "picklejar", "pickledeggs", "peanutbutter", "rationpack", "honey", "saltpork", "venisonstew", "farmersoup", "fishchowder", "harborbeans", "orchardpeaches", "chowdertin",
    ];

    /// <summary>The seconds a kit is worked on.</summary>
    public static readonly float KitSeconds = 1.2f;

    /// <summary>The seconds a map, note, compass or pair of binoculars is held up.</summary>
    public static readonly float HeldSeconds = 1.5f;

    /// <summary>The seconds a drink, a bite or a dose takes.</summary>
    public static readonly float EatSeconds = 1.2f;

    /// <summary>The seconds a whistle or a flare is held before it is used.</summary>
    public static readonly float BriefSeconds = 0.7f;

    /// <summary>The seconds a snare, trap or camp is set at the feet.</summary>
    public static readonly float SetSeconds = 0.8f;

    /// <summary>Returns the tool the figure holds while it works a repair kit on a weapon.</summary>
    public static CrewTool RepairKit => CrewTool.Wrench;

    /// <summary>Returns the tool the figure holds while it stitches a patch kit onto armor: a roll of cloth.</summary>
    public static CrewTool PatchKit => CrewTool.Bandage;

    /// <summary>Returns the tool held for a medicine, which is wound on, or none for anything else.</summary>
    public static CrewTool Medicine(ItemKind kind)
        => kind == ItemKind.Medicine ? CrewTool.Bandage : CrewTool.None;

    /// <summary>Returns what the figure holds while it uses a food or a medicine: a steaming or raw dish, a bottle, a tin, a few pills, a syringe, a wrapped snack or a roll of bandage; none for anything that is not used this way.</summary>
    public static CrewTool Using(string id, ItemKind kind)
    {
        if (kind is not (ItemKind.Food or ItemKind.Medicine))
        {
            return CrewTool.None;
        }

        // A hot tea or brew is cooked at a stove and still drunk, not eaten off a plate.
        if (BaseCrewRules.PlateFor(id) is var plate && plate != CrewTool.None && !drinks.Contains(id))
        {
            return plate;
        }

        if (ItemCatalogHarvest.HotFood.Contains(id) || ItemCatalogCooking.HotFood.Contains(id))
        {
            return CrewTool.Plate;
        }

        if (drinks.Contains(id))
        {
            return CrewTool.Bottle;
        }

        if (pills.Contains(id))
        {
            return CrewTool.Pills;
        }

        if (syringes.Contains(id))
        {
            return CrewTool.Syringe;
        }

        if (tins.Contains(id))
        {
            return CrewTool.Tin;
        }

        return kind == ItemKind.Food ? CrewTool.Snack : CrewTool.Bandage;
    }

    /// <summary>Returns the tool held for a moment before a gadget is used, or none when the gadget shows nothing in the hands: the whistle at the lips, a flare or firecracker lit and held up, a trap or kit set from a coil.</summary>
    public static CrewTool Gadget(string id)
        => id switch
        {
            "whistle" => CrewTool.Whistle,
            "flare" or "firecracker" => CrewTool.Flare,
            _ => CrewTool.None,
        };

    /// <summary>Returns what the hands feed into a ranged weapon while it is reloaded, or <see cref="CrewTool.None"/> for anything else.</summary>
    public static CrewTool Reload(string weaponId)
        => weaponId switch
        {
            "pistol" or "assaultrifle" or "smg" or "nailgun" => CrewTool.Magazine,
            "revolver" or "marshalrevolver" or "huntingrifle" or "callowayrifle" => CrewTool.Cartridge,
            "shotgun" or "sawedoff" => CrewTool.Shell,
            "crossbow" or "pistolcrossbow" => CrewTool.Quarrel,
            "bow" or "compoundbow" => CrewTool.Arrow,
            "slingshot" => CrewTool.Stone,
            _ => CrewTool.None,
        };

    /// <summary>Returns whether a tool is ammunition going into a weapon.</summary>
    public static bool IsReload(CrewTool tool)
        => tool is CrewTool.Magazine or CrewTool.Cartridge or CrewTool.Shell or CrewTool.Quarrel or CrewTool.Arrow or CrewTool.Stone;

    /// <summary>Returns the seconds a tool is held for a use.</summary>
    public static float Seconds(CrewTool tool)
        => tool switch
        {
            CrewTool.Whistle or CrewTool.Flare => BriefSeconds,
            CrewTool.Coil => SetSeconds,
            CrewTool.Syringe => 0.9f,
            CrewTool.Binoculars or CrewTool.Paper or CrewTool.Compass => HeldSeconds,
            _ => EatSeconds,
        };

    /// <summary>Returns whether a tool is brought up to the mouth and back down: a plate, a bottle, a tin, a snack or a few pills.</summary>
    public static bool ToMouth(CrewTool tool)
        => tool is CrewTool.Plate or CrewTool.RawPlate or CrewTool.Bottle or CrewTool.Tin or CrewTool.Snack or CrewTool.Pills or CrewTool.Handful;

    /// <summary>Returns whether a tool is held up and kept still instead of swung: a plate at the mouth, binoculars at the eyes, a map or note to read, a compass in the palm, a bottle, a syringe, a whistle, a flare or a rod.</summary>
    public static bool Raised(CrewTool tool)
        => ToMouth(tool) || IsReload(tool) || tool is CrewTool.Binoculars or CrewTool.Paper or CrewTool.Compass or CrewTool.Syringe or CrewTool.Whistle or CrewTool.Flare or CrewTool.Rod or CrewTool.WateringCan or CrewTool.SignalPistol or CrewTool.FillBottle;

    /// <summary>Returns how high up the body a raised tool is held, as a share of the figure's height.</summary>
    public static float Height(CrewTool tool)
        => tool switch
        {
            CrewTool.Binoculars => 0.84f,
            CrewTool.Paper => 0.6f,
            CrewTool.Compass => 0.5f,
            CrewTool.Whistle => 0.8f,
            CrewTool.Flare => 0.72f,
            CrewTool.Rod => 0.6f,
            CrewTool.WateringCan => 0.46f,
            CrewTool.SignalPistol => 1.08f,
            CrewTool.Handful => 0.5f,
            CrewTool.FillBottle => 0.42f,
            CrewTool.Syringe => 0.6f,
            CrewTool.Magazine or CrewTool.Cartridge or CrewTool.Shell or CrewTool.Quarrel or CrewTool.Arrow or CrewTool.Stone => 0.46f,
            CrewTool.Bottle or CrewTool.Tin or CrewTool.Snack or CrewTool.Pills => 0.58f,
            _ => 0.52f,
        };

    /// <summary>Returns how far in front of the body a raised tool is held, in pixels.</summary>
    public static float Reach(CrewTool tool)
        => tool switch
        {
            CrewTool.Binoculars => 5f,
            CrewTool.Paper => 8f,
            CrewTool.Whistle => 3f,
            CrewTool.Rod => 9f,
            CrewTool.WateringCan => 11f,
            CrewTool.SignalPistol => 5f,
            CrewTool.Handful => 8f,
            CrewTool.FillBottle => 10f,
            CrewTool.Flare => 7f,
            CrewTool.Magazine or CrewTool.Cartridge or CrewTool.Shell or CrewTool.Stone => 9f,
            CrewTool.Quarrel => 10f,
            CrewTool.Arrow => 7f,
            _ => 6f,
        };

    /// <summary>Returns how far, in pixels, a tool that goes to the mouth is lifted at a moment of the use: it rises, stays a moment and sinks again, once a use.</summary>
    public static float Lift(CrewTool tool, float clock)
    {
        if (IsReload(tool))
        {
            // Ammunition comes up from the belt into the weapon, again and again for those loaded one round at a time.
            float period = tool is CrewTool.Shell or CrewTool.Cartridge ? 0.45f : 0.9f;
            float share = Math.Clamp((clock % period) / (period * 0.7f), 0f, 1f);
            return -MathF.Round(9f * (1f - share));
        }

        if (!ToMouth(tool))
        {
            return 0f;
        }

        float size = tool is CrewTool.Pills or CrewTool.Snack ? 8f : 5f;
        return MathF.Round(MathF.Max(0f, MathF.Sin(clock * 3.2f) * size));
    }

    /// <summary>Returns the tilt, in radians, of a bottle at a moment of the use: it is tipped toward the mouth as it rises; other tools stay upright.</summary>
    public static float Tilt(CrewTool tool, float clock)
        => tool switch
        {
            CrewTool.Bottle => MathF.Max(0f, MathF.Sin(clock * 3.2f)) * 0.9f,
            // A can tips forward and down, the other way from a bottle at the mouth.
            CrewTool.WateringCan => -0.45f - (MathF.Sin(clock * 4f) * 0.1f),
            _ => 0f,
        };

    /// <summary>Returns the pose whose swing a tool that is not raised follows.</summary>
    public static CrewPose Swing(CrewTool tool)
        => tool switch
        {
            CrewTool.Hammer or CrewTool.Wrench or CrewTool.Crowbar => CrewPose.Hammer,
            CrewTool.Bandage or CrewTool.Coil or CrewTool.Basket or CrewTool.Bucket => CrewPose.Dress,
            CrewTool.Shovel => CrewPose.Hoe,
            CrewTool.SeedPacket => CrewPose.Dress,
            _ => CrewPose.Stir,
        };

    /// <summary>Returns the tool held while a plant is picked: a basket under the leaves.</summary>
    public static CrewTool Picking => CrewTool.Basket;

    /// <summary>Returns the tool held while rain water is drawn from a barrel: a bucket dipped in.</summary>
    public static CrewTool Drawing => CrewTool.Bucket;

    /// <summary>Returns the tool held while a wreck, crate or blockage is worked: a crowbar with a pry tool, otherwise bare hands at the metal.</summary>
    public static CrewTool Prying(bool crowbar)
        => crowbar ? CrewTool.Crowbar : CrewTool.Hand;

    /// <summary>Returns the tool held while a lock is worked: thin picks for a lockpick set, a crowbar for forcing, an open hand for a key.</summary>
    public static CrewTool ForLock(LockMethod method)
        => method switch
        {
            LockMethod.Lockpick => CrewTool.Lockpick,
            LockMethod.Force => CrewTool.Crowbar,
            _ => CrewTool.Hand,
        };

    /// <summary>Returns the tool held for a held action by the icon of its marker: a crowbar to smash or pry, picks to unlock, a hand to take or pet, nothing otherwise.</summary>
    public static CrewTool ForIcon(ActionIcon icon)
        => icon switch
        {
            ActionIcon.Smash => CrewTool.Crowbar,
            ActionIcon.Unlock => CrewTool.Lockpick,
            ActionIcon.Take or ActionIcon.Pet => CrewTool.Hand,
            _ => CrewTool.None,
        };

    /// <summary>Returns whether a tool throws sparks where it strikes: a hammer, a wrench or a crowbar.</summary>
    public static bool Sparks(CrewTool tool)
        => tool is CrewTool.Hammer or CrewTool.Wrench or CrewTool.Crowbar;
}
