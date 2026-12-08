namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Builds the small tree a speaker falls back on when no tree is made for their kind: a greeting, who they are, small talk, a survival tip and a farewell, in the words of one tone.</summary>
    internal static DialogueTree Fallback(DialogueTone tone)
    {
        (string Hello, string Who, string Talk, string Tip, string Bye) words = tone switch
        {
            DialogueTone.Friendly => ("Hello there! Good to see a friendly face.", "I am {name}, a {trade}. Happy to meet you.", "I try to keep everyone's spirits up. It is half the work of surviving.", "Share what you can. People remember kindness longer than they remember hunger.", "Take care, friend."),
            DialogueTone.Grim => ("What do you want?", "{name}. I was a {trade}. That is all you need.", "There is not much to say. We are alive. Most are not.", "Do not trust the quiet. Do not trust the loud either.", "Go."),
            DialogueTone.Jumpy => ("Oh! You scared me. Hello. Quietly, please.", "I am {name}. I was a {trade}. I am not sure what I am now.", "Do you hear things at night? It is probably nothing. Probably.", "Stay off the main roads. Keep a way out behind you.", "Be careful. Please."),
            DialogueTone.Practical => ("Good. You are here. State your business.", "{name}. {trade}. Still useful.", "I plan, I count, I check the doors. It is not exciting, but it works.", "Know your exits, carry a spare bandage and never search two rooms at once.", "Do not waste time."),
            DialogueTone.Funny => ("Well, hello! The apocalypse has not killed my sense of humor yet.", "I am {name}, a {trade} by trade and a comedian by necessity.", "I once told a joke to a zombie. Tough crowd, but it did not walk out.", "Rule one: do not die. Rule two: see rule one.", "Do not do anything I would do."),
            _ => ("Hello. You are brave, coming here.", "I am {name}. I was a {trade}. I try to help where I can.", "I pray a little, and I watch the sky. It helps more than you would think.", "Move slowly, listen first, and trust your fear. It is usually right.", "Go gently."),
        };
        string key = tone.ToString().ToLowerInvariant();
        DialogueBuilder b = new($"fallback.{key}");
        b.Node("start")
            .Say(words.Hello)
            .Choice("Who are you?", "about")
            .Choice("Just talking.", "chat")
            .Choice("Any advice?", "advice")
            .Choice("Goodbye.", "bye");
        b.Node("hub")
            .Say("Anything else?")
            .Choice("Who are you?", "about")
            .Choice("Just talking.", "chat")
            .Choice("Any advice?", "advice")
            .Choice("Goodbye.", "bye");
        b.Node("about").Say(words.Who).Choice("Back", "hub");
        b.Node("chat").Say(words.Talk).Choice("Back", "hub");
        b.Node("advice").Say(words.Tip).Choice("Back", "hub");
        b.Node("bye").Say(words.Bye).Choice("Leave", null);
        return b.Build();
    }
}
