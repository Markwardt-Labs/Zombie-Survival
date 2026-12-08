namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shoots every street of the city (or `--district=Name`) at a few x positions: `--per` shots per street (default 3), `--hour` sets the time (default 12), `--first` and `--every` pick which streets. Prints the width, gates and props of each.</summary>
    private async Task StreetSweep(GameWorld world)
    {
        world.Hud.Visible = false;
        world.Lighting.Cycle.Set(float.Parse(arguments.GetValueOrDefault("hour", "12"), System.Globalization.CultureInfo.InvariantCulture));
        world.Lighting.DebugFreezeClock = true;
        int per = int.Parse(arguments.GetValueOrDefault("per", "3"), System.Globalization.CultureInfo.InvariantCulture);
        int every = int.Parse(arguments.GetValueOrDefault("every", "1"), System.Globalization.CultureInfo.InvariantCulture);
        int first = int.Parse(arguments.GetValueOrDefault("first", "0"), System.Globalization.CultureInfo.InvariantCulture);
        string only = arguments.GetValueOrDefault("district", string.Empty);
        int index = 0;
        FrameProbe probe = new();
        AddChild(probe);
        foreach (ZoneInfo street in world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && (only.Length == 0 || z.District.ToString() == only)))
        {
            index++;
            if (index <= first || (index - first - 1) % every != 0)
            {
                continue;
            }

            GD.Print($"sweep {street.District} street {street.Id} width {street.Width} gates {street.Gates.Count} props {street.StreetProps.Count}");
            foreach (BuildingInfo building in world.City.Buildings.Where(b => b.Street == street.Id && !b.IsManor))
            {
                int height = ArtLibrary.Facade(building).Texture.GetHeight();
                if (height > CityMap.BaseY)
                {
                    GD.Print($"sweep tall {street.District} street {street.Id} {building.Type} x {building.CenterX:0} height {height} (top {CityMap.BaseY - height})");
                }
            }

            world.DebugClearZone(street.Id);
            for (int i = 0; i < per; i++)
            {
                float x = per == 1 ? street.Width * 0.5f : CityMap.Margin + 40f + (street.Width - 2f * (CityMap.Margin + 40f)) * i / (per - 1);
                world.DebugTeleport(street.Id, new Vector2(x, CityMap.LaneY + 6f));
                await Wait(0.3);
                probe.Reset();
                ulong started = Time.GetTicksMsec();
                await Wait(0.8);
                GD.Print($"sweep perf {street.District} {street.Id} #{i}: {probe.Count} frames, {(Time.GetTicksMsec() - started) / (double)Math.Max(1, probe.Count):0.0} ms average, worst {probe.MaxMilliseconds:0} ms");
                Shot($"sweep_{street.District}_{street.Id}_{i}");
            }
        }
    }
}
