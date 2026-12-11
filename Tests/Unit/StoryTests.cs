namespace Markwardt.ZombieSurvival;

public class StoryTests(Node testScene) : TestClass(testScene)
{
    private static readonly string[] dashes = ["\u2014", "\u2013"];

    private static StorySnapshot Everything()
        => new()
        {
            BaseSet = true,
            Groups = 5,
            Connected = 15,
            Sources = [.. Enum.GetValues<SourceKind>()],
            Nights = 60,
            Hordes = 12,
            Outposts = 10,
            Survivors = 12,
            Specialists = 4,
            Districts = [.. Enum.GetValues<District>()],
            HostilesSeen = true,
            CampsFreed = 2,
            BeaconParts = 3,
            Raids = 8,
            FinalStarted = true,
            FinalWon = true,
            DaysSinceWin = 30,
        };

    private static short[] Samples(string name)
    {
        byte[] data = SoundBank.Get(name).Data;
        short[] samples = new short[data.Length / 2];
        Buffer.BlockCopy(data, 0, samples, 0, data.Length);
        return samples;
    }

    private static EpilogueInput Sample()
        => new()
        {
            Players = ["Ada", "Ben"],
            Survivors = ["Mara", "Gus", "Nora"],
            Specialists = ["Sparks"],
            Days = 9,
            Deaths = 2,
            CampsFreed = 1,
            CampsTotal = 2,
            DistrictsVisited = 6,
            Kills = 412,
            Outposts = 5,
            Hordes = 3,
            Raids = 2,
            Achievements = 14,
            Difficulty = "Hard",
            PlaySeconds = 3 * 3600.0,
            Seed = 5,
        };

    private static IEnumerable<string> AllText(Epilogue epilogue)
        => epilogue.Lines.Concat([epilogue.Survivors, epilogue.Achievements]).Concat(epilogue.Credits).Concat(epilogue.Stats.SelectMany(s => new[] { s.Label, s.Value }));

    [Test]
    public void TheSubtitlesNarrowToALargeInterface()
    {
        SubtitleBox.LineWidthFor(640f).ShouldBe(430f);
        SubtitleBox.LeftFor(444f, 640f).ShouldBe(98f);
        foreach (float width in new[] { 640f, 512f, 1280f / 3f })
        {
            float box = SubtitleBox.LineWidthFor(width) + 14f;
            float left = SubtitleBox.LeftFor(box, width);
            left.ShouldBeGreaterThanOrEqualTo(320f - (width / 2f));
            (left + box).ShouldBeLessThanOrEqualTo(320f + (width / 2f) - 80f);
        }

        SubtitleBox.LineWidthFor(1280f / 3f).ShouldBeLessThan(1280f / 3f);
    }

    [Test]
    public void TheSubtitlesDropUnderTheCornerNoteOnlyWhenTheyWouldCrossIt()
    {
        Rect2 box = new(99f, SubtitleBox.Top, 442f, 40f);
        Rect2 note = new(HudNoteLayout.Left, HudNoteLayout.Top, HudNoteLayout.MaxWidth, 31f);
        SubtitleBox.TopFor(box, note).ShouldBeGreaterThan(note.End.Y);
        SubtitleBox.TopFor(box, new Rect2()).ShouldBe(SubtitleBox.Top);
        // A wide window leaves the note clear to the left, and a note put at the bottom is clear as well.
        SubtitleBox.TopFor(new Rect2(200f, SubtitleBox.Top, 442f, 40f), note).ShouldBe(SubtitleBox.Top);
        SubtitleBox.TopFor(box, note with { Position = new Vector2(note.Position.X, 320f) }).ShouldBe(SubtitleBox.Top);
    }

    [Test]
    public void TheStoryHasAboutSixtyBeatsWithUniqueIdsAndTwoToFiveShortLines()
    {
        StoryCatalog.All.Count.ShouldBeInRange(55, 70);
        StoryCatalog.All.Select(b => b.Id).Distinct().Count().ShouldBe(StoryCatalog.All.Count);
        foreach (StoryBeat beat in StoryCatalog.All)
        {
            beat.Lines.Count.ShouldBeInRange(2, 5, beat.Id);
            beat.Title.ShouldNotBeNullOrWhiteSpace();
            beat.Speaker.ShouldNotBeNullOrWhiteSpace();
            foreach (string line in beat.Lines)
            {
                line.Length.ShouldBeInRange(10, 100, $"{beat.Id}: {line}");
            }
        }
    }

    [Test]
    public void NoBroadcastUsesADash()
    {
        foreach (string line in StoryCatalog.All.SelectMany(b => b.Lines.Concat([b.Title, b.Speaker])))
        {
            dashes.ShouldAllBe(d => !line.Contains(d), line);
        }
    }

