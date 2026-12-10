namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules that pick a sound by what is actually there: the weapon being swung, the kind of container being opened, what goes into the bag, what a door is made of, the voice of a kind of zombie, the gunfire of a district and the echo of a room.</summary>
internal static class SoundPicks
{
    /// <summary>Returns the sound of a swing: a fist, a quick blade, a heavy axe, a long stick or anything else.</summary>
    public static string Swing(WeaponStyle style)
        => style switch
        {
            WeaponStyle.None => "swing_fist",
            WeaponStyle.Knife or WeaponStyle.Machete or WeaponStyle.Cleaver => "swing_blade",
            WeaponStyle.FireAxe or WeaponStyle.Crowbar or WeaponStyle.FryingPan => "swing_heavy",
            WeaponStyle.HockeyStick or WeaponStyle.Pipe => "swing_long",
            _ => "swing",
        };

    /// <summary>Returns the sound of going through a kind of container.</summary>
    public static string Open(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Drawers or ContainerKind.Desk or ContainerKind.Counter or ContainerKind.Wardrobe or ContainerKind.Cabinet or ContainerKind.Register or ContainerKind.Kiosk => "open_wood",
            ContainerKind.Locker or ContainerKind.Safe or ContainerKind.Armory or ContainerKind.Tools or ContainerKind.Vehicle or ContainerKind.Mailbox or ContainerKind.Dumpster or ContainerKind.StreetLocker or ContainerKind.Maintenance => "open_metal",
            ContainerKind.Crate or ContainerKind.Cargo or ContainerKind.MilitaryCrate or ContainerKind.Reliquary => "open_crate",
            ContainerKind.Luggage or ContainerKind.Trunk => "open_cloth",
            ContainerKind.Fridge or ContainerKind.Vending or ContainerKind.Lab or ContainerKind.Medical or ContainerKind.CrashCart => "open_cold",
            ContainerKind.Shelf or ContainerKind.Bookcase => "open_shelf",
            _ => "search",
        };

    /// <summary>Returns the sound of an item going into the bag.</summary>
    public static string Pickup(string id, ItemKind kind)
        => id.StartsWith("ammo_", StringComparison.Ordinal) || id is "arrow" or "bolt" or "slingstone" or "battery" ? "pickup_ammo" : kind switch
        {
            ItemKind.Food => "pickup_food",
            ItemKind.Medicine => "pickup_med",
            ItemKind.Weapon => "pickup_steel",
            ItemKind.Material => "pickup_junk",
            ItemKind.Tool or ItemKind.Gadget => "pickup_tool",
            _ => "pickup",
        };

    /// <summary>Returns which of the things taken together is heard: a weapon first, then ammunition, tools, medicine, food and last the odds and ends.</summary>
    public static string PickupOf(IEnumerable<(string Id, ItemKind Kind)> items)
    {
        string[] order = ["pickup_steel", "pickup_ammo", "pickup_tool", "pickup_med", "pickup_food", "pickup_junk", "pickup"];
        int best = order.Length - 1;
        foreach ((string id, ItemKind kind) in items)
        {
            best = Math.Min(best, Array.IndexOf(order, Pickup(id, kind)));
        }

        return order[best];
    }

    /// <summary>Returns the sound of a front door from how it is painted: a rattling pane for glass, a clang for steel, a creak for planks.</summary>
    public static string FrontDoor(DoorStyle style)
        => style switch
        {
            DoorStyle.Glass => "door_glass",
            DoorStyle.Steel => "door_metal",
            DoorStyle.Plank or DoorStyle.Arch => "door_plank",
            _ => "door",
        };

    /// <summary>Returns the sound of a door between two rooms: iron into cells and vaults, rough planks into store rooms and workshops.</summary>
    public static string Doorway(RoomType first, RoomType second)
    {
        if (first is RoomType.Cell or RoomType.Vault || second is RoomType.Cell or RoomType.Vault)
        {
            return "door_metal";
        }

        return first is RoomType.Storage or RoomType.Workshop or RoomType.Garage || second is RoomType.Storage or RoomType.Workshop or RoomType.Garage ? "door_plank" : "door";
    }

    /// <summary>Returns the voice of a kind of zombie when it rises or catches sight of someone.</summary>
    public static string Voice(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Lurker => "lurkerrise",
            ZombieKind.Prowler => "prowlsnarl",
            ZombieKind.Sludge => "sludgesquelch",
            ZombieKind.Mauler => "maulerroar",
            ZombieKind.Brute or ZombieKind.Juggernaut or ZombieKind.Grinder or ZombieKind.Riot or ZombieKind.Warden or ZombieKind.HiveMother => "groan_deep",
            ZombieKind.Runner or ZombieKind.Screamer or ZombieKind.Stalker or ZombieKind.Howler or ZombieKind.Ripper or ZombieKind.Swarmer => "groan_high",
            ZombieKind.Bloater or ZombieKind.Drowned or ZombieKind.Swimmer or ZombieKind.Rotter or ZombieKind.Spitter or ZombieKind.Angler => "groan_wet",
            ZombieKind.Crawler or ZombieKind.Burned or ZombieKind.Shroud or ZombieKind.Miasma or ZombieKind.Gnawer or ZombieKind.Orderly => "groan_wheeze",
            _ => "groan",
        };

    /// <summary>Returns the death cry of a kind of zombie, in the register of its voice.</summary>
    public static string Death(ZombieKind kind)
        => Voice(kind) switch
        {
            "groan_deep" or "maulerroar" => "die_deep",
            "groan_high" or "prowlsnarl" or "lurkerrise" => "die_high",
            "groan_wet" or "sludgesquelch" => "die_wet",
            _ => "die",
        };

    /// <summary>Returns the far gunfire of a district: it slaps back between the towers of the centre and rolls long over the water.</summary>
    public static string Gunshot(District district)
        => district switch
        {
            District.Downtown or District.Midtown => "gunshot_echo",
            District.Waterfront => "gunshot_water",
            _ => "gunshot_far",
        };

    /// <summary>Returns the echo of where the player stands as the size and the share of reflected sound of a reverb: none outdoors, a long one underground and in a church, a short dry one in a carpeted room, more in big bare rooms.</summary>
    public static (float RoomSize, float Wet) Echo(ZoneKind kind, RoomType type, float area)
    {
        if (kind == ZoneKind.Tunnel)
        {
            return (0.8f, 0.24f);
        }

        if (kind != ZoneKind.Room)
        {
            return (0f, 0f);
        }

        float size = Math.Clamp(area / 200000f, 0.1f, 0.7f);
        float wet = type switch
        {
            RoomType.Sanctuary or RoomType.Hall or RoomType.Vault => 0.18f,
            RoomType.Garage or RoomType.Storage or RoomType.Workshop or RoomType.Cell or RoomType.Bathroom or RoomType.Laundry => 0.13f,
            RoomType.Bedroom or RoomType.Living or RoomType.Office or RoomType.Library => 0.04f,
            _ => 0.08f,
        };
        return (type is RoomType.Sanctuary ? Math.Max(size, 0.6f) : size, wet);
    }
}
