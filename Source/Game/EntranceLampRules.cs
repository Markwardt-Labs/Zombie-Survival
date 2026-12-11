namespace Markwardt.ZombieSurvival;

/// <summary>Where the lamp over a front door hangs: just over the door leaf, or beside it when a name board or a house number is there.</summary>
public static class EntranceLampRules
{
    private static readonly Vector2I fixtureSize = new(13, 12);

    // The fixture is drawn from this far above the bulb.
    private static readonly int fixtureRise = 7;

    private static readonly int beside = 9;

    /// <summary>Returns moths where the lamp they gather at hangs: those of a door lamp move with it, the others stay.</summary>
    public static AmbientLoop Moths(CityMap city, int zone, AmbientLoop loop)
    {
        foreach (GateInfo gate in city.Zones[zone].Gates.Where(g => g.Kind == GateKind.FrontDoor))
        {
            if (LampPlan.MothSpot(new Vector2(gate.Position, CityMap.BaseY - NightLights.EntranceHeight)) == loop.Position)
            {
                Vector2 spot = Spot(ArtLibrary.Facade(city.Buildings[gate.BuildingId]));
                return loop with { Position = LampPlan.MothSpot(new Vector2(gate.Position + spot.X, CityMap.BaseY - spot.Y)) };
            }
        }

        return loop;
    }

    /// <summary>Returns the pixels of the facade picture the fixture covers when its bulb hangs at a spot of <see cref="Spot"/>.</summary>
    public static Rect2I Fixture(FacadeInfo facade, Vector2 spot)
        => new(facade.DoorCenterX + (int)spot.X - (fixtureSize.X / 2), facade.Height - (int)spot.Y - fixtureRise, fixtureSize.X, fixtureSize.Y);

    /// <summary>Returns where the bulb hangs: X pixels right of the door middle and Y pixels above the base of the facade.</summary>
    public static Vector2 Spot(FacadeInfo facade)
    {
        float rise = MathF.Max(NightLights.EntranceHeight, facade.Height - facade.DoorOpening.Position.Y + 6);
        float side = (facade.DoorOpening.Size.X / 2) + beside;
        Vector2 over = new(0f, rise);
        foreach (Vector2 spot in (ReadOnlySpan<Vector2>)[over, new(side, rise), new(-side, rise), new(side, rise - 12f), new(-side, rise - 12f), new(side, rise - 24f), new(-side, rise - 24f)])
        {
            Rect2I box = Fixture(facade, spot);
            if (box.Position.X >= 0 && box.End.X <= facade.Width && !box.Intersects(facade.SignArea) && !box.Intersects(facade.NumberPlate))
            {
                return spot;
            }
        }

        return over;
    }
}