    [Test]
    public void EveryBeatDueWhenTheGameIsFinishedAndNoneBeforeABase()
    {
        StorySnapshot all = Everything();
        StoryCatalog.All.ShouldAllBe(b => b.When(all), "every beat has a condition that can come true");
        StoryCatalog.All.Count(b => b.When(new StorySnapshot())).ShouldBe(0);
    }

    [Test]
    public void EverySourceHasItsOwnBeat()
    {
        foreach (SourceKind kind in Enum.GetValues<SourceKind>())
        {
            StorySnapshot with = new() { BaseSet = true, Sources = [kind] };
            StoryCatalog.All.Count(b => b.When(with)).ShouldBeGreaterThanOrEqualTo(1, kind.ToString());
        }
    }

    [Test]
    public void TheRecurringVoicesAndTheEnemyAreNamed()
    {
        string[] speakers = StoryCatalog.All.Select(b => b.Speaker).Distinct().ToArray();
        foreach (string who in new[] { "Harbor Watch", "pharmacist", "Military Reserve", "Industrial Zone", "boatman", "archivist", "Voss" })
        {
            speakers.ShouldContain(s => s.Contains(who, StringComparison.Ordinal), who);
        }

        string all = string.Join(' ', StoryCatalog.All.SelectMany(b => b.Lines));
        all.ShouldContain("the Ashen");
        all.ShouldContain("Warden Voss");
        all.ShouldContain("last broadcast");
    }

    [Test]
    public void NothingIsBroadcastBeforeABaseIsPicked()
    {
        StoryPlan.Next(new HashSet<string>(), new StorySnapshot { Nights = 3, Groups = 4 }, 10000.0, double.NegativeInfinity).ShouldBeNull();
        StoryBeat? first = StoryPlan.Next(new HashSet<string>(), new StorySnapshot { BaseSet = true }, 5.0, double.NegativeInfinity);
        first.ShouldNotBeNull();
        first.Id.ShouldBe("base_set");
    }

    [Test]
    public void BeatsAreThreeMinutesApartExceptUrgentOnes()
    {
        HashSet<string> done = ["base_set"];
        StorySnapshot snapshot = new() { BaseSet = true, Nights = 1 };
        StoryPlan.Next(done, snapshot, 100.0, 0.0).ShouldBeNull();
        StoryPlan.Next(done, snapshot, 179.0, 0.0).ShouldBeNull();
        StoryPlan.Next(done, snapshot, 180.0, 0.0)!.Id.ShouldBe("first_night");
        StoryPlan.Next(done, new StorySnapshot { BaseSet = true, FinalStarted = true }, 10.0, 0.0)!.Id.ShouldBe("final_started");
    }

    [Test]
    public void ABeatThatWentOutIsNeverRepeatedAndTheNextOneFollowsInOrder()
    {
        HashSet<string> done = [];
        StorySnapshot snapshot = Everything();
        List<string> order = [];
        double now = 0.0;
        StoryBeat? beat;
        while ((beat = StoryPlan.Next(done, snapshot, now, now - StoryPlan.MinGap)) != null)
        {
            order.Add(beat.Id);
            done.Add(beat.Id);
            now += StoryPlan.MinGap;
        }

        // Once Harbor Watch has said goodnight to the finished city, its older broadcasts are not sent any more.
        int win = StoryCatalog.All.Select(b => b.Id).ToList().IndexOf("final_won");
        StoryBeat[] due = [.. StoryCatalog.All.Where((b, i) => i <= win || b.Speaker != StoryCatalog.Station || b.Id == "after_band_last")];
        order.ShouldBe(due.Select(b => b.Id));
    }

    [Test]
    public void LinesAppearOneByOneAndTheTotalCoversThemAll()
    {
        foreach (StoryBeat beat in StoryCatalog.All)
        {
            for (int i = 1; i < beat.Lines.Count; i++)
            {
                StoryPlan.LineStart(beat, i).ShouldBeGreaterThan(StoryPlan.LineStart(beat, i - 1));
            }

            StoryPlan.TotalSeconds(beat).ShouldBeGreaterThan(StoryPlan.LineStart(beat, beat.Lines.Count - 1) + StoryPlan.Linger);
        }

        StoryPlan.LineSeconds("short").ShouldBeLessThan(StoryPlan.LineSeconds(new string('x', 90)));
    }

