namespace Markwardt.ZombieSurvival;

/// <summary>The hints of staying alive: each waits until the body has first complained of it.</summary>
internal static class HintPlanSurvival
{
    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "hunger", Title = "An empty stomach", Text = "Hunger slows your breath, and starving wears your health away. Eat from the bag with its number key. Hot and hearty food fills you most, and the Character page shows how fed, watered, rested and warm you are.", When = c => c.Needs.HasFlag(SurvivalSigns.Hungry) },
        new() { Id = "thirst", Title = "Thirst comes first", Text = "You thirst sooner than you hunger, and sooner still in the heat or with a fever. Taps, coolers, hydrants, fountains and wells can be drunk from where they stand, or fill an empty bottle; brown or green water can make you sick. Rain barrels give clean water too.", When = c => c.Needs.HasFlag(SurvivalSigns.Thirsty) },
        new() { Id = "weariness", Title = "Dead on your feet", Text = "Sleep gives your rest back: a safehouse bed, the base, an outpost cot or a bedroll. Sitting by a fire helps too, and coffee will carry you for a while.", When = c => c.Needs.HasFlag(SurvivalSigns.Tired) },
        new() { Id = "coldnights", Title = "The cold creeps in", Text = "Nights are cold in the open, and rain, wet clothes and cold snaps make them bitter. Get indoors or to a fire, wear something warm and take a hot meal. Stay frozen too long and a fever follows.", When = c => c.Needs.HasFlag(SurvivalSigns.Cold) },
        new() { Id = "hotdays", Title = "Out of the sun", Text = "In a heat wave stay under a roof. Heavy plate cooks you, a sun hat and a canteen cool you, and you will want far more water.", When = c => c.Needs.HasFlag(SurvivalSigns.Hot) },
        new() { Id = "soaked", Title = "Soaked to the skin", Text = "Rain and sewer water soak your clothes, and wet clothes let the cold in. A poncho, an umbrella or an oilskin keeps the rain off. You dry indoors, and quickly by a fire.", When = c => c.Needs.HasFlag(SurvivalSigns.Wet) },
        new() { Id = "chill", Title = "Burning up", Text = "A bad chill has become a fever. Fever brew, willow bark tea, chicken soup, aspirin or antibiotics break it. Warmth and rest shorten it.", When = c => c.Needs.HasFlag(SurvivalSigns.Fever) },
        new() { Id = "badwound", Title = "Bind it before it turns", Text = "A cut left to stop bleeding on its own can fester. Bandage a bleed at once. Once it has turned, only something that cleans it will do: antiseptic, iodine, a salve, honey or a medkit.", When = c => c.Needs.HasFlag(SurvivalSigns.Festering) },
    ];
}
