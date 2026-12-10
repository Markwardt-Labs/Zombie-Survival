namespace Markwardt.ZombieSurvival;

/// <summary>Chooses how a window in a back wall is dressed from the kind of building, the room, the district and how ruined it is. Pure and seeded by the window, so every peer sees the same.</summary>
public static class WindowDressingRules
{
    /// <summary>Returns the dressing and the sill of a window of a building with a ruin from 0 to 3.</summary>
    public static (WindowDressing Dressing, WindowSill Sill) Choose(BuildingType building, RoomType room, District district, int ruin, WindowInfo window)
    {
        if (window.Stained || window.Kind == WindowKind.Slit || window.Side != GateSide.North)
        {
            return (WindowDressing.Bare, WindowSill.Empty);
        }

        SeededRandom random = SeededRandom.From(window.Seed, 9803);
        if (building == BuildingType.Manor)
        {
            return (WindowDressing.Drapes, WindowSill.Empty);
        }

        BuildingType kind = BuildingTypes.InteriorOf(building);
        WindowDressing[] usual = kind switch
        {
            BuildingType.Office or BuildingType.Highrise => [WindowDressing.Blinds, WindowDressing.Blinds, WindowDressing.Roller, WindowDressing.Bare],
            BuildingType.Clinic or BuildingType.Pharmacy => [WindowDressing.Roller, WindowDressing.Blinds, WindowDressing.Bare],
            BuildingType.PoliceStation => [WindowDressing.Mesh, WindowDressing.Blinds],
            BuildingType.School => [WindowDressing.Roller, WindowDressing.Mesh, WindowDressing.Bare],
            BuildingType.Bank => [WindowDressing.Blinds, WindowDressing.Drapes, WindowDressing.Mesh],
            BuildingType.Warehouse or BuildingType.Garage or BuildingType.Hardware => [WindowDressing.Grid, WindowDressing.Grid, WindowDressing.Mesh, WindowDressing.Bare],
            BuildingType.Diner or BuildingType.Bakery => [WindowDressing.CafeCurtain, WindowDressing.CafeCurtain, WindowDressing.Roller],
            BuildingType.Bar => [WindowDressing.CafeCurtain, WindowDressing.Blinds, WindowDressing.Bare],
            BuildingType.Church or BuildingType.Library => [WindowDressing.Leaded, WindowDressing.Leaded, WindowDressing.Drapes],
            BuildingType.Theater or BuildingType.Hotel => [WindowDressing.Drapes, WindowDressing.Drapes, WindowDressing.Curtains],
            BuildingType.CornerShop or BuildingType.Supermarket or BuildingType.Laundromat => [WindowDressing.Roller, WindowDressing.Bare, WindowDressing.Mesh],
            _ => room is RoomType.Kitchen or RoomType.Bathroom
                ? [WindowDressing.CafeCurtain, WindowDressing.Roller, WindowDressing.Bare]
                : [WindowDressing.Curtains, WindowDressing.Curtains, WindowDressing.Drapes, WindowDressing.Blinds, WindowDressing.Bare],
        };
        WindowDressing dressing = usual[random.Int(0, usual.Length)];

        // The years and the people since: broken, taped and boarded windows grow commoner with ruin, and some survivor has hung a sheet over a few.
        float worn = random.Float();
        float boarded = ruin >= 3 ? 0.28f : ruin == 2 ? 0.14f : 0.03f;
        float broken = ruin >= 3 ? 0.24f : ruin == 2 ? 0.16f : ruin == 1 ? 0.07f : 0.01f;
        if (worn < boarded)
        {
            dressing = WindowDressing.Boards;
        }
        else if (worn < boarded + broken)
        {
            dressing = WindowDressing.Broken;
        }
        else if (worn < boarded + broken + 0.08f)
        {
            dressing = WindowDressing.Taped;
        }
        else if (worn < boarded + broken + (district is District.Military or District.Medical ? 0.16f : 0.12f))
        {
            dressing = WindowDressing.Sheet;
        }

        WindowSill[] sills = kind switch
        {
            BuildingType.Clinic or BuildingType.Pharmacy => [WindowSill.Bottles, WindowSill.Jars],
            BuildingType.School => [WindowSill.Jars, WindowSill.Plant, WindowSill.Books],
            BuildingType.Library or BuildingType.Office or BuildingType.Highrise => [WindowSill.Books, WindowSill.Plant],
            BuildingType.Warehouse or BuildingType.Garage or BuildingType.Hardware => [WindowSill.Can, WindowSill.Bottles],
            BuildingType.Bar or BuildingType.Diner => [WindowSill.Bottles, WindowSill.Can],
            BuildingType.Bakery => [WindowSill.Jars],
            _ => [WindowSill.Plant, WindowSill.Frame, WindowSill.Books, WindowSill.Bottles],
        };
        bool covered = dressing is WindowDressing.Boards or WindowDressing.Mesh;
        return (dressing, !covered && random.Chance(0.45f) ? sills[random.Int(0, sills.Length)] : WindowSill.Empty);
    }
}
