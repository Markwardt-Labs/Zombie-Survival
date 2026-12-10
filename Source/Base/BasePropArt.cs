namespace Markwardt.ZombieSurvival;

/// <summary>Paints the props of the base projects at run time. Every texture is anchored at its bottom centre (a flat one at its centre) and cached; the stage picks the look of a prop that changes (crops, stash, barrels, banner).</summary>
public static partial class BasePropArt
{
    private static readonly Color wood = new(0.46f, 0.32f, 0.2f);

    private static readonly Color woodDark = new(0.28f, 0.19f, 0.12f);

    private static readonly Color woodLight = new(0.6f, 0.44f, 0.28f);

    private static readonly Color iron = new(0.4f, 0.42f, 0.46f);

    private static readonly Color ironDark = new(0.2f, 0.21f, 0.25f);

    private static readonly Color brick = new(0.55f, 0.28f, 0.2f);

    private static readonly Color brickDark = new(0.34f, 0.17f, 0.13f);

    private static readonly Color cloth = new(0.78f, 0.74f, 0.66f);

    private static readonly Color glass = new(0.6f, 0.8f, 0.85f, 0.8f);

    private static readonly Color red = new(0.7f, 0.18f, 0.16f);

    private static readonly Color green = new(0.28f, 0.52f, 0.26f);

    private static readonly Color soil = new(0.3f, 0.2f, 0.13f);

    private static readonly Color glow = new(1f, 0.66f, 0.25f);

    private static readonly Dictionary<string, Texture2D> cache = [];

    private static readonly Dictionary<string, Task<PixelCanvas>> jobs = [];

    private static readonly object gate = new();

    /// <summary>Returns the texture of a prop in a look and a stage. A prop painted by <see cref="Prepare"/> on a worker only costs its upload; one nobody prepared is painted on the spot.</summary>
    public static Texture2D Get(BaseProp prop, int variant = 0, int stage = 0)
    {
        string key = Key(prop, variant, stage);
        Task<PixelCanvas>? job;
        lock (gate)
        {
            if (cache.TryGetValue(key, out Texture2D? known))
            {
                return known;
            }

            jobs.Remove(key, out job);
        }

        Texture2D texture = (WorkerPool.Taken(job) ?? Paint(prop, variant, stage)).ToTexture();
        lock (gate)
        {
            cache[key] = texture;
        }

        return texture;
    }

    /// <summary>Returns whether a prop in a look and a stage is ready to show without painting: uploaded, or painted by a worker.</summary>
    public static bool Ready(BaseProp prop, int variant, int stage)
    {
        string key = Key(prop, variant, stage);
        lock (gate)
        {
            return cache.ContainsKey(key) || (jobs.TryGetValue(key, out Task<PixelCanvas>? job) && job.IsCompleted);
        }
    }

    /// <summary>Starts painting a prop in the background in every stage it has, unless it is painted or already being painted.</summary>
    public static void Prepare(BaseProp prop, int variant = 0)
    {
        for (int stage = 0; stage < Stages(prop); stage++)
        {
            string key = Key(prop, variant, stage);
            int at = stage;
            lock (gate)
            {
                if (!cache.ContainsKey(key) && !jobs.ContainsKey(key))
                {
                    jobs[key] = ArtLibrary.Workers.Run(() => Paint(prop, variant, at));
                }
            }
        }
    }

    private static string Key(BaseProp prop, int variant, int stage)
        => $"{prop}:{variant}:{stage}";

    /// <summary>Returns the stand of a piece that has no wall to hang on: a post at each side, from its top to the floor.</summary>
    public static Texture2D Posts(int width, int height)
    {
        string key = $"posts:{width}:{height}";
        lock (gate)
        {
            if (!cache.TryGetValue(key, out Texture2D? texture))
            {
                PixelCanvas c = new(width, height);
                foreach (int x in (ReadOnlySpan<int>)[1, width - 3])
                {
                    c.Rect(x, 0, 2, height - 2, wood);
                    c.Rect(x, 0, 1, height - 2, woodLight);
                    c.Rect(x - 1, height - 3, 4, 2, woodDark);
                }

                texture = c.ToTexture();
                cache[key] = texture;
            }

            return texture;
        }
    }

    /// <summary>Returns the overlay of gashes and splinters for a gate of a size at a damage stage (1 scarred, 2 splintered), painted from fixed seeds so every machine draws the same marks.</summary>
    public static Texture2D GateScar(int width, int height, int stage)
    {
        string key = $"scar:{width}:{height}:{stage}";
        lock (gate)
        {
            if (!cache.TryGetValue(key, out Texture2D? texture))
            {
                PixelCanvas c = new(width, height);
                SeededRandom random = SeededRandom.From(width, 7311, stage);
                int marks = stage == 1 ? 7 : 16;
                for (int i = 0; i < marks; i++)
                {
                    int x = random.Int(4, Math.Max(5, width - 8));
                    int y = random.Int(Math.Max(2, height / 3), Math.Max(3, height - 6));
                    c.Line(x, y, x + random.Int(-4, 5), y + random.Int(3, 9), new Color(0.12f, 0.08f, 0.06f, 0.85f), 1);
                    c.Rect(x + 1, y, 2, 1, woodLight);
                    if (stage == 2 && i % 3 == 0)
                    {
                        c.Line(x, y + 6, x + random.Int(-6, 7), y + 14, woodLight, 1);
                    }
                }

                texture = c.ToTexture();
                cache[key] = texture;
            }

            return texture;
        }
    }

