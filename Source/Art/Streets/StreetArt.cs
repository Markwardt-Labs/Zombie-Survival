namespace Markwardt.ZombieSurvival;

/// <summary>Paints the outdoor props of the city; every sprite is exactly the catalog size with its ground contact on the bottom row.</summary>
public static class StreetArt
{
    /// <summary>Paints one prop, deterministic for the seed.</summary>
    public static PixelCanvas Prop(string propId, int seed)
    {
        StreetPropDef def = StreetPropCatalog.Get(propId);
        PixelCanvas canvas = new(def.Width, def.Height);
        RandomNumberGenerator random = StreetPalette.Random(Stable(propId) + (seed * 7919));
        switch (propId)
        {
            case "tree_oak":
                StreetTrees.Oak(canvas, random, seed);
                break;
            case "tree_dead":
                StreetTrees.Dead(canvas, random);
                break;
            case "bush":
                StreetTrees.Bush(canvas, random, seed);
                break;
            case "lamp_post":
                StreetPoles.Lamp(canvas, random, seed);
                break;
            case "stop_sign":
                StreetPoles.StopSign(canvas, random);
                break;
            case "car_sedan":
                StreetVehicles.Sedan(canvas, random, seed, false);
                break;
            case "car_wreck":
                StreetVehicles.Sedan(canvas, random, seed, true);
                break;
            case "car_van":
                StreetVehicles.Van(canvas, random, seed);
                break;
            case "truck":
                StreetVehicles.Truck(canvas, random, seed);
                break;
            case "barricade_wood":
                StreetBarriers.Wood(canvas, random);
                break;
            case "barricade_sandbags":
                StreetBarriers.Sandbags(canvas, random);
                break;
            case "cone":
                StreetBarriers.Cone(canvas, random, seed);
                break;
            case "debris":
                StreetBarriers.Debris(canvas, random);
                break;
            case "fence_chain":
                StreetBarriers.Fence(canvas, random);
                break;
            case "crate_pile":
                StreetBarriers.Crates(canvas, random);
                break;
            case "bench":
                StreetFurniture.Bench(canvas, random);
                break;
            case "hydrant":
                StreetFurniture.Hydrant(canvas, random, seed);
                break;
            case "trash_can":
                StreetFurniture.TrashCan(canvas, random, seed);
                break;
            case "dumpster":
                StreetFurniture.Dumpster(canvas, random, seed);
                break;
            case "mailbox":
                StreetFurniture.Mailbox(canvas, random, seed);
                break;
            case "news_box":
                StreetFurniture.NewsBox(canvas, random, seed);
                break;
            case "bus_stop":
                StreetFurniture.BusStop(canvas, random);
                break;
            case "phone_booth":
                StreetFurniture.PhoneBooth(canvas, random);
                break;
            case "planter":
                StreetFurniture.Planter(canvas, random);
                break;
            default:
                canvas.Rect(2, 2, canvas.Width - 4, canvas.Height - 3, StreetPalette.Rust.Mid);
                canvas.Outline(StreetPalette.Outline);
                break;
        }

        return canvas;
    }

    private static int Stable(string text)
    {
        int hash = 17;
        foreach (char ch in text)
        {
            hash = (hash * 31) + ch;
        }

        return hash & 0xffffff;
    }
}
