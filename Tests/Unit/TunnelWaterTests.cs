namespace Markwardt.ZombieSurvival;

public class TunnelWaterTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void FeetStandInTheWaterOfAFloodedTunnelOnly()
    {
        List<ZoneInfo> tunnels = [.. new[] { 4, 15, 12345 }.SelectMany(s => TestCities.Get(s).Zones).Where(z => z.Kind == ZoneKind.Tunnel)];
        ZoneInfo sewer = tunnels.First(z => z.Access == AccessType.Sewer);
        ZoneInfo culvert = tunnels.First(z => z.Access == AccessType.LargeSewer && z.Width > (TunnelWater.Dock * 2f) + 40f);
        float sewerTop = sewer.Floor.Position.Y;
        float culvertTop = culvert.Floor.Position.Y;

        TunnelWater.At(sewer, new Vector2(300f, sewerTop + TunnelWater.ChannelTop + 20f)).ShouldBeTrue();
        TunnelWater.At(sewer, new Vector2(300f, sewerTop + 10f)).ShouldBeFalse();
        TunnelWater.At(sewer, new Vector2(300f, sewerTop + TunnelWater.ChannelTop + TunnelWater.ChannelDepth + 10f)).ShouldBeFalse();
        TunnelWater.At(culvert, new Vector2(culvert.Width / 2f, culvertTop + 60f)).ShouldBeTrue();
        TunnelWater.At(culvert, new Vector2(100f, culvertTop + 60f)).ShouldBeFalse();
        TunnelWater.At(culvert, new Vector2(culvert.Width / 2f, culvertTop + 10f)).ShouldBeFalse();

        foreach (ZoneInfo dry in tunnels.Where(z => z.Access is AccessType.Subway or AccessType.Catacomb))
        {
            TunnelWater.At(dry, new Vector2(dry.Width / 2f, dry.Floor.Position.Y + 60f)).ShouldBeFalse();
        }
    }
}