    /// <summary>Returns whether a prop has a second look for a roof base: tubs for the beds, a painted drum for the barrel, sandbags and tin for the fence.</summary>
    public static bool HasRoofLook(BaseProp prop)
        => prop is BaseProp.Planters or BaseProp.PotatoBed or BaseProp.RainBarrel or BaseProp.RainNetwork or BaseProp.Palisade;

    /// <summary>Returns the number of looks a stage prop has, so a gallery can walk them.</summary>
    public static int Stages(BaseProp prop)
        => prop switch
        {
            BaseProp.Stash => BaseStages.StashStages + 1,
            BaseProp.FuelStore => BaseStages.FuelStages,
            BaseProp.LabBench => BaseStages.JarStages,
            BaseProp.Planters or BaseProp.PotatoBed or BaseProp.FarmField => BaseStages.CropStages * 2,
            BaseProp.Stove or BaseProp.Forge or BaseProp.Armory or BaseProp.ToolWall or BaseProp.Generator => 3,
            BaseProp.RainBarrel or BaseProp.RainNetwork => BaseStages.BarrelStages,
            BaseProp.FeastTable or BaseProp.WatchPost or BaseProp.SentryBell or BaseProp.BeaconCable or BaseProp.Cot or BaseProp.Memorial or BaseProp.ColdLarder => 2,
            BaseProp.Vehicle => RideLookRules.ParkedCarStages,
            BaseProp.BoatStand or BaseProp.HandcarCradle => RideLookRules.ParkedCraftStages,
            BaseProp.GarrisonBanner => 4,
            BaseProp.Bunk => 3,
            BaseProp.Workbench => 9,
            _ => 1,
        };

