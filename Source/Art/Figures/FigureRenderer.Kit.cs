namespace Markwardt.ZombieSurvival;

internal sealed partial class FigureRenderer
{
    private static readonly Color kitLeather = new(0.34f, 0.19f, 0.09f);

    private static readonly Color kitStrap = new(0.2f, 0.13f, 0.09f);

    private static readonly Color kitBrass = new(0.92f, 0.74f, 0.26f);

    private static readonly Color kitGlove = new(0.84f, 0.66f, 0.2f);

    private static readonly Color kitCuff = new(0.86f, 0.4f, 0.12f);

    private static readonly Color kitBoot = new(0.42f, 0.25f, 0.12f);

    private static readonly Color kitFelt = new(0.9f, 0.86f, 0.72f);

    private static readonly Color kitWader = new(0.25f, 0.33f, 0.19f);

    private static readonly Color kitWrap = new(0.66f, 0.62f, 0.52f);

    private static readonly Color kitCanvas = new(0.68f, 0.55f, 0.32f);

    private static readonly Color kitSteel = new(0.7f, 0.72f, 0.76f);

    private static readonly Color kitIron = new(0.13f, 0.13f, 0.15f);

    private static readonly Color kitWhite = new(0.93f, 0.92f, 0.88f);

    private static readonly Color kitRed = new(0.82f, 0.12f, 0.12f);

    private static readonly Color kitWool = new(0.74f, 0.2f, 0.16f);

    private static readonly Color kitCowl = new(0.17f, 0.22f, 0.2f);

    private static readonly Color kitVein = new(0.17f, 0.34f, 0.27f);

    private static readonly Color kitGold = new(0.98f, 0.78f, 0.18f);

    private static readonly Color kitSash = new(0.6f, 0.22f, 0.82f);

    private bool Has(FigureKit piece)
        => !zombie && (look.Kit & piece) != 0;

    // A poncho or a winter coat thrown over everything hides what hangs on the chest and belt.
    private bool Covered
        => look.Vest == FigureTellRules.PonchoGarment || look.Vest == FigureTellRules.CoatGarment;

    // Boots, socks, waders and wraps go on the leg while it is drawn, so the near leg still covers the far one.
    private void DrawKitLeg(FigureBuffer b, bool near, Vector2 hip, Vector2 knee, Vector2 ankle, Vector2 heel, Vector2 toe)
    {
        if (zombie || (look.Kit & (FigureKit.Boots | FigureKit.FeltSocks | FigureKit.Waders | FigureKit.Footwraps)) == 0)
        {
            return;
        }

        if (Has(FigureKit.Waders))
        {
            Vector2 top = knee.Lerp(hip, 0.62f);
            b.Capsule(top, knee, spec.ThighR * 1.08f, spec.ThighR * 0.98f, (t, w) => Dim(near, t < 0.14f ? kitWader.Lightened(0.3f) : kitWader), false, true);
            b.Capsule(knee, ankle, spec.ShinR * 1.18f, spec.ShinR * 0.95f, (t, w) => Dim(near, kitWader));
            Foot(b, near, heel, toe, kitWader.Darkened(0.25f), 1.12f);
        }
        else if (Has(FigureKit.Boots))
        {
            Vector2 top = knee.Lerp(ankle, 0.45f);
            b.Capsule(top, ankle, spec.ShinR * 1.2f, spec.ShinR, (t, w) => Dim(near, t < 0.22f ? kitBoot.Lightened(0.28f) : kitBoot), false, true);
            Foot(b, near, heel, toe, kitBoot, 1.14f);
        }

        if (Has(FigureKit.FeltSocks) && !Has(FigureKit.Waders))
        {
            Vector2 from = knee.Lerp(ankle, Has(FigureKit.Boots) ? 0.28f : 0.58f);
            Vector2 to = knee.Lerp(ankle, Has(FigureKit.Boots) ? 0.47f : 0.78f);
            b.Capsule(from, to, spec.ShinR * 1.14f, spec.ShinR * 1.14f, (t, w) => Dim(near, kitFelt), false, false);
        }

        if (Has(FigureKit.Footwraps))
        {
            Vector2 from = knee.Lerp(ankle, 0.7f);
            b.Capsule(from, ankle, spec.ShinR * 1.2f, spec.ShinR * 1.1f, (t, w) => Dim(near, ((int)((t * 5f) + (w * 1.5f) + 4f) & 1) == 0 ? kitWrap : kitWrap.Darkened(0.35f)), false, true);
            b.Capsule(heel, heel.Lerp(toe, 0.7f), spec.FootR * 1.08f, spec.FootR * 1.08f, (t, w) => Dim(near, ((int)((t * 6f) + (w * 1.5f) + 4f) & 1) == 0 ? kitWrap : kitWrap.Darkened(0.35f)));
        }
    }

