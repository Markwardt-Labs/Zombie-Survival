namespace Markwardt.ZombieSurvival;

/// <summary>What a choice does to the world. The kinds are plain data so an effect can be sent to the host as a name and a text.</summary>
public enum DialogueEffectKind
{
    /// <summary>Gives the player items.</summary>
    Give,

    /// <summary>Takes items from the player's bag.</summary>
    Take,

    /// <summary>Takes some items and gives others.</summary>
    Swap,

    /// <summary>Gives experience to a skill.</summary>
    Xp,

    /// <summary>Heals the player.</summary>
    Heal,

    /// <summary>Changes how much the speaker trusts the players.</summary>
    Trust,

    /// <summary>Adds contract reputation.</summary>
    Reputation,

    /// <summary>Sets a flag that later talks can ask about.</summary>
    Flag,

    /// <summary>Recruits the speaker, paying what they ask for.</summary>
    Recruit,

    /// <summary>Opens the trade panel of the trader over the talk.</summary>
    OpenTrade,

    /// <summary>Opens the contract board and ends the talk.</summary>
    OpenBoard,

    /// <summary>Asks the speaker for a request.</summary>
    AskRequest,

    /// <summary>Adds a rumour to the journal.</summary>
    Reveal,

    /// <summary>Adds a hint to the journal.</summary>
    Hint,

    /// <summary>Gives the speaker a role.</summary>
    Role,

    /// <summary>Tells the party to hold or follow.</summary>
    Hold,

    /// <summary>Counts one use of a limited service today, so the same service cannot be had again past its daily limit.</summary>
    Use,

    /// <summary>Cures the sickness of the player.</summary>
    Cure,

    /// <summary>Repairs the held weapon.</summary>
    Repair,

    /// <summary>Mends the worn armor.</summary>
    Mend,

    /// <summary>Fits a mod to the held weapon, taking the materials of the mod.</summary>
    Mod,

    /// <summary>Gives the player a full rest: health and stamina.</summary>
    Rest,

    /// <summary>Gives the player a strength for a few minutes.</summary>
    Buff,

    /// <summary>Stakes items on the dice: the same number again comes back as a prize when the dice fall right.</summary>
    Wager,

    /// <summary>Heals and feeds the dog that walks with the player.</summary>
    Care,

    /// <summary>Opens a shop, craft or services panel over the talk, listing the choices of some nodes of the tree as rows.</summary>
    OpenPanel,
}

/// <summary>One effect of a choice or a node: what it is and its arguments.</summary>
/// <param name="Kind">What the effect does.</param>
/// <param name="Arg">The item, skill, flag, rumour, hint or role it is about.</param>
/// <param name="Amount">How many, how much, or for <see cref="DialogueEffectKind.Hold"/> one to hold and zero to follow.</param>
/// <param name="Arg2">The item given by a swap.</param>
/// <param name="Amount2">How many of the item given by a swap.</param>
public sealed record DialogueEffect(DialogueEffectKind Kind, string Arg = "", int Amount = 0, string Arg2 = "", int Amount2 = 0)
{
    /// <summary>Gets whether the effect is sent to the host, which owns what it changes.</summary>
    public bool IsHostState
        => Kind is DialogueEffectKind.Give or DialogueEffectKind.Swap or DialogueEffectKind.Trust or DialogueEffectKind.Reputation or DialogueEffectKind.Flag or DialogueEffectKind.Recruit or DialogueEffectKind.AskRequest or DialogueEffectKind.Role or DialogueEffectKind.Hold or DialogueEffectKind.Use or DialogueEffectKind.Wager or DialogueEffectKind.Care;

    /// <summary>Gets whether the effect ends the talk.</summary>
    public bool Closes
        => Kind is DialogueEffectKind.OpenBoard;

