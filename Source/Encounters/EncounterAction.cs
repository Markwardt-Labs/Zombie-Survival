namespace Markwardt.ZombieSurvival;

/// <summary>What the local player can do at an encounter spot: the prompt, the step the host is asked to run once the hold is over, how long to hold, and what is paid from the bag. With no step the prompt only explains what is missing.</summary>
public sealed record EncounterAction(string Prompt, ActionIcon Icon, string Step = "", float Seconds = 0f, string PayItem = "", int PayCount = 0);