    private void Foot(FigureBuffer b, bool near, Vector2 heel, Vector2 toe, Color color, float swell)
        => b.Capsule(heel, toe, spec.FootR * swell, spec.FootR * swell * 0.92f, (t, w) => Dim(near, w > 0.45f ? color.Shadowed(0.45f) : t > 0.82f ? color.Lightened(0.18f) : color));

    // What hangs on the chest, belt, neck and back, drawn after the near leg so nothing at the hip is lost behind it.
    private void DrawKitBody(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        if (zombie || (look.Kit == FigureKit.None))
        {
            return;
        }

        Vector2 up = (l.ChestTop - l.Hip).Normalized();
        Vector2 front = new(-up.Y, up.X);
        Vector2 At(float t, float x) => l.Hip.Lerp(l.ChestTop, t) + (front * x);
        float chest = spec.ChestR;
        float hips = spec.PelvisR;
        bool open = !Covered;
        DrawKitBack(b, At);
        if (open && Has(FigureKit.RecipeCards))
        {
            // Stiff cards stand up out of the chest pocket, written lines and all.
            Vector2 card = At(0.66f, chest * 0.4f);
            b.Begin();
            b.Capsule(card + new Vector2(0f, -2f), card + new Vector2(0f, 1f), 1.6f, 1.6f, (t, w) => t > 0.62f ? kitStrap : t > 0.28f && t < 0.45f ? kitRed : kitWhite);
            b.End(0.4f);
        }

        if (open && Has(FigureKit.Apron))
        {
            b.Begin();
            b.Capsule(At(0.12f, 0.8f), At(-0.4f, 1.6f), hips * 0.72f, hips * 0.82f, (t, w) => t > 0.86f ? kitCanvas.Darkened(0.3f) : t < 0.14f ? kitStrap : t > 0.36f && t < 0.62f && w > -0.4f && w < 0.5f ? kitCanvas.Darkened(0.18f) : kitCanvas, false, true);
            b.End(0.3f);
        }

        if (open && (Has(FigureKit.ToolBelt) || Has(FigureKit.Whetstone) || Has(FigureKit.Pouch) || Has(FigureKit.Bandages) || Has(FigureKit.WireCoil)))
        {
            b.Begin();
            b.Capsule(At(0.12f, -hips), At(0.12f, hips), 1f, 1f, (t, w) => ((int)(t * 7f) & 3) == 1 ? kitBrass : kitStrap);
            b.End(0.15f);
        }

        if (open && (Has(FigureKit.Bandolier) || Has(FigureKit.CrossBandolier)))
        {
            // The strap runs down the front of the chest, clear of the arm that hangs at the side.
            Bandolier(b, At(1f, chest * 0.2f), At(0.62f, chest * 0.85f), At(0.16f, -hips * 0.5f));
            if (Has(FigureKit.CrossBandolier))
            {
                Bandolier(b, At(1f, -chest * 0.6f), At(0.6f, -chest * 0.75f), At(0.2f, hips * 0.9f));
            }
        }

        if (open && Has(FigureKit.ToolBelt))
        {
            Vector2 head = At(0.02f, -hips - 0.4f);
            b.Begin();
            b.Line(head, head + new Vector2(-0.5f, 5.5f), new Color(0.66f, 0.46f, 0.24f));
            b.Line(head + new Vector2(1f, 0f), head + new Vector2(0.5f, 5.5f), new Color(0.5f, 0.34f, 0.18f));
            b.Line(head + new Vector2(-2f, 5.5f), head + new Vector2(2f, 5.5f), kitSteel);
            b.Line(head + new Vector2(-2f, 6.5f), head + new Vector2(2f, 6.5f), kitSteel.Darkened(0.3f));
            b.End(0.4f);
        }

        if (open && Has(FigureKit.Pouch))
        {
            bool big = Has(FigureKit.BigPouch);
            Vector2 bag = At(-0.06f, hips * 0.85f);
            b.Begin();
            b.Ellipse(bag.X, bag.Y + (big ? 1.4f : 0.8f), big ? 3.1f : 2.2f, big ? 3.4f : 2.4f, (u, v) => v < -0.45f ? kitStrap : v < -0.15f ? kitCanvas.Lightened(0.22f) : u > 0.35f ? kitCanvas.Darkened(0.22f) : kitCanvas);
            if (big)
            {
                b.Stamp(bag + new Vector2(0f, 1.2f), kitBrass);
                b.Stamp(bag + new Vector2(1f, 1.2f), kitBrass.Lightened(0.3f));
            }

            b.End(0.4f);
        }

        if (open && Has(FigureKit.MedBag))
        {
            Vector2 bag = At(0.02f, -hips * 0.35f);
            b.Begin();
            b.Line(At(0.92f, chest * 0.5f), bag, kitStrap);
            b.Capsule(bag + new Vector2(-1.4f, 1.6f), bag + new Vector2(1.4f, 1.6f), 2.5f, 2.5f, (t, w) => kitWhite);
            Vector2 mark = bag + new Vector2(0f, 1.6f);
            b.Stamp(mark, kitRed);
            b.Stamp(mark + new Vector2(-1f, 0f), kitRed);
            b.Stamp(mark + new Vector2(1f, 0f), kitRed);
            b.Stamp(mark + new Vector2(0f, -1f), kitRed);
            b.Stamp(mark + new Vector2(0f, 1f), kitRed);
            b.End(0.4f);
        }

        if (open && Has(FigureKit.Bandages) && !Has(FigureKit.MedBag))
        {
            Vector2 roll = At(0.08f, hips * 0.15f);
            b.Begin();
            b.Ellipse(roll.X, roll.Y + 0.8f, 1.6f, 1.6f, (u, v) => (u * u) + (v * v) < 0.18f ? kitWhite.Darkened(0.35f) : kitWhite);
            b.Line(roll + new Vector2(1f, 1.5f), roll + new Vector2(1.5f, 4f), kitWhite);
            b.End(0.35f);
        }

        if (open && Has(FigureKit.Whetstone))
        {
            Vector2 stone = At(0.06f, -hips * 0.15f);
            b.Begin();
            b.Capsule(stone + new Vector2(0f, 0.5f), stone + new Vector2(0f, 4f), 1.2f, 1.2f, (t, w) => t < 0.25f ? kitStrap : w > 0f ? kitSteel : kitSteel.Darkened(0.4f));
            b.End(0.4f);
        }

        if (open && Has(FigureKit.WireCoil))
        {
            Vector2 coil = At(0.0f, Has(FigureKit.Pouch) ? -hips * 0.75f : hips * 0.6f) + new Vector2(0f, 2f);
            Color copper = new(0.9f, 0.52f, 0.22f);
            b.Begin();
            b.Ellipse(coil.X, coil.Y, 2.4f, 2.4f, (u, v) => (u * u) + (v * v) < 0.22f ? default : ((int)((u + v + 4f) * 3f) & 1) == 0 ? copper : copper.Darkened(0.28f));
            b.End(0.4f);
        }

        if (open && Has(FigureKit.Master))
        {
            // A broad purple sash round the middle with a brass knot and two tails.
            b.Begin();
            b.Capsule(At(0.3f, -hips - 0.5f), At(0.3f, hips + 0.5f), 2f, 2f, (t, w) => w > 0.35f ? kitSash.Lightened(0.25f) : kitSash);
            Vector2 knot = At(0.28f, -hips * 0.7f);
            b.Capsule(knot, At(-0.28f, -hips - 1.2f), 1.1f, 0.7f, (t, w) => t > 0.75f ? kitBrass : kitSash.Darkened(0.2f));
            b.Capsule(knot, At(-0.2f, -hips * 0.35f), 1f, 0.6f, (t, w) => t > 0.75f ? kitBrass : kitSash);
            b.Stamp(knot, kitBrass);
            b.Stamp(knot + new Vector2(1f, 0f), kitBrass.Lightened(0.3f));
            b.End(0.35f);
        }

        if (open && Has(FigureKit.Cowl))
        {
            b.Begin();
            b.Capsule(At(1.02f, -chest * 0.75f), At(0.98f, chest * 0.7f), 2f, 1.9f, (t, w) => w > 0.3f ? kitCowl.Lightened(0.1f) : kitCowl);
            b.Capsule(At(0.98f, -chest * 0.75f), At(0.52f, -chest - 1.6f), 1.5f, 0.9f, (t, w) => t > 0.75f ? kitCowl.Darkened(0.3f) : kitCowl);
            b.End(0.35f);
        }

        if (Has(FigureKit.Kerchief))
        {
            Vector2 knot = At(0.97f, chest * 0.45f);
            b.Begin();
            b.Capsule(At(1.02f, -chest * 0.4f), knot, 1.2f, 1.3f, (t, w) => kitGold);
            b.Capsule(knot, knot + new Vector2(0.6f, 3.4f), 1.2f, 0.5f, (t, w) => t > 0.6f ? kitGold.Darkened(0.25f) : kitGold);
            b.End(0.35f);
        }

        if (Has(FigureKit.TacLamp))
        {
            // A black barrel clipped high on the strap, its pale lens looking ahead.
            Vector2 lamp = At(0.84f, chest * 0.75f);
            b.Begin();
            b.Line(At(1f, chest * 0.2f), lamp, kitStrap);
            b.Capsule(lamp + new Vector2(-2f, 0f), lamp + new Vector2(2f, 0f), 1.4f, 1.6f, (t, w) => t > 0.72f ? kitWhite : w < -0.3f ? kitSteel : kitIron);
            b.End(0.45f);
        }

        DrawKitHead(b, pose, l);
    }

