namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Paints the idle, walk, attack and death frames of every zombie kind into one sheet, and with --kind=Name the whole of one kind frame by frame.</summary>
    private void ZombieGallery()
    {
        int scale = 3;
        Vector2I cell = FigureSheet.FrameSize * scale;
        ZombieKind[] kinds = Enum.GetValues<ZombieKind>();
        Image sheet = Image.CreateEmpty(kinds.Length * cell.X, 4 * cell.Y, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.45f, 0.5f, 0.55f));
        for (int k = 0; k < kinds.Length; k++)
        {
            FigureFrames frames = ArtLibrary.Zombie(kinds[k], 1);
            Texture2D[] column = [frames.Idle[0], frames.Walk[1], frames.Attack[3], frames.Die[^1]];
            for (int r = 0; r < column.Length; r++)
            {
                Paste(sheet, column[r], scale, k * cell.X, r * cell.Y);
            }
        }

        sheet.SavePng($"{output}/zombiegallery.png");
        GD.Print("shot zombiegallery");
        if (!arguments.TryGetValue("kind", out string? name) || !Enum.TryParse(name, out ZombieKind kind))
        {
            return;
        }

        FigureFrames detail = ArtLibrary.Zombie(kind, int.Parse(arguments.GetValueOrDefault("variant", "1"), System.Globalization.CultureInfo.InvariantCulture));
        Texture2D[][] rows = [detail.Idle, detail.Walk, detail.Attack, detail.Hurt, detail.Die];
        Image sheetDetail = Image.CreateEmpty(6 * cell.X, rows.Length * cell.Y, false, Image.Format.Rgba8);
        sheetDetail.Fill(new Color(0.45f, 0.5f, 0.55f));
        for (int r = 0; r < rows.Length; r++)
        {
            for (int i = 0; i < rows[r].Length && i < 6; i++)
            {
                Paste(sheetDetail, rows[r][i], scale, i * cell.X, r * cell.Y);
            }
        }

        sheetDetail.SavePng($"{output}/zombie_{kind}.png");
        GD.Print($"shot zombie_{kind}");
    }

    /// <summary>Puts every zombie kind in a street row facing the player, shoots them standing, hunting and dying, and prints what the special behaviours did.</summary>
    private async Task ZombieTypes(GameWorld world)
    {
        world.DebugTeleport(3, new Vector2(1200, CityMap.LaneY));
        await Wait(0.5);
        List<ZombieActor> row = world.DebugSpawnRow(50f, 34f, false);
        foreach (ZombieActor zombie in row)
        {
            zombie.Position += new Vector2(0, 0);
        }

        await Wait(0.3);
        Shot("zombietypes_row");
        GD.Print($"group={world.ZombieGroup} kinds={string.Join(",", row.Select(z => $"{z.Kind}:{z.MaxHealth:0}hp:{z.Speed:0}"))}");
        await Wait(1.5);
        Shot("zombietypes_hunt");
        GD.Print($"screamer states={string.Join(",", row.Select(z => $"{z.Kind}:{z.State}:aggro={z.Aggro}"))}");
        foreach (ZombieActor zombie in row.Where(z => z.Kind is ZombieKind.Bloater or ZombieKind.Burned))
        {
            world.DebugKill(zombie);
        }

        await Wait(0.9);
        Shot("zombietypes_gas_fire");
        GD.Print($"hp before gas={world.DebugHealth():0}");
        world.DebugTeleport(3, row.First(z => z.Kind == ZombieKind.Bloater).Position);
        await Wait(2.5);
        GD.Print($"hp after gas={world.DebugHealth():0}");
        Shot("zombietypes_in_gas");
        await Wait(6);
        Shot("zombietypes_end");
    }

    private static void Paste(Image sheet, Texture2D texture, int scale, int x, int y)
    {
        Image image = texture.GetImage();
        image.Resize(image.GetWidth() * scale, image.GetHeight() * scale, Image.Interpolation.Nearest);
        sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), new Vector2I(x, y));
    }
}