    /// <summary>Returns a canvas painted for a prop, for tests and galleries.</summary>
    public static PixelCanvas Paint(BaseProp prop, int variant = 0, int stage = 0)
    {
        BasePropInfo info = BaseCatalog.Info(prop);
        PixelCanvas c = new(info.Width, info.Height);
        int w = info.Width;
        int h = info.Height;
        switch (prop)
        {
            case BaseProp.Stash:
                if (stage == BaseStages.RansackedStash)
                {
                    Ransacked(c);
                }
                else
                {
                    Stash(c, stage >= 4 ? stage - 3 : stage, stage >= 4);
                }

                break;
            case BaseProp.Stove:
                Block(c, 4, h - 28, w - 8, 28, ironDark, iron);
                c.Rect(w - 14, 2, 4, h - 30, iron);
                c.Rect(w - 16, 2, 8, 3, ironDark);
                Pot(c, 8, h - 38);
                c.Rect(8, h - 20, 12, 10, new Color(0.08f, 0.04f, 0.02f));
                c.Rect(10, h - 16, 8, 4, glow);
                c.Rect(24, h - 22, 8, 2, ironDark.Lightened(0.2f));
                WearStove(c, w, h, stage);
                break;
            case BaseProp.Workbench:
                Bench(c, 0, h - 16, w, 16);
                c.Rect(w - 12, h - 26, 10, 10, iron);
                c.Rect(w - 10, h - 30, 6, 4, ironDark);
                c.Rect(8, h - 20, 12, 4, ironDark.Lightened(0.3f));
                c.Line(24, h - 17, 34, h - 22, iron, 2);
                c.Rect(20, h - 28, 2, 12, woodDark);
                c.Rect(18, h - 34, 8, 6, new Color(0.9f, 0.8f, 0.45f));
                c.Rect(2, 2, w - 4, h - 34, woodDark.Darkened(0.2f));
                Pegs(c, 4, 4, w - 8, h - 38);
                BenchTierParts(c, w, h, stage % 3);
                WearBench(c, w, h, stage / 3);
                break;
            case BaseProp.RepairRack:
                Frame(c, 2, 4, w - 4, h - 4);
                for (int i = 0; i < 4; i++)
                {
                    c.Line(8 + (i * 9), h - 6, 10 + (i * 9), 8, i % 2 == 0 ? iron : woodLight, 2);
                }

                c.Rect(6, h - 14, w - 12, 3, woodDark);
                c.Rect(w - 12, h - 22, 8, 8, iron);
                break;
            case BaseProp.Whetstone:
                Block(c, 4, h - 14, w - 8, 14, wood, woodLight);
                c.Ellipse(6, 4, 16, 16, iron);
                c.Ellipse(9, 7, 10, 10, iron.Lightened(0.3f));
                c.Rect(13, 20, 3, h - 34, woodDark);
                c.Rect(18, h - 18, 8, 3, cloth);
                break;
            case BaseProp.Forge:
                Block(c, 0, h - 30, w - 12, 30, brick, brickDark);
                c.Rect(6, h - 22, w - 24, 14, new Color(0.08f, 0.04f, 0.03f));
                c.Rect(10, h - 16, w - 32, 6, glow);
                c.Rect(14, h - 17, w - 40, 2, new Color(1f, 0.9f, 0.5f));
                c.Polygon([new Vector2I(2, h - 30), new Vector2I(w - 14, h - 30), new Vector2I(w - 22, 4), new Vector2I(10, 4)], brickDark);
                c.Rect(w - 12, h - 18, 11, 6, ironDark);
                c.Rect(w - 10, h - 12, 7, 12, iron);
                c.Rect(w - 12, h - 20, 12, 3, iron.Lightened(0.2f));
                c.Rect(2, h - 12, 8, 12, wood);
                WearForge(c, w, h, stage);
                break;
            case BaseProp.Foundry:
                Block(c, 2, h - 40, w - 4, 40, brick, brickDark);
                c.Ellipse(14, h - 38, w - 28, 28, new Color(0.08f, 0.04f, 0.03f));
                c.Ellipse(18, h - 32, w - 36, 20, glow);
                c.Ellipse(24, h - 28, w - 48, 12, new Color(1f, 0.9f, 0.5f));
                c.Rect(w - 22, 2, 14, h - 42, brickDark);
                c.Rect(w - 24, 0, 18, 3, ironDark);
                c.Rect(6, h - 8, w - 12, 8, ironDark);
                break;
            case BaseProp.Loom:
                Frame(c, 4, 2, w - 8, h - 8);
                for (int x = 10; x < w - 10; x += 3)
                {
                    c.Rect(x, 8, 1, h - 22, cloth.Darkened(0.1f));
                }

                c.Rect(8, h - 24, w - 16, 5, woodLight);
                c.Rect(8, 6, w - 16, 3, woodLight);
                c.Rect(w - 18, 14, 8, h - 32, red);
                c.Rect(6, h - 8, w - 12, 8, wood);
                break;
            case BaseProp.Armory:
                Frame(c, 0, 2, w, h - 2);
                for (int i = 0; i < 5; i++)
                {
                    c.Rect(6 + (i * 9), 8, 3, h - 22, i % 2 == 0 ? ironDark : woodDark);
                    c.Rect(5 + (i * 9), 8, 5, 4, ironDark);
                }

                c.Rect(2, h - 12, w - 4, 10, wood);
                c.Rect(8, h - 10, 10, 6, ironDark);
                c.Rect(24, h - 10, 12, 6, new Color(0.35f, 0.4f, 0.25f));
                WearArmory(c, w, h, stage);
                break;
            case BaseProp.HeavyArmory:
                Block(c, 0, 4, w, h - 4, iron.Darkened(0.2f), iron);
                c.Rect(4, 8, 24, h - 14, ironDark);
                c.Rect(30, 8, 24, h - 14, ironDark);
                c.Rect(24, h / 2, 3, 5, new Color(0.8f, 0.7f, 0.2f));
                c.Rect(50, h / 2, 3, 5, new Color(0.8f, 0.7f, 0.2f));
                c.Line(8, h - 12, 22, 14, iron.Lightened(0.2f), 3);
                c.Rect(36, 12, 14, 5, red);
                break;
            case BaseProp.HeavyCrate:
                Block(c, 0, 2, w, h - 2, new Color(0.3f, 0.34f, 0.26f), new Color(0.4f, 0.45f, 0.34f));
                c.Rect(0, 8, w, 2, ironDark);
                c.Rect(w / 2 - 3, 10, 6, 7, new Color(0.8f, 0.7f, 0.2f));
                c.Rect(w / 2 - 1, 12, 2, 3, ironDark);
                break;
            case BaseProp.ArmorStand:
                c.Rect(10, 12, 4, h - 14, woodDark);
                c.Rect(4, h - 4, 16, 4, wood);
                c.Ellipse(6, 2, 12, 10, iron.Lightened(0.1f));
                c.Rect(6, 8, 12, 3, ironDark);
                c.Polygon([new Vector2I(3, 14), new Vector2I(21, 14), new Vector2I(19, 30), new Vector2I(5, 30)], new Color(0.3f, 0.34f, 0.28f));
                c.Rect(10, 14, 4, 16, ironDark);
                break;
            case BaseProp.PikeRack:
                for (int i = 0; i < 5; i++)
                {
                    c.Line(6 + (i * 6), h - 4, 8 + (i * 5), 6, woodLight, 1);
                    c.Polygon([new Vector2I(6 + (i * 5), 10), new Vector2I(10 + (i * 5), 10), new Vector2I(8 + (i * 5), 0)], iron.Lightened(0.3f));
                }

                c.Rect(2, h - 20, w - 4, 3, woodDark);
                c.Rect(2, h - 10, w - 4, 3, woodDark);
                c.Rect(4, h - 6, 4, 6, woodDark);
                c.Rect(w - 8, h - 6, 4, 6, woodDark);
                break;
            case BaseProp.LabBench:
                Bench(c, 0, h - 18, w, 18);
                Flask(c, 6, h - 36, new Color(0.3f, 0.8f, 0.4f));
                Flask(c, 16, h - 32, new Color(0.35f, 0.5f, 0.9f));
                Flask(c, 26, h - 38, new Color(0.9f, 0.4f, 0.35f));
                c.Rect(38, h - 32, 10, 14, ironDark);
                c.Rect(40, h - 36, 4, 6, iron);
                c.Rect(w - 5, h - 30, 2, 12, ironDark);
                c.Rect(w - 6, h - 34, 4, 4, new Color(0.3f, 0.9f, 0.4f));
                c.Rect(2, h - 40, w - 4, 3, iron);
                SpecimenShelf(c, w, h, stage);
                break;
            case BaseProp.Purifier:
                Block(c, 4, 10, w - 8, h - 14, iron, iron.Lightened(0.15f));
                c.Rect(4, 4, w - 8, 8, ironDark);
                c.Rect(8, 16, w - 16, 3, new Color(0.35f, 0.55f, 0.7f));
                c.Rect(w - 6, h - 16, 6, 3, iron);
                c.Rect(w - 6, h - 14, 2, 6, iron);
                c.Rect(2, h - 8, 8, 8, wood);
                c.Rect(4, h - 7, 4, 4, new Color(0.3f, 0.55f, 0.75f));
                break;
            case BaseProp.FuelStore:
                FuelRack(c, stage);
                break;
            case BaseProp.DryingRack:
                c.Rect(2, 4, 3, h - 4, woodDark);
                c.Rect(w - 5, 4, 3, h - 4, woodDark);
                c.Rect(2, 4, w - 4, 3, wood);
                c.Rect(8, 7, 12, 20, new Color(0.45f, 0.5f, 0.62f));
                c.Rect(22, 7, 8, 24, new Color(0.7f, 0.55f, 0.4f));
                c.Rect(32, 7, 3, 12, green);
                c.Rect(37, 7, 3, 16, green.Darkened(0.2f));
                break;
            case BaseProp.DressingTable:
                Bench(c, 0, h - 16, w, 16);
                c.Rect(2, h - 20, w - 4, 5, cloth);
                c.Rect(6, h - 24, 10, 5, new Color(0.9f, 0.9f, 0.85f));
                c.Rect(20, h - 24, 8, 5, red);
                c.Ellipse(32, h - 26, 11, 8, iron.Lightened(0.2f));
                c.Rect(2, 2, 3, 12, iron);
                c.Rect(0, 0, 10, 4, new Color(0.95f, 0.85f, 0.5f));
                break;
            case BaseProp.Cot:
                Cot(c, variant, stage);
                break;
            case BaseProp.Bunk:
                c.Rect(2, 6, 3, h - 6, woodDark);
                c.Rect(w - 5, 6, 3, h - 6, woodDark);
                for (int level = 0; level < 2; level++)
                {
                    int y = 12 + (level * 20);
                    c.Rect(2, y, w - 4, 4, wood);
                    c.Rect(4, y - 5, w - 8, 6, level == 0 ? new Color(0.4f, 0.5f, 0.7f) : new Color(0.6f, 0.4f, 0.35f));
                    c.Rect(4, y - 6, 12, 4, cloth);
                }

                c.Rect(2, 2, w - 4, 3, woodLight);
                for (int bed = 0; bed < stage; bed++)
                {
                    int by = 12 + (bed * 20);
                    Color hair = bed == 0 ? new Color(0.22f, 0.15f, 0.1f) : new Color(0.52f, 0.34f, 0.16f);
                    c.Ellipse(6, by - 9, 9, 8, new Color(0.78f, 0.6f, 0.46f));
                    c.Rect(8, by - 10, 6, 2, hair);
                    c.Rect(6, by - 9, 4, 6, hair);
                    c.Rect(12, by - 6, 2, 1, hair.Darkened(0.4f));
                    Color blanket = new(0.4f, 0.44f, 0.3f);
                    c.Ellipse(14, by - 10, 14, 8, blanket);
                    c.Rect(20, by - 8, w - 28, 6, blanket);
                    c.Rect(15, by - 7, 2, 5, blanket.Lightened(0.3f));
                    c.Rect(20, by - 3, w - 28, 1, blanket.Darkened(0.3f));

                    // A slack arm hangs over the side and the boots stand at the foot, so the sleeper reads without any sign over them.
                    Color skin = new(0.78f, 0.6f, 0.46f);
                    c.Rect(17 + (bed * 6), by - 3, 2, 8, skin.Darkened(0.12f));
                    c.Rect(17 + (bed * 6), by + 4, 3, 2, skin);
                    Color boot = new(0.2f, 0.13f, 0.09f);
                    c.Rect(w - 18 + (bed * 5), h - 4, 4, 4, boot);
                    c.Rect(w - 18 + (bed * 5), h - 1, 5, 1, boot.Darkened(0.35f));
                }

                break;
            case BaseProp.Hearth:
                Block(c, 0, 4, w, h - 4, new Color(0.45f, 0.43f, 0.42f), new Color(0.58f, 0.56f, 0.54f));
                c.Rect(10, h - 34, w - 20, 32, new Color(0.07f, 0.04f, 0.03f));
                c.Rect(4, 2, w - 8, 6, woodDark);
                c.Rect(6, 0, w - 12, 3, wood);
                c.Rect(14, h - 6, w - 28, 4, ironDark);
                break;
            case BaseProp.FeastTable:
                FeastTable(c, stage);
                break;
            case BaseProp.BakeOven:
                Block(c, 2, h - 18, w - 4, 18, brick, brickDark);
                c.Ellipse(4, 2, w - 8, h - 8, brick);
                c.Ellipse(8, 8, w - 16, h - 22, brickDark);
                c.Rect(12, h - 20, w - 24, 12, new Color(0.07f, 0.04f, 0.03f));
                c.Rect(14, h - 14, w - 28, 4, glow);
                c.Rect(w - 10, 0, 6, 8, ironDark);
                break;
            case BaseProp.ColdLarder:
                Block(c, 2, 2, w - 4, h - 2, stage == 1 ? new Color(0.7f, 0.78f, 0.82f) : new Color(0.52f, 0.55f, 0.56f), stage == 1 ? new Color(0.88f, 0.94f, 0.96f) : new Color(0.66f, 0.68f, 0.66f));
                c.Rect(4, h / 2, w - 8, 2, iron);
                c.Rect(w - 8, 10, 2, 8, iron);
                if (stage == 1)
                {
                    c.Rect(4, 4, w - 8, 3, new Color(0.9f, 0.97f, 1f));
                    c.Speckle(2, 2, w - 4, h - 2, new Color(0.95f, 1f, 1f), 7, 0.25f, 0.05f);
                    c.Rect(5, h - 8, 6, 1, new Color(0.85f, 0.95f, 1f));
                }
                else
                {
                    c.Rect(6, h - 14, 5, 3, new Color(0.4f, 0.52f, 0.25f));
                    c.Rect(w - 14, h - 12, 5, 2, new Color(0.45f, 0.5f, 0.28f));
                }

                break;
            case BaseProp.SaltBox:
                Block(c, 0, 6, w, h - 6, wood, woodLight);
                c.Rect(2, 2, w - 4, 6, new Color(0.9f, 0.9f, 0.86f));
                c.Rect(0, 8, w, 2, new Color(0.88f, 0.88f, 0.84f));
                break;
            case BaseProp.CiderPress:
                Barrel(c, 6, h - 24, 22, 24);
                c.Rect(4, 8, 3, h - 20, woodDark);
                c.Rect(w - 8, 8, 3, h - 20, woodDark);
                c.Rect(4, 6, w - 8, 4, wood);
                c.Rect(w / 2 - 2, 2, 4, 16, iron);
                c.Rect(w / 2 - 8, 16, 16, 4, woodLight);
                c.Ellipse(30, h - 8, 6, 6, red);
                c.Ellipse(34, h - 6, 5, 5, new Color(0.7f, 0.6f, 0.2f));
                break;
            case BaseProp.Memorial:
                Memorial(c, stage);
                break;
            case BaseProp.TrapBench:
                Bench(c, 0, h - 14, w, 14);
                c.Rect(2, 2, w - 4, h - 20, woodDark.Darkened(0.2f));
                for (int i = 0; i < 3; i++)
                {
                    c.Ellipse(6 + (i * 14), 6, 10, 8, iron);
                    c.Line(11 + (i * 14), 14, 11 + (i * 14), 20, ironDark, 1);
                }

                c.Rect(8, h - 20, 16, 4, iron);
                c.Line(30, h - 18, 44, h - 20, ironDark, 1);
                break;
            case BaseProp.RadioSet:
                Bench(c, 0, h - 14, w, 14);
                Block(c, 6, h - 30, 22, 16, ironDark, iron);
                c.Rect(9, h - 27, 8, 8, new Color(0.2f, 0.4f, 0.25f));
                c.Ellipse(20, h - 26, 5, 5, iron.Lightened(0.3f));
                c.Line(24, h - 30, 28, 4, iron, 1);
                c.Rect(32, h - 20, 8, 6, new Color(0.25f, 0.25f, 0.28f));
                break;
            case BaseProp.Generator:
                Block(c, 2, 6, w - 4, h - 6, new Color(0.3f, 0.45f, 0.3f), new Color(0.4f, 0.58f, 0.4f));
                c.Rect(6, 10, 14, 10, ironDark);
                c.Rect(w - 12, 0, 4, 10, iron);
                c.Rect(24, 10, 6, 6, new Color(0.85f, 0.8f, 0.3f));
                c.Rect(2, h - 4, w - 4, 4, ironDark);
                PowerParts(c, w, h, stage);
                break;
            case BaseProp.DoseRack or BaseProp.ColdRig or BaseProp.ChargeShelf or BaseProp.ScoutMap:
                PaintRig(c, prop, w, h);
                break;
            default:
                PaintMore(c, prop, variant, stage, w, h);
                break;
        }

        return c;
    }

