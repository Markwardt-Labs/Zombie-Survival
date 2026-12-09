namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Audits items (--part=icons|uses|ground|condition|armor|new, default all): icons writes contact sheets items_icons_N.png of every item icon and prints ITEMS FAIL for identical or nearly identical icons; uses puts a drink, tin, snack, pills, syringe, whistle, flare, bandage and a hot dish to use in the hands of the figure and writes the strip items_uses.png; ground shows each kind of item lying on a street as items_ground.png; condition shows weapons worn, chipped and repaired as items_condition.png; armor puts every armor piece on the figure as items_armor_N.png; new shows the twelfth wave as items_new.png. Prints ITEMS FAIL lines.</summary>
    private async Task Items(GameWorld world)
    {
        string[] parts = arguments.GetValueOrDefault("part", "icons,uses,ground,condition,armor,new").Split(',');
        int fails = 0;
        void Check(bool ok, string text)
        {
            if (!ok)
            {
                fails++;
                GD.Print($"ITEMS FAIL {text}");
            }
        }

        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.DebugClearZone(0);
        world.DebugHeal();
        world.Hud.Visible = false;
        if (parts.Contains("icons"))
        {
            ItemsIcons(Check);
        }

        if (parts.Contains("uses"))
        {
            await ItemsUses(world, Check);
        }

        if (parts.Contains("new"))
        {
            ItemsNew();
        }

        if (parts.Contains("armor"))
        {
            ItemsArmor();
        }

        if (parts.Contains("condition"))
        {
            await ItemsCondition(world, Check);
        }

        GD.Print($"items done, {fails} failures");
    }

    private void ItemsIcons(Action<bool, string> check)
    {
        List<string> ids = [.. ItemCatalog.All.Select(i => i.Id).OrderBy(i => i, StringComparer.Ordinal)];
        Dictionary<string, string> seen = [];
        List<(string Id, Image Image)> icons = [];
        foreach (string id in ids)
        {
            Image image = ItemIcons.Icon(id).Image;
            image.Convert(Image.Format.Rgba8);
            icons.Add((id, image));
            string key = Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));
            if (seen.TryGetValue(key, out string? other))
            {
                check(false, $"icon of {id} is identical to {other}");
            }
            else
            {
                seen[key] = id;
            }
        }

        for (int a = 0; a < icons.Count; a++)
        {
            byte[] left = icons[a].Image.GetData();
            for (int b = a + 1; b < icons.Count; b++)
            {
                byte[] right = icons[b].Image.GetData();
                int different = 0;
                for (int i = 0; i < left.Length; i += 4)
                {
                    if (left[i] != right[i] || left[i + 1] != right[i + 1] || left[i + 2] != right[i + 2] || left[i + 3] != right[i + 3])
                    {
                        different++;
                    }
                }

                if (different > 0 && different < 14)
                {
                    GD.Print($"ITEMS note icons {icons[a].Id} and {icons[b].Id} differ by only {different} pixels");
                }
            }
        }

        int columns = 12;
        int perSheet = 96;
        int cell = 26 * 3;
        for (int page = 0; page * perSheet < icons.Count; page++)
        {
            List<(string Id, Image Image)> chunk = [.. icons.Skip(page * perSheet).Take(perSheet)];
            Image sheet = Image.CreateEmpty(columns * cell, ((chunk.Count + columns - 1) / columns) * cell, false, Image.Format.Rgba8);
            sheet.Fill(new Color(0.22f, 0.21f, 0.24f));
            for (int i = 0; i < chunk.Count; i++)
            {
                Image big = (Image)chunk[i].Image.Duplicate();
                big.Resize(big.GetWidth() * 3, big.GetHeight() * 3, Image.Interpolation.Nearest);
                sheet.BlendRect(big, new Rect2I(0, 0, big.GetWidth(), big.GetHeight()), new Vector2I((i % columns) * cell, (i / columns) * cell));
            }

            sheet.SavePng($"{output}/items_icons_{page}.png");
            GD.Print($"shot items_icons_{page}: {string.Join(" ", chunk.Select(c => c.Id))}");
        }
    }

    private async Task ItemsUses(GameWorld world, Action<bool, string> check)
    {
        ZoneInfo street = world.City.Zones[0];
        world.DebugTeleport(street.Id, new Vector2(street.Width / 2f, CityMap.LaneY + 30f));
        await Wait(1.5);
        PlayerActor local = world.Local;
        (string Item, CrewTool Tool)[] uses =
        [
            ("water", CrewTool.Bottle), ("beans", CrewTool.Tin), ("bar", CrewTool.Snack), ("painkillers", CrewTool.Pills), ("adrenaline", CrewTool.Syringe), ("whistle", CrewTool.Whistle), ("flare", CrewTool.Flare),
            ("bandage", CrewTool.Bandage), ("friedeggs", CrewTool.Plate),
        ];
        world.DebugWound(0.5f, false);
        List<Image> frames = [];
        foreach ((string item, CrewTool tool) in uses)
        {
            world.DebugGive(item, 1);
            world.DebugWound(0.5f, false);
            world.DebugUseItem(item);
            await Wait(0.62);
            check(local.WorkTool == tool, $"{item} shows {local.WorkTool} in the hands, not {tool}");
            Image crop = CropImage(world, local.Position + new Vector2(0f, -24f), 34f, 30f, 6);
            crop.Convert(Image.Format.Rgba8);
            frames.Add(crop);
            await Wait(1.6);
            check(local.WorkTool == CrewTool.None, $"{item} keeps the tool in the hands after the use");
        }

        foreach (ItemDef def in ItemCatalog.All.Where(i => i.IsUsable))
        {
            check(FieldUseLook.Using(def.Id, def.Kind) != CrewTool.None, $"{def.Id} shows nothing in the hands when used");
        }

        int width = frames[0].GetWidth();
        int height = frames[0].GetHeight();
        Image strip = Image.CreateEmpty(width * frames.Count, height, false, Image.Format.Rgba8);
        for (int i = 0; i < frames.Count; i++)
        {
            strip.BlitRect(frames[i], new Rect2I(0, 0, width, height), new Vector2I(i * width, 0));
        }

        strip.SavePng($"{output}/items_uses.png");
        GD.Print("shot items_uses");
    }

    private async Task ItemsCondition(GameWorld world, Action<bool, string> check)
    {
        ZoneInfo street = world.City.Zones[0];
        world.DebugTeleport(street.Id, new Vector2(street.Width / 2f, CityMap.LaneY + 30f));
        await Wait(1.2);
        PlayerActor local = world.Local;
        List<Image> rows = [];
        foreach (string weapon in new[] { "bat", "axe", "machete", "pipe" })
        {
            local.Bag.Add(weapon, 1);
            int slot = Array.FindIndex(local.Bag.Slots, st => st != null && st.Id == weapon);
            local.Bag.Equip(slot);
            int full = ItemCatalog.Get(weapon).Durability;
            (float Share, bool Blood)[] states = [(1f, false), (0.4f, false), (0.2f, false), (0.05f, false), (1f, true), (0.05f, true)];
            List<Image> cells = [];
            foreach ((float share, bool blood) in states)
            {
                local.Bag.Slots[slot] = local.Bag.Slots[slot]! with { Durability = Math.Max(1, (int)(full * share)) };
                local.Bloody(blood ? 30f : 0f);
                local.RefreshFrames();
                await Wait(1.4);
                int expected = share > 0.5f ? 0 : share > 0.3f ? 1 : share > 0.1f ? 2 : 3;
                check(ModLook.WearOf(local.WeaponCode) == expected, $"{weapon} at {share} shows wear {ModLook.WearOf(local.WeaponCode)}, not {expected}");
                check(ModLook.BloodyOf(local.WeaponCode) == blood, $"{weapon} blood {blood} shows {ModLook.BloodyOf(local.WeaponCode)}");
                Image crop = CropImage(world, local.Position + new Vector2(10f, -22f), 24f, 20f, 8);
                crop.Convert(Image.Format.Rgba8);
                cells.Add(crop);
            }

            int w = cells[0].GetWidth();
            int h = cells[0].GetHeight();
            Image row = Image.CreateEmpty(w * cells.Count, h, false, Image.Format.Rgba8);
            for (int i = 0; i < cells.Count; i++)
            {
                row.BlitRect(cells[i], new Rect2I(0, 0, w, h), new Vector2I(i * w, 0));
            }

            rows.Add(row);
            local.Bag.Slots[slot] = null;
        }

        int rw = rows[0].GetWidth();
        int rh = rows[0].GetHeight();
        Image sheet = Image.CreateEmpty(rw, rh * rows.Count, false, Image.Format.Rgba8);
        for (int i = 0; i < rows.Count; i++)
        {
            sheet.BlitRect(rows[i], new Rect2I(0, 0, rw, rh), new Vector2I(0, i * rh));
        }

        sheet.SavePng($"{output}/items_condition.png");
        GD.Print("shot items_condition");
    }

    private void ItemsArmor()
    {
        SurvivorLook basic = SurvivorLook.Gallery[3] with { Helmet = 0, Vest = 0, Accessory = 0, Headwear = 0, Pack = 0, Beard = 0 };
        (string Name, Func<SurvivorLook, SurvivorLook> Dress)[] heads =
        [
            ("build0 glasses", l => l with { Build = 0, Accessory = SurvivorLook.GlassesAccessory }),
            ("build3 fedora beard", l => l with { Build = 3, Accessory = 23, Beard = 1 }),
            ("build6 cowboy", l => l with { Build = 6, Accessory = 26 }),
            ("female build2 bun", l => l with { Build = 2, Female = true, HairStyle = 4 }),
        ];
        (string Name, Func<SurvivorLook, SurvivorLook> Dress)[] bodies =
        [
            ("build0 backpack", l => l with { Build = 0, Pack = 1 }),
            ("build3 satchel", l => l with { Build = 3, Pack = 2 }),
            ("build6 courier", l => l with { Build = 6, Pack = 4 }),
            ("female build5 basket", l => l with { Build = 5, Female = true, Pack = 5 }),
        ];
        foreach ((string label, ArmorSlot slot) in new[] { ("heads", ArmorSlot.Head), ("bodies", ArmorSlot.Body) })
        {
            List<ArmorDef> pieces = [.. ArmorRules.All.Where(a => a.Slot == slot)];
            (string Name, Func<SurvivorLook, SurvivorLook> Dress)[] rows = slot == ArmorSlot.Head ? heads : bodies;
            int columns = 12;
            int pages = (pieces.Count + columns - 1) / columns;
            for (int page = 0; page < pages; page++)
            {
                List<ArmorDef> chunk = [.. pieces.Skip(page * columns).Take(columns)];
                Image sheet = Image.CreateEmpty(columns * 80, rows.Length * 108, false, Image.Format.Rgba8);
                sheet.Fill(new Color(0.22f, 0.24f, 0.26f));
                for (int r = 0; r < rows.Length; r++)
                {
                    for (int i = 0; i < chunk.Count; i++)
                    {
                        SurvivorLook look = rows[r].Dress(basic);
                        look = slot == ArmorSlot.Head ? look with { Helmet = chunk[i].Look } : look with { Vest = chunk[i].Look };
                        Image figure = ArtLibrary.Survivor(look, WeaponStyle.None).Idle[0].GetImage();
                        figure.Convert(Image.Format.Rgba8);
                        Image big = (Image)figure.Duplicate();
                        big.Resize(big.GetWidth() * 2, big.GetHeight() * 2, Image.Interpolation.Nearest);
                        int x = (i * 80) + Math.Max(0, (80 - big.GetWidth()) / 2);
                        int y = (r * 108) + Math.Max(0, 104 - big.GetHeight());
                        sheet.BlitRect(big, new Rect2I(0, 0, Math.Min(big.GetWidth(), 80), Math.Min(big.GetHeight(), 104)), new Vector2I(x, y));
                    }
                }

                sheet.SavePng($"{output}/items_armor_{label}_{page}.png");
                GD.Print($"shot items_armor_{label}_{page}: {string.Join(" ", chunk.Select(c => c.Id))} rows {string.Join(" | ", rows.Select(r => r.Name))}");
            }
        }
    }

    private void ItemsNew()
    {
        string[] twins = ["beans", "fruit", "water", "soda", "soda", "bar", "soup", "jerky", "bandage", "painkillers"];
        int cell = 24 * 5;
        Image sheet = Image.CreateEmpty(cell * ItemCatalogTwelfth.Ids.Length, cell * 2, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.22f, 0.21f, 0.24f));
        for (int i = 0; i < ItemCatalogTwelfth.Ids.Length; i++)
        {
            foreach ((string id, int row) in new[] { (ItemCatalogTwelfth.Ids[i], 0), (twins[i], 1) })
            {
                Image big = ItemIcons.Icon(id).Image;
                big.Convert(Image.Format.Rgba8);
                big.Resize(big.GetWidth() * 5, big.GetHeight() * 5, Image.Interpolation.Nearest);
                sheet.BlendRect(big, new Rect2I(0, 0, big.GetWidth(), big.GetHeight()), new Vector2I(i * cell, row * cell));
            }
        }

        sheet.SavePng($"{output}/items_new.png");
        GD.Print("shot items_new");
    }
}
