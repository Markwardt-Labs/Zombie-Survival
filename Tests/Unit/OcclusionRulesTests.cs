namespace Markwardt.ZombieSurvival;

public class OcclusionRulesTests(Node testScene) : TestClass(testScene)
{
    private static readonly Vector2 foot = new(100f, 300f);

    private static Rect2 Person => OcclusionRules.Box(foot, 12f, 32f);

    [Test]
    public void ATallCoverInFrontHidesAndASeeThroughOneDoesNot()
    {
        bool[] hides = new bool[1];
        OcclusionRules.Covered(Person, foot.Y, [new Wall(320f, new Rect2(60f, 250f, 90f, 70f))], hides).ShouldBe(1f);
        hides[0].ShouldBeTrue();
        OcclusionRules.Covered(Person, foot.Y, [new Wall(320f, new Rect2(60f, 250f, 90f, 70f), false)], hides).ShouldBe(0f);
        hides[0].ShouldBeFalse();
    }

    [Test]
    public void WhatStandsBehindIsDrawnBelowAndHidesNothing()
    {
        bool[] hides = new bool[1];
        OcclusionRules.Covered(Person, foot.Y, [new Wall(290f, new Rect2(60f, 220f, 90f, 90f))], hides).ShouldBe(0f);
        OcclusionRules.InFront(foot.Y, foot.Y).ShouldBeFalse();
    }

    [Test]
    public void AKneeHighThingStaysUnderTheShareAndTwoHalvesAddUp()
    {
        bool[] hides = new bool[2];
        Wall low = new(320f, new Rect2(60f, 288f, 90f, 32f));
        OcclusionRules.Covered(Person, foot.Y, [low], hides).ShouldBeLessThan(OcclusionRules.FigureShare);
        Wall left = new(320f, new Rect2(94f, 260f, 6f, 60f));
        Wall right = new(310f, new Rect2(100f, 260f, 6f, 60f));
        OcclusionRules.Covered(Person, foot.Y, [left, right], hides).ShouldBeGreaterThanOrEqualTo(OcclusionRules.FigureShare);
        hides.ShouldBe([true, true]);
    }

    [Test]
    public void OnlyAPieceAllButHiddenBehindOthersIsTucked()
    {
        Rect2 bucket = new(90f, 280f, 20f, 20f);
        OcclusionRules.Tucked(bucket, 300f, [(new Rect2(80f, 250f, 40f, 70f), 320f)]).ShouldBeTrue();
        OcclusionRules.Tucked(bucket, 300f, [(new Rect2(80f, 250f, 40f, 70f), 290f)]).ShouldBeFalse();
        OcclusionRules.Tucked(bucket, 300f, [(new Rect2(100f, 250f, 40f, 70f), 320f)]).ShouldBeFalse();
    }

    [Test]
    public void TheFadeGoesDownSmoothlyAndComesBack()
    {
        float factor = 1f;
        factor = OcclusionRules.Ease(factor, true, 0.05f);
        factor.ShouldBeInRange(OcclusionRules.FadedAlpha + 0.01f, 0.99f);
        factor = OcclusionRules.Ease(factor, true, 1f);
        factor.ShouldBe(OcclusionRules.FadedAlpha);
        OcclusionRules.Ease(factor, false, 1f).ShouldBe(1f);
    }

    private sealed class Wall(float footY, Rect2 bounds, bool solid = true) : IOccluderShape
    {
        public float FootY => footY;

        public Rect2 Bounds => bounds;

        public bool Opaque(Vector2 point) => solid;
    }
}