    private static void Block(PixelCanvas c, int x, int y, int w, int h, Color body, Color top)
    {
        c.Rect(x, y, w, h, body);
        c.Rect(x, y, w, 2, top);
        c.Rect(x, y + h - 2, w, 2, body.Darkened(0.25f));
        c.Rect(x, y, 1, h, body.Darkened(0.15f));
        c.Rect(x + w - 1, y, 1, h, body.Darkened(0.3f));
    }

    private static void Bench(PixelCanvas c, int x, int y, int w, int h)
    {
        c.Rect(x, y, w, 4, woodLight);
        c.Rect(x, y + 4, w, 2, woodDark);
        c.Rect(x + 2, y + 6, 4, h - 6, wood);
        c.Rect(x + w - 6, y + 6, 4, h - 6, wood);
        c.Rect(x + 6, y + 8, w - 12, 3, wood.Darkened(0.15f));
    }

    private static void Frame(PixelCanvas c, int x, int y, int w, int h)
    {
        c.Rect(x, y, 3, h, woodDark);
        c.Rect(x + w - 3, y, 3, h, woodDark);
        c.Rect(x, y, w, 3, wood);
        c.Rect(x, y + h - 3, w, 3, woodDark);
    }

    private static void Pegs(PixelCanvas c, int x, int y, int w, int h)
    {
        for (int i = 0; i < w - 6; i += 8)
        {
            c.Rect(x + i + 2, y + 2, 2, Math.Max(3, h - 6 - ((i / 8 % 3) * 3)), i / 8 % 2 == 0 ? iron : woodLight);
        }
    }