    // The tool roll and the pot ride behind the back, where they show past the body.
    private void DrawKitBack(FigureBuffer b, Func<float, float, Vector2> at)
    {
        float back = -(look.Pack > 0 ? spec.ChestR + 3.2f : spec.ChestR + 0.6f);
        if (Has(FigureKit.ToolRoll) && !Covered)
        {
            b.Begin();
            b.Capsule(at(0.82f, back), at(0.3f, back + 0.2f), 2f, 2f, (t, w) => (t > 0.18f && t < 0.3f) || (t > 0.68f && t < 0.8f) ? kitStrap : w > 0.2f ? kitCanvas.Lightened(0.14f) : kitCanvas);
            b.End(0.4f);
        }

        if (Has(FigureKit.CampStove))
        {
            Vector2 burner = at(0.55f, back - 1.6f);
            b.Begin();
            b.Line(at(0.62f, back + 1f), burner, kitStrap);
            b.Line(burner + new Vector2(-2.4f, -2.2f), burner + new Vector2(2.4f, -2.2f), kitSteel);
            b.Line(burner + new Vector2(-1.8f, -2.2f), burner + new Vector2(-1.8f, 0f), kitIron);
            b.Line(burner + new Vector2(1.8f, -2.2f), burner + new Vector2(1.8f, 0f), kitIron);
            b.Ellipse(burner.X, burner.Y + 1.4f, 2.2f, 2f, (u, v) => v < -0.35f ? kitSteel : u < -0.25f ? kitRed.Lightened(0.2f) : kitRed);
            b.End(0.4f);
        }

        if (Has(FigureKit.CookPot))
        {
            Vector2 pot = at(-0.08f, -(spec.PelvisR + 2.2f));
            b.Begin();
            b.Line(at(0.14f, -spec.PelvisR), pot + new Vector2(0f, -2.4f), kitStrap);
            b.Ellipse(pot.X, pot.Y, 2.7f, 2.4f, (u, v) => v < -0.45f ? kitSteel : u < -0.2f && v < 0.3f ? kitIron.Lightened(0.28f) : kitIron.Lightened(0.08f));
            b.End(0.4f);
        }
    }

