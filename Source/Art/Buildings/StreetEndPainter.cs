namespace Markwardt.ZombieSurvival;

/// <summary>Paints the building cut off by the end of a street: a plain front with shuttered ground floor, rows of windows and a cornice, made of the wall material of the neighbouring building's district. It has no door, because nothing leads into it.</summary>
internal static class StreetEndPainter
{
    private static readonly int pitch = 26;

    private static readonly int ground = 54;

    /// <summary>Paints one end building. It touches no texture, so it can run on a worker thread.</summary>
    public static FacadeResult Paint(StreetEndSpec spec)
    {
        FacadeSpec facade = new() { Kind = spec.Kind, Seed = spec.Seed, Width = spec.Width, Ruin = 1 + (Math.Abs(spec.Seed) % 2) };
        int floors = 3 + FacadeLayout.Roll(spec.Seed, 1, 3);
        int height = ground + (pitch * (floors - 1)) + 28;
        FacadeContext f = new(facade, spec.Width, height);
        FacadeCanvas c = f.C;
        int x0 = StreetEnds.BuildingInset;
        int x1 = spec.Width - StreetEnds.BuildingInset - 1;
        int wallW = x1 - x0 + 1;
        int g0 = height - ground;
        int wallTop = g0 - (pitch * (floors - 1)) - 8;
        (WallMaterial material, bool slits, bool arches) = Style(f, spec.Kind, spec.District);
        Ramp wallR = Ramp.Of(material switch
        {
            WallMaterial.Brick => FacadeColors.Brick(f),
            WallMaterial.Concrete or WallMaterial.Corrugated => new Color(0.5f, 0.52f, 0.56f).Mixed(FacadeColors.Wall(f), 0.2f),
            _ => FacadeColors.Wall(f),
        });
        Ramp trimR = Ramp.Of(FacadeColors.Trim(f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, height - wallTop, material, wallR);

        int rx = f.Int(x0 + 8, Math.Max(x0 + 9, x1 - 30));
        switch (f.Int(0, 5))
        {
            case 0:
                FacadeRoofs.WaterTank(f, rx, wallTop + 3);
                break;
            case 1:
                FacadeRoofs.Chimney(f, rx, wallTop + 4, 14, Ramp.Of(FacadeColors.Brick(f)));
                break;
            case 2:
                FacadeRoofs.Vent(f, rx, wallTop + 2);
                break;
            case 3:
                FacadeRoofs.AcUnit(f, rx, wallTop + 2, 14);
                break;
            default:
                FacadeRoofs.Antenna(f, rx, wallTop + 2, 18);
                break;
        }

        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped), trimR, 8);
        FacadeWalls.Cornice(f, x0 + 1, wallTop + 8, wallW - 2, trimR, f.Chance(0.5f));

        int columns = Math.Max(2, wallW / 34);
        int[] cx = FacadeLayout.SlotCenters(x0 + 12, x1 - 12, columns);
        for (int i = 1; i < floors; i++)
        {
            int wy = g0 - (pitch * i) + 4;
            FacadeWalls.Band(c, x0, g0 - (pitch * i) + pitch - 1, wallW, 2, trimR);
            foreach (int x in cx)
            {
                if (slits)
                {
                    FacadeOpenings.Window(f, x - 12, wy + 5, 24, 9, trimR, sill: false);
                }
                else
                {
                    FacadeOpenings.Window(f, x - 7, wy, 14, 18, trimR, arch: arches && i == floors - 1);
                }
            }
        }

        FacadeWalls.Band(c, x0, g0 - 1, wallW, 3, trimR);
        GroundFloor(f, x0, x1, height, trimR);
        FacadeWalls.Plinth(f, x0, wallW, 7, stoneR);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 30, wallW, g0 - wallTop - 30), wallR);
        c.Outline(f.Ink);
        f.Finish();
        FacadePainter.Shade(c);
        return new FacadeResult(c.ToImage(), f.DoorX, f.DoorW, f.Name, f.SignY, f.Openings, f.Floors, f.DoorOpening, f.SignArea) { Veils = f.Veils };
    }

    private static (WallMaterial Material, bool Slits, bool Arches) Style(FacadeContext f, BuildingKind kind, District district)
        => district switch
        {
            District.Military => (WallMaterial.Concrete, true, false),
            District.Industrial => (f.Pick(WallMaterial.Corrugated, WallMaterial.Brick, WallMaterial.Brick), true, false),
            District.Medical => (f.Pick(WallMaterial.Stucco, WallMaterial.Concrete), false, false),
            District.Waterfront => (f.Pick(WallMaterial.Planks, WallMaterial.Brick, WallMaterial.Corrugated), kind is BuildingKind.Warehouse, false),
            District.OldTown => (WallMaterial.Stone, false, true),
            District.Downtown => (f.Pick(WallMaterial.Concrete, WallMaterial.Stone, WallMaterial.Brick), false, false),
            _ => kind switch
            {
                BuildingKind.House or BuildingKind.Cottage => (FacadeWalls.PickHomeMaterial(f), false, false),
                BuildingKind.Warehouse or BuildingKind.Garage => (f.Pick(WallMaterial.Corrugated, WallMaterial.Brick), true, false),
                BuildingKind.Office or BuildingKind.Highrise or BuildingKind.Bank or BuildingKind.Hotel => (f.Pick(WallMaterial.Stone, WallMaterial.Concrete), false, false),
                BuildingKind.Church or BuildingKind.Library or BuildingKind.School => (f.Pick(WallMaterial.Stone, WallMaterial.Brick), false, true),
                _ => (f.Pick(WallMaterial.Brick, WallMaterial.Brick, WallMaterial.Brick, WallMaterial.Stucco), false, f.Chance(0.25f)),
            },
        };

    /// <summary>Paints a ground floor with a rolled down steel shutter between barred windows, so the front reads as a closed shop without a door.</summary>
    private static void GroundFloor(FacadeContext f, int x0, int x1, int height, Ramp trimR)
    {
        FacadeCanvas c = f.C;
        int[] slots = FacadeLayout.SlotCenters(x0 + 6, x1 - 6, 3);
        Ramp steel = Ramp.Of(new Color(0.46f, 0.49f, 0.54f));
        int shutterW = 40;
        int shutterTop = height - 46;
        int shutterX = slots[1] - (shutterW / 2);
        c.Rect(shutterX - 2, shutterTop - 4, shutterW + 4, 6, trimR.Base);
        c.Rect(shutterX - 2, shutterTop - 4, shutterW + 4, 1, trimR.High);
        c.Rect(shutterX, shutterTop, shutterW, 38, steel.Base);
        for (int y = shutterTop + 2; y < shutterTop + 38; y += 3)
        {
            c.Rect(shutterX, y, shutterW, 1, steel.Shade);
            c.Rect(shutterX, y + 1, shutterW, 1, steel.Light);
        }

        c.Rect(shutterX, shutterTop, 1, 38, steel.Dark);
        c.Rect(shutterX + shutterW - 1, shutterTop, 1, 38, steel.Dark);
        c.Rect(shutterX + (shutterW / 2) - 3, shutterTop + 33, 6, 2, steel.High);
        c.Rect(shutterX + 6, shutterTop + 12, f.Int(8, 20), 2, FacadeColors.Neon(f).Shadowed(0.5f));
        foreach (int slot in new[] { slots[0], slots[2] })
        {
            FacadeOpenings.Window(f, slot - 8, height - 38, 16, 22, trimR, bars: true);
        }
    }
}
