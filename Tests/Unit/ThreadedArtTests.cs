namespace Markwardt.ZombieSurvival;

/// <summary>Painting runs on worker threads, so it has to give exactly the pixels it gives on the main thread, and the main thread must be able to pick up what a worker painted.</summary>
public class ThreadedArtTests(Node testScene) : TestClass(testScene)
{
    private static byte[] Pixels(FigureSheet.Painted painted)
        => [.. painted.Frames.SelectMany(frame => frame.GetData())];

    [Test]
    public void AFigureSheetPaintedOnAWorkerMatchesTheMainThread()
    {
        FigureLook look = FigureLook.RandomZombie(FigureKind.Walker, 13);
        byte[] main = Pixels(FigureSheet.Paint(look, FigureWeapon.None));
        byte[] worker = Task.Run(() => Pixels(FigureSheet.Paint(look, FigureWeapon.None))).GetAwaiter().GetResult();
        worker.Length.ShouldBeGreaterThan(0);
        worker.ShouldBe(main);
    }

    [Test]
    public void SeveralFigureSheetsPaintAtOnceWithoutDisturbingEachOther()
    {
        FigureLook[] looks = [FigureLook.RandomZombie(FigureKind.Walker, 1), FigureLook.RandomZombie(FigureKind.Runner, 2), FigureLook.RandomZombie(FigureKind.Brute, 3)];
        byte[][] alone = [.. looks.Select(l => Pixels(FigureSheet.Paint(l, FigureWeapon.None)))];
        Task<byte[]>[] together = [.. looks.Select(l => Task.Run(() => Pixels(FigureSheet.Paint(l, FigureWeapon.None))))];
        Task.WaitAll(together);
        for (int i = 0; i < looks.Length; i++)
        {
            together[i].Result.ShouldBe(alone[i]);
        }
    }

    [Test]
    public void AFacadePaintedOnAWorkerMatchesTheMainThread()
    {
        FacadeSpec spec = new() { Kind = BuildingKind.Apartments, Seed = 77, Width = 240, Ruin = 1 };
        FacadeResult main = FacadePainter.Paint(spec);
        FacadeResult worker = Task.Run(() => FacadePainter.Paint(spec)).GetAwaiter().GetResult();
        worker.Size.ShouldBe(main.Size);
        worker.DoorCenterX.ShouldBe(main.DoorCenterX);
        worker.Name.ShouldBe(main.Name);
        worker.Texture.GetImage().GetData().ShouldBe(main.Texture.GetImage().GetData());
    }

    [Test]
    public void AFacadeKnowsItsSizeBeforeItHasATexture()
    {
        FacadeResult facade = Task.Run(() => FacadePainter.Paint(new FacadeSpec { Kind = BuildingKind.House, Seed = 5, Width = 160, Ruin = 0 })).GetAwaiter().GetResult();
        facade.Size.X.ShouldBeGreaterThan(0);
        facade.Size.Y.ShouldBeGreaterThan(0);
        facade.Texture.GetWidth().ShouldBe(facade.Size.X);
        facade.Texture.ShouldBeSameAs(facade.Texture);
    }

    [Test]
    public void AlleyArtPaintsOnTwoThreadsAtOnce()
    {
        PixelCanvas main = BackdropArt.AlleyNorth(3);
        Task<PixelCanvas>[] jobs = [.. Enumerable.Range(0, 4).Select(_ => Task.Run(() => BackdropArt.AlleyNorth(3)))];
        Task.WaitAll(jobs);
        foreach (Task<PixelCanvas> job in jobs)
        {
            job.Result.Image.GetData().ShouldBe(main.Image.GetData());
        }
    }

    [Test]
    public void AFigurePaintedInTheBackgroundIsPickedUpByTheLibrary()
    {
        SurvivorLook look = new() { Shirt = 3, Pant = 2, HairStyle = 4 };
        ArtLibrary.PrepareSurvivor(look, WeaponStyle.Bat);
        for (int i = 0; i < 200 && !ArtLibrary.SurvivorReady(look, WeaponStyle.Bat); i++)
        {
            Task.Delay(50).GetAwaiter().GetResult();
        }

        ArtLibrary.SurvivorReady(look, WeaponStyle.Bat).ShouldBeTrue();
        FigureFrames frames = ArtLibrary.Survivor(look, WeaponStyle.Bat);
        frames.Walk.Length.ShouldBeGreaterThan(0);
        ArtLibrary.Survivor(look, WeaponStyle.Bat).ShouldBeSameAs(frames);
        ArtLibrary.SurvivorReady(look, WeaponStyle.Bat).ShouldBeTrue();
    }

    [Test]
    public void AGroupOfBackgroundJobsReportsWhenItIsAllPainted()
    {
        PropDef def = PropCatalog.Get("sofa");
        Func<bool> ready = ArtLibrary.Batch(() =>
        {
            ArtLibrary.PrepareProp(def, 1);
            ArtLibrary.PrepareShadow(31);
        });
        for (int i = 0; i < 200 && !ready(); i++)
        {
            Task.Delay(25).GetAwaiter().GetResult();
        }

        ready().ShouldBeTrue();
        ArtLibrary.Prop(def, 1).GetWidth().ShouldBeGreaterThan(0);
        ArtLibrary.Shadow(31).GetWidth().ShouldBeGreaterThan(0);
        ArtLibrary.Batch(() => ArtLibrary.PrepareShadow(31))().ShouldBeTrue();
    }
}