    [Test]
    public void TheRadioSoundsAreAudibleAndDoNotClip()
    {
        foreach (string name in new[] { "static", "tune" })
        {
            short[] samples = Samples(name);
            samples.Length.ShouldBeGreaterThan(22050 / 2);
            int peak = samples.Max(s => Math.Abs((int)s));
            peak.ShouldBeInRange(12000, 31999, name);
            double rms = Math.Sqrt(samples.Average(s => (double)s * s));
            rms.ShouldBeGreaterThan(1500, name);
        }
    }

    [Test]
    public void BarksCoverTheSituationsWithUpToAboutTwoHundredAndFiftyLines()
    {
        BarkPlan.Count.ShouldBeInRange(100, 1000);
        foreach (BarkSituation situation in Enum.GetValues<BarkSituation>().Where(s => s != BarkSituation.Job))
        {
            BarkPlan.Lines(situation).Count.ShouldBeGreaterThanOrEqualTo(5, situation.ToString());
        }

        foreach (SurvivorTrade trade in Enum.GetValues<SurvivorTrade>())
        {
            BarkPlan.Lines(BarkSituation.Idle, trade).Count.ShouldBeGreaterThan(BarkPlan.Lines(BarkSituation.Idle).Count);
            BarkPlan.Lines(BarkSituation.Zombie, trade).Count.ShouldBeGreaterThan(BarkPlan.Lines(BarkSituation.Zombie).Count);
            BarkPlan.Lines(BarkSituation.Loot, trade).Count.ShouldBeGreaterThan(BarkPlan.Lines(BarkSituation.Loot).Count);
        }

        foreach (Specialist specialist in Enum.GetValues<Specialist>())
        {
            BarkPlan.Lines(BarkSituation.Job, null, specialist).Count.ShouldBe(3);
        }
    }

    [Test]
    public void BarksAreShortAndHaveNoDashes()
    {
        List<string> all = [];
        foreach (BarkSituation situation in Enum.GetValues<BarkSituation>())
        {
            foreach (SurvivorTrade trade in Enum.GetValues<SurvivorTrade>())
            {
                foreach (Specialist? specialist in new Specialist?[] { null, Specialist.Scientist, Specialist.Engineer, Specialist.Demolitions, Specialist.Scout })
                {
                    all.AddRange(BarkPlan.Lines(situation, trade, specialist));
                }
            }
        }

        all.Count.ShouldBeGreaterThan(100);
        foreach (string line in all.Distinct())
        {
            line.Length.ShouldBeInRange(4, 48, line);
            dashes.ShouldAllBe(d => !line.Contains(d), line);
        }
    }

    [Test]
    public void ALineIsPickedFromTheSituationAndTheSameSeedGivesTheSameLine()
    {
        foreach (BarkSituation situation in Enum.GetValues<BarkSituation>().Where(s => s != BarkSituation.Job))
        {
            for (int seed = 0; seed < 40; seed++)
            {
                string? line = BarkPlan.Pick(situation, SurvivorTrade.Soldier, null, seed);
                line.ShouldNotBeNull();
                BarkPlan.Lines(situation, SurvivorTrade.Soldier).ShouldContain(line);
                BarkPlan.Pick(situation, SurvivorTrade.Soldier, null, seed).ShouldBe(line);
            }
        }

        Enumerable.Range(0, 60).Select(seed => BarkPlan.Pick(BarkSituation.Idle, null, null, seed)).Distinct().Count().ShouldBeGreaterThan(3);
        BarkPlan.Pick(BarkSituation.Job, null, null, 1).ShouldBeNull();
        BarkPlan.Pick(BarkSituation.Job, null, Specialist.Scout, 1).ShouldNotBeNull();
    }

    [Test]
    public void ASpeakerWaitsTwentyToFortySecondsAndAtMostTwoBubblesShow()
    {
        for (int seed = 0; seed < 200; seed++)
        {
            BarkPlan.Cooldown(seed).ShouldBeInRange(BarkPlan.CooldownMin, BarkPlan.CooldownMax);
        }

        BarkPlan.CooldownMin.ShouldBe(20f);
        BarkPlan.CooldownMax.ShouldBe(40f);
        BarkPlan.BubbleSeconds.ShouldBe(3f);
        BarkPlan.MayShow(true, 0, 10.0, 5.0).ShouldBeTrue();
        BarkPlan.MayShow(true, 1, 10.0, 5.0).ShouldBeTrue();
        BarkPlan.MayShow(true, 2, 10.0, 5.0).ShouldBeFalse();
        BarkPlan.MayShow(true, 0, 10.0, 11.0).ShouldBeFalse();
        BarkPlan.MayShow(false, 0, 10.0, 5.0).ShouldBeFalse();
    }

    [Test]
    public void BarksAreOnByDefault()
        => new GameSettings().Barks.ShouldBeTrue();

