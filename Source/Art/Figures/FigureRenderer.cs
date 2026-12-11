namespace Markwardt.ZombieSurvival;

/// <summary>Paints one pose of a figure: rig solving, body parts, clothes, hair, weapon, outline.</summary>
internal sealed partial class FigureRenderer
{
    private static readonly Color blood = new(0.52f, 0.07f, 0.08f);
    private static readonly Color bloodDark = new(0.3f, 0.04f, 0.06f);
    private static readonly Color flesh = new(0.8f, 0.36f, 0.38f);
    private static readonly Color dirt = new(0.3f, 0.26f, 0.2f);
    private static readonly Color boilPus = new(0.86f, 0.88f, 0.4f);
    private static readonly Color boilGreen = new(0.46f, 0.6f, 0.22f);
    private static readonly Color boilDark = new(0.28f, 0.34f, 0.16f);

    private readonly FigureLook look;
    private readonly FigureWeapon weapon;
    private readonly WeaponLook? weaponLook;
    private readonly FigureSpec spec;
    private readonly bool zombie;
    private readonly bool brute;
    private readonly bool riot;
    private readonly bool screamer;
    private readonly bool bloater;
    private readonly bool crawler;
    private readonly bool burned;
    private readonly int seed;
    private readonly Color skin;
    private readonly Color hair;
    private readonly Color shirt;
    private readonly Color pants;
    private readonly Color shoes;
    private readonly Color belt = new(0.22f, 0.15f, 0.1f);
    private readonly float sleeveEndN = 2f;
    private readonly float sleeveEndF = 2f;
    private readonly float legEndN = 2f;
    private readonly float legEndF = 2f;
    private readonly float hemT = 0.23f;
    private readonly bool barefoot;
    private readonly bool bareShoulder;
    private readonly bool bloodyMouth;
    private readonly Color eyeGlint;
    private readonly FigureBlob[] torsoBlobs = [];
    private readonly FigureBlob[] armBlobsN = [];
    private readonly FigureBlob[] armBlobsF = [];
    private readonly FigureBlob[] legBlobsN = [];
    private readonly FigureBlob[] legBlobsF = [];
    private readonly FigureBlob[] headBlobs = [];

