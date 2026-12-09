namespace Markwardt.ZombieSurvival;

public sealed partial class AutoPilot
{
    /// <summary>Generates the shared seeds and twelve more cities and prints what none of them ever places (street props, set pieces, loops, critters, ground marks, interior props) as `COVERAGE FAIL` lines, then `coverage: ok` or `coverage: N FAIL`. `--seeds=1,2,3` audits other seeds; `--part=time` prints the generation time and the number of streets whose coverage was rolled back; `--part=shots` (`--per=N`, `--district=Name`) keeps shots beside props the pass added, as `cov_District_street_prop.png`.</summary>
    private async Task Coverage(GameWorld world)
    {
        await Wait(0.2);
        int[] seeds = arguments.GetValueOrDefault("seeds") is { } list ? [.. list.Split(',').Select(int.Parse)] : [4, 15, 12345, .. CoverageAudit.MoreSeeds];

        if (arguments.GetValueOrDefault("part") == "time")
        {
            StartupTrace.TakeTotals();
            foreach (int seed in new[] { 12345, 4, 15, 12345, 4, 15 })
            {
                System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();
                long cpu = ThreadCpuNanoseconds();
                CityMap built = CityMap.Generate(seed);
                GD.Print($"TIME generate {seed}: {clock.ElapsedMilliseconds} ms wall, {(ThreadCpuNanoseconds() - cpu) / 1000000} ms main thread cpu (fallbacks {built.CoverageFallbacks})");
            }

            foreach ((string name, double total, int count, double worst) in StartupTrace.TakeTotals().OrderByDescending(t => t.Total).Take(30))
            {
                GD.Print($"TIME scope {total / 6.0,8:0.0} ms per city  x{count / 6.0,-6:0.#} {name}");
            }

            return;
        }

        if (arguments.GetValueOrDefault("part") == "shots")
        {
            await CoverageShots(world);
            return;
        }

        List<CityMap> cities = [];
        foreach (int seed in seeds)
        {
            cities.Add(seed == world.City.Seed ? world.City : CityMap.Generate(seed));
        }

        CoverageReport report = CoverageAudit.Of(cities);
        int fails = 0;
        foreach (string line in CoverageAudit.Describe(report))
        {
            GD.Print(line);
            fails += line.Contains("COVERAGE FAIL", StringComparison.Ordinal) ? 1 : 0;
        }

        GD.Print(fails == 0 ? "coverage: ok" : $"coverage: {fails} FAIL");
    }

    // The time this thread has spent on a processor, which stays near the same when other programs share the machine; zero where /proc has no such file.
    private static long ThreadCpuNanoseconds()
        => long.TryParse(System.IO.File.Exists("/proc/thread-self/schedstat") ? System.IO.File.ReadAllText("/proc/thread-self/schedstat").Split(' ')[0] : "0", out long value) ? value : 0;

    // Stands the player beside props the coverage pass added, a few of different kinds in every district of the tour city, and keeps a shot of each, so the new props can be checked for floating, overlap with doors and wrong scale.
    private async Task CoverageShots(GameWorld world)
    {
        world.Hud.Visible = false;
        world.Lighting.Cycle.Set(float.Parse(arguments.GetValueOrDefault("hour", "12"), System.Globalization.CultureInfo.InvariantCulture));
        world.Lighting.DebugFreezeClock = true;
        int per = int.Parse(arguments.GetValueOrDefault("per", "6"), System.Globalization.CultureInfo.InvariantCulture);
        string only = arguments.GetValueOrDefault("district", string.Empty);
        foreach (District district in Enum.GetValues<District>().Where(d => only.Length == 0 || d.ToString() == only))
        {
            List<(ZoneInfo Street, StreetProp Prop)> picks = [];
            HashSet<string> ids = [];
            foreach (ZoneInfo street in world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.District == district))
            {
                foreach (StreetProp prop in street.CoverageProps.OrderByDescending(p => StreetPropCatalog.Get(p.Id).Width * StreetPropCatalog.Get(p.Id).Height))
                {
                    if (ids.Add(prop.Id) && picks.Count(p => p.Street == street) < (per + 1) / 2)
                    {
                        picks.Add((street, prop));
                    }
                }
            }

            foreach ((ZoneInfo street, StreetProp prop) in picks.OrderBy(p => p.Prop.Id, StringComparer.Ordinal).Take(per * 2))
            {
                world.DebugClearZone(street.Id);
                world.DebugTeleport(street.Id, new Vector2(prop.Position.X, CityMap.LaneY + 6f));
                await Wait(0.5);
                GD.Print($"COVSHOT {district} street {street.Id} {prop.Id} at {prop.Position}");
                Shot($"cov_{district}_{street.Id}_{prop.Id}");
            }
        }
    }
}
