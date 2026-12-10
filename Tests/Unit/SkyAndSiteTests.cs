namespace Markwardt.ZombieSurvival;

public class SkyAndSiteTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static IEnumerable<SkyHappening> Happenings(int seed, District district, int days)
    {
        for (int day = 1; day <= days; day++)
        {
            for (int slot = 0; slot < SkyHappenings.SlotsPerDay; slot++)
            {
                for (float s = 0f; s < SkyHappenings.SlotSeconds; s += 1f)
                {
                    if (SkyHappenings.InSlot(seed, day, slot, s, district) is { } found)
                    {
                        yield return found;
                        break;
                    }
                }
            }
        }
    }

    [Test]
    public void EveryKindOfThingCrossesTheSkyWithinAFewDays()
    {
        foreach (int seed in seeds)
        {
            HashSet<SkyHappeningKind> seen = [.. Happenings(seed, District.Suburbs, 20).Select(h => h.Kind)];
            seen.Count.ShouldBe(Enum.GetValues<SkyHappeningKind>().Length, $"seed {seed} saw only {string.Join(", ", seen)}");
        }
    }

    [Test]
    public void TheSkyIsTheSameForTheSameSeedDayAndHourAndEachHappeningHasItsOwnKey()
    {
        List<SkyHappening> first = [.. Happenings(4, District.OldTown, 3)];
        Happenings(4, District.OldTown, 3).ShouldBe(first);
        first.Select(h => h.Key).Distinct().Count().ShouldBe(first.Count);
        first.Count.ShouldBeInRange(SkyHappenings.SlotsPerDay, SkyHappenings.SlotsPerDay * 3);
        SkyHappenings.At(4, 2, 10f, District.OldTown).ShouldBe(SkyHappenings.At(4, 2, 10f, District.OldTown));
        foreach (SkyHappening h in first)
        {
            h.Elapsed.ShouldBeInRange(0f, h.Duration);
            h.Duration.ShouldBeLessThanOrEqualTo(SkyHappenings.SlotSeconds);
        }
    }

    [Test]
    public void NightThingsStayInTheNightAndDayThingsInTheDay()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            SkyHappenings.Weight(SkyHappeningKind.ShootingStars, 12f, district).ShouldBe(0f);
            SkyHappenings.Weight(SkyHappeningKind.Lanterns, 12f, district).ShouldBe(0f);
            SkyHappenings.Weight(SkyHappeningKind.Balloon, 0f, district).ShouldBe(0f);
            SkyHappenings.Weight(SkyHappeningKind.Kite, 23f, district).ShouldBe(0f);
            for (int hour = 0; hour < 24; hour++)
            {
                Enum.GetValues<SkyHappeningKind>().Sum(k => SkyHappenings.Weight(k, hour, district)).ShouldBeGreaterThan(0f);
            }
        }
    }

    [Test]
    public void EverythingInTheSkyHasItsPictureAndItsSoundExists()
    {
        foreach (SkyHappeningKind kind in Enum.GetValues<SkyHappeningKind>())
        {
            if (SkyHappenings.SoundOf(kind) is { } sound)
            {
                SoundBank.Has(sound).ShouldBeTrue(sound);
                SoundBank.Samples(sound).Max(s => Math.Abs((int)s)).ShouldBeInRange(2000, 31999, sound);
            }

            if (kind is not (SkyHappeningKind.ShootingStars or SkyHappeningKind.Rocket))
            {
                Painted(SkyHappeningArt.Paint(kind, 0)).ShouldBeGreaterThan(8, kind.ToString());
            }
        }

        SoundBank.Sky.ShouldAllBe(n => SoundBank.Has(n));
    }

    [Test]
    public void NewThingsInTheSkyComeAfterTheOldOnesAndKeepTheirHours()
    {
        ((int)SkyHappeningKind.Lanterns).ShouldBe(8);
        ((int)SkyHappeningKind.Starlings).ShouldBe(9);
        ((int)SkyHappeningKind.Vultures).ShouldBe(16);
        foreach (District district in Enum.GetValues<District>())
        {
            foreach (SkyHappeningKind night in new[] { SkyHappeningKind.Searchlight, SkyHappeningKind.HeatLightning })
            {
                SkyHappenings.Weight(night, 12f, district).ShouldBe(0f);
                SkyHappenings.Weight(night, 23f, district).ShouldBeGreaterThan(0f);
            }

            foreach (SkyHappeningKind day in new[] { SkyHappeningKind.SmokeSignal, SkyHappeningKind.WeatherBalloon, SkyHappeningKind.Vultures })
            {
                SkyHappenings.Weight(day, 0f, district).ShouldBe(0f);
                SkyHappenings.Weight(day, 12f, district).ShouldBeGreaterThan(0f);
            }
        }

        SkyHappenings.Weight(SkyHappeningKind.Fireflies, 20f, District.Suburbs).ShouldBeGreaterThan(0f);
        SkyHappenings.Weight(SkyHappeningKind.Fireflies, 20f, District.Industrial).ShouldBe(0f);
        SkyHappenings.Weight(SkyHappeningKind.Fireflies, 12f, District.Suburbs).ShouldBe(0f);
        Enumerable.Range(0, 300).Max(i => SkyHappeningView.LightningAt(7, i * 0.1f)).ShouldBeGreaterThan(0.8f);
        Enumerable.Range(0, 300).Count(i => SkyHappeningView.LightningAt(7, i * 0.1f) > 0f).ShouldBeLessThan(100);
        FireflyView.Greenery(TestCities.Get(4).Zones.Where(z => z.Kind == ZoneKind.Street).SelectMany(z => z.StreetProps)).Count.ShouldBeGreaterThan(20);
    }

    [Test]
    public void EveryJobThatSendsYouToASpotHasItsOwnThingStandingThere()
    {
        List<ContractKind> sited = [.. Enum.GetValues<ContractKind>().Where(k => ContractRules.Mechanic(k) is ContractKind.Survey or ContractKind.Recover or ContractKind.Hold)];
        List<ContractSiteLook> looks = [.. sited.Select(ContractMarkers.LookOf)];
        looks.Distinct().Count().ShouldBe(sited.Count, "two kinds of job share a thing at their site");
        List<string> pictures = [];
        foreach (ContractSiteLook look in looks.Where(ContractSiteArt.Paints))
        {
            PixelCanvas picture = ContractSiteArt.Paint(look);
            Painted(picture).ShouldBeGreaterThan(60, look.ToString());
            pictures.Add(Convert.ToBase64String(picture.Image.GetData()));
        }

        pictures.Distinct().Count().ShouldBe(pictures.Count);
        foreach (ContractKind kind in sited.Where(k => ContractMarkers.PropFor(k) != null))
        {
            StreetPropCatalog.TryGet(ContractMarkers.PropFor(kind)!, out _).ShouldBeTrue();
        }
    }

    [Test]
    public void AWaitingSiteShowsTheWaitAndARecoverySaysWhatLiesThere()
    {
        foreach (ContractSiteLook look in new[] { ContractSiteLook.Stool, ContractSiteLook.Candles, ContractSiteLook.CrateSeat })
        {
            ContractSiteArt.Paint(look, 0).Image.GetData().ShouldNotBe(ContractSiteArt.Paint(look, ContractSiteArt.Stages).Image.GetData(), look.ToString());
        }

        List<string> prompts = [.. new[] { ContractKind.Recover, ContractKind.Cache, ContractKind.Reclaim, ContractKind.PantryReclaim }.Select(ContractMarkers.RecoverPrompt)];
        prompts.Distinct().Count().ShouldBe(4);
    }

    [Test]
    public void ASiteStepsOutFromBehindATallThingInFrontOfIt()
    {
        Vector2 spot = new(500f, 200f);
        ContractMarkers.ClearShift(spot, []).ShouldBe(0f);
        ContractMarkers.ClearShift(spot, [(40f, 60f, new Vector2(500f, 190f))]).ShouldBe(0f, "a thing behind the site hides nothing");
        float shift = ContractMarkers.ClearShift(spot, [(30f, 60f, new Vector2(500f, 210f))]);
        Math.Abs(shift).ShouldBeInRange(1f, 50f);
    }

    [Test]
    public void NotesLookLikeWhatTheyAreWrittenOn()
    {
        HashSet<NoteForm> used = [.. NoteCatalog.All.Select(NoteForms.Of)];
        used.Count.ShouldBe(Enum.GetValues<NoteForm>().Length, $"only {string.Join(", ", used)}");
        NoteCatalog.All.Where(n => n.Kind == NoteKind.Map).ShouldAllBe(n => NoteForms.Of(n) == NoteForm.Map);
        NoteCatalog.All.Where(n => n.Kind == NoteKind.Hint).ShouldAllBe(n => NoteForms.Of(n) == NoteForm.Advice);
        NoteForms.FromTitle("Sergeant's letter").ShouldBe(NoteForm.Letter);
        NoteForms.FromTitle("Crayon bus drawing").ShouldBe(NoteForm.Drawing);
        NoteForms.FromTitle("Shed key tag").ShouldBe(NoteForm.Tag);
        NoteForms.FromTitle("Road toll receipt").ShouldBe(NoteForm.Receipt);
        NoteForms.FromTitle("Welder's logbook").ShouldBe(NoteForm.Book);
        NoteForms.FromTitle("Plumber's work order").ShouldBe(NoteForm.Receipt, "a two word name wins over its last word");
        NoteForms.FromTitle("Butcher's wax paper").ShouldBe(NoteForm.Receipt);
        List<string> icons = [.. Enum.GetValues<NoteForm>().Select(f => Convert.ToBase64String(ItemIcons.NoteIcon(f).Image.GetData()))];
        icons.Distinct().Count().ShouldBe(icons.Count);
    }

    private static int Painted(PixelCanvas canvas)
    {
        int count = 0;
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                count += canvas.Get(x, y).A > 0.1f ? 1 : 0;
            }
        }

        return count;
    }
}
