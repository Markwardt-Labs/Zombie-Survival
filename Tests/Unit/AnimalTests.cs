namespace Markwardt.ZombieSurvival;

public class AnimalTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void DogsEatCookedFoodAndCansButNotDrinksOrMedicine()
    {
        foreach (string id in new[] { "beans", "soup", "fruit", "jerky", "meal", "cookedfish", "cookedrabbit", "fish", "rabbit" })
        {
            DogRules.IsDogFood(id).ShouldBeTrue(id);
            ItemCatalog.Exists(id).ShouldBeTrue(id);
            ItemCatalog.Get(id).Kind.ShouldBe(ItemKind.Food);
        }

        foreach (string id in new[] { "water", "soda", "bandage", "bat", "berries", "mushroom" })
        {
            DogRules.IsDogFood(id).ShouldBeFalse(id);
        }
    }

    [Test]
    public void ADogJoinsItsFriendFirstThenTheBaseAndNowhereWhenBothAreFull()
    {
        DogRules.Join(0, 0, false).ShouldBe(DogJoin.Companion);
        DogRules.Join(0, 3, true).ShouldBe(DogJoin.Companion);
        DogRules.Join(1, 0, true).ShouldBe(DogJoin.Base);
        DogRules.Join(1, 2, true).ShouldBe(DogJoin.Base);
        DogRules.Join(1, 3, true).ShouldBe(DogJoin.Refused);
        DogRules.Join(1, 0, false).ShouldBe(DogJoin.Refused);
        DogRules.MaxPerPlayer.ShouldBe(1);
        DogRules.MaxAtBase.ShouldBe(3);
    }

    [Test]
    public void TheRosterKeepsOneDogPerPlayerAndThreeAtTheBaseAndNeverTakesTheSameStrayTwice()
    {
        DogRoster roster = new();
        roster.Adopt(1, DogBreed.Husky, "Ghost", "Ann", true)!.AtBase.ShouldBeFalse();
        roster.Adopt(1, DogBreed.Husky, "Ghost", "Bob", true).ShouldBeNull();
        roster.Adopt(2, DogBreed.Mutt, "Ash", "Ann", true)!.AtBase.ShouldBeTrue();
        roster.Adopt(3, DogBreed.Hound, "Duke", "Ann", true)!.AtBase.ShouldBeTrue();
        roster.Adopt(4, DogBreed.Shepherd, "Rex", "Ann", true)!.AtBase.ShouldBeTrue();
        roster.Adopt(5, DogBreed.Shepherd, "Maple", "Ann", true).ShouldBeNull();
        roster.CountFor("Ann").ShouldBe(1);
        roster.BaseCount.ShouldBe(3);
        roster.EverAdopted.ShouldBe(4);
        roster.HasAdopted(5).ShouldBeFalse();
        roster.Adopt(5, DogBreed.Shepherd, "Maple", "Bob", false)!.Owner.ShouldBe("Bob");
        roster.SendToBase(5, true).ShouldBeFalse();
        roster.TakeAlong(2, "Ann").ShouldBeFalse();
        roster.TakeAlong(2, "Cara").ShouldBeTrue();
        roster.Find(2)!.Owner.ShouldBe("Cara");
        roster.SendToBase(2, true).ShouldBeTrue();
        roster.SendToBase(5, false).ShouldBeFalse();
    }

    [Test]
    public void ADogGetsHungryAfterAMealRunsOutAndAKitchenMakesAMealLastLonger()
    {
        DogRules.MealSeconds.ShouldBe(2400f);
        DogRules.MealInterval(false).ShouldBe(2400f);
        DogRules.MealInterval(true).ShouldBeGreaterThan(DogRules.MealInterval(false));
        DogRoster roster = new();
        DogMember dog = roster.Adopt(1, DogBreed.Mutt, "Ash", "Ann", true)!;
        int meals = 0;
        roster.TickHunger(2399f, false, () => ++meals > 0).ShouldBeEmpty();
        dog.Hungry.ShouldBeFalse();
        meals.ShouldBe(0);
        roster.TickHunger(2f, false, () => false).ShouldBe([dog]);
        dog.Hungry.ShouldBeTrue();
        roster.TickHunger(2f, false, () => true).ShouldBeEmpty();
        dog.Hungry.ShouldBeTrue();
        roster.TickHunger(DogRules.RetrySeconds, true, () => true).ShouldBeEmpty();
        dog.Hungry.ShouldBeFalse();
        dog.FedLeft.ShouldBe(DogRules.KitchenMealSeconds);
    }

    [Test]
    public void FeedingByHandOnlyWorksOnADogThatWantsAMeal()
    {
        DogRoster roster = new();
        DogMember dog = roster.Adopt(1, DogBreed.Mutt, "Ash", "Ann", true)!;
        roster.Feed(1, false).ShouldBeFalse();
        dog.FedLeft = 600f;
        roster.Feed(1, false).ShouldBeTrue();
        dog.FedLeft.ShouldBe(DogRules.MealSeconds);
        dog.FedLeft = 0f;
        roster.Feed(1, true).ShouldBeTrue();
        dog.FedLeft.ShouldBe(DogRules.KitchenMealSeconds);
        roster.Feed(99, false).ShouldBeFalse();
    }

    [Test]
    public void EachFedDogOnItsFeetAtTheBaseAddsOneToTheRaidDefense()
    {
        DogRoster roster = new();
        DogRules.Defense(roster.Guards).ShouldBe(0);
        roster.Adopt(1, DogBreed.Husky, "Ghost", "Ann", true);
        roster.Adopt(2, DogBreed.Mutt, "Ash", "Bo", true);
        roster.Adopt(3, DogBreed.Hound, "Duke", "Cy", true);
        roster.Adopt(4, DogBreed.Shepherd, "Rex", "Di", true);
        roster.Guards.ShouldBe(0);
        roster.SendToBase(1, true).ShouldBeTrue();
        roster.SendToBase(2, true).ShouldBeTrue();
        roster.SendToBase(3, true).ShouldBeTrue();
        roster.SendToBase(4, true).ShouldBeFalse();
        roster.Guards.ShouldBe(3);
        DogRules.Defense(roster.Guards).ShouldBe(3);
        roster.Find(2)!.FedLeft = 0f;
        DogRules.Defense(roster.Guards).ShouldBe(2);
        roster.Find(3)!.Health = 0f;
        DogRules.Defense(roster.Guards).ShouldBe(1);
        DogRules.Defense(9).ShouldBe(3);
        roster.Find(1)!.AtBase = false;
        roster.Guards.ShouldBe(0);
    }

    [Test]
    public void ABiteIsSmallAndNeverKillsAnEliteOnItsOwn()
    {
        DogRules.Bite(0f).ShouldBe(3f);
        DogRules.Bite(1f).ShouldBe(6f);
        DogRules.Bite(0.5f).ShouldBe(4.5f);
        DogRules.BiteCooldown.ShouldBe(1.2f);
        DogRules.BiteDamage(5f, 100f, true).ShouldBe(5f);
        DogRules.BiteDamage(5f, 5f, true).ShouldBe(4f);
        DogRules.BiteDamage(5f, 2f, true).ShouldBe(1f);
        DogRules.BiteDamage(5f, 1f, true).ShouldBe(0f);
        DogRules.BiteDamage(5f, 2f, false).ShouldBe(5f);
    }

    [Test]
    public void ADogWarnsAt260PixelsOnceUntilItsCooldownPassesAndNeverWhenHungryOrHurt()
    {
        DogRules.BarkRadius.ShouldBe(260f);
        DogRules.MayBark(0f, false, false, false).ShouldBeTrue();
        DogRules.MayBark(3f, false, false, false).ShouldBeFalse();
        DogRules.MayBark(0f, true, false, false).ShouldBeFalse();
        DogRules.MayBark(0f, false, true, false).ShouldBeFalse();
        DogRules.MayBark(0f, false, false, true).ShouldBeFalse();
        DogRules.BarkCooldown.ShouldBeGreaterThan(DogRules.AlertSeconds);
    }

    [Test]
    public void AHurtDogFleesAtLowHealthRecoversAfter40SecondsAndHealsFasterAtTheBase()
    {
        DogRules.ShouldFlee(DogRules.MaxHealth).ShouldBeFalse();
        DogRules.ShouldFlee(DogRules.MaxHealth * 0.29f).ShouldBeTrue();
        DogRules.ShouldFlee(0f).ShouldBeFalse();
        DogRules.DownSeconds.ShouldBe(40f);
        DogRules.StandFraction.ShouldBe(0.5f);
        DogRules.Regen(true).ShouldBeGreaterThan(DogRules.Regen(false));
    }

    [Test]
    public void ANoseFindsTheNearestSpotWithin90PixelsAndAGuardKeepsSittingWhileItsOwnerIsNear()
    {
        Vector2 dog = new(100f, 280f);
        DogSniff.Nearest(dog, [new Vector2(300f, 280f), new Vector2(180f, 280f), new Vector2(160f, 280f)]).ShouldBe(new Vector2(160f, 280f));
        DogSniff.Nearest(dog, [new Vector2(191f, 280f)]).ShouldBeNull();
        DogSniff.Nearest(dog, []).ShouldBeNull();
        DogRules.Sniffs(90f).ShouldBeTrue();
        DogRules.Sniffs(91f).ShouldBeFalse();
        DogSniff.Keeps(new Vector2(0f, 280f), new Vector2(150f, 280f)).ShouldBeTrue();
        DogSniff.Keeps(new Vector2(0f, 280f), new Vector2(400f, 280f)).ShouldBeFalse();
    }

    [Test]
    public void EachDistrictAfterTheSuburbsHoldsOneStrayAndThePlanIsTheSameEveryTime()
    {
        foreach (int seed in seeds.Take(1))
        {
            CityMap city = CityMap.Generate(seed);
            List<DogSpot> spots = DogPlanner.Plan(city, seed);
            spots.Select(s => s.District).Order().ShouldBe(Enum.GetValues<District>().Where(d => d != District.Suburbs).Order());
            spots.Select(s => s.Id).Distinct().Count().ShouldBe(spots.Count);
            foreach (DogSpot spot in spots)
            {
                ZoneInfo zone = city.Zones[spot.Zone];
                zone.Kind.ShouldBe(ZoneKind.Street);
                zone.District.ShouldBe(spot.District);
                zone.CanStand(spot.Position).ShouldBeTrue();
                spot.Name.ShouldNotBeNullOrWhiteSpace();
            }

            string again = string.Join(";", DogPlanner.Plan(CityMap.Generate(seed), seed).Select(s => $"{s.Id}:{s.Zone}:{s.Position}:{s.Breed}:{s.Name}"));
            again.ShouldBe(string.Join(";", spots.Select(s => $"{s.Id}:{s.Zone}:{s.Position}:{s.Breed}:{s.Name}")));
        }
    }

    [Test]
    public void TheDogsOfAGameSurviveASaveAndLoadAndOldSavesHaveNone()
    {
        DogRoster roster = new();
        roster.Adopt(2, DogBreed.Husky, "Ghost", "Ann", true);
        roster.Adopt(5, DogBreed.Hound, "Duke", "Ann", true);
        roster.Find(5)!.FedLeft = 123f;
        roster.Find(5)!.Health = 17f;
        SaveData save = new() { Dogs = roster.ToData() };
        SaveData back = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(save))!;
        DogRoster loaded = new();
        loaded.Load(back.Dogs);
        loaded.Members.Count.ShouldBe(2);
        loaded.Find(2)!.Breed.ShouldBe(DogBreed.Husky);
        loaded.Find(2)!.Owner.ShouldBe("Ann");
        loaded.Find(5)!.AtBase.ShouldBeTrue();
        loaded.Find(5)!.FedLeft.ShouldBe(123f);
        loaded.Find(5)!.Health.ShouldBe(17f);
        loaded.HasAdopted(2).ShouldBeTrue();
        loaded.EverAdopted.ShouldBe(2);
        SaveData old = JsonSerializer.Deserialize<SaveData>("{}")!;
        old.Dogs.Members.ShouldBeEmpty();
        old.Forage.Snares.ShouldBeEmpty();
        DogRoster bad = new();
        bad.Load(new DogData { Members = [new DogSave { Id = 1, Name = "Lost", Owner = string.Empty, AtBase = false }, new DogSave { Id = 2, Name = "Odd", Breed = "Poodle", Owner = "Ann" }] });
        bad.Members.Count.ShouldBe(1);
        bad.Find(2)!.Breed.ShouldBe(DogBreed.Mutt);
    }

    [Test]
    public void EveryBreedIsPaintedInEveryPoseAndLooksDifferentFromTheOthers()
    {
        HashSet<string> looks = [];
        foreach (DogBreed breed in Enum.GetValues<DogBreed>())
        {
            foreach (DogPose pose in new DogPose[] { new(), new() { Walk = 0.25f }, new() { Sit = true }, new() { Mouth = true, HeadUp = 3 }, new() { Lunge = 4, Mouth = true }, new() { Lie = true } })
            {
                PixelCanvas canvas = DogArt.Paint(breed, pose);
                int opaque = 0;
                for (int y = 0; y < canvas.Height; y++)
                {
                    for (int x = 0; x < canvas.Width; x++)
                    {
                        opaque += canvas.Get(x, y).A > 0f ? 1 : 0;
                    }
                }

                opaque.ShouldBeGreaterThan(120, $"{breed} {pose}");
                looks.Add(Convert.ToHexString(canvas.Image.GetData())).ShouldBeTrue($"{breed} {pose} repeats another frame");
            }
        }
    }

    [Test]
    public void TheDogSoundsExist()
    {
        foreach (string name in SoundBank.Animals)
        {
            SoundBank.Samples(name).Length.ShouldBeGreaterThan(1000, name);
        }
    }

    [Test]
    public void CommandsCycleFollowStayGuardFetchAndBackAndUnknownNamesFollow()
    {
        DogCommand command = DogCommand.Follow;
        List<DogCommand> seen = [];
        for (int i = 0; i < 4; i++)
        {
            command = DogCommandRules.Next(command);
            seen.Add(command);
        }

        seen.ShouldBe([DogCommand.Stay, DogCommand.Guard, DogCommand.Fetch, DogCommand.Follow]);
        DogCommandRules.Parse("Guard").ShouldBe(DogCommand.Guard);
        DogCommandRules.Parse("Sit").ShouldBe(DogCommand.Follow);
        DogCommandRules.Parse("99").ShouldBe(DogCommand.Follow);
        DogCommandRules.Parse(null).ShouldBe(DogCommand.Follow);
        DogCommandRules.HoldsSpot(DogCommand.Stay).ShouldBeTrue();
        DogCommandRules.HoldsSpot(DogCommand.Guard).ShouldBeTrue();
        DogCommandRules.HoldsSpot(DogCommand.Follow).ShouldBeFalse();
        DogCommandRules.HoldsSpot(DogCommand.Fetch).ShouldBeFalse();
        DogCommandRules.LeashFor(DogCommand.Stay).ShouldBeLessThan(DogCommandRules.LeashFor(DogCommand.Guard));
    }

    [Test]
    public void EveryCommandHasItsOwnPromptKeyedToEAndACueThatExists()
    {
        HashSet<string> prompts = [];
        foreach (DogCommand command in Enum.GetValues<DogCommand>())
        {
            string prompt = DogCommandRules.Prompt("Rex", command);
            prompt.ShouldStartWith("E  ");
            prompt.ShouldContain("Rex");
            prompts.Add(prompt).ShouldBeTrue(prompt);
            DogCommandRules.SecondPrompt("Rex", command).ShouldStartWith("R  ");
            SoundBank.Animals.ShouldContain(DogCommandRules.Cue(command));
        }
    }

    [Test]
    public void OnlyTheOwnerOfAWalkingDogGivesItACommandAndTheBaseResetsIt()
    {
        DogRoster roster = new();
        roster.Adopt(1, DogBreed.Husky, "Ghost", "Ann", true);
        roster.Adopt(2, DogBreed.Mutt, "Ash", "Ann", true);
        roster.Command(1, "Bob", DogCommand.Stay).ShouldBeFalse();
        roster.Command(2, "Ann", DogCommand.Stay).ShouldBeFalse("a dog at the base follows nobody");
        roster.Command(9, "Ann", DogCommand.Stay).ShouldBeFalse();
        roster.Command(1, "Ann", (DogCommand)77).ShouldBeFalse();
        roster.Command(1, "Ann", DogCommand.Guard).ShouldBeTrue();
        roster.Find(1)!.Command.ShouldBe(DogCommand.Guard);
    }

    [Test]
    public void SendingADogToTheBaseOrTakingItAlongMakesItFollow()
    {
        DogRoster roster = new();
        roster.Adopt(1, DogBreed.Husky, "Ghost", "Ann", true);
        roster.Command(1, "Ann", DogCommand.Stay);
        roster.SendToBase(1, true).ShouldBeTrue();
        roster.Find(1)!.Command.ShouldBe(DogCommand.Follow);
        roster.TakeAlong(1, "Bob").ShouldBeTrue();
        roster.Command(1, "Bob", DogCommand.Fetch).ShouldBeTrue();
        roster.Find(1)!.Command.ShouldBe(DogCommand.Fetch);
    }

    [Test]
    public void FetchRunsToTheNearestSpotBetweenSeventyAndAbout380PixelsFromTheOwner()
    {
        Vector2 owner = new(1000f, 200f);
        DogCommandRules.FetchTarget(owner, []).ShouldBeNull();
        DogCommandRules.FetchTarget(owner, [new Vector2(1020f, 200f)]).ShouldBeNull();
        DogCommandRules.FetchTarget(owner, [new Vector2(1500f, 200f)]).ShouldBeNull();
        DogCommandRules.FetchTarget(owner, [new Vector2(1500f, 200f), new Vector2(700f, 200f), new Vector2(1250f, 200f)]).ShouldBe(new Vector2(1250f, 200f));
    }

    [Test]
    public void AFetchEndsWhenTheTimeRunsOutTheOwnerArrivesOrTheSpotWasSearched()
    {
        DogCommandRules.FetchDone(10f, 200f, true).ShouldBeFalse();
        DogCommandRules.FetchDone(0f, 200f, true).ShouldBeTrue();
        DogCommandRules.FetchDone(10f, DogCommandRules.FetchArrive, true).ShouldBeTrue();
        DogCommandRules.FetchDone(10f, 200f, false).ShouldBeTrue();
    }

    [Test]
    public void ACommandSurvivesASaveAndOldSavesAndBadNamesFollow()
    {
        DogRoster roster = new();
        roster.Adopt(2, DogBreed.Husky, "Ghost", "Ann", true);
        roster.Command(2, "Ann", DogCommand.Guard);
        DogData back = JsonSerializer.Deserialize<DogData>(JsonSerializer.Serialize(roster.ToData()))!;
        DogRoster loaded = new();
        loaded.Load(back);
        loaded.Find(2)!.Command.ShouldBe(DogCommand.Guard);
        DogData old = JsonSerializer.Deserialize<DogData>("{\"Members\":[{\"Id\":3,\"Name\":\"Old\",\"Owner\":\"Ann\"}]}")!;
        DogRoster fromOld = new();
        fromOld.Load(old);
        fromOld.Find(3)!.Command.ShouldBe(DogCommand.Follow);
        DogRoster odd = new();
        odd.Load(new DogData { Members = [new DogSave { Id = 4, Name = "Odd", Owner = "Ann", Command = "Dance" }, new DogSave { Id = 5, Name = "Base", AtBase = true, Command = "Stay" }] });
        odd.Find(4)!.Command.ShouldBe(DogCommand.Follow);
        odd.Find(5)!.Command.ShouldBe(DogCommand.Follow);
    }

    [Test]
    public void TheCommandTravelsInTheSnapshotFlagsWithoutTouchingTheOtherBits()
    {
        foreach (DogCommand command in Enum.GetValues<DogCommand>())
        {
            DogCommandRules.FromFlags(DogCommandRules.ToFlags(command) | 31).ShouldBe(command);
            (DogCommandRules.ToFlags(command) & 31).ShouldBe(0);
        }

        DogCommandRules.ToFlags(DogCommand.Follow).ShouldBe(0);
        DogCommandRules.ToFlags(DogCommand.Guard).ShouldBeLessThan(256);
    }
}
