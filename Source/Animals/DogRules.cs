namespace Markwardt.ZombieSurvival;

/// <summary>Where a befriended dog goes: along with its owner, to guard the base, or nowhere because there is no room.</summary>
public enum DogJoin
{
    Companion,
    Base,
    Refused,
}

/// <summary>The numbers and pure rules of the stray dogs: befriending, hunger, barking, biting and guarding the base.</summary>
public static class DogRules
{
    /// <summary>The most dogs that walk along with one player.</summary>
    public static readonly int MaxPerPlayer = 1;

    /// <summary>The most dogs that guard the base gate.</summary>
    public static readonly int MaxAtBase = 3;

    /// <summary>The seconds a player holds out food to a stray before it trusts them.</summary>
    public static readonly float BefriendSeconds = 3f;

    /// <summary>How close the player must be to the stray to offer food.</summary>
    public static readonly float FoodReach = 70f;

    /// <summary>How far away a dog notices a zombie and barks.</summary>
    public static readonly float BarkRadius = 260f;

    /// <summary>The seconds before a dog may bark again at the same group of zombies.</summary>
    public static readonly float BarkCooldown = 9f;

    /// <summary>The seconds the warning marker stays up.</summary>
    public static readonly float AlertSeconds = 3f;

    /// <summary>The seconds between two bites.</summary>
    public static readonly float BiteCooldown = 1.2f;

    /// <summary>How far a bite reaches.</summary>
    public static readonly float BiteReach = 30f;

    /// <summary>The least damage of one bite.</summary>
    public static readonly float BiteMin = 3f;

    /// <summary>The most damage of one bite.</summary>
    public static readonly float BiteMax = 6f;

    /// <summary>The health of a dog.</summary>
    public static readonly float MaxHealth = 40f;

    /// <summary>The share of health below which a dog runs from the fight.</summary>
    public static readonly float FleeFraction = 0.3f;

    /// <summary>The seconds a dog that was put down lies before it gets up.</summary>
    public static readonly float DownSeconds = 40f;

    /// <summary>The share of health a dog stands up with.</summary>
    public static readonly float StandFraction = 0.5f;

    /// <summary>The seconds one meal lasts without a kitchen.</summary>
    public static readonly float MealSeconds = 2400f;

    /// <summary>The seconds one meal lasts at a base with a kitchen.</summary>
    public static readonly float KitchenMealSeconds = 3600f;

    /// <summary>The seconds a dog sits at its bowl over a meal.</summary>
    public static readonly float EatSeconds = 7f;

    /// <summary>The seconds between two tries to find a meal in the stash for a hungry dog.</summary>
    public static readonly float RetrySeconds = 5f;

    /// <summary>How close a dog must come to an unfound stash or unsearched container to sit and mark it.</summary>
    public static readonly float SniffRadius = 90f;

    /// <summary>How far from itself a dog goes after a zombie.</summary>
    public static readonly float EngageRadius = 200f;

    /// <summary>How far from its owner a dog goes after a zombie.</summary>
    public static readonly float LeashRadius = 420f;

    /// <summary>The distance in a zone beyond which a dog is brought back beside its owner.</summary>
    public static readonly float SnapDistance = 520f;

    /// <summary>The defense a dog at the base adds to the raid defense while it is fed and on its feet.</summary>
    public static readonly int GuardDefense = 1;

    private static readonly string[] food = ["dogbiscuit", "fish", "rabbit", "beans", "fruit", "jerky", "soup", "cookedfish", "cookedrabbit", "meal", "eel", "smokedeel", "pigeon", "roastpigeon"];

    private static readonly string[] names = ["Rex", "Scout", "Duke", "Bella", "Ghost", "Biscuit", "Tank", "Pepper", "Ranger", "Juno", "Moose", "Ash", "Sarge", "Maple", "Bandit", "Clover"];

    /// <summary>Gets the items a dog eats, cheapest first, which is the order the stash is searched for a meal.</summary>
    public static IReadOnlyList<string> Food => food;

    /// <summary>Returns whether a dog eats an item: any cooked food or canned item, and raw fish or rabbit.</summary>
    public static bool IsDogFood(string item)
        => food.Contains(item);

    /// <summary>Returns the seconds one meal lasts.</summary>
    public static float MealInterval(bool kitchen)
        => kitchen ? KitchenMealSeconds : MealSeconds;

    /// <summary>Returns whether a dog with this many seconds of meal left is hungry.</summary>
    public static bool IsHungry(float fedLeft)
        => fedLeft <= 0f;

