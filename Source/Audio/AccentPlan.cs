namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the sounds that sit on top of the ambience loops: footsteps that follow the ground and now and then a bird, a cricket chorus, a far siren, a church bell or a drip, chosen by the place and the hour.</summary>
public static class AccentPlan
{
    /// <summary>The seconds between two walking steps.</summary>
    public static readonly float WalkStep = 0.42f;

    /// <summary>The seconds between two running steps.</summary>
    public static readonly float RunStep = 0.27f;

    /// <summary>The fewest seconds between two accents.</summary>
    public static readonly float AccentMin = 14f;

    /// <summary>The most seconds between two accents.</summary>
    public static readonly float AccentMax = 38f;

    /// <summary>The loudness of a sound that comes from a thing, right beside it.</summary>
    public static readonly float ThingVolume = 0.75f;

    /// <summary>Returns the footstep sound for the ground of a place: grass in yards and the suburbs, wood in rooms, metal on roofs and in the subway, water in the sewers and concrete elsewhere.</summary>
    public static string Step(ZoneKind kind, AccessType access, District district, RoomType? room = null, WorldEventKind weather = WorldEventKind.None)
        => Surface(kind, weather, StepGround(kind, access, district, room));

    /// <summary>Returns the factor a footstep sound puts on how far the dead notice a walking or running player.</summary>
    public static float StepLoudness(string step)
        => step switch
        {
            "step_grass" or "step_carpet" => 0.85f,
            "step_sand" or "step_snow" => 0.9f,
            "step_wood" or "step_tile" or "step_wet" => 1.05f,
            "step_gravel" => 1.15f,
            "step_metal" or "step_water" => 1.2f,
            _ => 1f,
        };

    /// <summary>Returns what a step throws up on ground that carries further than most (see <see cref="StepLoudness"/>), or null. A running step shows every time, a walking one every other time, and a careful crouched one never.</summary>
    public static FxKind? StepKick(string step, bool running, bool crouched, int count)
        => crouched || StepLoudness(step) <= 1f || (!running && (count & 1) != 0)
            ? null
            : step switch
            {
                "step_water" or "step_wet" => FxKind.Splash,
                "step_gravel" => FxKind.Pebbles,
                "step_metal" => FxKind.Rust,
                _ => FxKind.Grit,
            };

    /// <summary>Lets the weather change the ground under the foot outdoors: snow crunches in a cold snap and rain wets concrete, gravel and sand, while grass, wood and metal keep their own sound.</summary>
    public static string Surface(ZoneKind kind, WorldEventKind weather, string ground)
    {
        if (kind is not (ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof))
        {
            return ground;
        }

        if (weather == WorldEventKind.ColdSnap)
        {
            return "step_snow";
        }

        return WorldEventPlan.Rains(weather) && ground is "step_concrete" or "step_gravel" or "step_sand" ? "step_wet" : ground;
    }

    private static string StepGround(ZoneKind kind, AccessType access, District district, RoomType? room)
        => kind switch
        {
            ZoneKind.Room => room switch
            {
                RoomType.Medical or RoomType.Bathroom or RoomType.Kitchen or RoomType.Laundry => "step_tile",
                RoomType.Office or RoomType.Lobby or RoomType.Library or RoomType.Bedroom or RoomType.Living or RoomType.Classroom or RoomType.Sanctuary => "step_carpet",
                _ => "step_wood",
            },
            ZoneKind.Yard => "step_grass",
            ZoneKind.Roof => "step_metal",
            ZoneKind.Tunnel => access switch
            {
                AccessType.Subway => "step_metal",
                AccessType.Catacomb => "step_concrete",
                _ => "step_water",
            },
            _ => district switch
            {
                District.Suburbs => "step_grass",
                District.Industrial or District.Military => "step_gravel",
                District.Waterfront => "step_sand",
                _ => "step_concrete",
            },
        };

    /// <summary>Returns whether a step kicks up a puff of dust: only a sprinting step on dry concrete, never in a storm.</summary>
    public static bool StepDust(bool running, string stepSound, bool storm)
        => running && !storm && stepSound == "step_concrete";

    /// <summary>Returns how loud a step is, from 0 to 1: running is louder, and sprinting and the stealth skill are folded in by the noise multiplier.</summary>
    public static float StepVolume(bool running, float noise)
        => Math.Clamp((running ? 0.34f : 0.2f) * noise, 0.04f, 0.5f);