    public FigureRenderer(FigureLook look, FigureWeapon weapon, WeaponLook? weaponLook = null)
    {
        this.look = look;
        this.weapon = look.Kind == FigureKind.Survivor ? weapon : FigureWeapon.None;
        this.weaponLook = this.weapon == FigureWeapon.None ? null : weaponLook;
        spec = FigureSpec.For(look.Kind, look.Female);
        zombie = look.Kind != FigureKind.Survivor;
        if (look.Build != 0)
        {
            spec = spec.Built(look.Build);
        }

        brute = look.Kind == FigureKind.Brute;
        riot = look.Kind == FigureKind.Riot;
        screamer = look.Kind == FigureKind.Screamer;
        bloater = look.Kind == FigureKind.Bloater;
        crawler = look.Kind == FigureKind.Crawler;
        burned = look.Kind == FigureKind.Burned;
        seed = look.Seed;
        Color dirty = new(0.32f, 0.27f, 0.2f);
        skin = zombie ? ZombieSkin(look) : look.Skin;
        hair = zombie ? look.Hair.Mixed(dirty, 0.3f) : look.Hair;
        shirt = zombie ? ZombieShirt(look) : look.Shirt;
        pants = zombie ? ZombiePants(look) : look.Pants;
        shoes = zombie ? (riot ? new Color(0.07f, 0.07f, 0.09f) : look.Shoes.Mixed(dirty, 0.2f)) : look.Shoes;
        eyeGlint = new Color(0.9f, 0.9f, 0.9f);
        if (!zombie)
        {
            // Hoodies, sweaters and long coats hang over the belt.
            hemT = look.Top is 2 or 7 or 9 ? 0.12f : hemT;
            return;
        }

        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)look.Seed * 2654435761UL) + 17UL };
        float RollSleeve() => r.Randf() switch
        {
            < 0.2f => r.RandfRange(0.05f, 0.4f),
            < 0.5f => r.RandfRange(0.9f, 1.35f),
            _ => r.RandfRange(1.7f, 2.1f),
        };
        sleeveEndN = brute ? 0f : RollSleeve();
        sleeveEndF = brute ? 0f : RollSleeve();
        legEndN = brute ? r.RandfRange(1.3f, 1.6f) : r.Randf() < 0.25f ? r.RandfRange(1.0f, 1.6f) : 2.1f;
        legEndF = brute ? r.RandfRange(1.3f, 1.6f) : r.Randf() < 0.25f ? r.RandfRange(1.0f, 1.6f) : 2.1f;
        hemT = r.RandfRange(0.28f, 0.5f);
        bool rolledBarefoot = !brute && r.Randf() < 0.3f;
        barefoot = !riot && (rolledBarefoot || screamer || burned || crawler);
        if (riot)
        {
            sleeveEndN = 2.4f;
            sleeveEndF = 2.4f;
            legEndN = 2.4f;
            legEndF = 2.4f;
        }
        else if (screamer)
        {
            sleeveEndN = 0.1f;
            sleeveEndF = 0.1f;
            legEndN = 1.2f;
            legEndF = 1.05f;
            hemT = 0f;
        }
        else if (bloater)
        {
            sleeveEndN = 0.35f;
            sleeveEndF = 0.2f;
            legEndN = 1.15f;
            legEndF = 1.3f;
            hemT = 0.56f;
        }
        else if (burned)
        {
            sleeveEndN = 0f;
            sleeveEndF = 0f;
            legEndN = 1.3f;
            legEndF = 1.0f;
            hemT = 0.2f;
        }
        else if (Added)
        {
            (sleeveEndN, sleeveEndF, legEndN, legEndF, hemT, barefoot) = DistrictCut(look.Kind);
        }

        bareShoulder = r.Randf() < 0.3f;
        bloodyMouth = r.Randf() < 0.6f;
        eyeGlint = r.Randf() switch
        {
            < 0.4f => new Color(0.95f, 0.2f, 0.15f),
            < 0.75f => new Color(0.95f, 0.85f, 0.25f),
            _ => new Color(0.75f, 0.8f, 0.7f),
        };
        eyeGlint = riot ? new Color(1f, 0.25f, 0.2f) : screamer ? new Color(0.98f, 0.98f, 0.92f) : burned ? new Color(1f, 0.62f, 0.12f) : bloater ? new Color(0.85f, 0.9f, 0.3f) : eyeGlint;
        eyeGlint = DistrictEye(look.Kind, eyeGlint);
        shoes = DistrictShoes(look.Kind, shoes);
        if (look.Outfit != 0)
        {
            (sleeveEndN, sleeveEndF, legEndN, legEndF, barefoot) = OutfitCut(look.Outfit, sleeveEndN, sleeveEndF, legEndN, legEndF, barefoot);
            shoes = OutfitShoes(look.Outfit, shoes).Mixed(dirty, 0.15f);
        }

        FigureBlob[] Blobs(int stains, int wounds, int holes, float t0, float t1, float w0, float w1, float rmin, float rmax)
        {
            List<FigureBlob> list = [];
            for (int i = 0; i < stains + wounds + holes; i++)
            {
                int kind = i < stains ? 0 : i < stains + wounds ? 1 : 2;
                list.Add(new FigureBlob(r.RandfRange(t0, t1), r.RandfRange(w0, w1), r.RandfRange(rmin, rmax), kind));
            }

            return [.. list];
        }

        float big = brute ? 1.8f : 1f;
        torsoBlobs = Blobs(r.RandiRange(2, 4), r.Randf() < 0.6f ? 1 : 0, brute ? 0 : r.RandiRange(0, 2), 0.2f, 0.95f, -0.5f, 0.8f, 1.2f * big, 2.6f * big);
        if (bloater || look.Kind is FigureKind.Drowned or FigureKind.HiveMother)
        {
            torsoBlobs = Boils(r);
        }
        armBlobsN = Blobs(r.RandiRange(0, 1), r.Randf() < 0.5f ? 1 : 0, 0, 0.2f, 1.9f, -0.4f, 0.4f, 1.0f * big, 1.7f * big);
        armBlobsF = Blobs(r.RandiRange(0, 1), r.Randf() < 0.4f ? 1 : 0, 0, 0.2f, 1.9f, -0.4f, 0.4f, 1.0f * big, 1.7f * big);
        legBlobsN = Blobs(r.RandiRange(0, 1), r.Randf() < 0.35f ? 1 : 0, r.Randf() < 0.3f ? 1 : 0, 0.3f, 1.9f, -0.4f, 0.4f, 1.0f * big, 1.8f * big);
        legBlobsF = Blobs(r.RandiRange(0, 1), r.Randf() < 0.35f ? 1 : 0, r.Randf() < 0.3f ? 1 : 0, 0.3f, 1.9f, -0.4f, 0.4f, 1.0f * big, 1.8f * big);
        headBlobs = Blobs(0, r.Randf() < 0.55f ? 1 : 0, 0, -0.4f, 0.5f, -3.5f, 0.5f, 1.4f, 2.2f);
        if (look.Torn > 0)
        {
            // Extra rips from a stream of their own, so the other marks of the zombie stay where they were.
            RandomNumberGenerator rips = new() { Seed = ((ulong)(uint)look.Seed * 2246822519UL) + 29UL };
            List<FigureBlob> more = [.. torsoBlobs];
            for (int i = 0; i < 2 + (look.Torn * 2); i++)
            {
                more.Add(new FigureBlob(rips.RandfRange(0.2f, 0.95f), rips.RandfRange(-0.6f, 0.9f), rips.RandfRange(1.3f, 2.4f) * big, 2));
            }

            torsoBlobs = [.. more];
            if (look.Torn > 1)
            {
                legBlobsN = [.. legBlobsN, new FigureBlob(rips.RandfRange(0.4f, 1.6f), rips.RandfRange(-0.3f, 0.3f), 1.6f * big, 2)];
                armBlobsF = [.. armBlobsF, new FigureBlob(rips.RandfRange(0.4f, 1.6f), rips.RandfRange(-0.3f, 0.3f), 1.3f * big, 2)];
            }
        }
    }

    public FigureLayout Layout(FigurePose p)
    {
        // The stoop fades out as the pose leans over (a lunge, a fall, a crawl), so a body lying down is not bent through the floor.
        float stoop = FigureSpec.StoopOf(look.Build) * Math.Clamp(1f - (MathF.Abs(p.Lean) / 0.9f), 0f, 1f);
        if (stoop > 0f)
        {
            p = p with { Lean = p.Lean + stoop, HeadFwd = p.HeadFwd + 1.5f, HeadTilt = p.HeadTilt - (stoop * 0.5f) };
        }

        Vector2 hip = new(p.HipX, p.HipY);
        Vector2 tdir = new(MathF.Sin(p.Lean), -MathF.Cos(p.Lean));
        float torso = spec.Torso + (p.Breath * 0.8f);
        Vector2 shoulder = hip + (tdir * torso * 0.88f);
        Vector2 chest = hip + (tdir * torso);
        float ha = (p.Lean * 0.55f) + p.HeadTilt;
        Vector2 ndir = new(MathF.Sin(ha), -MathF.Cos(ha));
        Vector2 head = chest + (ndir * (spec.Neck + (spec.HeadRy * 0.8f))) + new Vector2(p.HeadFwd, 0f);
        Vector2 legSide = new(1f, -0.3f);
        (Vector2 kneeN, Vector2 ankleN) = Ik(hip, p.FootN, spec.Thigh, spec.Shin, legSide, 1f);
        (Vector2 kneeF, Vector2 ankleF) = Ik(hip, p.FootF, spec.Thigh, spec.Shin, legSide, 1f);
        Vector2 targetN = shoulder + (FigureMath.Dir(p.ArmNAngle) * spec.ArmLen * p.ArmNReach);
        (Vector2 elbowN, Vector2 handN) = Ik(shoulder, targetN, spec.UpperArm, spec.ForeArm, null, p.ArmNBend);
        Vector2 targetF = shoulder + (FigureMath.Dir(p.ArmFAngle) * spec.ArmLen * p.ArmFReach);
        if (p.TwoHand && weapon != FigureWeapon.None)
        {
            targetF = handN + (new Vector2(MathF.Cos(p.WeaponAngle), MathF.Sin(p.WeaponAngle)) * FigureWeaponArt.SupportReach(weapon));
        }

        (Vector2 elbowF, Vector2 handF) = Ik(shoulder, targetF, spec.UpperArm, spec.ForeArm, null, p.ArmFBend);
        return new FigureLayout(hip, shoulder, chest, head, kneeN, ankleN, kneeF, ankleF, elbowN, handN, elbowF, handF, handN, p.WeaponAngle);
    }

    /// <summary>Returns where the glint of the near eye sits in a pose, in the 64 pixel body cell.</summary>
    public Vector2 EyeAt(FigurePose pose)
    {
        float hs = spec.HeadRx / 4.5f;
        return Layout(pose).Head + new Vector2(2.1f * hs, -0.1f * hs).Rotated(HeadTiltOf(pose)) + new Vector2(0.4f, 0.4f);
    }

    public FigureBuffer Render(FigurePose pose, FigurePose? previous = null)
    {
        FigureBuffer b = new(64, 64, FigureSheet.SideMargin, FigureSheet.TopMargin) { Skin = zombie ? null : skin };
        FigureLayout l = Layout(pose);
        bool holding = weapon != FigureWeapon.None;
        bool free = holding && pose.WeaponPos is not null;
        if (FarArmGone)
        {
            DrawStump(b, l, false);
        }
        else
        {
            DrawArm(b, l, false);
        }

        DrawLeg(b, pose, l, false);
        if (free)
        {
            FigureWeaponArt.Draw(b, weapon, pose.WeaponPos!.Value, pose.WeaponAngle, 1f, weaponLook);
        }

        DrawHairBack(b, pose, l);
        DrawBackGear(b, l);
        DrawTopBack(b, l);
        DrawMutationBack(b, l);
        DrawBossBack(b, l);
        DrawRelicBack(b, l);
        DrawTorso(b, l);
        DrawWornVest(b, l);
        DrawLanyard(b, l);
        DrawMutationBody(b, l);
        DrawBossBody(b, l);
        DrawRelicBody(b, l);
        DrawChiefCollar(b, l);
        DrawHead(b, pose, l);
        DrawMutationHead(b, pose, l);
        DrawBossHead(b, pose, l);
        DrawWornHelmet(b, pose, l);
        DrawBatteredHelmet(b, pose, l);
        DrawNeckwear(b, pose, l);
        DrawRelicHead(b, pose, l);
        DrawLeg(b, pose, l, true);
        DrawSkirt(b, l);
        DrawCoatTails(b, l);
        DrawRelicLeg(b, l);
        DrawKitBody(b, pose, l);
        if (NearArmGone)
        {
            DrawStump(b, l, true);
        }
        else
        {
            DrawArm(b, l, true);
            DrawWornSleeve(b, l);
            DrawKitArm(b, l);
            DrawBatteredVest(b, l);
        }

        DrawChiefPlate(b, l);

        DrawMutationArms(b, l);
        DrawBossArms(b, l);
        if (riot)
        {
            DrawShield(b, l);
        }

        if (holding && !free)
        {
            FigureWeaponArt.Draw(b, weapon, l.Grip, l.WeaponAngle, 1f, weaponLook);
        }

        if (!FarArmGone)
        {
            DrawHand(b, pose, l, false);
        }

        if (!NearArmGone)
        {
            DrawHand(b, pose, l, true);
        }

        DrawHeld(b, pose, l);
        DrawRelicHeld(b, l);
        DrawIdleProp(b, pose, l);
        b.Outline();
        if (holding && !free && previous is not null && !FigureWeaponArt.IsRanged(weapon))
        {
            DrawSwoosh(b, l, Layout(previous));
        }

        return b;
    }

    private static (Vector2 Mid, Vector2 End) Ik(Vector2 root, Vector2 target, float l1, float l2, Vector2? side, float bend)
    {
        Vector2 d = target - root;
        float dist = d.Length();
        float maxD = (l1 + l2) * 0.999f;
        float minD = MathF.Abs(l1 - l2) + 0.3f;
        float clamped = Math.Clamp(dist, minD, maxD);
        Vector2 dir = dist > 0.001f ? d / dist : new Vector2(0f, 1f);
        d = dir * clamped;
        float a = ((clamped * clamped) + (l1 * l1) - (l2 * l2)) / (2f * clamped);
        float h = MathF.Sqrt(MathF.Max((l1 * l1) - (a * a), 0f));
        Vector2 perp = new(-dir.Y, dir.X);
        if (side is not null)
        {
            if (perp.Dot(side.Value) < 0f)
            {
                perp = -perp;
            }
        }
        else if (bend < 0f)
        {
            perp = -perp;
        }

        return (root + (dir * a) + (perp * h), root + d);
    }

    /// <summary>Darkens the skin color; living skin keeps its saturation, where the cool shift of Shadowed would grey it.</summary>
    private Color SkinShadow(float amount)
        => zombie
            ? skin.Shadowed(amount)
            : new Color(skin.R * (1f - (amount * 0.7f)), skin.G * (1f - (amount * 0.95f)), skin.B * (1f - amount), skin.A);

    private Color Dim(bool near, Color c)
    {
        if (near)
        {
            return c;
        }

        return !zombie && FigureBuffer.IsSkin(c, skin)
            ? new Color(c.R * 0.76f, c.G * 0.68f, c.B * 0.66f, c.A)
            : c.Shadowed(0.34f);
    }

    private static Color Decals(Color c, FigureBlob[] blobs, int seed, float t, float w, float len, float rad, Color under)
    {
        foreach (FigureBlob blob in blobs)
        {
            float dx = (t - blob.T) * len;
            float dy = (w - blob.W) * rad;
            float jitter = 0.82f + (0.36f * FigureMath.Hash(seed, (int)MathF.Floor(t * len * 1.5f), (int)MathF.Floor((w * rad * 1.5f) + 20f)));
            float d = MathF.Sqrt((dx * dx) + (dy * dy)) / (blob.R * jitter);
            if (d >= 1f)
            {
                continue;
            }

            c = blob.Kind switch
            {
                0 => c.Mixed(blood, d < 0.55f ? 0.85f : 0.5f),
                1 => d < 0.4f ? flesh : d < 0.75f ? blood : bloodDark,
                3 => d < 0.35f ? boilPus : d < 0.75f ? boilGreen : boilDark,
                _ => d < 0.8f ? under.Shadowed(0.1f) : bloodDark,
            };
        }

        return c;
    }

    private Color TorsoPaint(float t, float w, float len)
    {
        if (Added)
        {
            return DistrictTorso(t, w, len);
        }

        if (riot || bloater || burned)
        {
            return KindTorso(t, w, len);
        }

        float rad = t < 0.42f ? FigureMath.Lerp(spec.PelvisR, spec.Waist, t / 0.42f) : FigureMath.Lerp(spec.Waist, spec.ChestR, (t - 0.42f) / 0.58f);
        float ragged = zombie ? (FigureMath.Hash(seed, (int)MathF.Floor(w * rad * 0.9f) + 30, 3) - 0.3f) * 0.16f : 0f;
        float hem = hemT + ragged;
        Color result;
        if (t < 0.13f)
        {
            result = pants;
        }
        else if (t < hem && !brute)
        {
            if (!zombie || hemT < 0.3f)
            {
                bool buckle = t > 0.14f && t < 0.2f && w > 0.5f && w < 0.95f;
                result = buckle ? new Color(0.8f, 0.66f, 0.26f) : belt;
            }
            else
            {
                result = t < 0.2f ? belt : SkinShadow(0.05f);
            }
        }
        else if (brute)
        {
            result = skin;
            bool rag = t > 0.62f && w < -0.05f && w > -1.05f && t < 0.92f - (FigureMath.Hash(seed, (int)MathF.Floor(w * rad * 0.8f) + 50) * 0.12f);
            if (t < 0.2f)
            {
                result = t < 0.17f ? belt : pants.Shadowed(0.1f);
            }
            else if (rag)
            {
                result = shirt;
            }
            else
            {
                // pectoral and abdominal definition
                bool pecLine = t > 0.62f && t < 0.68f && w > -0.1f && w < 0.95f;
                bool abLine = ((t > 0.33f && t < 0.37f) || (t > 0.47f && t < 0.51f)) && w > 0.1f && w < 0.8f;
                bool spine = w > 0.1f && w < 0.3f && t > 0.25f && t < 0.6f && (int)(t * len) % 4 == 0;
                if (pecLine || abLine)
                {
                    result = SkinShadow(0.22f);
                }
                else if (t > 0.68f && w > 0.25f && w < 0.9f)
                {
                    result = skin.Lightened(0.05f);
                }
                else if (spine)
                {
                    result = SkinShadow(0.08f);
                }
            }
        }
        else
        {
            result = shirt;
            if (!zombie && look.Top != 0)
            {
                result = TopTorso(t, w, len);
            }
            else if (!zombie)
            {
                bool pocket = !look.Female && t > 0.5f && t < 0.68f && w > 0.05f && w < 0.6f;
                bool pocketEdge = pocket && (t > 0.64f || w > 0.52f);
                bool placket = !look.Female && w > 0.66f && w < 0.82f && t > 0.3f && t < 0.9f;
                bool bustLine = look.Female && t > 0.6f && t < 0.67f && w > 0.35f && w < 1.0f;
                bool bustTop = look.Female && t >= 0.67f && t < 0.78f && w > 0.45f && w < 0.95f;
                bool collar = t > 0.88f;
                bool hemBand = t < hem + 0.05f;
                if (bustLine)
                {
                    result = shirt.Shadowed(0.22f);
                }
                else if (bustTop)
                {
                    result = shirt.Lightened(0.08f);
                }
                else if (pocketEdge)
                {
                    result = shirt.Shadowed(0.3f);
                }
                else if (placket)
                {
                    result = shirt.Shadowed(0.25f);
                }
                else if (collar)
                {
                    result = shirt.Lightened(0.1f).Shadowed(0.1f);
                }
                else if (hemBand)
                {
                    result = shirt.Shadowed(0.18f);
                }
            }
            else if (bareShoulder && t > 0.78f && w < 0.1f && w > -1.05f && !(look.Kind == FigureKind.Brute))
            {
                result = skin;
            }
        }

        if (zombie)
        {
            result = Decals(result, torsoBlobs, seed + 1, t, w, len, rad, skin);
        }

        return result;
    }

    private Color ArmPaint(bool near, float u, float w)
    {
        if (!zombie && look.Top != 0)
        {
            return TopArm(u, w, TopSleeve(look.Top));
        }

        float end = near ? sleeveEndN : sleeveEndF;
        float ragged = zombie ? (FigureMath.Hash(seed, (int)MathF.Floor(w * 3f) + 70, near ? 1 : 2) - 0.4f) * 0.3f : 0f;
        Color result;
        if (u < end + ragged)
        {
            result = shirt;
            if (!zombie && u > 1.7f)
            {
                result = shirt.Shadowed(0.22f);
            }
            else if (!zombie && u > 0.93f && u < 1.07f)
            {
                result = shirt.Shadowed(0.12f);
            }
        }
        else
        {
            result = skin;
        }

        if (burned && result == skin)
        {
            result = Embers(result, u * 6.5f, w * 2f);
        }

        return zombie ? Decals(result, near ? armBlobsN : armBlobsF, seed + (near ? 2 : 3), u, w, spec.UpperArm * 2f, spec.ArmR, skin) : result;
    }

    private Color LegPaint(bool near, float u, float w)
    {
        float end = near ? legEndN : legEndF;
        float ragged = zombie ? (FigureMath.Hash(seed, (int)MathF.Floor(w * 3f) + 90, near ? 4 : 5) - 0.4f) * 0.3f : 0f;
        Color result;
        if (u < end + ragged)
        {
            result = pants;
            if (!zombie || !barefoot)
            {
                if (u > 1.74f)
                {
                    result = shoes.Lightened(0.04f);
                }
                else if (u > 1.62f)
                {
                    result = shoes.Lightened(0.22f);
                }
            }

            if (!zombie && u > 0.96f && u < 1.04f)
            {
                result = pants.Shadowed(0.15f);
            }

            if (!zombie && look.Footwear == 4 && u > 1.62f)
            {
                result = pants;
            }
        }
        else
        {
            result = skin;
        }

        if (!zombie && (look.Legs != 0 || look.Footwear != 0))
        {
            return WardrobeLeg(u, w, result);
        }

        if (burned && result == skin)
        {
            result = Embers(result, u * 6.5f, w * 2f);
        }

        return zombie ? Decals(result, near ? legBlobsN : legBlobsF, seed + (near ? 4 : 5), u, w, spec.Thigh * 2f, spec.ThighR, skin) : result;
    }

    private void DrawArm(FigureBuffer b, FigureLayout l, bool near)
    {
        Vector2 elbow = near ? l.ElbowN : l.ElbowF;
        Vector2 hand = near ? l.HandN : l.HandF;
        b.Begin();
        b.Capsule(l.Shoulder, elbow, spec.ArmR * 1.12f, spec.ArmR * 0.95f, (t, w) => Dim(near, ArmPaint(near, t, w)));
        b.Capsule(elbow, hand, spec.ForeR, spec.ForeR * 0.78f, (t, w) => Dim(near, ArmPaint(near, 1f + t, w)), true, false);
        b.End(near ? 0.34f : 0.26f);
    }

    private void DrawHand(FigureBuffer b, FigurePose pose, FigureLayout l, bool near)
    {
        Vector2 hand = near ? l.HandN : l.HandF;
        Vector2 elbow = near ? l.ElbowN : l.ElbowF;
        b.Begin();
        float r = spec.HandR;
        b.Capsule(hand, hand, r, r, (t, w) => Dim(near, HandColor));
        DrawKitHand(b, l, near);
        if (zombie)
        {
            Vector2 dir = (hand - elbow).Normalized();
            float spread = 0.25f + (pose.Claw * 0.35f);
            float reach = r + 1.2f + (pose.Claw * 1.6f) + (brute ? 1.5f : 0f);
            Color nail = Dim(near, skin.Lightened(0.35f).Mixed(new Color(0.8f, 0.78f, 0.6f), 0.4f));
            Color finger = Dim(near, SkinShadow(0.12f));
            foreach (float a in new[] { -spread, 0f, spread })
            {
                Vector2 d = dir.Rotated(a);
                b.Line(hand + (d * (r * 0.4f)), hand + (d * reach), finger);
                b.Stamp(hand + (d * (reach + 0.3f)), nail);
            }
        }

        b.End(0.12f);
    }

    private void DrawLeg(FigureBuffer b, FigurePose pose, FigureLayout l, bool near)
    {
        Vector2 knee = near ? l.KneeN : l.KneeF;
        Vector2 ankle = near ? l.AnkleN : l.AnkleF;
        float angle = near ? pose.FootAngN : pose.FootAngF;
        float drop = spec.AnkleH - spec.FootR;
        Vector2 heel = ankle + new Vector2(-spec.FootHeel, drop).Rotated(angle);
        Vector2 toe = ankle + new Vector2(spec.FootToe, drop).Rotated(angle);
        bool bare = zombie && barefoot;
        b.Begin();
        b.Capsule(l.Hip, knee, spec.ThighR, spec.ThighR * 0.84f, (t, w) => Dim(near, LegPaint(near, t, w)));
        if (crawler && !near)
        {
            b.Capsule(knee, knee.Lerp(ankle, 0.5f), spec.ShinR * 1.02f, spec.ShinR * 0.85f, (t, w) => Dim(near, t > 0.7f ? (t > 0.9f ? flesh : bloodDark) : LegPaint(near, 1f + t, w)));
            b.End(0.22f);
            return;
        }

        b.Capsule(knee, ankle, spec.ShinR * 1.02f, spec.ShinR * 0.72f, (t, w) => Dim(near, LegPaint(near, 1f + t, w)));
        if (riot)
        {
            b.Capsule(knee, knee.Lerp(ankle, 0.35f), spec.ShinR * 1.4f, spec.ShinR * 1.3f, (t, w) => Dim(near, w > 0.4f ? riotPlate.Shadowed(0.25f) : t < 0.2f ? riotPlate.Lightened(0.12f) : riotPlate));
        }

        DistrictLeg(b, near, knee, ankle);

        b.Capsule(heel, toe, spec.FootR, spec.FootR * 0.92f, (t, w) =>
        {
            Color c = bare ? SkinShadow(0.06f) : FootColor(t, w);
            return Dim(near, c);
        });
        if (!bare && near && look.Footwear != 4)
        {
            b.Stamp(ankle + new Vector2(spec.FootToe * 0.35f, drop - 1.1f).Rotated(angle), shoes.Lightened(0.4f));
        }

        DrawKitLeg(b, near, l.Hip, knee, ankle, heel, toe);

        b.End(near ? 0.3f : 0.22f);
    }

    private void DrawTorso(FigureBuffer b, FigureLayout l)
    {
        float len = (l.ChestTop - l.Hip).Length();
        b.Begin();
        Vector2 waist = l.Hip.Lerp(l.ChestTop, 0.42f);
        b.Capsule(l.Hip, waist, spec.PelvisR, spec.Waist, (t, w) => TorsoPaint(t * 0.42f, w, len));
        b.Capsule(waist, l.ChestTop, spec.Waist, spec.ChestR, (t, w) => TorsoPaint(0.42f + (t * 0.58f), w, len));
        if (look.Female)
        {
            Vector2 up = (l.ChestTop - l.Hip).Normalized();
            Vector2 front = new(up.Y * -1f, up.X);
            Vector2 bust = l.Hip.Lerp(l.ChestTop, 0.68f) + (front * spec.ChestR * 0.62f);
            Color cloth = !zombie && look.Top != 0 ? TopTorso(0.68f, 0.4f, (l.ChestTop - l.Hip).Length()) : shirt;
            b.Capsule(bust, bust, 2.0f, 2.0f, (t, w) => w < -0.2f ? cloth.Shadowed(0.2f) : cloth.Lightened(0.05f));
        }

        if (riot)
        {
            b.Capsule(l.Shoulder, l.Shoulder + new Vector2(0.5f, 0.5f), 3.1f, 3.1f, (t, w) => w < -0.3f ? riotPlate.Shadowed(0.3f) : w > 0.4f ? riotPlate.Lightened(0.14f) : riotPlate);
        }

        DistrictShoulders(b, l);

        b.End(0.3f);
    }

    private void DrawHairBack(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        int style = look.HairStyle;
        if (style is not (2 or 3 or 6 or 7 or 10 or 11 or 12 or 13 or 14 or 15 or 18 or 19 or 22 or 23 or 24 or 27) || (style == 18 && HatWorn))
        {
            return;
        }

        float tilt = HeadTiltOf(pose);
        Vector2 c = l.Head;
        Vector2 W(float u, float v) => c + new Vector2(u, v).Rotated(tilt);
        float s = spec.HeadRx / 4.5f;
        b.Begin();
        if (style == 6)
        {
            Vector2 end = W(-4.2f * s, 4.4f * s) + new Vector2(pose.HairSwing * -1f, 0f);
            b.Capsule(W(-2.8f * s, -2f * s), end, 2.5f * s, 2.1f * s, (t, w) => hair);
        }
        else if (style == 7)
        {
            Vector2 bun = W(-3.6f * s, -5.6f * s);
            b.Capsule(bun, bun, 2.2f * s, 2.2f * s, (t, w) => (w < -0.3f) ? hair.Shadowed(0.15f) : hair);
        }
        else if (style == 10)
        {
            Vector2 puff = W(-3.4f * s, -1.4f * s);
            b.Capsule(puff, puff, 3.1f * s, 3.1f * s, (t, w) => w < -0.3f ? hair.Shadowed(0.18f) : hair);
        }
        else if (style == 11)
        {
            Vector2 near = W(-3.6f * s, -1.2f * s);
            Vector2 far = W(-1.4f * s, -2.4f * s);
            Color tie = new(0.86f, 0.3f, 0.36f);
            b.Capsule(far, W((-3.2f - (pose.HairSwing * 0.8f)) * s, 7f * s), 1.9f * s, 1.1f * s, (t, w) => hair.Shadowed(0.14f));
            b.Capsule(near, W((-7.2f - (pose.HairSwing * 1.4f)) * s, 5.2f * s), 1.9f * s, 1.1f * s, (t, w) => hair);
            b.Capsule(near, near, 0.9f, 0.9f, (t, w) => tie);
            b.Capsule(far, far, 0.9f, 0.9f, (t, w) => tie);
        }
        else if (style == 12)
        {
            Vector2 tie = W(-3.4f * s, -1.4f * s);
            Vector2 end = W((-5.2f - (pose.HairSwing * 1.4f)) * s, 8.6f * s);
            Color band = look.Shirt.Shadowed(0.1f).Lightened(0.2f);
            b.Capsule(tie, end, 1.7f * s, 1.3f * s, (t, w) => t > 0.9f ? band : ((int)(t * 13f) & 1) == 0 ? hair.Shadowed(0.22f) : hair.Lightened(0.06f));
        }
        else if (style == 13)
        {
            Vector2 end = W((-4.6f - (pose.HairSwing * 1.2f)) * s, 5.4f * s);
            b.Capsule(W(-3f * s, -2f * s), end, 2.6f * s, 1.9f * s, (t, w) => t > 0.6f && ((int)((t * 14f) + (w * 4f)) % 3 == 0) ? hair.Shadowed(0.22f) : hair);
        }
        else if (style >= 14)
        {
            DrawHairBackNinth(b, pose, style, W, s);
        }
        else if (style == 2)
        {
            Vector2 end = W(-4.4f * s, 10f * s) + new Vector2(pose.HairSwing * -2f, 0f);
            b.Capsule(W(-3f * s, -1f * s), end, 2.4f * s, 1.7f * s, (t, w) => (t > 0.45f && (int)((t * 20f) + (w * 4f)) % 3 == 0) ? Dim(true, hair.Shadowed(0.25f)) : hair);
        }
        else
        {
            Vector2 tie = W(-4.3f * s, -1f * s);
            Vector2 tail = W((-5.6f - (pose.HairSwing * 1.2f)) * s, 6.2f * s);
            b.Capsule(tie, tail, 1.5f * s, 0.9f * s, (t, w) => hair);
            b.Capsule(tie, tie, 0.9f, 0.9f, (t, w) => look.Shirt.Shadowed(0.1f).Lightened(0.15f));
        }

        b.End(0.3f);
    }

    private float HeadTiltOf(FigurePose pose) => (pose.Lean * 0.35f) + (pose.HeadTilt * 0.8f);

    private void DrawHead(FigureBuffer b, FigurePose pose, FigureLayout l)
    {
        float tilt = HeadTiltOf(pose);
        Vector2 c = l.Head;
        float hs = spec.HeadRx / 4.5f;
        float rx = spec.HeadRx;
        float ry = spec.HeadRy;
        float jaw = pose.Mouth * (zombie ? (screamer ? 2.7f : 1.9f) : 1.0f) * hs;
        Vector2 W(float u, float v) => c + new Vector2(u * hs, v * hs).Rotated(tilt);

        // neck
        b.Begin();
        float nr = spec.ChestR * 0.4f;
        b.Capsule(l.ChestTop, c, nr, nr * 0.95f, (t, w) => SkinShadow(0.1f));
        b.End(0.3f);

        b.Begin();
        Vector2 lightLocal = FigureBuffer.Light.Rotated(-tilt);
        int rr = (int)MathF.Ceiling(MathF.Max(rx, ry) + 8f);
        float cosT = MathF.Cos(tilt);
        float sinT = MathF.Sin(tilt);
        for (int y = (int)c.Y - rr; y <= (int)c.Y + rr; y++)
        {
            for (int x = (int)c.X - rr; x <= (int)c.X + rr; x++)
            {
                float px = x + 0.5f - c.X;
                float py = y + 0.5f - c.Y;
                float u = ((px * cosT) + (py * sinT)) / hs;
                float v = ((-px * sinT) + (py * cosT)) / hs;
                bool inCranium = Sq((u + 0.4f) / 4.5f) + Sq((v + 0.5f) / 4.7f) <= 1f;
                bool inFace = Sq((u - 0.8f) / 3.7f) + Sq((v - 1.3f) / 3.8f) <= 1f;
                bool inJaw = zombie && jaw > 0.1f && Sq((u - 0.5f) / 3.1f) + Sq((v - (3.4f + (jaw / hs * 0.55f))) / 2.1f) <= 1f;
                bool inNose = Sq((u - 3.8f) / 1.9f) + Sq((v - 0.6f) / 1.5f) <= 1f;
                if (!inCranium && !inFace && !inJaw && !inNose)
                {
                    continue;
                }

                Vector2 n = new((u + 0.2f) / 4.5f, (v + 0.2f) / 4.8f);
                float len = n.Length();
                float s = len < 0.01f ? 0.3f : n.Dot(lightLocal) / len * MathF.Min(1f, len * 1.3f);
                Color baseColor = skin;
                if (zombie)
                {
                    if (v > 0.8f && v < 2.0f && u > 0.6f && u < 3.4f)
                    {
                        baseColor = SkinShadow(0.14f);
                    }

                    baseColor = Decals(baseColor, headBlobs, seed + 6, v / 4f, u / 4f, 4f * hs, 4f * hs, skin);
                    if (burned)
                    {
                        baseColor = Embers(baseColor, u * 0.9f, v * 0.9f);
                    }
                }

                if (inJaw && !inFace && !inCranium)
                {
                    baseColor = baseColor.Shadowed(0.1f);
                }

                b.Put(x, y, b.Shade(baseColor, FigureBuffer.Level(inFace ? s + 0.35f : s)));
            }
        }

        b.End(0.3f);

        DrawBeard(b, tilt, c, hs);
        Vector2 eye = W(2.1f, -0.1f);
        Vector2 ear = W(-1.1f, 0.6f);
        b.Stamp(ear, SkinShadow(0.3f));
        b.Stamp(ear + new Vector2(0f, 1f).Rotated(tilt), SkinShadow(0.18f));
        if (zombie)
        {
            Color socket = new(0.1f, 0.05f, 0.08f);
            b.Stamp(eye + new Vector2(-0.6f, -0.6f), socket);
            b.Stamp(eye + new Vector2(0.4f, -0.6f), socket);
            b.Stamp(eye + new Vector2(-0.6f, 0.4f), socket);
            b.Stamp(eye + new Vector2(0.4f, 0.4f), eyeGlint);
            if (brute)
            {
                b.Stamp(eye + new Vector2(1.4f, -0.6f), socket);
                b.Stamp(eye + new Vector2(1.4f, 0.4f), socket);
            }

            if (screamer)
            {
                b.Stamp(eye + new Vector2(1.4f, 0.4f), eyeGlint);
                b.Stamp(eye + new Vector2(0.4f, 1.4f), socket);
            }

            Vector2 m0 = W(2.3f, 2.6f);
            int mw = screamer ? 4 : 3;
            int mh = 1 + (int)MathF.Round(jaw * 0.9f);
            Color inner = new(0.28f, 0.04f, 0.07f);
            for (int i = 0; i < mw; i++)
            {
                for (int j = 0; j < mh; j++)
                {
                    b.Stamp(m0 + new Vector2(i, j + (jaw > 1f ? 0.2f : 0f)).Rotated(tilt), j == 0 && jaw > 0.6f && i != 1 ? new Color(0.84f, 0.82f, 0.7f) : inner);
                }
            }

            if (bloodyMouth)
            {
                b.Stamp(m0 + new Vector2(1f, mh + 0.2f).Rotated(tilt), blood);
                b.Stamp(m0 + new Vector2(2.4f, mh + 1.1f).Rotated(tilt), blood);
            }
        }
        else
        {
            Color ink = new(0.1f, 0.07f, 0.1f);
            if (pose.Pain > 0.5f)
            {
                b.Stamp(eye, ink);
                b.Stamp(eye + new Vector2(0.9f, 0f), ink);
                b.Stamp(W(0.6f, -1.8f), hair.Shadowed(0.3f));
                b.Stamp(W(1.8f, -1.3f), hair.Shadowed(0.3f));
            }
            else
            {
                b.Stamp(eye, ink);
                b.Stamp(eye + new Vector2(0f, 1f), ink);
                b.Stamp(eye + new Vector2(-0.9f, 0f), new Color(0.92f, 0.92f, 0.88f));
                if (look.Female)
                {
                    b.Stamp(eye + new Vector2(0.9f, -0.9f).Rotated(tilt), ink);
                }
                b.Stamp(W(1.2f, -1.9f), hair.Shadowed(0.25f));
                b.Stamp(W(2.2f, -1.9f), hair.Shadowed(0.25f));
            }

            Vector2 m0 = W(2.4f, 2.8f);
            if (pose.Mouth > 0.4f)
            {
                b.Stamp(m0, new Color(0.35f, 0.08f, 0.1f));
                b.Stamp(m0 + new Vector2(1f, 0f).Rotated(tilt), new Color(0.35f, 0.08f, 0.1f));
                b.Stamp(m0 + new Vector2(0f, 1f).Rotated(tilt), new Color(0.25f, 0.05f, 0.08f));
                b.Stamp(m0 + new Vector2(1f, 1f).Rotated(tilt), new Color(0.25f, 0.05f, 0.08f));
            }
            else
            {
                Color lips = look.Female ? new Color(0.72f, 0.28f, 0.34f) : SkinShadow(0.45f);
                b.Stamp(m0, lips);
                b.Stamp(m0 + new Vector2(1f, 0f).Rotated(tilt), lips);
            }
        }

        DrawHairFront(b, tilt, c, hs, W);
        DrawEyewear(b, tilt, c, hs);
        DrawFaceCloth(b, tilt, c, hs);
        DrawHeadwear(b, tilt, c, hs);
        DrawAccessory(b, tilt, c, hs);
        if (riot)
        {
            DrawHelmet(b, pose, tilt, c, hs);
        }

        DrawDistrictHead(b, tilt, c, hs);
    }

    private static float Sq(float v) => v * v;

    // Hair that stands up from the head (mohawk, pompadour, afro) is flattened to short or curly hair under a hat, so the crown never pokes through it.
    private bool HatWorn
        => look.Headwear > 0 || look.Helmet > 0 || look.Accessory is 2 or 3 or 5 or 7 or 8 or 9 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20 or 21 or 23 or 24 or 26 or 27 or 28 or 29;

    // A worn helmet sits where a hat would, so a hat or cap the figure also wears is not drawn under it (the brim used to stick out around the shell).
    private bool HelmetCoversHat
        => look.Helmet > 0 && !(zombie && look.Outfit == 0);

    private static bool IsHatAccessory(int accessory)
        => accessory is 2 or 3 or 5 or 7 or 8 or 9 or 11 or 12 or 13 or 15 or 16 or 17 or 18 or 19 or 20 or 21 or 22 or 23 or 24 or 26 || accessory >= 27;

    private int FrontStyle()
        => HatWorn ? look.HairStyle switch { 4 => 1, 9 => 1, 10 => 5, 16 => 1, 17 => 1, 21 => 1, 26 => 1, _ => look.HairStyle } : look.HairStyle;

    private void DrawHairFront(FigureBuffer b, float tilt, Vector2 c, float hs, Func<float, float, Vector2> w)
    {
        int style = FrontStyle();
        if (style == 0)
        {
            return;
        }

        float cosT = MathF.Cos(tilt);
        float sinT = MathF.Sin(tilt);
        Vector2 lightLocal = FigureBuffer.Light.Rotated(-tilt);
        int rr = (int)MathF.Ceiling((spec.HeadRy + 8f) * hs);
        b.Begin();
        for (int y = (int)c.Y - rr; y <= (int)c.Y + rr; y++)
        {
            for (int x = (int)c.X - rr; x <= (int)c.X + rr; x++)
            {
                float px = x + 0.5f - c.X;
                float py = y + 0.5f - c.Y;
                float u = ((px * cosT) + (py * sinT)) / hs;
                float v = ((-px * sinT) + (py * cosT)) / hs;
                if (!HairCovers(style, u, v, out bool shaved))
                {
                    continue;
                }

                if (zombie && FigureMath.Hash(seed, (int)MathF.Floor(u * 0.8f) + 40, (int)MathF.Floor(v * 0.8f) + 40) > 0.86f)
                {
                    continue;
                }

                Vector2 n = new((u + 0.8f) / 6f, (v + 0.7f) / 6f);
                float len = n.Length();
                float s = len < 0.01f ? 0.3f : n.Dot(lightLocal) / len * MathF.Min(1f, len * 1.4f);
                Color color = !shaved ? hair : style == 25 ? hair.Mixed(skin, 0.6f) : SkinShadow(0.2f);
                if (!shaved && FigureMath.Hash(seed + 5, (int)MathF.Floor(u) + 20, (int)MathF.Floor(v) + 20) > 0.84f)
                {
                    s -= 0.5f;
                }

                b.Put(x, y, FigureBuffer.Tone(color, FigureBuffer.Level(s)));
            }
        }

        b.End(0.28f);
    }

    private bool HairCovers(int style, float u, float v, out bool shaved)
    {
        shaved = false;
        bool round = style is 5 or 10;
        float expand = style switch { 5 => 1.9f, 10 => 2.7f, 8 => 0.3f, _ => 0.9f };
        float cx = -0.6f;
        float cy = -0.7f;
        float rx = 4.5f + expand;
        float ry = 4.7f + expand - 0.1f;
        float dx = u - cx;
        float dy = v - cy;
        bool inside;
        if (round)
        {
            float theta = MathF.Atan2(dy, dx);
            float bump = 1f + ((style == 10 ? 0.07f : 0.1f) * MathF.Sin(theta * 6f));
            inside = Sq(dx / (rx * bump)) + Sq(dy / (ry * bump)) <= 1f;
        }
        else
        {
            inside = Sq(dx / rx) + Sq(dy / ry) <= 1f;
        }

        float bottom = u > 0.9f ? (round ? -1.9f : -2.5f) : u > -1.2f ? (round ? -0.2f : -0.8f) : (round ? 2.6f : 2.2f);
        if (style == 8)
        {
            bottom -= 0.5f;
        }

        bool cap = inside && v < bottom;
        if (style >= 16)
        {
            return HairCoversNinth(style, u, v, cap, ref shaved);
        }

        if (style == 9)
        {
            bool quiff = Sq((u - 1.2f) / 3.4f) + Sq((v + 7f) / 2.9f) <= 1f;
            bool curl = Sq((u - 3.8f) / 2.1f) + Sq((v + 4.6f) / 1.5f) <= 1f;
            return cap || ((quiff || curl) && v < -2.6f);
        }

        if (style == 4)
        {
            bool crestZone = u > -3.9f && u < 2.7f;
            float phase = ((u + 3.9f) / 2.2f) % 1f;
            float spike = 3.4f * (1f - MathF.Abs((phase * 2f) - 1f));
            bool crest = crestZone && v >= -(4.7f + 0.5f) - spike - 0.2f && v <= -2.4f;
            if (crest)
            {
                return true;
            }

            if (cap && !(u > -3f && u < 2.2f && v < -1.8f))
            {
                shaved = true;
                return true;
            }

            return false;
        }

        return cap;
    }

    private void DrawHeadwear(FigureBuffer b, float tilt, Vector2 c, float hs)
    {
        if (look.Headwear == 0 || HelmetCoversHat)
        {
            return;
        }

        bool cap = look.Headwear == 1;
        bool bowler = look.Headwear == 3;
        Color color = bowler ? new Color(0.17f, 0.14f, 0.14f) : cap ? look.Shirt.Mixed(new Color(0.5f, 0.5f, 0.5f), 0.1f).Shadowed(0.1f) : look.Pants.Lightened(0.2f).Mixed(look.Hair, 0.2f);
        if (zombie)
        {
            color = color.Mixed(dirt, 0.3f);
        }

        float cosT = MathF.Cos(tilt);
        float sinT = MathF.Sin(tilt);
        Vector2 lightLocal = FigureBuffer.Light.Rotated(-tilt);
        int rr = (int)MathF.Ceiling((spec.HeadRy + 9f) * hs);
        b.Begin();
        for (int y = (int)c.Y - rr; y <= (int)c.Y + rr; y++)
        {
            for (int x = (int)c.X - rr; x <= (int)c.X + rr; x++)
            {
                float px = x + 0.5f - c.X;
                float py = y + 0.5f - c.Y;
                float u = ((px * cosT) + (py * sinT)) / hs;
                float v = ((-px * sinT) + (py * cosT)) / hs;
                float dome = Sq((u + 0.5f) / 5.7f) + Sq((v + 0.9f) / 5.5f);
                float bottom;
                bool brim = false;
                if (cap)
                {
                    bottom = u > -1.5f ? -1.1f : 0.6f;
                    brim = u > 2.4f && u < 8.4f && v > -2.6f + ((u - 2.4f) * 0.12f) && v < -0.9f + ((u - 2.4f) * 0.2f);
                }
                else if (bowler)
                {
                    bottom = -1.4f;
                    brim = Math.Abs(u + 0.4f) < 7f && v >= -1.4f && v < -0.5f;
                }
                else
                {
                    bottom = u > 0.5f ? -0.9f : 1.2f;
                }

                bool covered = (dome <= 1f && v < bottom) || brim;
                if (!covered)
                {
                    continue;
                }

                Vector2 n = new((u + 0.5f) / 5.5f, (v + 0.9f) / 5.5f);
                float len = n.Length();
                float s = len < 0.01f ? 0.3f : n.Dot(lightLocal) / len * MathF.Min(1f, len * 1.4f);
                Color pixel = color;
                if (brim)
                {
                    pixel = color.Shadowed(0.2f);
                    s = v < -1.6f ? 0.5f : s;
                }
                else if (!cap && !bowler && v > bottom - 2.2f)
                {
                    pixel = (int)MathF.Floor((u * hs) + (v * hs * 0.0f)) % 2 == 0 ? color.Lightened(0.12f) : color.Shadowed(0.1f);
                    s = 0f;
                }
                else if (cap && v > bottom - 0.7f)
                {
                    pixel = color.Shadowed(0.15f);
                }

                b.Put(x, y, FigureBuffer.Tone(pixel, FigureBuffer.Level(s)));
            }
        }

        b.End(0.3f);
    }

    // The path of the head since the frame before, as one unbroken sliver: a thin faint tail that widens and brightens toward the weapon. Dithering it reads as steam.
    private void DrawSwoosh(FigureBuffer b, FigureLayout now, FigureLayout before)
    {
        (float tail, float tip) = FigureWeaponArt.Extent(weapon, weaponLook);
        Color bright = new(0.93f, 0.95f, 0.97f);
        Color soft = new(0.68f, 0.74f, 0.82f);
        int samples = 96;
        for (int i = 0; i <= samples; i++)
        {
            float t = i / (float)samples;
            if (t < 0.15f)
            {
                continue;
            }

            Vector2 grip = before.Grip.Lerp(now.Grip, t);
            float angle = FigureMath.Lerp(before.WeaponAngle, now.WeaponAngle, t);
            Vector2 axis = new(MathF.Cos(angle), MathF.Sin(angle));
            float edge = tip + 0.4f;
            float width = t * t * t * tip * 0.35f;
            for (float s = edge - width; s <= edge; s += 0.35f)
            {
                Vector2 p = grip + (axis * s);
                int x = (int)MathF.Floor(p.X);
                int y = (int)MathF.Floor(p.Y);
                if (b.Get(x, y).A > 0f && b.Get(x, y) != soft)
                {
                    continue;
                }

                b.Put(x, y, t > 0.5f && s > edge - 1.4f ? bright : soft);
            }

            Vector2 rim = grip + (axis * edge);
            int rx = (int)MathF.Floor(rim.X);
            int ry = (int)MathF.Floor(rim.Y);
            if (b.Get(rx, ry).A <= 0f || b.Get(rx, ry) == soft)
            {
                b.Put(rx, ry, t > 0.5f ? bright : soft);
            }
        }
    }
}
