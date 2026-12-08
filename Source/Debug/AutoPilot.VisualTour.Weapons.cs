namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Paints one survivor holding each weapon style in the idle, walk, sprint and attack frames (every attack frame, so the swing arc and the muzzle flash show) and saves the sheet as weapons.png, one row per style.</summary>
    private void TourWeapons()
    {
        WeaponStyle[] styles = Enum.GetValues<WeaponStyle>();
        SurvivorLook look = SurvivorLook.Gallery[0];
        int scale = 3;
        List<List<Texture2D>> rows = [];
        foreach (WeaponStyle style in styles)
        {
            FigureFrames frames = ArtLibrary.Survivor(look, style);
            rows.Add([frames.Idle[0], frames.Walk[Math.Min(1, frames.Walk.Length - 1)], frames.Sprint[Math.Min(1, frames.Sprint.Length - 1)], .. frames.Attack]);
        }

        int columns = rows.Max(r => r.Count);
        int cellWidth = rows[0][0].GetWidth() * scale;
        int cellHeight = rows[0][0].GetHeight() * scale;
        Image sheet = Image.CreateEmpty(columns * cellWidth, rows.Count * cellHeight, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.45f, 0.5f, 0.55f));
        for (int row = 0; row < rows.Count; row++)
        {
            for (int column = 0; column < rows[row].Count; column++)
            {
                Image image = rows[row][column].GetImage();
                image.Resize(image.GetWidth() * scale, image.GetHeight() * scale, Image.Interpolation.Nearest);
                sheet.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), new Vector2I(column * cellWidth, row * cellHeight));
            }
        }

        sheet.SavePng($"{output}/weapons.png");
        GD.Print($"TOUR weapons: {styles.Length} styles, {columns} columns, cell {cellWidth}x{cellHeight}");
    }
}