    // A strap over the shoulder and across the body with a row of brass cartridge ends.
    private void Bandolier(FigureBuffer b, Vector2 from, Vector2 bend, Vector2 to)
    {
        b.Begin();
        b.Capsule(from, bend, 1.25f, 1.25f, (t, w) => ((int)(t * 5f) & 1) == 0 ? kitBrass : kitStrap);
        b.Capsule(bend, to, 1.25f, 1.25f, (t, w) => ((int)(t * 8f) & 1) == 0 ? kitBrass : kitStrap);
        b.End(0.35f);
    }

    private void DrawKitHead(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        float tilt = HeadTiltOf(pose);
        float hs = spec.HeadRx / 4.5f;
        Vector2 W(float u, float v) => l.Head + new Vector2(u * hs, v * hs).Rotated(tilt);
        int serum = FigureKitRules.SerumOf(look.Kit);
        if (serum > 0 && !Covered && (look.Kit & FigureKit.Cowl) == 0)
        {
            b.Begin();
            if (serum == 1)
            {
                // A plaster on the cheek where the needle went in.
                Color plaster = new(0.97f, 0.93f, 0.8f);
                b.Stamp(W(-0.6f, 1.6f), plaster);
                b.Stamp(W(0.4f, 1.6f), plaster);
                b.Stamp(W(1.4f, 1.6f), plaster);
                b.Stamp(W(0.4f, 2.6f), plaster.Darkened(0.25f));
                b.Stamp(W(0.4f, 0.6f), plaster);
                b.Stamp(W(0.4f, 1.6f), kitRed);
            }
            else
            {
                b.Line(W(-1f, 5f), W(0.4f, 3.2f), kitVein);
                b.Line(W(0.4f, 3.2f), W(-0.6f, 1.6f), kitVein);
                b.Line(W(0.4f, 3.2f), W(2.4f, 2.8f), kitVein);
            }

            b.End(0f);
        }

        if (serum >= 3 && look.Helmet == 0)
        {
            b.Begin();
            b.Line(W(2.4f, 2.8f), W(2f, 0.8f), kitVein);
            b.Line(W(2f, 0.8f), W(3.6f, 0.4f), kitVein);
            b.Stamp(W(3.2f, -1.4f), kitVein.Lightened(0.35f));
            b.End(0f);
        }

        if (Has(FigureKit.Goggles) && look.Helmet == 0 && look.Headwear == 0 && (look.Accessory == 0 || look.Accessory == SurvivorLook.GlassesAccessory))
        {
            b.Begin();
            b.Line(W(-4.2f, -2.6f), W(3.8f, -3.4f), kitStrap);
            foreach (float u in new[] { 0.4f, 3.2f })
            {
                b.Stamp(W(u, -4.4f), kitBrass);
                b.Stamp(W(u + 1f, -4.4f), kitBrass);
                b.Stamp(W(u, -3.4f), new Color(0.55f, 0.85f, 0.95f));
                b.Stamp(W(u + 1f, -3.4f), new Color(0.3f, 0.55f, 0.7f));
            }

            b.End(0.3f);
        }
    }