    /// <summary>Returns the damage of a bite for a roll from 0 to 1.</summary>
    public static float Bite(float roll)
        => BiteMin + (Math.Clamp(roll, 0f, 1f) * (BiteMax - BiteMin));

    /// <summary>Returns the damage a bite really does: a dog never kills an elite on its own, so a bite that would finish one leaves a sliver of its health.</summary>
    public static float BiteDamage(float damage, float targetHealth, bool elite)
        => elite && damage >= targetHealth ? Math.Max(0f, targetHealth - 1f) : damage;

    /// <summary>Returns whether a dog of this health runs from the fight.</summary>
    public static bool ShouldFlee(float health)
        => health > 0f && health < MaxHealth * FleeFraction;

    /// <summary>The share of its health under which a dog limps.</summary>
    public static readonly float LimpFraction = 0.5f;

    /// <summary>Returns whether a dog with this health limps: it is hurt but still on its feet.</summary>
    public static bool Limps(float health)
        => health > 0f && health < MaxHealth * LimpFraction;

    /// <summary>Returns the health a dog regains in a second: quicker at the base than out in the street.</summary>
    public static float Regen(bool atBase)
        => atBase ? 1.5f : 0.4f;

    /// <summary>Returns where a newly befriended dog goes: along with the player when they have no dog yet, otherwise to guard the base when it has room.</summary>
    public static DogJoin Join(int ownerDogs, int baseDogs, bool hasBase)
        => ownerDogs < MaxPerPlayer ? DogJoin.Companion : hasBase && baseDogs < MaxAtBase ? DogJoin.Base : DogJoin.Refused;

    /// <summary>Returns whether a dog may be sent to guard the gate.</summary>
    public static bool CanGuard(int baseDogs, bool hasBase)
        => hasBase && baseDogs < MaxAtBase;

    /// <summary>Returns whether a guard dog may go along with a player who has this many dogs.</summary>
    public static bool CanTakeAlong(int ownerDogs)
        => ownerDogs < MaxPerPlayer;

    /// <summary>Returns the defense that the dogs at the base add: one for each fed dog on its feet.</summary>
    public static int Defense(int guards)
        => Math.Clamp(guards, 0, MaxAtBase) * GuardDefense;

    /// <summary>Returns the defense that the dogs at the base add; with a kennel every guard dog counts for twice as much.</summary>
    public static int Defense(int guards, bool kennel)
        => Defense(guards) * (kennel ? 2 : 1);

    /// <summary>Returns the lying frame of a hurt dog after some seconds: first flat and panting, then licking the wound, then its head and chest propped up with the tail beating before it stands. Each has two frames.</summary>
    public static int DownFrame(float downSeconds)
    {
        int stage = PartyRules.DownStage(PartyRules.DownCourse(downSeconds, DownSeconds));
        float period = stage == 1 ? 0.6f : PartyRules.DownBreath(PartyRules.DownCourse(downSeconds, DownSeconds));
        return (stage * 2) + (downSeconds % period < period / 2f ? 0 : 1);
    }

    /// <summary>Returns whether a dog may bark now: not while the cooldown runs, and never when hungry, put down or running from a fight.</summary>
    public static bool MayBark(float cooldownLeft, bool hungry, bool down, bool fleeing)
        => cooldownLeft <= 0f && !hungry && !down && !fleeing;

    /// <summary>Returns whether a dog at a distance from a spot that holds something unfound should sit and mark it.</summary>
    public static bool Sniffs(float distance)
        => distance <= SniffRadius;

    /// <summary>Returns the breed of a stray from its seed.</summary>
    public static DogBreed BreedFor(int seed)
        => (DogBreed)SeededRandom.From(seed, 8001).Int(0, Enum.GetValues<DogBreed>().Length);

    /// <summary>Returns the coat colouring of a dog from its id, so every peer paints the same dog.</summary>
    public static int CoatFor(int id)
    {
        // The first five coats keep their old draw; about a third of the dogs wear one of the later coats, chosen from a stream of its own.
        SeededRandom later = SeededRandom.From(id, 8003);
        return later.Chance(0.3f) ? 5 + later.Int(0, DogArt.Coats - 5) : SeededRandom.From(id, 8002).Int(0, 5);
    }

    /// <summary>Returns the build of a dog (ear shape, tail, snout and body, see <see cref="DogArt.Traits"/>) from its id, from a stream of its own so every other draw of the dog stays as it was.</summary>
    public static int TraitFor(int id)
        => SeededRandom.From(id, 8007).Int(0, DogArt.Traits);

    /// <summary>Returns the name a stray gets, from its seed.</summary>
    public static string NameFor(int seed)
        => names[SeededRandom.From(seed, 8002).Int(0, names.Length)];
}
