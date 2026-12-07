namespace Markwardt.ZombieSurvival;

public class SoundBankTests(Node testScene) : TestClass(testScene)
{
    private static short[] Samples(string name)
    {
        byte[] data = SoundBank.Get(name).Data;
        short[] samples = new short[data.Length / 2];
        Buffer.BlockCopy(data, 0, samples, 0, data.Length);
        return samples;
    }

    [Test]
    public void TheHordeRoarIsALoudThreeSecondChorusThatDoesNotClip()
    {
        short[] samples = Samples("roar");
        samples.Length.ShouldBeGreaterThan(22050 * 3);
        int peak = samples.Max(s => Math.Abs((int)s));
        peak.ShouldBeInRange(20000, 31999);
        double rms = Math.Sqrt(samples.Average(s => (double)s * s));
        rms.ShouldBeGreaterThan(4000);
    }

    [Test]
    public void TheRoarMostlyLivesInTheLowMidRangeLikeAThroatNotAShriek()
    {
        short[] samples = Samples("roar");
        double total = 0;
        double low = 0;
        float state = 0f;
        for (int i = 0; i < samples.Length; i++)
        {
            state += 0.45f * (samples[i] - state);
            total += (double)samples[i] * samples[i];
            low += (double)state * state;
        }

        (low / total).ShouldBeGreaterThan(0.6);
    }
}