    /// <summary>Writes the arguments as the text sent with the effect name.</summary>
    public string Encode()
        => string.Join('|', Arg, Amount.ToString(System.Globalization.CultureInfo.InvariantCulture), Arg2, Amount2.ToString(System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>Reads an effect from its kind name and <see cref="Encode"/> text, or returns null when they are not valid.</summary>
    public static DialogueEffect? Decode(string kind, string text)
    {
        string[] parts = text.Split('|');
        if (!Enum.TryParse(kind, out DialogueEffectKind parsed) || !Enum.IsDefined(parsed) || parts.Length != 4
            || !int.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture, out int amount) || !int.TryParse(parts[3], System.Globalization.CultureInfo.InvariantCulture, out int amount2))
        {
            return null;
        }

        return new DialogueEffect(parsed, parts[0], amount, parts[2], amount2);
    }
}

/// <summary>Short ways to write the effects of a dialogue.</summary>
public static class Fx
{
    /// <summary>The node of the trader tree whose swaps the trade panel lists beside the deals of the stall.</summary>
    public static readonly string TradeSwapsNode = "swaps";

    /// <summary>Gives items.</summary>
    public static DialogueEffect Give(string item, int count = 1)
        => new(DialogueEffectKind.Give, item, count);

    /// <summary>Takes items from the bag.</summary>
    public static DialogueEffect Take(string item, int count = 1)
        => new(DialogueEffectKind.Take, item, count);

    /// <summary>Takes items and gives others for them.</summary>
    public static DialogueEffect Swap(string takeItem, int takeCount, string giveItem, int giveCount)
        => new(DialogueEffectKind.Swap, takeItem, takeCount, giveItem, giveCount);

    /// <summary>Gives skill experience.</summary>
    public static DialogueEffect Xp(SkillKind kind, int amount)
        => new(DialogueEffectKind.Xp, kind.ToString(), amount);

    /// <summary>Heals the player.</summary>
    public static DialogueEffect Heal(int amount)
        => new(DialogueEffectKind.Heal, string.Empty, amount);

    /// <summary>Changes the trust of the speaker.</summary>
    public static DialogueEffect Trust(int amount = 1)
        => new(DialogueEffectKind.Trust, string.Empty, amount);

    /// <summary>Adds contract reputation points.</summary>
    public static DialogueEffect Reputation(int amount)
        => new(DialogueEffectKind.Reputation, string.Empty, amount);

    /// <summary>Sets a flag; {id} in the name stands for the speaker.</summary>
    public static DialogueEffect Flag(string flag)
        => new(DialogueEffectKind.Flag, flag);

    /// <summary>Recruits the speaker.</summary>
    public static DialogueEffect Recruit()
        => new(DialogueEffectKind.Recruit);

    /// <summary>Opens the trade panel over the talk.</summary>
    public static DialogueEffect OpenTrade()
        => new(DialogueEffectKind.OpenTrade, string.Empty, 0, TradeSwapsNode);


    /// <summary>Opens the contract board.</summary>
    public static DialogueEffect OpenBoard()
        => new(DialogueEffectKind.OpenBoard);

    /// <summary>Asks the speaker for something to do.</summary>
    public static DialogueEffect AskRequest()
        => new(DialogueEffectKind.AskRequest);

    /// <summary>Adds a rumour to the journal.</summary>
    public static DialogueEffect Reveal(string rumor)
        => new(DialogueEffectKind.Reveal, rumor);

    /// <summary>Adds a hint to the journal.</summary>
    public static DialogueEffect Hint(string id)
        => new(DialogueEffectKind.Hint, id);

    /// <summary>Gives the speaker a role.</summary>
    public static DialogueEffect Role(SurvivorRole role)
        => new(DialogueEffectKind.Role, role.ToString());

    /// <summary>Tells the party to hold its ground or follow.</summary>
    public static DialogueEffect Hold(bool hold)
        => new(DialogueEffectKind.Hold, string.Empty, hold ? 1 : 0);