    private static void Pot(PixelCanvas c, int x, int y)
    {
        c.Rect(x, y + 2, 14, 8, ironDark);
        c.Rect(x + 1, y, 12, 3, ironDark.Lightened(0.15f));
        c.Rect(x - 2, y + 3, 2, 2, ironDark);
        c.Rect(x + 14, y + 3, 2, 2, ironDark);
    }

    private static void Flask(PixelCanvas c, int x, int y, Color liquid)
    {
        c.Rect(x + 2, y, 4, 5, glass);
        c.Ellipse(x, y + 4, 8, 9, glass);
        c.Ellipse(x + 1, y + 7, 6, 5, liquid);
    }

    // One specimen jar for each zombie power the lab has finished, on a board above the bench.
    private static void SpecimenShelf(PixelCanvas c, int w, int h, int jars)
    {
        if (jars <= 0)
        {
            return;
        }

        int board = h - 43;
        c.Rect(1, board, w - 2, 3, wood);
        c.Rect(1, board, w - 2, 1, woodLight);
        Color[] fill = [new(0.45f, 0.85f, 0.4f), new(0.95f, 0.75f, 0.25f), new(0.85f, 0.35f, 0.35f), new(0.45f, 0.7f, 0.95f), new(0.8f, 0.45f, 0.85f), new(0.35f, 0.85f, 0.75f), new(0.95f, 0.55f, 0.25f), new(0.75f, 0.85f, 0.35f)];
        for (int i = 0; i < Math.Min(jars, fill.Length); i++)
        {
            int x = 1 + (i * 7);
            c.Rect(x, board - 9, 6, 9, new Color(0.12f, 0.14f, 0.18f));
            c.Rect(x + 1, board - 7, 4, 6, fill[i]);
            c.Rect(x + 1, board - 8, 4, 1, glass);
            c.Rect(x + 1, board - 11, 4, 2, ironDark.Lightened(0.35f));

            // A pale shape floats in each jar.
            c.Rect(x + 2 + (i % 2), board - 5, 2, 3, new Color(0.93f, 0.88f, 0.78f));
        }
    }

