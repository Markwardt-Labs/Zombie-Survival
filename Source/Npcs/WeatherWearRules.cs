namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of how people who are not players dress when the sky turns: umbrellas and rain gear in the wet, thick clothes and wool caps in a cold snap, sun hats in a heat wave and a cloth over the mouth in dust and smoke. The choice comes from the look itself, so every machine dresses a person alike and nobody changes their mind while the weather lasts. Armor stays on.</summary>
public static class WeatherWearRules
{
    /// <summary>The number of umbrella cloths.</summary>
    public static readonly int Umbrellas = 4;

    private static readonly int[] rainGear = [FigureTellRules.PonchoGarment, 39, 45];

    private static readonly int[] coldGear = [FigureTellRules.CoatGarment, 40, 37];

    private static readonly int[] coldHats = [20, 27, 21];

    private static readonly int[] sunHats = [7, 22, 28];

    private static readonly int hood = 9;

    private static readonly int scarf = 1;

    // The garments up to here are armor, which nobody takes off or covers for the weather.
    private static readonly int armorGarments = 7;

    /// <summary>Returns the umbrella a person holds up in a weather, or minus one: about four in ten of those with free hands, in rain and hail.</summary>
    public static int Umbrella(SurvivorLook look, WorldEventKind weather, bool handsFree)
        => handsFree && Wet(weather) && look.Helmet == 0 && Roll(look) % 10 < 4 ? Roll(look) / 10 % Umbrellas : -1;

    /// <summary>Returns the look of a person dressed for a weather, or the look as it is when nothing calls for a change.</summary>
    public static SurvivorLook Dress(SurvivorLook look, WorldEventKind weather, bool handsFree)
    {
        int roll = Roll(look);
        bool bare = look.Helmet == 0 && look.Headwear == 0 && look.Accessory is 0 or 6;
        bool armored = look.Vest >= 1 && look.Vest <= armorGarments;
        if (Wet(weather))
        {
            if (Umbrella(look, weather, handsFree) >= 0)
            {
                return look;
            }

            // The last two in ten own nothing for the rain but their hood.
            int garment = roll % 10 < 8 && !armored ? rainGear[roll / 7 % rainGear.Length] : look.Vest;
            return look with { Vest = garment, Accessory = bare ? hood : look.Accessory };
        }

        return weather switch
        {
            WorldEventKind.ColdSnap => look with
            {
                Vest = armored ? look.Vest : coldGear[roll % coldGear.Length],
                Accessory = bare ? coldHats[roll / 3 % coldHats.Length] : look.Accessory,
                Neck = scarf,
            },
            WorldEventKind.Heatwave when bare && roll % 4 != 0 => look with { Accessory = sunHats[roll / 4 % sunHats.Length] },
            WorldEventKind.DustStorm or WorldEventKind.SmokePall => look with { Neck = SurvivorLook.FaceCloth },
            _ => look,
        };
    }

    private static bool Wet(WorldEventKind weather)
        => WorldEventPlan.Rains(weather) || weather == WorldEventKind.Hail;

    // A number that is the same for the same look on every machine and every run.
    private static int Roll(SurvivorLook look)
    {
        int hash = (look.Shirt * 7919) + (look.Pant * 104729) + (look.HairStyle * 1299709) + (look.HairColor * 15485863) + (look.Skin * 32452843) + (look.Female ? 49979687 : 0) + (look.Build * 67867967);
        return (int)((uint)hash * 2654435761u >> 12);
    }
}
