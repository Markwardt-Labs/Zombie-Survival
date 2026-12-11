namespace Markwardt.ZombieSurvival;

/// <summary>The working state shared by every part while one facade is painted.</summary>
internal sealed class FacadeContext
{
    public FacadeContext(FacadeSpec spec, int width, int height)
    {
        Kind = spec.Kind;
        Seed = spec.Seed;
        Ruin = Math.Clamp(spec.Ruin, 0, 3);
        District = spec.District;
        W = width;
        H = height;
        C = new FacadeCanvas(width, height);
        Rng = new RandomNumberGenerator { Seed = (ulong)(((long)spec.Seed * 7919L) + ((int)spec.Kind * 104729L) + 12345L) };
        Rng.Randi();
        Damage = new RandomNumberGenerator { Seed = (ulong)(((long)spec.Seed * 104729L) + ((int)spec.Kind * 7919L) + 99L) };
        Ink = new Color(0.14f, 0.1f, 0.15f);
        // No power: windows are never lit. The roll is kept so later random draws stay stable.
        Rng.Randf();
        LitChance = 0f;
        Style = FacadeStyles.Of(spec.Kind, spec.Seed, spec.District);
        Name = spec.Name ?? FacadeNames.Make(spec.Kind, spec.Seed, spec.District, spec.NameRotation, spec.NameSlot, Style);
        DoorW = 28;
    }

    public BuildingKind Kind { get; }

    /// <summary>Gets the look the building has besides the ordinary painter of its kind.</summary>
    public FacadeStyle Style { get; }

    public int Seed { get; }

    public int Ruin { get; }

    /// <summary>Gets the district the building stands in, when the city says.</summary>
    public District? District { get; }

    public int W { get; }

    public int H { get; private set; }

    public FacadeCanvas C { get; private set; }

    public RandomNumberGenerator Rng { get; }

    public RandomNumberGenerator Damage { get; }

    public Color Ink { get; }

    public float LitChance { get; }

    public string Name { get; }

    public int DoorX { get; set; }

    public int DoorW { get; set; }

    /// <summary>Gets or sets the leaf of the front door in the facade texture, which the game covers when the door is open or barricaded.</summary>
    public Rect2I DoorOpening { get; set; }

    /// <summary>Gets or sets how the front door is made.</summary>
    public DoorStyle FrontDoor { get; set; }

    public int SignY { get; set; }

    /// <summary>Gets or sets the board or neon sign of the name, or an empty rectangle when the facade has none, which the street redraws over a ladder that hangs across it.</summary>
    public Rect2I SignArea { get; set; }

    /// <summary>Gets or sets the painted house number plate, or an empty rectangle.</summary>
    public Rect2I NumberPlate { get; set; }

    /// <summary>Gets where words and tags were sprayed on the wall, which marks hung there later keep off.</summary>
    public List<Rect2I> Tags { get; } = [];

    /// <summary>Gets the windows painted so far, in the order they were painted.</summary>
    public List<FacadeOpening> Openings { get; } = [];

    /// <summary>Gets or sets whether windows painted now belong to the roof space and do not count as a storey.</summary>
    public bool Attic { get; set; }

    /// <summary>Gets the number of storeys the facade shows, known after <see cref="Finish"/>.</summary>
    public int Floors { get; private set; } = 1;

    /// <summary>Gets the names of the extras the variety passes drew (fire escape, door canopy, shop awning, upper awning), which tests and the gallery read.</summary>
    public HashSet<string> Features { get; } = [];

    /// <summary>Gets the rectangles taken by windows, doors and signs, which overlays avoid.</summary>
    public List<Rect2I> Used { get; } = [];

    public int Ground => H - 1;

    /// <summary>Gets the window pixels something was painted over, each with the share of the lamp light that still gets through there.</summary>
    public Dictionary<Vector2I, float> Veils { get; private set; } = [];

    /// <summary>Runs a painter that may cross windows already painted and remembers the pixels of them it changed, so the night light does not shine through them.</summary>
    public void Veil(float pass, Action paint)
    {
        List<(Vector2I At, Color Was)> glass = [];
        foreach (FacadeOpening opening in Openings)
        {
            for (int y = opening.Top; y < opening.Top + opening.Height; y++)
            {
                for (int x = opening.CenterX - (opening.Width / 2); x < opening.CenterX - (opening.Width / 2) + opening.Width; x++)
                {
                    if (C.In(x, y))
                    {
                        glass.Add((new Vector2I(x, y), C.Get(x, y)));
                    }
                }
            }
        }

        paint();
        foreach ((Vector2I at, Color was) in glass)
        {
            if (C.Get(at.X, at.Y) != was)
            {
                Veils[at] = Math.Min(Veils.GetValueOrDefault(at, 1f), pass);
            }
        }
    }

    private RoofLine? roof;

    /// <summary>Gets the roof line of the painted roof as it was when the variety pass began, measured once from the painted pixels (after the painter, the room made for a roof shape and before any roof item of the variety passes), which every roof item stands on.</summary>
    public RoofLine Roof => roof ??= RoofLine.Measure(C);

    /// <summary>Gets or sets the roof line of the finished picture, outline and all, which birds and the animated roof sprites stand on.</summary>
    public RoofLine Silhouette { get; set; } = null!;

    /// <summary>Gets the smoke puffs to paint once the picture is finished.</summary>
    public List<SmokePuff> Plumes { get; } = [];