    private static void Barrel(PixelCanvas c, int x, int y, int w, int h)
    {
        c.Ellipse(x, y, w, h, wood);
        c.Rect(x + 1, y + 4, w - 2, 2, ironDark);
        c.Rect(x + 1, y + h - 6, w - 2, 2, ironDark);
        c.Rect(x + 3, y + 2, 2, h - 4, woodLight);
        c.Ellipse(x + 2, y, w - 4, 4, woodDark);
    }

    private static void Crate(PixelCanvas c, int x, int y, int w, int h)
    {
        Block(c, x, y, w, h, wood, woodLight);
        c.Rect(x, y + (h / 2), w, 1, woodDark);
        c.Rect(x + (w / 2), y, 1, h, woodDark);
        c.Line(x + 1, y + 1, x + w - 2, y + h - 2, woodDark, 1);
    }

    // With gaps the stash shows where stock was taken: the top crates are gone, the sack is slumped and a crate lies on its side with splinters and straw about.
    private static void Stash(PixelCanvas c, int stage, bool gaps = false)
    {
        int w = c.Width;
        int h = c.Height;
        if (stage == 0)
        {
            Crate(c, 8, h - 14, 20, 14);
            c.Rect(8, h - 16, 20, 3, woodDark);
            c.Line(10, h - 16, 4, h - 22, woodLight, 2);
            return;
        }

        Crate(c, 2, h - 14, 16, 14);
        c.Ellipse(20, h - 12, 12, gaps ? 7 : 12, new Color(0.62f, 0.54f, 0.38f));
        c.Rect(23, gaps ? h - 8 : h - 14, 6, 3, new Color(0.5f, 0.42f, 0.3f));
        if (stage >= 2 && !gaps)
        {
            Crate(c, 8, h - 26, 16, 12);
            Crate(c, 18, h - 22, 14, 10);
        }

        if (stage >= 3 && !gaps)
        {
            Barrel(c, w - 14, 2, 12, 16);
            Crate(c, 2, h - 38 > 0 ? h - 38 : 2, 14, 10);
            c.Rect(8, 2, 10, 5, cloth);
        }

        if (gaps && stage >= 2)
        {
            Crate(c, 8, h - 26, 16, 12);
        }

        if (gaps && stage >= 3)
        {
            c.Rect(8, h - 29, 10, 3, cloth);
        }

        if (gaps)
        {
            Color straw = new(0.72f, 0.62f, 0.34f);
            c.Rect(w - 14, h - 5, 12, 5, wood);
            c.Rect(w - 14, h - 5, 12, 1, woodLight);
            c.Rect(w - 12, h - 4, 5, 3, new Color(0.1f, 0.07f, 0.05f));
            c.Line(w - 16, h - 1, w - 22, h - 3, woodDark, 1);
            c.Line(4, h - 15, 0, h - 19, woodDark, 1);
            c.Rect(3, h - 15, 3, 1, straw);
            c.Rect(14, h - 1, 4, 1, straw);
            c.Rect(19, h - 2, 3, 1, straw);
            c.Rect(9, h - 16, 6, 1, woodDark);
        }
    }

