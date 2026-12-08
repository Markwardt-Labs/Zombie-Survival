namespace Markwardt.ZombieSurvival;

public static partial class PlaceGreetings
{
    private static readonly Dictionary<string, Lines> sixth = new()
    {
        ["apiary"] = new(
            "Slowly, please. I am Mabel. The bees decide who is welcome, and so far they have said yes.",
            "There you are. The hive hummed a different note when you came up the path.",
            "You move like someone who has been stung and learned, {player}. The old watch kept a hive on the tower roof, I helped them with it.",
            "I will tell you something, {player}. The night the sirens failed the bees did not come home until dawn. I have never known them to stay out, and I have never stopped wondering what they saw."),
        ["cobbler"] = new(
            "Feet up where I can see them. I am Tully. Do not apologise for the mud, mud is a story.",
            "Back already? The left heel has more to say than you do.",
            "You wear a boot well, {player}. The old watch sent me forty pairs to resole in a week. I did them all, and none came back.",
            "I kept one pair, {player}. The captain's. He left them behind on the night of the failed sirens and walked out in his socks. I think he knew he would not need them."),
        ["mill"] = new(
            "Do not touch the sacks! Oh, you were not going to. I am Nell. Porridge is on.",
            "Look at you, flour on the boots already. Sit, sit, there is a bowl.",
            "You are one of the quiet ones, {player}. The old watch used to send a cart for my oats every drill night. Forty sacks, always.",
            "Here is the truth, {player}. On the night the sirens failed the cart came for every sack I had. They did not weigh it, which was how I knew it was no drill. Nobody had ever taken oats without weighing them."),
        ["tinsmith"] = new(
            "Mind the bench. I am Brandt. Tap it twice if it rings, three times if it does not.",
            "Good, you are back. Your canteen is still telling me about the last river.",
            "You treat tin right, {player}. The old watch asked me for a hundred whistles, all the same note. I made them and never learned why.",
            "I should say it, {player}. The whistles were for the night the sirens failed. They were meant to be blown from every roof in the city at once. I made enough for the whole district. Nobody used them."),
    };
}
