namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly string[] rangedWeapons = ["crossbow", "pistol", "revolver", "huntingrifle", "shotgun", "assaultrifle"];

    /// <summary>Paints the figure holding each gun and bow ready and through its shot, then every piece of worn armor, into two sheets.</summary>
    private void RangedGallery()
    {
        WeaponStyle[] styles = [WeaponStyle.Pistol, WeaponStyle.Rifle, WeaponStyle.Shotgun, WeaponStyle.Crossbow];
        SurvivorLook look = new() { Female = false, HairStyle = 1, HairColor = 1, Shirt = 2, Pant = 1, Skin = 2 };
        int scale = 3;
        Vector2I cell = FigureSheet.FrameSize * scale;
        Image sheet = Image.CreateEmpty(10 * cell.X, styles.Length * cell.Y, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.45f, 0.5f, 0.55f));
        for (int w = 0; w < styles.Length; w++)
        {
            FigureFrames frames = ArtLibrary.Survivor(look, styles[w]);
            List<Texture2D> shown = [frames.Idle[0], frames.Walk[1], frames.Sprint[2], .. frames.Attack.Take(5), frames.Search[1]];
            for (int i = 0; i < shown.Count && i < 10; i++)
            {
                Image image = shown[i].GetImage();
                image.Resize(image.GetWidth() * scale, image.GetHeight() * scale, Image.Interpolation.Nearest);
                sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), new Vector2I(i * cell.X, w * cell.Y));
            }
        }

        sheet.SavePng($"{output}/ranged_figures.png");
        GD.Print("shot ranged_figures");
        Image armor = Image.CreateEmpty(10 * cell.X, 2 * cell.Y, false, Image.Format.Rgba8);
        armor.Fill(new Color(0.45f, 0.5f, 0.55f));
        for (int i = 0; i < 10; i++)
        {
            for (int row = 0; row < 2; row++)
            {
                SurvivorLook worn = (row == 0 ? look : look with { Female = true, HairStyle = 3, Shirt = 9 }) with { Helmet = i < 3 ? i + 1 : 0, Vest = i < 7 ? i + 1 : 0 };
                if (i >= 7)
                {
                    worn = worn with { Helmet = i - 6, Vest = 0 };
                }

                Image image = ArtLibrary.Survivor(worn, row == 0 ? WeaponStyle.None : WeaponStyle.Pistol).Idle[0].GetImage();
                image.Resize(image.GetWidth() * scale, image.GetHeight() * scale, Image.Interpolation.Nearest);
                armor.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), new Vector2I(i * cell.X, row * cell.Y));
            }
        }

        armor.SavePng($"{output}/ranged_armor.png");
        GD.Print("shot ranged_armor");
    }

    private async Task PressAttack(double seconds)
    {
        Input.ActionPress(GameInput.Attack);
        await Wait(seconds);
        Input.ActionRelease(GameInput.Attack);
    }

    /// <summary>Fires every firearm and the crossbow at zombies in the street lane, reloads, dry fires, checks noise and armor wear, shows armor worn and the mod tab.</summary>
    private async Task Ranged(GameWorld world)
    {
        RangedGallery();
        CityMap city = world.City;
        float lane = CityMap.LaneY;
        int street = city.StartZone;
        world.DebugTeleport(street, new Vector2(1500, lane));
        await Wait(1.0);
        foreach (string id in rangedWeapons)
        {
            world.DebugGive(id, 1);
        }

        world.DebugGive("ammo_9mm", 30);
        world.DebugGive("ammo_rifle", 30);
        world.DebugGive("ammo_shell", 12);
        world.DebugGive("bolt", 12);
        foreach (string id in rangedWeapons)
        {
            world.UseSlot(SlotOf(world, id));
            RangedSpec spec = RangedRules.Of(id)!;
            GD.Print($"equipped={world.Local.Bag.Equipped?.Id} busy={world.Local.Busy} blocked={world.InputBlocked} dead={world.Local.Dead} hiding={world.Local.IsHiding}");
            Input.ParseInputEvent(new InputEventAction { Action = GameInput.Reload, Pressed = true });
            await Wait(0.15);
            Input.ParseInputEvent(new InputEventAction { Action = GameInput.Reload, Pressed = false });
            GD.Print($"reloading={world.Reloading}");
            await Wait(spec.Reload + 0.4f);
            GD.Print($"{id}: loaded {world.Local.Bag.Equipped?.Loaded}/{spec.Magazine} reserve={world.Local.Bag.CountOf(spec.Ammo)}");
            List<ZombieActor> targets = [];
            foreach (float offset in new[] { 90f, 150f, 210f })
            {
                ZombieActor zombie = world.SpawnZombie(ZombieKind.Walker, street, new Vector2(1500 + offset, lane + (offset > 100f ? 8f : 0f)));
                targets.Add(zombie);
            }

            await Wait(0.05);
            float before = targets.Sum(z => z.Health);
            await PressAttack(0.05);
            await Wait(0.04);
            Shot($"ranged_{id}_fire");
            await Wait(0.7);
            GD.Print($"{id}: damage dealt {before - targets.Sum(z => z.Health):0}, loaded now {world.Local.Bag.Equipped?.Loaded}, hp {string.Join(",", targets.Select(z => z.Health.ToString("0", System.Globalization.CultureInfo.InvariantCulture)))}");
            foreach (ZombieActor zombie in targets)
            {
                zombie.TakeHit(9999f, Vector2.Zero, -1);
            }

            await Wait(0.3);
        }

        // Dry fire with the pistol empty and no ammunition left.
        world.UseSlot(SlotOf(world, "pistol"));
        int pistolSlot = world.Local.Bag.HeldSlot;
        world.Local.Bag.Slots[pistolSlot] = world.Local.Bag.Slots[pistolSlot]! with { Loaded = 0 };
        world.Local.Bag.Remove("ammo_9mm", world.Local.Bag.CountOf("ammo_9mm"));
        world.BagChanged();
        await PressAttack(0.1);
        await Wait(0.6);
        Shot("ranged_dryfire");
        GD.Print($"dry fire: loaded={world.Local.Bag.Equipped?.Loaded} prompt only");

        // Noise: a shot draws wandering zombies; a silent crossbow does not.
        world.DebugGive("ammo_9mm", 12);
        world.Local.Bag.Slots[pistolSlot] = world.Local.Bag.Slots[pistolSlot]! with { Loaded = 10 };
        world.DebugTeleport(street, new Vector2(2400, lane));
        List<ZombieActor> idlers = [];
        foreach (float offset in new[] { -420f, 380f, 540f })
        {
            idlers.Add(world.SpawnZombie(ZombieKind.Walker, street, new Vector2(2400 + offset, lane)));
        }

        await Wait(0.3);
        await PressAttack(0.05);
        await Wait(3.0);
        GD.Print($"gun noise lured: {Describe(idlers)}");
        Shot("ranged_noise");
        foreach (ZombieActor zombie in idlers)
        {
            zombie.TakeHit(9999f, Vector2.Zero, -1);
        }

        // Armor worn on the figure and in the inventory.
        world.DebugHeal();
        world.DebugGive("riothelmet", 1);
        world.DebugGive("platecarrier", 1);
        world.WearSlot(SlotOf(world, "riothelmet"));
        world.WearSlot(SlotOf(world, "platecarrier"));
        world.DebugGive("hockeymask", 1);
        await Wait(0.5);
        world.Hud.ToggleInventory();
        await Wait(0.5);
        Shot("ranged_inventory_armor");
        world.Hud.ToggleInventory();
        float healthBefore = world.Local.Health;
        world.HurtPlayer(world.Local, 20f, 1f);
        await Wait(0.3);
        GD.Print($"armor stops {world.ArmorStopped * 100f:0}%: hurt 20 -> lost {healthBefore - world.Local.Health:0.0}, worn conditions {string.Join(",", world.Local.Bag.Worn.Select(w => w?.Durability.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "-"))}");
        world.DebugHeal();

        // The Modify tab at the base.
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.4);
        world.CampaignAction("base");
        world.Campaign.AddProject(BaseProjects.Armory);
        world.Campaign.AddProject(BaseProjects.Workbench);
        foreach ((string id, int count) in new[] { ("scrap", 12), ("tape", 6), ("fittings", 4), ("cloth", 6), ("springs", 4), ("electronics", 2), ("glue", 2), ("sheet", 2), ("nails", 10), ("bricks", 4) })
        {
            world.DebugGive(id, count);
        }

        world.DebugGive("revolver", 1);
        world.UseSlot(SlotOf(world, "revolver"));
        await Wait(0.3);
        world.Hud.OpenBase();
        await Wait(0.3);
        world.Hud.OpenBaseMods();
        await Wait(0.4);
        Shot("ranged_mods");
        world.FitMod(ModRules.Suppressor);
        world.FitMod(ModRules.Scope);
        world.FitMod(ModRules.Extended);
        await Wait(0.4);
        Shot("ranged_mods_fitted");
        ItemStack? modded = world.Local.Bag.Equipped;
        GD.Print($"revolver mods: {modded?.Mods} noise={ModRules.ShotNoise(RangedRules.Of("revolver")!, modded?.Mods):0} range={RangedRules.Of("revolver")!.Range * ModRules.Range(modded?.Mods):0}");
        world.UseSlot(SlotOf(world, "bat"));
        world.Hud.CloseBasePanel();
    }
}