    // The fuel store: a drum and a rack of red cans that fills with the fuel in the stash.
    private static void FuelRack(PixelCanvas c, int stage)
    {
        int w = c.Width;
        int h = c.Height;
        c.Rect(0, h - 2, w - 12, 2, woodDark);
        if (stage >= 1)
        {
            Block(c, 2, 6, 14, h - 8, red, red.Lightened(0.15f));
            c.Rect(4, 2, 4, 5, ironDark);
        }

        if (stage >= 2)
        {
            Block(c, 18, 8, 14, h - 10, red.Darkened(0.1f), red.Lightened(0.1f));
            c.Rect(20, 4, 4, 5, ironDark);
        }

        if (stage == 0)
        {
            c.Rect(4, h - 6, 10, 4, new Color(0.12f, 0.09f, 0.07f, 0.8f));
            c.Rect(20, h - 5, 6, 3, new Color(0.12f, 0.09f, 0.07f, 0.8f));
        }

        c.Ellipse(w - 12, 4, 12, h - 4, ironDark);
        c.Rect(w - 12, 8, 12, 4, new Color(0.85f, 0.75f, 0.2f));
    }

    // A stash that raiders went through: a crate on its side with the lid off, a split sack with grain on the floor, boards and cans strewn about.
    private static void Ransacked(PixelCanvas c)
    {
        int w = c.Width;
        int h = c.Height;
        Block(c, 1, h - 10, 18, 10, wood, woodLight);
        c.Rect(1, h - 10, 18, 2, woodDark);
        c.Rect(3, h - 7, 14, 5, new Color(0.1f, 0.07f, 0.05f));
        c.Line(18, h - 11, 26, h - 4, woodLight, 2);
        c.Line(22, h - 14, 30, h - 8, woodDark, 1);
        c.Ellipse(20, h - 9, 13, 8, new Color(0.55f, 0.48f, 0.34f));
        c.Rect(23, h - 6, 8, 2, new Color(0.4f, 0.34f, 0.24f));
        for (int i = 0; i < 9; i++)
        {
            c.Set(Math.Min(w - 1, 8 + (i * 3)), h - 1 - (i % 2), new Color(0.78f, 0.7f, 0.46f));
        }

        c.Rect(w - 9, h - 4, 5, 4, new Color(0.5f, 0.5f, 0.52f));
        c.Rect(w - 9, h - 4, 5, 1, new Color(0.7f, 0.7f, 0.72f));
        c.Line(5, h - 14, 9, h - 18, woodLight, 1);
    }

