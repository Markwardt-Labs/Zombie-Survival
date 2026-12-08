namespace Markwardt.ZombieSurvival;

/// <summary>The states of a figure that show on its body: the short conditions of a player, the weather it is dressed for and what is going on in a zombie's head. Each one has a pose, a tint or a few particles in <see cref="FigureTells"/>.</summary>
[Flags]
public enum FigureTell : uint
{
    /// <summary>Nothing shows.</summary>
    None = 0,

    /// <summary>Blood drips from the figure.</summary>
    Bleeding = 1u << 0,

    /// <summary>Soft green crosses rise while health comes back.</summary>
    Mending = 1u << 1,

    /// <summary>A few bright sparkles and a lighter step.</summary>
    Rested = 1u << 2,

    /// <summary>A faint warm glow around the figure.</summary>
    Warm = 1u << 3,

    /// <summary>A thin blue shimmer around the figure.</summary>
    Steady = 1u << 4,

    /// <summary>A bandage patch on the arm.</summary>
    Clotted = 1u << 5,

    /// <summary>A washed out grey figure.</summary>
    Numb = 1u << 6,

    /// <summary>A shaking figure with motion lines at the hands.</summary>
    Jittery = 1u << 7,

    /// <summary>A slumped, glazed figure with a few Z puffs.</summary>
    Drowsy = 1u << 8,

    /// <summary>A greenish, queasy figure that retches now and then.</summary>
    Sick = 1u << 9,

    /// <summary>A grip holds the feet: dust drag lines and a half speed stride.</summary>
    Slowed = 1u << 10,

    /// <summary>Green droplets rise off the figure.</summary>
    Poisoned = 1u << 11,

    /// <summary>The figure shivers in the cold and its breath shows.</summary>
    ColdBreath = 1u << 12,

    /// <summary>Sweat drops run down the face in the heat.</summary>
    Sweat = 1u << 13,

    /// <summary>The clothes are soaked: a darker figure that drips.</summary>
    Wet = 1u << 14,

    /// <summary>Out of breath: bent over with heavy puffs.</summary>
    Winded = 1u << 15,

    /// <summary>Low to the ground with a longer shadow.</summary>
    Crouched = 1u << 16,

    /// <summary>A zombie that doubts the chase keeps its head low.</summary>
    Doubt = 1u << 17,

    /// <summary>Rope or net wraps the figure and it struggles.</summary>
    Rooted = 1u << 18,

    /// <summary>A zombie knits its wounds shut: green sparkles.</summary>
    Regrowing = 1u << 19,

    /// <summary>A zombie follows a noise: it keeps its head turned toward it.</summary>
    Lured = 1u << 20,

    /// <summary>A zombie too hurt to regrow: it sags and lists.</summary>
    Crippled = 1u << 21,

    /// <summary>A trap or weapon has it reeling: a wobble and a spark.</summary>
    Stunned = 1u << 22,

    /// <summary>A hum of power from research: a faint ring of light at the feet.</summary>
    Empowered = 1u << 23,

    /// <summary>The figure shivers in cold clothes: a small shake.</summary>
    Shiver = 1u << 24,

    /// <summary>Crouched in the dark with no light on: the figure fades into the shade and a few dark motes hang about it.</summary>
    Shadowed = 1u << 25,

    /// <summary>A fast swimmer in water: rings of ripples spread from the feet.</summary>
    Wading = 1u << 26,

    /// <summary>A howler or screamer mid cry: head thrown back and rings of sound from the mouth.</summary>
    Howling = 1u << 27,

    /// <summary>A gas mask on a protected figure: a faint green sheen where the air is bad, and a filter canister glints.</summary>
    Filtered = 1u << 28,

    /// <summary>Caltrop spikes in the feet: the figure limps forward with a few red drops and steel glints at the ground.</summary>
    Pricked = 1u << 29,
}
