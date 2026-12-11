namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Lays the content added by the variety pass out in rows on a plain background with labels: --part=street (new street props, four looks each), interior (new furniture), zombies (district outfits), people (survivor looks and place characters), hostiles, facades and ground. --scale sets the zoom, --first and --count page through long parts.</summary>
    private void VarietyGallery()
    {
        string part = arguments.GetValueOrDefault("part", "street");
        int scale = int.Parse(arguments.GetValueOrDefault("scale", "2"), System.Globalization.CultureInfo.InvariantCulture);
        int first = int.Parse(arguments.GetValueOrDefault("first", "0"), System.Globalization.CultureInfo.InvariantCulture);
        int count = int.Parse(arguments.GetValueOrDefault("count", "200"), System.Globalization.CultureInfo.InvariantCulture);
        List<(string Label, List<Image> Images)> items = [];
        switch (part)
        {
            case "street":
                foreach (string id in StreetPropCatalog.VarietyIds.Skip(first).Take(count))
                {
                    items.Add((id, Enumerable.Range(0, 4).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                break;
            case "interior":
                foreach (string id in PropCatalog.VarietyIds.Skip(first).Take(count))
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()));
                }

                break;
            case "zombies":
                foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute })
                {
                    foreach (int outfit in Enumerable.Range(0, ZombieOutfits.Count))
                    {
                        items.Add(($"{kind} {ZombieOutfits.Name(outfit)}", Enumerable.Range(0, 3).Select(v => ArtLibrary.Zombie(kind, ZombieOutfits.Variant(outfit, v)).Idle[0].GetImage()).ToList()));
                    }
                }

                break;
            case "people":
                for (int i = 0; i < SurvivorLook.Gallery.Length; i++)
                {
                    items.Add(($"look {i}", [ArtLibrary.Survivor(SurvivorLook.Gallery[i], WeaponStyle.None).Idle[0].GetImage()]));
                }

                break;
            default:
                if (!AddSurfaceItems(part, items) && !AddWorldItems(part, items) && !AddThirdItems(part, items) && !AddFourthItems(part, items) && !AddFifthItems(part, items) && !AddSixthItems(part, items) && !AddSeventhItems(part, items) && !AddEighthItems(part, items) && !AddNinthItems(part, items) && !AddTenthItems(part, items) && !AddElevenItems(part, items) && !AddUndergroundItems(part, items) && !AddLeftoverItems(part, items) && !AddClipItems(part, items) && !AddPetItems(part, items) && !AddRooftopItems(part, items) && !AddWorldContentItems(part, items) && !AddWeaponIdleItems(part, items) && !AddWorld15Items(part, items) && !AddBarrierItems(part, items))
                {
                    GD.Print($"variety gallery: unknown part {part}");
                    return;
                }

                break;
        }

        int width = int.Parse(arguments.GetValueOrDefault("width", "1600"), System.Globalization.CultureInfo.InvariantCulture);
        int x = 6;
        int y = 4;
        int rowHeight = 0;
        List<(int X, int Y, string Label, Image Image)> placed = [];
        foreach ((string label, List<Image> images) in items)
        {
            int itemWidth = images.Sum(i => (i.GetWidth() * scale) + 6);
            int itemHeight = images.Max(i => i.GetHeight()) * scale;
            if (x + Math.Max(itemWidth, (label.Length * 4 * 2) + 4) > width)
            {
                x = 6;
                y += rowHeight + 22;
                rowHeight = 0;
            }

            int cursor = x;
            foreach (Image image in images)
            {
                placed.Add((cursor, y + 12, label, image));
                cursor += (image.GetWidth() * scale) + 6;
            }

            rowHeight = Math.Max(rowHeight, itemHeight + 12);
            placed.Add((x, y, label, null!));
            x += Math.Max(itemWidth, (label.Length * 4 * 2) + 4) + 12;
        }

        int height = y + rowHeight + 24;
        Image sheet = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.42f, 0.46f, 0.5f));
        int rowTop = 0;
        foreach ((int px, int py, string label, Image image) in placed)
        {
            if (image is null)
            {
                DrawLabel(sheet, label, px, py);
                continue;
            }

            Image copy = (Image)image.Duplicate();
            copy.Resize(copy.GetWidth() * scale, copy.GetHeight() * scale, Image.Interpolation.Nearest);
            int rowMax = placed.Where(p => p.Image is not null && p.Y == py).Max(p => p.Image.GetHeight() * scale);
            sheet.BlendRect(copy, new Rect2I(Vector2I.Zero, copy.GetSize()), new Vector2I(px, py + rowMax - copy.GetHeight()));
            rowTop = py;
        }

        _ = rowTop;
        string file = $"{output}/variety_{part}{(first > 0 ? $"_{first}" : string.Empty)}.png";
        sheet.SavePng(file);
        GD.Print($"shot variety_{part}: {items.Count} items");
    }

    private static void DrawLabel(Image sheet, string text, int x, int y)
    {
        int cursor = x;
        foreach (char ch in text)
        {
            string[]? rows = PixelFont.Rows(ch);
            if (rows is not null)
            {
                for (int row = 0; row < rows.Length; row++)
                {
                    for (int col = 0; col < rows[row].Length; col++)
                    {
                        if (rows[row][col] == '#')
                        {
                            for (int dx = 0; dx < 2; dx++)
                            {
                                for (int dy = 0; dy < 2; dy++)
                                {
                                    sheet.SetPixel(Math.Min(sheet.GetWidth() - 1, cursor + (col * 2) + dx), Math.Min(sheet.GetHeight() - 1, y + (row * 2) + dy), new Color(0.95f, 0.95f, 0.8f));
                                }
                            }
                        }
                    }
                }
            }

            cursor += (PixelFont.GlyphWidth(ch) + 1) * 2;
        }
    }
}
