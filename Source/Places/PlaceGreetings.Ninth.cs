namespace Markwardt.ZombieSurvival;

public static partial class PlaceGreetings
{
    private static readonly Dictionary<string, Lines> ninth = new()
    {
        ["greengrocer"] = new(
            "Morning, stranger. Mind the crates, the eggs are on the bottom. Marta. Everything on the front is fresh, everything on the back is a story.",
            "Ah, you again. {player}! You have the look of someone who forgot to eat. Take a potato.",
            "You eat well when somebody puts it in front of you, {player}. The old watch bought three hundred eggs a week for the cells and never asked who laid them.",
            "I will tell you, {player}. The eggs were for the night shift, who had nothing else when the canteen closed. They ate them boiled, standing, in the dark, and nobody said it was a good meal. They said it was a meal."),
        ["butcher"] = new(
            "Door is open. Wipe your feet. Dale. Everything on the block is today, everything on the hook is yesterday and still good.",
            "Back already. {player}. You walk like someone who has not had bacon in a week. Sit.",
            "You trust a knife, {player}. The old watch had me cut for forty people on a Sunday and not a one of them said what the occasion was.",
            "I will say it, {player}. It was the last Sunday. They knew. The forty ate in silence, and when they left every plate was clean. I have not cut for more than five since."),
        ["outfitter"] = new(
            "You made it in. Tent poles in the barrel, stoves on the shelf. Jonah. Do not ask what is in the tin, it is fuel.",
            "Look who is back. {player}! You have been out in the rain, and you did not take the umbrella I offered.",
            "You carry little and carry it well, {player}. The old watch bought four hundred pairs of felt socks for a winter that never came.",
            "I will tell you, {player}. The socks were for the families who walked out along the coast road. They were not ordered by the watch. A clerk signed for them with the watch's name, and the clerk left with them."),
        ["healer"] = new(
            "Sit down first. Smell the jar before you open it. Hesper. Nothing here will cure you, but most of it will help.",
            "Still on your feet. You look tired, {player}. Sit, and I will put the kettle on for nettles.",
            "You listen, {player}, which is the whole of medicine. The old watch sent a captain here once to ask for something to help him sleep. I gave him chamomile and a story.",
            "I will tell you, {player}. He did not sleep that week, and neither did I. He came back to say the story was the better remedy. I have told it to everyone since, and I am no longer sure whose it was."),
        ["cookhouse"] = new(
            "Smell that? Skillets on the left, secrets on the right. Odette. If you are hungry, sit. If you are in a hurry, sit anyway.",
            "Hungry again. {player}. The pan is hot and the batter is ready. Do not tell me you are not hungry.",
            "You eat as if you earned it, {player}. The old watch kept a standing order for pies on the first of the month, and the first was always a bad day.",
            "I will say it, {player}. The last order was for a hundred pies, and nobody collected them. I gave them out at the gate. I stood there until the last one was gone, and then I swept up."),
        ["rider"] = new(
            "There you are. Do not lean on the bike. Rafe. The helmet is the black one, and yes, it is heavier than it looks.",
            "Back from the road. {player}. You walk like someone who does not trust their own legs. Come and look at something with wheels.",
            "You wear a jacket like you mean it, {player}. The old watch bought a dozen of my bomber jackets for the couriers.",
            "I will tell you, {player}. The couriers did not come back for them. They rode out the night the sirens failed, all twelve, to carry the word to the east gate. Nine of them got through."),
    };
}