    // What sits on the arm that faces the viewer, drawn over any sleeve.
    private void DrawKitArm(FigureBuffer b, FigureLayout l)
    {
        if (zombie || look.Kit == FigureKit.None)
        {
            return;
        }

        if (Has(FigureKit.Bracer))
        {
            bool plated = Has(FigureKit.SteelBracer);
            Color hide = plated ? kitSteel : kitLeather;
            Color stripe = plated ? kitSteel.Darkened(0.38f) : kitLeather.Lightened(0.28f);
            b.Begin();
            b.Capsule(l.ElbowN.Lerp(l.HandN, 0.08f), l.ElbowN.Lerp(l.HandN, 0.74f), spec.ForeR * (plated ? 1.55f : 1.35f), spec.ForeR * (plated ? 1.35f : 1.15f), (t, w) => t < 0.16f || t > 0.84f ? kitBrass.Darkened(0.15f) : (int)(t * 6f) % 2 == 0 && w > 0f && w < 0.5f ? stripe : hide, false, false);
            b.End(0.35f);
        }

        if (Has(FigureKit.CrossBand) && !Covered)
        {
            Vector2 from = l.Shoulder.Lerp(l.ElbowN, 0.42f);
            Vector2 to = l.Shoulder.Lerp(l.ElbowN, 0.78f);
            b.Begin();
            b.Capsule(from, to, spec.ArmR * 1.3f, spec.ArmR * 1.25f, (t, w) => kitWhite, false, false);
            Vector2 mark = from.Lerp(to, 0.5f);
            b.Stamp(mark, kitRed);
            b.Stamp(mark + new Vector2(1f, 0f), kitRed);
            b.Stamp(mark + new Vector2(-1f, 0f), kitRed);
            b.Stamp(mark + new Vector2(0f, 1f), kitRed);
            b.Stamp(mark + new Vector2(0f, -1f), kitRed);
            b.End(0.3f);
        }
    }