    private static void Cot(PixelCanvas c, int variant, int stage)
    {
        int w = c.Width;
        int h = c.Height;
        Color blanket = variant switch
        {
            1 => new Color(0.38f, 0.5f, 0.7f),
            2 => new Color(0.4f, 0.55f, 0.38f),
            _ => new Color(0.9f, 0.9f, 0.88f),
        };
        c.Rect(2, h - 6, 3, 6, woodDark);
        c.Rect(w - 5, h - 6, 3, 6, woodDark);
        c.Rect(0, h - 12, w, 7, wood);
        c.Rect(2, h - 18, w - 4, 8, blanket);
        c.Rect(2, h - 18, w - 4, 2, blanket.Lightened(0.15f));
        c.Rect(3, h - 20, 12, 5, cloth);
        if (variant == 0)
        {
            c.Rect(w - 20, h - 17, 8, 2, red);
            c.Rect(w - 17, h - 20, 2, 8, red);
        }

        if (stage == 1)
        {
            c.Ellipse(4, h - 24, 10, 8, new Color(0.78f, 0.6f, 0.46f));
            c.Rect(14, h - 22, w - 18, 5, blanket.Darkened(0.1f));
        }
    }

    private static void FeastTable(PixelCanvas c, int stage)
    {
        int w = c.Width;
        int h = c.Height;
        c.Rect(2, h - 20, w - 4, 6, woodLight);
        c.Rect(2, h - 14, w - 4, 2, woodDark);
        c.Rect(4, h - 12, 4, 12, wood);
        c.Rect(w - 8, h - 12, 4, 12, wood);
        c.Rect(6, h - 8, w - 12, 5, wood.Darkened(0.1f));
        if (stage == 1)
        {
            c.Rect(0, h - 22, w, 3, new Color(0.85f, 0.82f, 0.72f));
            for (int i = 0; i < 4; i++)
            {
                c.Ellipse(8 + (i * 18), h - 28, 10, 6, i % 2 == 0 ? new Color(0.9f, 0.85f, 0.7f) : new Color(0.8f, 0.4f, 0.3f));
            }

            c.Rect(w / 2 - 1, h - 34, 2, 8, new Color(0.95f, 0.9f, 0.7f));
            c.Rect(w / 2 - 1, h - 36, 2, 2, glow);
            c.Rect(14, h - 31, 6, 4, red);
            c.Rect(58, h - 31, 6, 4, green);
        }
        else
        {
            c.Rect(10, h - 24, 8, 4, ironDark);
            c.Rect(40, h - 24, 8, 4, cloth);
        }
    }

    private static void Memorial(PixelCanvas c, int stage)
    {
        int w = c.Width;
        int h = c.Height;
        c.Rect(4, h - 10, w - 8, 10, new Color(0.5f, 0.5f, 0.52f));
        c.Rect(8, 12, w - 16, h - 20, new Color(0.62f, 0.62f, 0.64f));
        c.Rect(10, 8, w - 20, 6, new Color(0.62f, 0.62f, 0.64f).Lightened(0.1f));
        c.Rect(12, 18, w - 24, 2, ironDark);
        c.Rect(12, 23, w - 24, 2, ironDark);
        for (int i = 0; i < 2; i++)
        {
            c.Rect(2 + (i * (w - 8)), h - 16, 4, 8, new Color(0.95f, 0.92f, 0.78f));
            c.Rect(3 + (i * (w - 8)), h - 18, 2, 2, stage == 1 ? new Color(1f, 0.9f, 0.4f) : glow);
        }

        if (stage != 1)
        {
            return;
        }

        // A funeral: a wreath of leaves and flowers hung on the stone and a row of candles on the step.
        int cx = w / 2;
        Color leaf = new(0.16f, 0.42f, 0.2f);
        c.Ellipse(cx - 9, h - 28, 18, 16, leaf.Darkened(0.4f));
        c.Ellipse(cx - 8, h - 27, 16, 14, leaf);
        c.Ellipse(cx - 4, h - 24, 8, 8, new Color(0.62f, 0.62f, 0.64f));
        foreach ((int x, int y, bool white) in new[] { (-6, -26, false), (1, -28, true), (5, -22, false), (-8, -20, true), (2, -16, false), (-3, -15, true) })
        {
            c.Rect(cx + x, h + y, 3, 3, white ? new Color(0.97f, 0.96f, 0.9f) : new Color(0.85f, 0.15f, 0.2f));
        }

        c.Rect(cx - 2, h - 15, 3, 6, new Color(0.35f, 0.1f, 0.4f));
        for (int i = 0; i < 3; i++)
        {
            int x = 7 + (i * 6);
            c.Rect(x, h - 8, 3, 6, new Color(0.95f, 0.92f, 0.78f));
            c.Rect(x, h - 11, 3, 3, new Color(1f, 0.72f, 0.2f));
        }
    }
}