    /// <summary>Gets the area of each round fifteen wall detail that was painted, by name, so a sheet can crop to it.</summary>
    public Dictionary<string, Rect2I> DetailSpots { get; } = [];

    /// <summary>Gets the things standing on the roof, in the order they were painted.</summary>
    public List<RoofItem> RoofItems { get; } = [];

    /// <summary>Remembers a roof item and what it covers, so tests and plans can check it stands on the roof line.</summary>
    public void AddRoofItem(string name, int x, int width, int bottom, int top)
        => RoofItems.Add(new RoofItem(name, x, width, bottom, top, roof != null));

    /// <summary>Returns the row of the highest solid pixel of a column of the canvas as painted now, or <see cref="RoofLine.None"/>.</summary>
    public int LiveTop(int x)
    {
        for (int y = 0; y < H; y++)
        {
            if (C.Solid(x, y))
            {
                return y;
            }
        }

        return RoofLine.None;
    }

    /// <summary>Adds empty rows above a finished painting, moving the picture, its windows, door, sign and used areas down, so a roof shape has room above a roof that reaches the top of the picture. The bottom of the building stays on the last row.</summary>
    public void Grow(int extra)
    {
        if (extra <= 0)
        {
            return;
        }

        FacadeCanvas grown = new(W, H + extra);
        grown.Blit(C, 0, extra);
        C = grown;
        roof = null;
        H += extra;
        for (int i = 0; i < Openings.Count; i++)
        {
            Openings[i] = Openings[i] with { Top = Openings[i].Top + extra };
        }

        for (int i = 0; i < Plumes.Count; i++)
        {
            Plumes[i] = Plumes[i] with { Y = Plumes[i].Y + extra };
        }

        Veils = Veils.ToDictionary(v => v.Key + new Vector2I(0, extra), v => v.Value);
        DoorOpening = new Rect2I(DoorOpening.Position + new Vector2I(0, extra), DoorOpening.Size);
        SignY += extra;
        SignArea = new Rect2I(SignArea.Position + new Vector2I(0, extra), SignArea.Size);
        NumberPlate = new Rect2I(NumberPlate.Position + new Vector2I(0, extra), NumberPlate.Size);
        for (int i = 0; i < Tags.Count; i++)
        {
            Tags[i] = new Rect2I(Tags[i].Position + new Vector2I(0, extra), Tags[i].Size);
        }

        for (int i = 0; i < Used.Count; i++)
        {
            Used[i] = new Rect2I(Used[i].Position + new Vector2I(0, extra), Used[i].Size);
        }
    }

    /// <summary>Resets the design stream after a part whose random use depends on the ruin level, so layout never depends on ruin.</summary>
    public void EndPart(ulong state)
    {
        Rng.State = state;
        Rng.Randi();
    }

    public bool Chance(float probability)
        => Rng.Randf() < probability;

    /// <summary>Returns true with a probability that grows with the ruin level.</summary>
    public bool Ruined(float perLevel)
        => Damage.Randf() < perLevel * Ruin;

    public int Int(int min, int maxExclusive)
        => maxExclusive <= min ? min : (int)(Rng.Randi() % (uint)(maxExclusive - min)) + min;

    public float Float(float min, float max)
        => min + (Rng.Randf() * (max - min));

    public T Pick<T>(params T[] options)
        => options[(int)(Rng.Randi() % (uint)options.Length)];

    public void Use(int x, int y, int width, int height)
        => Used.Add(new Rect2I(x, y, width, height));

    /// <summary>Remembers a painted window.</summary>
    public void Record(int x, int y, int width, int height, bool shop, bool barred, bool stained = false, bool broken = false)
    {
        if (!Attic)
        {
            Openings.Add(new FacadeOpening { CenterX = x + (width / 2), Top = y, Width = width, Height = height, Shop = shop, Barred = barred, Stained = stained, Broken = broken });
        }
    }

    /// <summary>Sorts the recorded windows into storeys: those near the ground are the ground floor, rows of two or more above it are upper floors and anything else is a roof window.</summary>
    public void Finish()
    {
        List<FacadeOpening> upper = [];
        foreach (FacadeOpening opening in Openings)
        {
            bool ground = opening.Shop || opening.Stained || opening.Height <= 10 || opening.Top + opening.Height >= H - 30;
            if (ground)
            {
                opening.Floor = 0;
            }
            else
            {
                upper.Add(opening);
            }
        }

        List<List<FacadeOpening>> rows = [];
        foreach (FacadeOpening opening in upper.OrderByDescending(o => o.Top + (o.Height / 2)))
        {
            List<FacadeOpening>? row = rows.FirstOrDefault(r => Math.Abs((r[0].Top + (r[0].Height / 2)) - (opening.Top + (opening.Height / 2))) <= 12);
            if (row == null)
            {
                rows.Add([opening]);
            }
            else
            {
                row.Add(opening);
            }
        }

        int floor = 1;
        foreach (List<FacadeOpening> row in rows)
        {
            if (row.Count < 2)
            {
                Openings.Remove(row[0]);
                continue;
            }

            foreach (FacadeOpening opening in row)
            {
                opening.Floor = floor;
            }

            floor++;
        }

        Floors = Math.Min(floor, 4);
        Openings.RemoveAll(o => o.Floor >= Floors);
    }

    public bool IsFree(int x, int y, int width, int height)
    {
        Rect2I box = new(x - 1, y - 1, width + 2, height + 2);
        foreach (Rect2I used in Used)
        {
            if (used.Intersects(box))
            {
                return false;
            }
        }

        return true;
    }
}
