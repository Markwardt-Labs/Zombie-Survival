namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Drinks from every kind of water in the city: a sheet <c>water_sheet.png</c> of each piece running, foul, half drawn and dry, then each kind found in a room or a street, the player at it before, while drinking and while filling and once it is drawn dry, cropped to <c>water_play.png</c>. Prints <c>WATER FAIL</c> lines when a marker, a drink, a bottle or a count does not match.</summary>
    private async Task Water(GameWorld world)
    {
        int failures = 0;
        void Check(bool ok, string what)
        {
            if (!ok)
            {
                failures++;
                GD.Print($"WATER FAIL {what}");
            }
        }

        WaterSheet();
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);

        string[] pieces = ["bath_sink", "sink_counter", "water_cooler", "hydrant", "water_fountain", "stone_fountain", "plaza_fountain", "water_trough", "stone_well", "wellhead", WaterRules.ManorFountain];
        List<Image> crops = [];
        int columns = 4;
        foreach (string piece in pieces)
        {
            // The first that holds water, with a spot beside it where it is the thing in reach, so the figure does not hide it.
            List<WaterSpot> candidates = [.. world.City.Zones
                .Where(z => !z.IsRoom || !world.City.Buildings[z.BuildingId].IsManor)
                .SelectMany(z => world.WaterIn(z.Id))
                .Where(s => s.PropId == piece && !world.WaterStateOf(s).Dry)
                .Take(12)];
            if (candidates.Count == 0)
            {
                GD.Print($"water: no {piece} in this city");
                continue;
            }

            WaterSpot spot = candidates[0];
            ZoneInfo zone = world.City.Zones[spot.Zone];
            bool clear = false;
            world.Survival.Load(new SurvivalData { Water = 10f });
            foreach ((WaterSpot candidate, float side) in candidates.SelectMany(c => new[] { (c, -1f), (c, 1f), (c, 0f) }))
            {
                spot = candidate;
                zone = world.City.Zones[spot.Zone];
                world.DebugClearZone(spot.Zone);
                world.DebugTeleport(spot.Zone, spot.Foot + new Vector2(side * ((spot.Width / 2f) + 4f), zone.IsRoom || piece == WaterRules.ManorFountain ? 11f : 4f));
                world.Local.FaceRight(side <= 0f);
                await Wait(0.5);
                if (world.DebugWaterTarget == spot.Key && world.PromptText?.Contains("stray") != true && (world.PromptText?.Contains("Drink") == true || world.Marker.Summary.Contains("[R]")))
                {
                    clear = true;
                    break;
                }
            }

            Check(clear, $"{piece}: nowhere to stand to drink from it");
            world.Local.Health = world.MaxHealthNow;
            world.Survival.Load(new SurvivalData { Water = 10f });
            world.Local.Bag.Remove("bottle", world.Local.Bag.CountOf("bottle"));
            await Wait(1.6);
            Check(world.PromptText != null && (world.PromptText.Contains("Drink") || world.Marker.Summary.Contains("[R]")), $"{piece}: prompt {world.PromptText ?? "none"}");
            crops.Add(PlayerCrop(world));
            Shot($"water_{piece}_a");

            // A search comes first at a cupboard under a sink: then the water is on the second key.
            string drink = world.PromptText?.Contains("Drink from") == true && world.PromptText.StartsWith('E') ? GameInput.Interact : GameInput.Secondary;
            float before = world.Survival.Water;
            await Tap(drink);
            await Wait(0.15);
            crops.Add(PlayerCrop(world));
            await Wait(1.3);
            Check(world.Survival.Water > before + 20f, $"{piece}: water {before:0} to {world.Survival.Water:0}");
            Check(world.DebugWaterDrawn(spot.Zone, spot.Index) == 1, $"{piece}: drawn {world.DebugWaterDrawn(spot.Zone, spot.Index)}");

            WaterState state = world.WaterStateOf(spot);
            if (!state.Dry)
            {
                world.DebugGive("bottle", 1);
                world.Survival.Load(new SurvivalData { Water = 10f });
                await Wait(1.4);
                string filled = WaterRules.Filled(state.Foul);
                int had = world.Local.Bag.CountOf(filled);
                // With a bottle in the bag the second key fills it, unless a search still holds the first.
                if (world.PromptText?.StartsWith("E  Drink") == true)
                {
                    await Tap(GameInput.Secondary);
                    await Wait(0.3);
                    crops.Add(PlayerCrop(world));
                    await Wait(1.9);
                    Check(world.Local.Bag.CountOf(filled) == had + 1 && world.Local.Bag.CountOf("bottle") == 0, $"{piece}: bottle not filled ({world.PromptText})");
                }
                else
                {
                    crops.Add(PlayerCrop(world));
                }
            }
            else
            {
                crops.Add(PlayerCrop(world));
            }

            // Drink it dry when it can run out.
            for (int i = 0; i < 4 && !world.WaterStateOf(spot).Dry && world.WaterStateOf(spot).Capacity > 0; i++)
            {
                world.Survival.Load(new SurvivalData { Water = 10f });
                await Wait(0.3);
                await Tap(world.PromptText?.StartsWith("E  Drink") == true ? GameInput.Interact : GameInput.Secondary);
                await Wait(2.1);
            }

            world.Local.Bag.Remove("bottle", world.Local.Bag.CountOf("bottle"));
            world.Survival.Load(new SurvivalData { Water = 10f });
            await Wait(1.5);
            if (world.WaterStateOf(spot).Capacity > 0)
            {
                Check(world.WaterStateOf(spot).Dry, $"{piece}: not drunk dry, {world.WaterStateOf(spot).Left} left ({world.PromptText})");
            }

            crops.Add(PlayerCrop(world));
            Shot($"water_{piece}_d");
        }

        if (crops.Count > 0)
        {
            Vector2I size = crops[0].GetSize();
            Image sheet = Image.CreateEmpty(size.X * columns, size.Y * ((crops.Count + columns - 1) / columns), false, crops[0].GetFormat());
            for (int i = 0; i < crops.Count; i++)
            {
                sheet.BlitRect(crops[i], new Rect2I(Vector2I.Zero, size), new Vector2I((i % columns) * size.X, (i / columns) * size.Y));
            }

            sheet.SavePng($"{output}/water_play.png");
        }

        GD.Print(failures == 0 ? "water: ok" : $"water: {failures} FAIL");
    }

    // The player and what stands about them, as large as the picture has it.
    private Image PlayerCrop(GameWorld world)
    {
        Image image = GetViewport().GetTexture().GetImage();
        float pixel = image.GetWidth() / 640f;
        Vector2 feet = world.Local.GetGlobalTransformWithCanvas().Origin * (image.GetSize() / (Vector2)GetViewport().GetVisibleRect().Size);
        Vector2 size = new Vector2(120f, 90f) * pixel;
        Vector2 corner = (feet - new Vector2(size.X / 2f, size.Y - (14f * pixel))).Clamp(Vector2.Zero, (Vector2)image.GetSize() - size);
        return image.GetRegion(new Rect2I((Vector2I)corner, (Vector2I)size));
    }

    // Every piece as it can look: full and clear, foul, partly drawn and drawn dry.
    private void WaterSheet()
    {
        (string Piece, bool Street, int Look)[] rows =
        [
            ("bath_sink", false, 0), ("sink_counter", false, 0), ("water_cooler", false, 0), ("water_cooler", false, 2), ("water_cooler", false, 3),
            ("hydrant", true, 0), ("hydrant", true, 1), ("water_fountain", true, 0), ("water_trough", true, 0), ("stone_well", true, 0), ("wellhead", true, 0),
            ("stone_fountain", true, 0), ("plaza_fountain", true, 0), ("plaza_fountain", true, 1),
        ];
        int cell = 104;
        int line = 72;
        Image sheet = Image.CreateEmpty(cell * 5, line * rows.Length, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.24f, 0.23f, 0.27f));
        for (int r = 0; r < rows.Length; r++)
        {
            (string piece, bool street, int look) = rows[r];
            WaterSourceKind kind = WaterRules.KindOf(piece)!.Value;
            Texture2D texture = street ? ArtLibrary.StreetProp(piece, look) : ArtLibrary.Prop(PropCatalog.Get(piece), look);
            int capacity = kind switch { WaterSourceKind.Tap => 2, WaterSourceKind.Hydrant => 4, WaterSourceKind.Fountain => 3, WaterSourceKind.Cooler => look == 2 ? 1 : 3, _ => -1 };
            (int Left, bool Foul, bool Used)[] states = [(capacity, false, false), (capacity, true, false), (capacity < 0 ? -1 : capacity / 2, false, true), (capacity < 0 ? -1 : 0, false, true), (capacity, true, true)];
            for (int s = 0; s < states.Length; s++)
            {
                Image image = texture.GetImage();
                image.Convert(Image.Format.Rgba8);
                Image over = WaterArt.Paint(piece, image.GetWidth(), image.GetHeight(), look, capacity, states[s].Left, states[s].Foul, states[s].Used, s == 4 ? 2 : 0).Image;
                image.BlendRect(over, new Rect2I(Vector2I.Zero, over.GetSize()), Vector2I.Zero);
                Vector2I at = new((s * cell) + ((cell - image.GetWidth()) / 2), (r * line) + line - 4 - image.GetHeight());
                sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), at);
            }
        }

        sheet.Resize(sheet.GetWidth() * 3, sheet.GetHeight() * 3, Image.Interpolation.Nearest);
        sheet.SavePng($"{output}/water_sheet.png");
    }
}
