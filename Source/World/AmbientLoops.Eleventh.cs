namespace Markwardt.ZombieSurvival;

public static partial class AmbientLoops
{
    /// <summary>Where a round eleven loop sits on the prop that carries it: the offset of its top left corner in the sprite of the prop and its size.</summary>
    private readonly record struct Fitting(AmbientLoopKind Kind, int X, int Y, int Width, int Height, int Variant, float Chance);

    private static Fitting? FittingOf(string id, int seed)
        => id switch
        {
            "charging_post" => new Fitting(AmbientLoopKind.ScreenFlicker, 5, 13, 10, 12, 0, 0.8f),
            "info_kiosk" => new Fitting(AmbientLoopKind.ScreenFlicker, 5, 9, 20, 26, 1, 0.7f),
            "decon_tunnel" => new Fitting(AmbientLoopKind.VentHiss, 70, 17, 12, 20, 0, 1f),
            "flag_halfmast" => new Fitting(AmbientLoopKind.BannerSwing, 8, 24, 16, 32, seed % 3, 0.9f),
            "water_station" => new Fitting(AmbientLoopKind.TapDrip, 54, 25, 4, 16, 0, 1f),
            "airdrop_chute" => new Fitting(AmbientLoopKind.DriftSmoke, 0, 6, 14, 28, 1, 0.9f),
            "fish_drying_line" => new Fitting(AmbientLoopKind.DriftSmoke, 28, 15, 14, 30, 0, 0.9f),
            _ => null,
        };

    /// <summary>Plans the round eleven loops from their own random stream (9300, zone, 5), after every older loop so none of them moves: a faulty screen on a charging post and an info kiosk, steam from a decon tunnel, a flag at half mast, a dripping jug at a water station and a trail of smoke from a flare canister and a smoking rack. Each one sits on the painted part of its prop, mirrored with it.</summary>
    public static IReadOnlyList<AmbientLoop> PlanEleventh(CityMap city, ZoneInfo zone)
    {
        List<AmbientLoop> loops = [];
        if (zone.Kind != ZoneKind.Street)
        {
            return loops;
        }

        SeededRandom random = SeededRandom.From(city.Seed, 9300, zone.Id, 5);
        foreach (StreetProp prop in zone.StreetProps)
        {
            if (FittingOf(prop.Id, prop.Seed) is not { } fit || !random.Chance(fit.Chance))
            {
                continue;
            }

            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            float left = prop.Position.X - (def.Width / 2f) + (prop.Flip ? def.Width - fit.X - fit.Width : fit.X);
            loops.Add(new AmbientLoop(fit.Kind, new Vector2(MathF.Round(left), MathF.Round(prop.Position.Y - def.Height + fit.Y)), random.Int(1, 1000), prop.Flip, fit.Variant, prop.Position.Y));
        }

        return loops;
    }
}
