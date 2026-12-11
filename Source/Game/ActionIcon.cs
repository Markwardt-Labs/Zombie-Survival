namespace Markwardt.ZombieSurvival;

/// <summary>The picture of an action in the marker over an interaction target. Each value is a verb the player does, not the object it is done to.</summary>
public enum ActionIcon
{
    /// <summary>No icon.</summary>
    None = 0,

    /// <summary>A door ajar: open a door.</summary>
    Open,

    /// <summary>A shut door: close a door.</summary>
    Close,

    /// <summary>An arrow through a door frame: go through a door, gate, alley, boat or any other way to another place.</summary>
    Travel,

    /// <summary>The same frame with an arrow up: stairs, ladders and manholes that lead up.</summary>
    TravelUp,

    /// <summary>The same frame with an arrow down: stairs, ladders and manholes that lead down.</summary>
    TravelDown,

    /// <summary>A magnifier: search a container, prop, stash or cache.</summary>
    Search,

    /// <summary>A head peeking over a box: hide, or come out of hiding.</summary>
    Hide,

    /// <summary>An arrow into a tray: take, pick up, collect, forage or fish.</summary>
    Take,

    /// <summary>A speech bubble: talk.</summary>
    Talk,

    /// <summary>A speech bubble with a plus: recruit.</summary>
    Recruit,

    /// <summary>Two arrows the other way round: trade, give, offer or hand over.</summary>
    Trade,

    /// <summary>A finger on a button: operate something (a switch, radio, valve, board or map).</summary>
    Use,

    /// <summary>A bed: rest and save.</summary>
    Rest,

    /// <summary>A hammer: craft, build and plan upgrades.</summary>
    Craft,

    /// <summary>A hammer with a plus: repair.</summary>
    Repair,

    /// <summary>Planks across: barricade.</summary>
    Barricade,

    /// <summary>A crowbar lifting planks: remove a barricade.</summary>
    Unbarricade,

    /// <summary>An arrow pushing a block against a door: brace.</summary>
    Brace,

    /// <summary>A closed red padlock: lock.</summary>
    Lock,

    /// <summary>An open green padlock: unlock or pick a lock.</summary>
    Unlock,

    /// <summary>A cracking block: smash, pry, force or clear.</summary>
    Smash,

    /// <summary>A flame: sit by a campfire.</summary>
    Fire,

    /// <summary>A fork and knife: eat.</summary>
    Eat,

    /// <summary>A red cross: dress a wound.</summary>
    Heal,

    /// <summary>A bone: feed or befriend a dog.</summary>
    Pet,

    /// <summary>A page of text: read or look at something.</summary>
    Read,

    /// <summary>A crossed circle: the action is not possible now.</summary>
    Blocked,

    /// <summary>A drop of water: drink.</summary>
    Drink,

    /// <summary>A bottle half full: fill a bottle.</summary>
    Fill,
}