    /// <summary>Picks the accent for a place and hour, or null for a silence. The same inputs and roll always give the same sound.</summary>
    public static string? Accent(ZoneKind kind, AccessType access, District district, float hour, bool storm, float roll)
    {
        bool night = hour >= 20f || hour < 5f;
        bool morning = hour is >= 5f and < 10f;
        List<string> options = [];
        switch (kind)
        {
            case ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof:
                if (storm)
                {
                    options.AddRange(["gust", "gust"]);
                    break;
                }

                if (night)
                {
                    options.AddRange(district <= District.Midtown ? ["crickets", "crickets", "dog_far", SoundPicks.Gunshot(district)] : ["dog_far", "siren_far", "gust", SoundPicks.Gunshot(district)]);
                    options.Add(district is District.Military or District.Downtown or District.Medical ? "gunburst_far" : "heli_far");
                }
                else if (morning)
                {
                    options.AddRange(district <= District.Midtown ? ["birds_a", "birds_b", "birds_a"] : ["birds_b", "gust"]);
                }
                else
                {
                    options.AddRange(district switch
                    {
                        District.Suburbs => ["birds_b", "gust", "dog_far", "banner_flap"],
                        District.Midtown or District.Downtown => ["siren_far", "gust", "clank", "heli_far", "vent_hiss"],
                        District.Industrial => ["clank", "clank", "gust", "chain_rattle", "vent_hiss"],
                        District.OldTown => ["churchbell", "gust", "birds_a", "banner_flap"],
                        District.Waterfront => ["gust", "clank", "birds_b", "gull_cry", "rope_creak"],
                        District.Military => ["gust", "siren_far", "heli_far", "chain_rattle"],
                        _ => ["gust", "siren_far", "heli_far"],
                    });
                }

                break;
            case ZoneKind.Room:
                options.AddRange(storm ? ["gust"] : ["drip", "clank"]);
                break;
            case ZoneKind.Tunnel:
                options.AddRange(access == AccessType.Subway ? ["drip", "clank", "drips"] : ["drips", "drip", "clank"]);
                break;
        }

        return options.Count == 0 ? null : options[Math.Clamp((int)(roll * options.Count), 0, options.Count - 1)];
    }

    /// <summary>Returns the accent the weather adds outdoors (or the sound of hail on a roof indoors), or null for none; callers use it before <see cref="Accent"/>, and a roll above 0.55 leaves the normal accents their turn so the weather does not fill every gap.</summary>
    public static string? WeatherAccent(WorldEventKind weather, ZoneKind kind, District district, float hour, float roll)
    {
        bool outdoors = kind is ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof;
        if (roll > 0.55f || !(outdoors || (kind == ZoneKind.Room && weather == WorldEventKind.Hail)))
        {
            return null;
        }

        bool day = hour is >= 7f and < 19f;
        float pick = roll / 0.55f;
        return weather switch
        {
            WorldEventKind.Hail => "hailpatter",
            WorldEventKind.Heatwave => day ? "cicadas" : "crickets",
            WorldEventKind.ColdSnap => pick < 0.6f ? "icecreak" : "gust",
            WorldEventKind.DustStorm => pick < 0.7f ? "dustwhisper" : "gust",
            WorldEventKind.Windstorm => pick < 0.4f ? "banner_flap" : pick < 0.7f ? "creak_a" : "clank",
            WorldEventKind.Fog => district == District.Waterfront ? "foghorn" : pick < 0.5f ? "drip" : "dog_far",
            WorldEventKind.SmokePall => pick < 0.5f ? "cough" : "siren_far",
            _ => null,
        };
    }

    /// <summary>Returns how loud an accent plays in a place, quieter when indoors and under the ground.</summary>
    public static float AccentVolume(ZoneKind kind)
        => kind switch
        {
            ZoneKind.Room => 0.3f,
            ZoneKind.Tunnel => 0.5f,
            _ => 0.6f,
        };

    /// <summary>Returns the seconds to wait for the next accent from a roll of 0 to 1.</summary>
    public static float NextAccent(float roll)
        => AccentMin + (Math.Clamp(roll, 0f, 1f) * (AccentMax - AccentMin));
}