    // The color of a hand: work gloves cover the skin.
    private Color HandColor
        => Has(FigureKit.Gloves) ? kitGlove : skin;

    private void DrawKitHand(FigureBuffer b, FigureLayout l, bool near)
    {
        Vector2 hand = near ? l.HandN : l.HandF;
        Vector2 elbow = near ? l.ElbowN : l.ElbowF;
        Vector2 dir = (hand - elbow).Normalized();
        if (Has(FigureKit.Warmers))
        {
            b.Capsule(hand - (dir * (spec.HandR + 1.6f)), hand - (dir * (spec.HandR * 0.5f)), spec.ForeR * 1.25f, spec.ForeR * 1.2f, (t, w) => Dim(near, t < 0.35f ? kitWool.Lightened(0.4f) : kitWool), false, false);
        }
        else if (Has(FigureKit.Gloves))
        {
            b.Capsule(hand - (dir * (spec.HandR + 1f)), hand - (dir * (spec.HandR * 0.7f)), spec.ForeR * 1.1f, spec.ForeR * 1.1f, (t, w) => Dim(near, kitCuff), false, false);
        }

        if (Has(FigureKit.GripWrap))
        {
            Vector2 across = new(-dir.Y, dir.X);
            b.Stamp(hand + across, Dim(near, kitWhite));
            b.Stamp(hand, Dim(near, kitWhite));
            b.Stamp(hand - across, Dim(near, kitWhite));
            b.Stamp(hand - (dir * 2f), Dim(near, kitWhite));
            b.Stamp(hand - (dir * 2f) + across, Dim(near, kitStrap));
        }

        if (!zombie && FigureKitRules.SerumOf(look.Kit) >= 3 && !Has(FigureKit.Gloves))
        {
            b.Stamp(hand, Dim(near, kitVein));
        }
    }
}