    /// <summary>Counts a use of a limited service of the speaker today, such as mod or lesson.</summary>
    public static DialogueEffect Use(string key)
        => new(DialogueEffectKind.Use, key);

    /// <summary>Cures sickness.</summary>
    public static DialogueEffect Cure()
        => new(DialogueEffectKind.Cure);

    /// <summary>Repairs the held weapon by a share of its condition.</summary>
    public static DialogueEffect Repair(int percent = 100)
        => new(DialogueEffectKind.Repair, string.Empty, percent);

    /// <summary>Mends every worn piece of armor by a share of its condition.</summary>
    public static DialogueEffect Mend(int percent = 100)
        => new(DialogueEffectKind.Mend, string.Empty, percent);

    /// <summary>Fits a mod to the held weapon.</summary>
    public static DialogueEffect Mod(string mod)
        => new(DialogueEffectKind.Mod, mod);

    /// <summary>Restores health and stamina.</summary>
    public static DialogueEffect Rest()
        => new(DialogueEffectKind.Rest);

    /// <summary>Gives a buff for a few minutes.</summary>
    public static DialogueEffect Buff(PlaceBuffKind kind)
        => new(DialogueEffectKind.Buff, kind.ToString());

    /// <summary>Stakes items on the dice. The stake is taken, and a won wager gives back double.</summary>
    public static DialogueEffect Wager(string item, int count)
        => new(DialogueEffectKind.Wager, item, count);

    /// <summary>Heals and feeds the dog of the player.</summary>
    public static DialogueEffect Care()
        => new(DialogueEffectKind.Care);

    /// <summary>Opens a panel over the talk that lists the action choices of the given nodes as rows.</summary>
    public static DialogueEffect OpenPanel(PanelKind kind, params string[] nodes)
        => new(DialogueEffectKind.OpenPanel, kind.ToString(), 0, string.Join(',', nodes));
}

/// <summary>What the dialogue effects act on. The game implements it with the host authoritative paths, tests with a recording fake.</summary>
public interface IDialogueHost
{
    /// <summary>Takes items from the local bag.</summary>
    void Take(string item, int count);

    /// <summary>Gives items to the local player through the host.</summary>
    void Give(int speaker, string item, int count);

    /// <summary>Gives skill experience to the local player.</summary>
    void Xp(SkillKind kind, int amount);

    /// <summary>Heals the local player.</summary>
    void Heal(float amount);

    /// <summary>Changes the trust of a speaker.</summary>
    void Trust(int speaker, int amount);

    /// <summary>Adds contract reputation.</summary>
    void Reputation(int amount);

    /// <summary>Sets a flag.</summary>
    void SetFlag(string flag);

    /// <summary>Recruits a waiting survivor.</summary>
    void Recruit(int speaker);

    /// <summary>Opens the trade panel.</summary>
    void OpenTrade();

    /// <summary>Opens the contract board.</summary>
    void OpenBoard();

    /// <summary>Asks a member for a request.</summary>
    void AskRequest(int speaker);

    /// <summary>Adds a rumour to the journal of the local player.</summary>
    void Reveal(string rumor);

    /// <summary>Adds a hint to the journal of the local player.</summary>
    void ShowHint(string id);

    /// <summary>Gives a member a role.</summary>
    void SetRole(int speaker, SurvivorRole role);

    /// <summary>Tells the local party to hold or follow.</summary>
    void SetHold(bool hold);

    /// <summary>Counts a use of a limited service of a speaker today.</summary>
    void Use(int speaker, string key);

    /// <summary>Cures the sickness of the local player.</summary>
    void Cure();

    /// <summary>Repairs the weapon the local player holds by a share of its condition.</summary>
    void Repair(int percent);

    /// <summary>Mends the armor the local player wears by a share of its condition.</summary>
    void Mend(int percent);

    /// <summary>Fits a mod to the held weapon of the local player, taking its materials.</summary>
    void FitMod(string mod);

    /// <summary>Restores the health and stamina of the local player.</summary>
    void Rest();

