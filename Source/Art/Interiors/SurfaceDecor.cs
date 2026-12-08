namespace Markwardt.ZombieSurvival;

/// <summary>Painters for wall mounted decoration and flat floor decals: rugs, stains, litter and debris.</summary>
internal static class SurfaceDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["wall_painting_large"] = WallPaintingLarge,
        ["wall_photos"] = WallPhotos,
        ["wall_sconce"] = WallSconce,
        ["mounted_antlers"] = MountedAntlers,
        ["wall_guitar"] = WallGuitar,
        ["wall_hooks"] = WallHooks,
        ["wall_tv"] = WallTv,
        ["wall_banner"] = WallBanner,
        ["wall_vent"] = WallVent,
        ["exit_sign"] = ExitSign,
        ["wall_damage"] = WallDamage,
        ["first_aid_box"] = FirstAidBox,
        ["wall_chart"] = WallChart,
        ["pot_rack"] = PotRack,
        ["neon_sign"] = NeonSign,
        ["scattered_papers"] = ScatteredPapers,
        ["floor_stain"] = FloorStain,
        ["blood_smear"] = BloodSmear,
        ["broken_glass"] = BrokenGlass,
        ["puddle_indoor"] = Puddle,
        ["rubble_flat"] = RubbleFlat,
        ["runner_rug"] = RunnerRug,
        ["round_rug"] = RoundRug,
        ["doormat"] = Doormat,
        ["oil_stain"] = OilStain,
        ["drop_cloth"] = DropCloth,
        ["bedroll"] = Bedroll,
        ["clothes_pile"] = ClothesPile,
    };

    /// <summary>The flat decals that fade into the floor, which are painted without a dark outline.</summary>
    public static readonly HashSet<string> Soft = ["bloody_footprints", "floor_stain", "blood_smear", "broken_glass", "puddle_indoor", "oil_stain", "scattered_papers", "rubble_flat"];

    public static void WallPaintingLarge(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a6a3a), InteriorPalette.Hex(0x4a3428), InteriorPalette.Hex(0xb89a48)]));
        c.Part(0, 0, 54, 34, frame);
        Color sky = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8aa8c0), InteriorPalette.Hex(0xc8a880), InteriorPalette.Hex(0x7a8aa8)]);
        c.Rect(4, 4, 46, 26, sky);
        c.Rect(4, 4, 46, 8, sky.Highlighted(0.15f));
        Color hill = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a6a44), InteriorPalette.Hex(0x6a5a3a), InteriorPalette.Hex(0x3a5a5a)]);
        c.Polygon([new Vector2I(4, 30), new Vector2I(4, 20), new Vector2I(16, 14), new Vector2I(28, 22), new Vector2I(38, 12), new Vector2I(50, 20), new Vector2I(50, 30)], hill);
        c.Polygon([new Vector2I(4, 30), new Vector2I(4, 25), new Vector2I(20, 21), new Vector2I(34, 26), new Vector2I(50, 24), new Vector2I(50, 30)], hill.Shadowed(0.25f));
        c.Ellipse(36, 6, 6, 6, InteriorPalette.Hex(0xe8d890));
        c.Rect(4, 4, 46, 1, InteriorPalette.Hex(0x15121a).WithAlpha(0.4f));
        c.Dust(0, 0, 54, 34, r, 0.25f);
    }

    public static void WallPhotos(PixelCanvas c, RandomNumberGenerator r)
    {
        int[] xs = [0, 12, 24, 5, 17];
        int[] ys = [0, 2, 0, 12, 12];
        int[] ws = [10, 10, 12, 11, 14];
        int[] hs = [10, 8, 11, 12, 10];
        for (int i = 0; i < 5; i++)
        {
            InteriorMat frame = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a2a28), InteriorPalette.Hex(0xb8a070), InteriorPalette.Hex(0xd0d0c8)]));
            c.Part(xs[i], ys[i], ws[i], hs[i], frame);
            c.Rect(xs[i] + 2, ys[i] + 2, ws[i] - 4, hs[i] - 4, InteriorPalette.Pick(r, [InteriorPalette.Hex(0x9aa8a0), InteriorPalette.Hex(0xb8a890), InteriorPalette.Hex(0x8a98b0)]));
            c.Set(xs[i] + (ws[i] / 2), ys[i] + (hs[i] / 2), InteriorPalette.Hex(0x4a3a34));
        }

        c.Dust(0, 0, 38, 24, r, 0.25f);
    }

    public static void WallSconce(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(3, 12, 4, 8, InteriorPalette.Brass);
        c.Rect(4, 8, 2, 5, InteriorPalette.Brass.Dark);
        c.Polygon([new Vector2I(1, 2), new Vector2I(9, 2), new Vector2I(7, 9), new Vector2I(3, 9)], InteriorPalette.Hex(0xcfc4a4));
        c.Rect(1, 2, 8, 1, InteriorPalette.Hex(0xe8e0c8));
        c.Rect(4, 9, 2, 2, InteriorPalette.Hex(0x7a6a50));
        c.Dust(0, 0, 10, 20, r, 0.3f);
    }

    public static void MountedAntlers(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat bone = InteriorMat.Hex(0xd8cdb0);
        c.Part(11, 14, 14, 12, wood);
        c.Ellipse(14, 17, 8, 8, InteriorMat.Hex(0x7a5a3a).Mid);
        c.Rect(15, 18, 1, 1, InteriorPalette.Hex(0x15131a));
        c.Rect(20, 18, 1, 1, InteriorPalette.Hex(0x15131a));
        c.Line(14, 16, 8, 9, bone.Mid, 2);
        c.Line(8, 9, 4, 3, bone.Mid, 2);
        c.Line(8, 9, 2, 10, bone.Dark, 1);
        c.Line(6, 6, 2, 4, bone.Mid, 1);
        c.Line(21, 16, 27, 9, bone.Mid, 2);
        c.Line(27, 9, 31, 3, bone.Mid, 2);
        c.Line(27, 9, 33, 10, bone.Dark, 1);
        c.Line(29, 6, 33, 4, bone.Mid, 1);
        c.Dust(0, 0, 36, 26, r, 0.3f);
    }

    public static void WallGuitar(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb07a3a), InteriorPalette.Hex(0x8a3a2c), InteriorPalette.Hex(0x3a5a8a)]));
        c.Ellipse(2, 20, 14, 18, wood.Mid);
        c.Ellipse(4, 14, 10, 12, wood.Mid);
        c.Ellipse(5, 21, 8, 8, InteriorPalette.Hex(0x1e1418));
        c.Ellipse(6, 22, 6, 6, InteriorPalette.Hex(0x3a2a24));
        c.Rect(4, 28, 10, 1, InteriorPalette.Hex(0x15121a));
        c.Rect(8, 3, 3, 14, InteriorPalette.Hex(0x3a2a24));
        c.Rect(7, 0, 5, 4, InteriorPalette.Hex(0x2a2018));
        c.Rect(8, 3, 1, 28, InteriorPalette.Hex(0xd8d0b8).WithAlpha(0.6f));
        c.Rect(2, 21, 1, 14, wood.Hi);
        c.Dust(0, 0, 18, 40, r, 0.25f);
    }

    public static void WallHooks(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat board = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 30, 5, board);
        for (int i = 0; i < 4; i++)
        {
            int x = 3 + (i * 7);
            c.Rect(x, 5, 1, 3, InteriorPalette.Steel.Mid);
            c.Rect(x - 1, 8, 3, 1, InteriorPalette.Steel.Mid);
            if (r.Randf() < 0.7f)
            {
                Color cloth = InteriorPalette.Pick(r, InteriorPalette.FabricColors);
                c.Polygon([new Vector2I(x - 2, 6), new Vector2I(x + 3, 6), new Vector2I(x + 4, 19), new Vector2I(x - 3, 19)], cloth);
                c.Rect(x - 2, 6, 1, 13, cloth.Highlighted(0.2f));
                c.Rect(x + 3, 8, 1, 11, cloth.Shadowed(0.3f));
            }
        }

        c.Dust(0, 0, 30, 20, r, 0.25f);
    }

    public static void WallTv(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 40, 24, InteriorPalette.Plastic);
        c.Rect(2, 2, 36, 18, InteriorPalette.Hex(0x0e1014));
        c.Line(4, 3, 14, 16, InteriorPalette.Hex(0x4a5260), 1);
        c.Line(5, 3, 8, 8, InteriorPalette.Hex(0x3a4250), 1);
        if (r.Randf() < 0.5f)
        {
            c.Line(20, 4, 28, 12, InteriorPalette.Hex(0x707a88), 1);
            c.Line(26, 7, 35, 5, InteriorPalette.Hex(0x707a88), 1);
        }

        c.Rect(18, 24, 4, 2, InteriorPalette.DarkSteel.Mid);
        c.Set(36, 21, InteriorPalette.Hex(0x58262a));
        c.Dust(0, 0, 40, 24, r, 0.3f);
    }

    public static void WallBanner(PixelCanvas c, RandomNumberGenerator r)
    {
        Color cloth = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a2f3a), InteriorPalette.Hex(0x2f4a8a), InteriorPalette.Hex(0x3a6a4a), InteriorPalette.Hex(0xa88a30)]);
        c.Part(0, 0, 20, 3, InteriorPalette.Brass);
        c.Polygon([new Vector2I(2, 3), new Vector2I(18, 3), new Vector2I(18, 44), new Vector2I(10, 49), new Vector2I(2, 44)], cloth);
        c.Rect(2, 3, 2, 41, cloth.Highlighted(0.2f));
        c.Rect(16, 3, 2, 41, cloth.Shadowed(0.3f));
        c.Polygon([new Vector2I(10, 10), new Vector2I(14, 18), new Vector2I(10, 26), new Vector2I(6, 18)], InteriorPalette.Hex(0xe0d4a0));
        c.Rect(9, 17, 2, 2, cloth.Shadowed(0.2f));
        c.Dust(0, 0, 20, 50, r, 0.3f);
    }

    public static void WallVent(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 28, 14, InteriorPalette.Steel);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(3, 2 + (i * 2), 22, 1, InteriorPalette.Hex(0x15171c));
        }

        c.Set(1, 1, InteriorPalette.Steel.Hi);
        c.Set(26, 12, InteriorPalette.Steel.Deep);
        if (r.Randf() < 0.6f)
        {
            c.Rect(8, 12, 2, 2, InteriorPalette.Stain);
        }

        c.Dust(0, 0, 28, 14, r, 0.35f);
    }

    public static void ExitSign(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 26, 12, InteriorMat.Hex(0x2a5a3a));
        c.Rect(3, 3, 3, 6, InteriorPalette.Hex(0xe8f0e0));
        c.Rect(4, 3, 3, 1, InteriorPalette.Hex(0xe8f0e0));
        c.Rect(4, 5, 2, 1, InteriorPalette.Hex(0xe8f0e0));
        c.Rect(4, 8, 3, 1, InteriorPalette.Hex(0xe8f0e0));
        c.Rect(9, 3, 1, 6, InteriorPalette.Hex(0xe8f0e0));
        c.Rect(13, 3, 1, 6, InteriorPalette.Hex(0xe8f0e0));
        c.Rect(10, 5, 2, 2, InteriorPalette.Hex(0xe8f0e0));
        c.Rect(16, 3, 1, 6, InteriorPalette.Hex(0xe8f0e0));
        c.Rect(19, 3, 4, 1, InteriorPalette.Hex(0xe8f0e0));
        c.Rect(21, 4, 1, 5, InteriorPalette.Hex(0xe8f0e0));
        c.Dust(0, 0, 26, 12, r, 0.3f);
    }

    public static void WallDamage(PixelCanvas c, RandomNumberGenerator r)
    {
        Color plaster = InteriorPalette.Hex(0x6a6258);
        c.Polygon([new Vector2I(8, 2), new Vector2I(20, 0), new Vector2I(29, 10), new Vector2I(24, 24), new Vector2I(11, 27), new Vector2I(2, 16)], InteriorPalette.Hex(0x2e2a30));
        c.Polygon([new Vector2I(10, 5), new Vector2I(19, 3), new Vector2I(25, 11), new Vector2I(21, 21), new Vector2I(12, 23), new Vector2I(6, 15)], plaster.Shadowed(0.3f));
        for (int y = 8; y < 20; y += 3)
        {
            c.Rect(10, y, 14, 1, InteriorPalette.Hex(0x7a4a3a));
            c.Rect(14 + ((y / 3) % 2) * 4, y + 1, 1, 2, InteriorPalette.Hex(0x7a4a3a));
        }

        c.Line(20, 2, 28, 6, InteriorPalette.Hex(0x1a181e), 1);
        c.Line(4, 14, 0, 20, InteriorPalette.Hex(0x1a181e), 1);
        c.Dots(2, 18, 26, 10, InteriorPalette.Dust, 10, r);
    }

    public static void FirstAidBox(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 20, 20, InteriorMat.Hex(0xe0e4dc));
        c.Rect(8, 4, 4, 12, InteriorPalette.Hex(0x3a8a4a));
        c.Rect(4, 8, 12, 4, InteriorPalette.Hex(0x3a8a4a));
        c.Rect(18, 8, 1, 4, InteriorPalette.DarkSteel.Mid);
        c.Dust(0, 0, 20, 20, r, 0.3f);
    }

    public static void WallChart(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 26, 36, InteriorMat.Hex(0xe0d8bc));
        c.Rect(2, 2, 22, 3, InteriorPalette.Hex(0x4a4048));
        c.Ellipse(9, 7, 8, 8, InteriorPalette.Hex(0xc8a090));
        c.Rect(10, 15, 6, 10, InteriorPalette.Hex(0xc8a090));
        c.Line(10, 17, 5, 24, InteriorPalette.Hex(0xc8a090), 1);
        c.Line(16, 17, 21, 24, InteriorPalette.Hex(0xc8a090), 1);
        c.Line(11, 25, 10, 33, InteriorPalette.Hex(0xc8a090), 1);
        c.Line(15, 25, 16, 33, InteriorPalette.Hex(0xc8a090), 1);
        c.Dots(3, 6, 20, 28, InteriorPalette.Hex(0xb8352c), 5, r);
        c.Dust(0, 0, 26, 36, r, 0.3f);
    }

    public static void PotRack(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(0, 0, 36, 2, InteriorPalette.DarkSteel.Mid);
        for (int i = 0; i < 4; i++)
        {
            int x = 3 + (i * 8);
            c.Rect(x + 2, 2, 1, 3, InteriorPalette.Steel.Mid);
            int size = 6 + (i % 2) * 2;
            InteriorMat metal = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a929c), InteriorPalette.Hex(0xb8743a), InteriorPalette.Hex(0x3a3d46)]));
            c.Part(x, 5, size, size + 2, metal);
            c.Rect(x + 1, 6, size - 2, 1, metal.Hi);
        }

        c.Dust(0, 0, 36, 18, r, 0.3f);
    }

    public static void NeonSign(PixelCanvas c, RandomNumberGenerator r)
    {
        Color glow = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7a3a4a), InteriorPalette.Hex(0x3a6a7a), InteriorPalette.Hex(0x7a6a3a)]);
        c.Part(0, 0, 36, 18, InteriorPalette.Plastic);
        c.Rect(3, 3, 30, 12, InteriorPalette.Hex(0x14121a));
        c.Line(6, 12, 10, 5, glow, 1);
        c.Line(10, 5, 14, 12, glow, 1);
        c.Line(8, 9, 12, 9, glow, 1);
        c.Rect(17, 5, 1, 8, glow);
        c.Rect(17, 5, 4, 1, glow);
        c.Rect(17, 9, 3, 1, glow);
        c.Ellipse(23, 5, 7, 8, glow.Shadowed(0.1f));
        c.Ellipse(25, 7, 3, 4, InteriorPalette.Hex(0x14121a));
        c.Dust(0, 0, 36, 18, r, 0.3f);
    }

    public static void ScatteredPapers(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 6; i++)
        {
            int x = r.RandiRange(0, 22);
            int y = r.RandiRange(0, 8);
            Color sheet = InteriorPalette.Hex(0xe0dccc).Shadowed(r.RandfRange(0f, 0.2f));
            c.Rect(x, y, 7, 5, sheet);
            c.Rect(x, y, 7, 1, sheet.Highlighted(0.3f));
            c.Rect(x + 1, y + 2, 4, 1, InteriorPalette.Hex(0x5a5460).WithAlpha(0.7f));
        }
    }

    public static void FloorStain(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Ellipse(1, 1, 24, 8, InteriorPalette.Stain.WithAlpha(0.5f));
        c.Ellipse(5, 2, 14, 5, InteriorPalette.Stain.WithAlpha(0.55f));
        for (int i = 0; i < 6; i++)
        {
            c.Set(r.RandiRange(1, 24), r.RandiRange(2, 8), InteriorPalette.Stain.WithAlpha(0.8f));
        }
    }

    public static void BloodSmear(PixelCanvas c, RandomNumberGenerator r)
    {
        Color blood = InteriorPalette.Blood;
        c.Ellipse(14, 2, 14, 8, blood.WithAlpha(0.78f));
        c.Line(2, 8, 18, 5, blood.WithAlpha(0.7f), 2);
        c.Line(18, 5, 32, 7, blood.Shadowed(0.15f).WithAlpha(0.7f), 1);
        for (int i = 0; i < 9; i++)
        {
            c.Set(r.RandiRange(0, 33), r.RandiRange(1, 11), blood.WithAlpha(0.85f));
        }

        c.Rect(18, 4, 4, 1, blood.Highlighted(0.2f).WithAlpha(0.6f));
    }

    public static void BrokenGlass(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 14; i++)
        {
            int x = r.RandiRange(0, 23);
            int y = r.RandiRange(0, 9);
            Color shard = r.Randf() < 0.5f ? InteriorPalette.Glass.Hi : InteriorPalette.Glass.Light;
            c.Set(x, y, shard.WithAlpha(0.9f));
            if (r.Randf() < 0.4f)
            {
                c.Set(x + 1, y, shard.WithAlpha(0.6f));
            }
        }
    }

    public static void Puddle(PixelCanvas c, RandomNumberGenerator r)
    {
        Color water = InteriorPalette.Glass.Mid.Shadowed(0.35f);
        c.Ellipse(0, 1, 30, 10, water.WithAlpha(0.55f));
        c.Ellipse(3, 2, 22, 7, water.WithAlpha(0.6f));
        c.Rect(7, 3, 8, 1, InteriorPalette.Glass.Hi.WithAlpha(0.55f));
        c.Set(r.RandiRange(5, 24), 7, InteriorPalette.Glass.Hi.WithAlpha(0.5f));
    }

    public static void RubbleFlat(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 12; i++)
        {
            int x = r.RandiRange(0, 25);
            int y = r.RandiRange(0, 6);
            int s = r.RandiRange(1, 3);
            Color rock = InteriorPalette.Hex(0x7a766c).Shadowed(r.RandfRange(0f, 0.35f));
            c.Rect(x, y, s + 1, s, rock);
            c.Set(x, y, rock.Highlighted(0.3f));
        }

    }

    public static void RunnerRug(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat base1 = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.FabricColors));
        Color accent = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
        c.Part(0, 0, 90, 14, base1);
        c.Frame(2, 2, 86, 10, accent.Shadowed(0.2f));
        c.Rect(3, 3, 84, 8, base1.Dark);
        for (int x = 6; x < 84; x += 8)
        {
            c.Polygon([new Vector2I(x, 7), new Vector2I(x + 3, 4), new Vector2I(x + 6, 7), new Vector2I(x + 3, 10)], accent);
        }

        for (int y = 1; y < 13; y += 2)
        {
            c.Set(0, y, base1.Hi);
            c.Set(89, y, base1.Hi);
        }

        c.Grime(0, 0, 90, 14, r, 0.15f, 0.08f);
    }

    public static void RoundRug(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat outer = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.FabricColors));
        Color inner = InteriorPalette.Pick(r, InteriorPalette.LabelColors).Shadowed(0.2f);
        c.Ellipse(0, 0, 44, 22, outer.Dark);
        c.Ellipse(1, 1, 42, 20, outer.Mid);
        c.Ellipse(6, 4, 32, 14, inner);
        c.Ellipse(11, 6, 22, 10, outer.Light);
        c.Ellipse(17, 8, 10, 6, inner.Shadowed(0.2f));
        c.Grime(0, 0, 44, 22, r, 0.14f, 0.08f);
    }

    public static void Doormat(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat coir = InteriorMat.Hex(0x7a6444);
        c.Part(0, 0, 30, 12, coir);
        for (int x = 2; x < 28; x += 2)
        {
            c.Rect(x, 2, 1, 8, coir.Dark);
        }

        c.Rect(6, 4, 18, 4, InteriorPalette.Hex(0x3a3028));
        c.Rect(8, 5, 14, 2, InteriorPalette.Hex(0xa89868));
        c.Grime(0, 0, 30, 12, r, 0.2f, 0.1f);
    }

    public static void OilStain(PixelCanvas c, RandomNumberGenerator r)
    {
        Color oil = InteriorPalette.Hex(0x15121a);
        c.Ellipse(2, 2, 26, 8, oil.WithAlpha(0.55f));
        c.Ellipse(8, 3, 14, 6, oil.WithAlpha(0.6f));
        c.Line(20, 4, 28, 9, oil.WithAlpha(0.45f), 1);
        c.Rect(10, 4, 4, 1, InteriorPalette.Hex(0x4a5a8a).WithAlpha(0.5f));
        c.Set(r.RandiRange(4, 24), r.RandiRange(3, 8), oil.WithAlpha(0.8f));
    }

    public static void DropCloth(PixelCanvas c, RandomNumberGenerator r)
    {
        Color cloth = InteriorPalette.Hex(0xcfc8b0);
        c.Polygon([new Vector2I(2, 1), new Vector2I(30, 0), new Vector2I(39, 6), new Vector2I(36, 13), new Vector2I(4, 13), new Vector2I(0, 7)], cloth.Shadowed(0.15f));
        c.Polygon([new Vector2I(4, 2), new Vector2I(28, 1), new Vector2I(34, 6), new Vector2I(30, 11), new Vector2I(6, 11)], cloth);
        c.Line(10, 3, 14, 10, cloth.Shadowed(0.25f), 1);
        c.Line(22, 2, 25, 9, cloth.Shadowed(0.25f), 1);
        for (int i = 0; i < 5; i++)
        {
            c.Set(r.RandiRange(4, 34), r.RandiRange(3, 10), InteriorPalette.Pick(r, InteriorPalette.PaintColors));
        }

        c.Rect(2, 1, 20, 1, cloth.Highlighted(0.3f));
    }

    public static void Bedroll(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat bag = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a5a3a), InteriorPalette.Hex(0x3a4a6a), InteriorPalette.Hex(0x6a3a3a)]));
        c.Round(0, 2, 40, 11, bag);
        c.Round(1, 3, 10, 9, InteriorMat.From(InteriorPalette.Hex(0xd8d0b8)));
        for (int x = 14; x < 38; x += 5)
        {
            c.Rect(x, 4, 1, 8, bag.Dark);
        }

        c.Rect(12, 3, 26, 1, bag.Hi);
        c.Grime(0, 0, 40, 14, r, 0.15f, 0.08f);
    }

    public static void ClothesPile(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 5; i++)
        {
            Color cloth = InteriorPalette.Pick(r, InteriorPalette.FabricColors);
            int x = 1 + (i * 4) + r.RandiRange(-1, 1);
            int y = r.RandiRange(1, 5);
            c.Ellipse(x, y, 9, 6, cloth);
            c.Rect(x + 2, y + 1, 4, 1, cloth.Highlighted(0.3f));
            c.Line(x + 1, y + 4, x + 7, y + 3, cloth.Shadowed(0.3f), 1);
        }
    }
}