    [Test]
    public void TheEpilogueIsTwelveToTwentyLinesWithNoDashes()
    {
        Epilogue epilogue = EpilogueBuilder.Build(Sample());
        epilogue.Lines.Count.ShouldBeInRange(12, 20);
        foreach (string text in AllText(epilogue))
        {
            text.ShouldNotBeNullOrWhiteSpace();
            dashes.ShouldAllBe(d => !text.Contains(d), text);
        }

        EpilogueBuilder.Build(new EpilogueInput()).Lines.Count.ShouldBeInRange(12, 20);
    }

    [Test]
    public void TheSameGameAlwaysGivesTheSameEpilogue()
    {
        Epilogue a = EpilogueBuilder.Build(Sample());
        Epilogue b = EpilogueBuilder.Build(Sample());
        a.Lines.ShouldBe(b.Lines);
        a.Survivors.ShouldBe(b.Survivors);
        a.Stats.ShouldBe(b.Stats);
    }

    [Test]
    public void TheEpilogueAdaptsToHowTheGameWent()
    {
        EpilogueInput sample = Sample();
        string baseline = string.Join('\n', EpilogueBuilder.Build(sample).Lines);
        EpilogueInput[] changed =
        [
            sample with { Survivors = [] },
            sample with { Survivors = ["A", "B", "C", "D", "E", "F", "G", "H"] },
            sample with { Specialists = [] },
            sample with { Specialists = ["A", "B", "C", "D"] },
            sample with { Deaths = 0 },
            sample with { Deaths = 1 },
            sample with { CampsFreed = 0 },
            sample with { CampsFreed = 2 },
            sample with { Difficulty = "Nightmare" },
            sample with { Difficulty = "Easy" },
            sample with { Days = 2 },
            sample with { Players = ["Ada"] },
            sample with { Players = ["Ada", "Ben", "Cy", "Di"] },
            sample with { PlaySeconds = 600.0 },
            sample with { Outposts = 0 },
            sample with { Raids = 0, Hordes = 0 },
        ];
        foreach (EpilogueInput input in changed)
        {
            string text = string.Join('\n', EpilogueBuilder.Build(input).Lines);
            text.ShouldNotBe(baseline);
        }
    }

    [Test]
    public void TheEpilogueNamesEveryoneWhoLivedAndShowsTheFinalNumbers()
    {
        Epilogue epilogue = EpilogueBuilder.Build(Sample());
        epilogue.Survivors.ShouldStartWith("They lived to see the morning: ");
        foreach (string name in new[] { "Ada", "Ben", "Mara", "Gus", "Nora", "Sparks" })
        {
            epilogue.Survivors.ShouldContain(name);
        }

        epilogue.Stats.ShouldContain(s => s.Label == "Play time" && s.Value == "3 hours 0 minutes");
        epilogue.Stats.ShouldContain(s => s.Label == "Deaths" && s.Value == "2");
        epilogue.Stats.ShouldContain(s => s.Label == "Survivors at the base" && s.Value == "4");
        epilogue.Stats.ShouldContain(s => s.Label == "Difficulty" && s.Value == "Hard");
        epilogue.Achievements.ShouldContain("14");
        epilogue.Achievements.ShouldNotContain(" of ");
        epilogue.Credits.ShouldContain(c => c.Contains("procedural art and sound, built with Godot", StringComparison.OrdinalIgnoreCase));
    }

    [Test]
    public void NamesAreJoinedWithAnAndAndTimeIsWritten()
    {
        EpilogueBuilder.JoinNames([]).ShouldBe(string.Empty);
        EpilogueBuilder.JoinNames(["A"]).ShouldBe("A");
        EpilogueBuilder.JoinNames(["A", "B"]).ShouldBe("A and B");
        EpilogueBuilder.JoinNames(["A", "B", "C"]).ShouldBe("A, B and C");
        EpilogueBuilder.FormatTime(45 * 60).ShouldBe("45 minutes");
        EpilogueBuilder.FormatTime(3600 + 300).ShouldBe("1 hour 5 minutes");
        EpilogueBuilder.FormatTime(2 * 3600).ShouldBe("2 hours 0 minutes");
        EpilogueBuilder.FormatTime(3660).ShouldBe("1 hour 1 minute");
    }

    [Test]
    public void TheStoryAndTheEndingSurviveASave()
    {
        SaveData save = new() { StoryDone = ["base_set", "food"], EndingSeen = true };
        SaveData loaded = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(save))!;
        loaded.StoryDone.ShouldBe(["base_set", "food"]);
        loaded.EndingSeen.ShouldBeTrue();
        new SaveData().StoryDone.ShouldBeEmpty();
        new SaveData().EndingSeen.ShouldBeFalse();
    }
}
