namespace Markwardt.ZombieSurvival;

public static partial class PlaceGreetings
{
    private static readonly Dictionary<string, Lines> seventh = new()
    {
        ["weaver"] = new(
            "Stand still, I am taking your measure. Nora. The loom is the loud one, the kettle is the quiet one.",
            "Back so soon? Your left sleeve has been talking about you.",
            "You wear wool as if you mean it, {player}. The old watch ordered two hundred coats from me, gray, no pockets.",
            "Between us, {player}: I made the coats with pockets anyway. The night the sirens failed, the watch found them, and found what I had left in them. A few of them wrote to say thank you. The letters came back unopened."),
        ["smokehouse"] = new(
            "Door shut behind you or the smoke gets out. Gus. The cat is not for sale.",
            "You smell of river. Good. Come and smell of hickory instead.",
            "You eat like someone who walks, {player}. The old watch bought pemmican by the barrel, never asked what was in it.",
            "I will tell you, {player}. The barrels they ordered the week before the sirens failed were not for the watch. They were for a hundred people who needed to leave the city on foot. They left. I never heard where they went."),
        ["cidery"] = new(
            "Sit, sit! Mind the barrel, it is shy. Bridie. The pot is on.",
            "{player}! I put the pot on when I saw you coming up the lane.",
            "You do not drink much, {player}, but you hold a cup well. The old watch bought a hundred bottles a month, for the officers.",
            "I will say it, {player}. The night the sirens failed the officers did not drink. They sat in a ring around the radio, and one of them cried. I poured, and nobody touched the cups. In the morning the radio was gone."),
        ["apothecary"] = new(
            "Do not touch the blue bottles. Dorothea. The labels are in my hand.",
            "You are pale about the eyes, {player}. Sit, I am mixing something.",
            "You follow instructions, {player}, which is rare. The old watch sent a clerk to buy a year of stock in one afternoon.",
            "I will tell you, {player}. They bought a year of syrup and smelling salts the week before the sirens failed. They were not planning for a fight. They were planning for a long night of people who could not sleep."),
        ["armorer"] = new(
            "Hands off the anvil. Hanne. Take off your hat and hold still.",
            "Your helmet has a dent in it that I can use as an argument.",
            "You carry weight well, {player}. The old watch ordered forty brigandines. I made thirty-nine.",
            "I will tell you, {player}. The fortieth I kept. A man came for it the night the sirens failed and said he was going to stand in a doorway and hold it. He paid in coin. I have not seen him since, or the coin."),
        ["farrier"] = new(
            "Mind the horse. There is no horse. Old habit. Amos.",
            "You walk like someone who needs a better stick. Come in.",
            "You grip well, {player}. The old watch sent me forty forks to sharpen, no questions.",
            "I will say it, {player}. The forks were not for the watch. They were for the wardens at the east gate, who had nothing else when the sirens failed. They held it with forks for three nights. That is the story, and nobody wrote it down."),
    };
}