    /// <summary>Starts a buff on the local player.</summary>
    void Buff(PlaceBuffKind kind);

    /// <summary>Takes a stake from the local bag and gives back double when the dice of a speaker fall right.</summary>
    void Wager(int speaker, string item, int count);

    /// <summary>Heals and feeds the dog of the local player.</summary>
    void CareForDog();

    /// <summary>Opens a panel over the talk for the action choices of some nodes of the tree.</summary>
    void OpenPanel(PanelKind kind, IReadOnlyList<string> nodes);
}

/// <summary>Runs dialogue effects on a host.</summary>
public static class DialogueEffects
{
    /// <summary>Runs one effect for a speaker. Returns whether the talk ends because of it.</summary>
    public static bool Apply(DialogueEffect effect, int speaker, IDialogueHost host)
    {
        switch (effect.Kind)
        {
            case DialogueEffectKind.Give:
                host.Give(speaker, effect.Arg, effect.Amount);
                break;
            case DialogueEffectKind.Take:
                host.Take(effect.Arg, effect.Amount);
                break;
            case DialogueEffectKind.Swap:
                host.Take(effect.Arg, effect.Amount);
                host.Give(speaker, effect.Arg2, effect.Amount2);
                break;
            case DialogueEffectKind.Xp:
                if (Enum.TryParse(effect.Arg, out SkillKind skill))
                {
                    host.Xp(skill, effect.Amount);
                }

                break;
            case DialogueEffectKind.Heal:
                host.Heal(effect.Amount);
                break;
            case DialogueEffectKind.Trust:
                host.Trust(speaker, effect.Amount);
                break;
            case DialogueEffectKind.Reputation:
                host.Reputation(effect.Amount);
                break;
            case DialogueEffectKind.Flag:
                host.SetFlag(effect.Arg.Replace("{id}", speaker.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal));
                break;
            case DialogueEffectKind.Recruit:
                host.Recruit(speaker);
                break;
            case DialogueEffectKind.OpenTrade:
                host.OpenTrade();
                break;
            case DialogueEffectKind.OpenBoard:
                host.OpenBoard();
                break;
            case DialogueEffectKind.AskRequest:
                host.AskRequest(speaker);
                break;
            case DialogueEffectKind.Reveal:
                host.Reveal(effect.Arg);
                break;
            case DialogueEffectKind.Hint:
                host.ShowHint(effect.Arg);
                break;
            case DialogueEffectKind.Role:
                if (Enum.TryParse(effect.Arg, out SurvivorRole role))
                {
                    host.SetRole(speaker, role);
                }

                break;
            case DialogueEffectKind.Hold:
                host.SetHold(effect.Amount != 0);
                break;
            case DialogueEffectKind.Use:
                host.Use(speaker, effect.Arg);
                break;
            case DialogueEffectKind.Cure:
                host.Cure();
                break;
            case DialogueEffectKind.Repair:
                host.Repair(effect.Amount);
                break;
            case DialogueEffectKind.Mend:
                host.Mend(effect.Amount);
                break;
            case DialogueEffectKind.Mod:
                host.FitMod(effect.Arg);
                break;
            case DialogueEffectKind.Rest:
                host.Rest();
                break;
            case DialogueEffectKind.Buff:
                if (Enum.TryParse(effect.Arg, out PlaceBuffKind buff))
                {
                    host.Buff(buff);
                }

                break;
            case DialogueEffectKind.Wager:
                host.Wager(speaker, effect.Arg, effect.Amount);
                break;
            case DialogueEffectKind.Care:
                host.CareForDog();
                break;
            case DialogueEffectKind.OpenPanel:
                if (Enum.TryParse(effect.Arg, out PanelKind panel))
                {
                    host.OpenPanel(panel, effect.Arg2.Split(',', StringSplitOptions.RemoveEmptyEntries));
                }

                break;
        }

        return effect.Closes;
    }
}
