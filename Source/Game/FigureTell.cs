namespace Markwardt.ZombieSurvival;

/// <summary>The states of a figure that show on its body: the short conditions of a player, the weather it is dressed for and what is going on in a zombie's head. Each one has a pose, a tint, a prop on the body or a few physical particles in <see cref="FigureTells"/>.</summary>
[Flags]
public enum FigureTell : ulong
{
    /// <summary>Nothing shows.</summary>
    None = 0,

    /// <summary>Blood drips from the figure.</summary>
    Bleeding = 1u << 0,

    /// <summary>The low bit of the wear stage of the weapon in hand: nicks and rust on the head.</summary>
    WeaponWear1 = 1u << 1,

    /// <summary>The high bit of the wear stage of the weapon in hand: a crack in the head. With the low bit it is nearly broken.</summary>
    WeaponWear2 = 1u << 2,

    /// <summary>A slightly warm tint and no cold breath.</summary>
    Warm = 1u << 3,

    /// <summary>The weapon in hand is smeared with fresh blood.</summary>
    WeaponBloody = 1u << 4,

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

    /// <summary>A heavy blow is being gathered: a raised fist or hammer, a dropped shoulder or a brick held back at the ear.</summary>
    Winding = 1u << 19,

    /// <summary>A zombie follows a noise: it keeps its head turned toward it.</summary>
    Lured = 1u << 20,

    /// <summary>A zombie too hurt to regrow: it sags and lists.</summary>
    Crippled = 1u << 21,

    /// <summary>A trap or weapon has it reeling: a wobble and a head thrown back.</summary>
    Stunned = 1u << 22,

    /// <summary>A hand bell swings on its cord and rings.</summary>
    Tolling = 1u << 23,

    /// <summary>The figure shivers in cold clothes: a small shake.</summary>
    Shiver = 1u << 24,

    /// <summary>Crouched in the dark with no light on: the figure fades into the shade and a few dark motes hang about it.</summary>
    Shadowed = 1u << 25,

    /// <summary>A fast swimmer in water: rings of ripples spread from the feet.</summary>
    Wading = 1u << 26,

    /// <summary>A howler or screamer mid cry: head thrown back.</summary>
    Howling = 1u << 27,

    /// <summary>A gas mask on a protected figure: a filter canister on the face.</summary>
    Filtered = 1u << 28,

    /// <summary>Caltrop spikes in the feet: the figure limps forward with a few red drops and spikes at the ground.</summary>
    Pricked = 1u << 29,

    /// <summary>The leader of a horde: a ragged red cloth knotted at the neck that streams behind it.</summary>
    Leader = 1u << 30,

    /// <summary>Flames lick up the figure and a thin smoke rises off it.</summary>
    Burning = 1u << 31,

    /// <summary>A bright sweat band tied round the forehead: food, drink or a drill has breath coming back faster.</summary>
    Rested = 1ul << 32,

    /// <summary>A keepsake on a cord over the chest and a braced stance: calm nerves or a blessing.</summary>
    Steady = 1ul << 33,

    /// <summary>A rain poncho from the bag thrown over the clothes, hood up.</summary>
    Poncho = 1ul << 34,

    /// <summary>An umbrella from the bag held up against the rain.</summary>
    Umbrella = 1ul << 35,

    /// <summary>The winter coat from the bag pulled on in a cold snap.</summary>
    Greatcoat = 1ul << 36,

    /// <summary>A canteen from the bag slung at the hip in the heat.</summary>
    Canteen = 1ul << 37,

    /// <summary>A thermos from the bag at the hip in the cold, steaming.</summary>
    Flask = 1ul << 38,

    /// <summary>A zombie caught by the legs in broken boards or under fallen plaster: low in it and heaving to get out.</summary>
    Sunk = 1ul << 39,

    /// <summary>Nails driven through the boots into the ground, with a few red drops: the figure heaves against them.</summary>
    Nailed = 1ul << 40,

    /// <summary>A zombie that smells blood: its nose goes up and it snorts.</summary>
    Scenting = 1ul << 41,

    /// <summary>A prowler's eyes catch what light there is at night.</summary>
    Eyeshine = 1ul << 42,

    /// <summary>A raider beside themself: flushed, leaning in and snorting hard.</summary>
    Enraged = 1ul << 43,

    /// <summary>A zombie that cannot see for the glare of a flare or the smoke around it: a forearm thrown across its eyes.</summary>
    Blinded = 1ul << 44,

    /// <summary>A hungry survivor: a little hunched, and arms across the stomach when standing still.</summary>
    Hungry = 1ul << 45,

    /// <summary>A thirsty survivor: head low, and a hand to the dry throat when standing still.</summary>
    Thirsty = 1ul << 46,

    /// <summary>A tired survivor: slow and slumped, with a yawn when standing still.</summary>
    Tired = 1ul << 47,

    /// <summary>A feverish survivor: flushed, sweating and coughing.</summary>
    Fever = 1ul << 48,

    /// <summary>A wound gone bad: a stained rag on the arm with flies about it.</summary>
    BadWound = 1ul << 49,

    /// <summary>Freezing: blue with cold, shaking and hugging the arms.</summary>
    Freezing = 1ul << 50,

    /// <summary>Overheating: red faced, wiping the brow.</summary>
    Overheated = 1ul << 51,

    /// <summary>Wet clothes steaming by a fire. Worked out on each machine from the wet tell and the fires it knows, never sent.</summary>
    Steaming = 1ul << 52,
}
