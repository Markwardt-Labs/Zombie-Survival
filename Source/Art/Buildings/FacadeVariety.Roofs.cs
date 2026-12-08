namespace Markwardt.ZombieSurvival;

internal static partial class FacadeVariety
{
    /// <summary>The roof shapes (see <see cref="FacadeRoofShapes"/>: 0 mansard, 1 sawtooth, 2 dome, 3 bell tower) a kind of building can carry on a flat roof, empty for kinds that already have a shaped roof of their own.</summary>
    internal static int[] RoofShapesOf(BuildingKind kind) => kind switch
    {
        BuildingKind.Hotel => [0, 2],
        BuildingKind.Brownstone or BuildingKind.Apartments or BuildingKind.Tenement => [0],
        BuildingKind.Bank or BuildingKind.Theater => [0, 2],
        BuildingKind.Clinic => [0, 2],
        BuildingKind.Warehouse or BuildingKind.Garage or BuildingKind.Supermarket or BuildingKind.Hardware => [1],
        BuildingKind.Library => [2, 3],
        BuildingKind.School or BuildingKind.PoliceStation => [3],
        BuildingKind.Office or BuildingKind.Highrise => [0],
        _ => [],
    };

    /// <summary>Returns the random stream of the roof shape of a facade seed, which no other facade piece uses.</summary>
    internal static RandomNumberGenerator RoofRandom(int seed)
    {
        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)seed * 2891336453UL) + 17UL };
        r.Randi();
        return r;
    }

    /// <summary>Decides the roof shape of a building from the stream: the shape, its look and a size roll, or null for none. About half of the buildings that can carry a shape get one.</summary>
    internal static (int Shape, int Variant, float Roll)? PlanRoof(BuildingKind kind, RandomNumberGenerator r)
    {
        int[] shapes = RoofShapesOf(kind);
        if (shapes.Length == 0 || r.Randf() > 0.55f)
        {
            return null;
        }

        return (shapes[r.RandiRange(0, shapes.Length - 1)], r.RandiRange(0, 7), r.Randf());
    }

    /// <summary>Adds the empty rows above the picture that a planned roof shape needs when the painted roof reaches almost to the top, before the variety pass runs.</summary>
    internal static void MakeRoom(FacadeContext f)
    {
        if (f.Kind == BuildingKind.Church || f.Style != FacadeStyle.Plain || Landmarks.Is(f.Kind) || PlanRoof(f.Kind, RoofRandom(f.Seed)) is not { } plan)
        {
            return;
        }

        int highest = f.H;
        for (int x = 0; x < f.W; x++)
        {
            highest = Math.Min(highest, Top(f, x));
        }

        f.Grow(Math.Clamp(FacadeRoofShapes.Size(plan.Shape, plan.Roll).Height + 8 - highest, 0, Math.Clamp(FacadePainter.MaxHeight - f.H, 0, 40)));
    }

    /// <summary>Puts a mansard, a sawtooth, a dome or a bell tower on a flat stretch of the roof line of some buildings, from a random of its own so no other piece moves. It skips a roof with no flat stretch wide and clear enough, so shaped roofs stay as painted.</summary>
    private static void RoofShape(FacadeContext f)
    {
        RandomNumberGenerator r = RoofRandom(f.Seed);
        if (PlanRoof(f.Kind, r) is not { } plan)
        {
            return;
        }

        for (int attempt = 0; attempt < 2; attempt++)
        {
            (int width, int height) = FacadeRoofShapes.Size(plan.Shape, plan.Roll);
            if (attempt == 1)
            {
                width = Math.Max(14, width * 3 / 4);
                height = Math.Max(9, height * 3 / 4);
            }

            if (width > f.W - 20 || !FlatSpot(f, r, width, height + 3, out int x, out int top))
            {
                continue;
            }

            Rect2I box = FacadeRoofShapes.Draw(f, plan.Shape, x, top, width, height, plan.Variant);
            f.AddRoofItem(plan.Shape switch { 0 => "Mansard", 1 => "Sawtooth", 2 => "Dome", _ => "BellTower" }, x, width, top, top - height);
            f.Use(box.Position.X, box.Position.Y, box.Size.X, box.Size.Y);
            return;
        }
    }
}
