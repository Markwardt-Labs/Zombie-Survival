namespace Markwardt.ZombieSurvival;

/// <summary>A notice board on the back wall of a room, with a lantern glow over the pinned papers.</summary>
public sealed partial class ContractBoardView : Node2D
{
    private readonly Sprite2D sprite;

    private readonly List<Sprite2D> crates = [];

    private int shownCrates = -1;

    private readonly List<Sprite2D> wanted = [];

    private string shownWanted = string.Empty;

    private Sprite2D? slips;

    private Sprite2D? tally;

    private int shownOpen = -1;

    private readonly List<CanvasItem> deadlines = [];

    /// <summary>Gets the stages of the candles burning for taken jobs, joined by dots.</summary>
    public string DeadlinesShown { get; private set; } = string.Empty;

    /// <summary>Stands a candle on a shelf beside the board for each taken job whose time runs with nothing at a site to show it; the shorter the candle the less time is left.</summary>
    /// <param name="stages">The candle stage of each job.</param>
    /// <param name="onLeft">Whether the shelf hangs left of the board, for a board near the right wall.</param>
    public void ShowDeadlines(IReadOnlyList<int> stages, bool onLeft)
    {
        string key = string.Join('.', stages);
        if (key == DeadlinesShown)
        {
            return;
        }

        DeadlinesShown = key;
        foreach (CanvasItem node in deadlines)
        {
            node.QueueFree();
        }

        deadlines.Clear();
        float edge = (sprite.Texture.GetWidth() / 2f) + 3f;
        float left = onLeft ? -edge - (stages.Count * 11f) - 2f : edge;
        float shelf = sprite.Position.Y + 28f;
        if (stages.Count > 0)
        {
            ColorRect plank = new() { Color = new Color(0.34f, 0.23f, 0.13f), Position = new Vector2(left - 1f, shelf - 1f), Size = new Vector2((stages.Count * 11f) + 4f, 3f), MouseFilter = Control.MouseFilterEnum.Ignore };
            AddChild(plank);
            deadlines.Add(plank);
        }

        for (int i = 0; i < stages.Count; i++)
        {
            Node2D holder = new() { Position = new Vector2(left + (i * 11f) - 1f, shelf - 27f) };
            holder.AddChild(new Sprite2D { Texture = AmountArt.Candle(stages[i]), Centered = false, TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
            holder.AddChild(new PointLight2D { Texture = LightTextures.Radial, TextureScale = 28f / 64f, Color = new Color(1f, 0.74f, 0.36f), Energy = 0.45f, Position = new Vector2(7f, 19f - (stages[i] * 4f)) });
            AddChild(holder);
            deadlines.Add(holder);
        }
    }

    /// <summary>Gets how many paper slips of open jobs hang over the board.</summary>
    public int SlipCount => Math.Max(0, shownOpen);

    public ContractBoardView()
    {
        Texture2D texture = ContractArt.Board().ToTexture();
        sprite = new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight() - 2f) };
        AddChild(sprite);
        Name = "ContractBoard";
        ZIndex = 1;
    }

    private Sprite2D? pins;

    /// <summary>Gets the reputation level the pins on the bottom rail show.</summary>
    public int RankShown { get; private set; } = 1;

    /// <summary>Pins a ribbon on the bottom rail for each level of reputation above the first, gold for those that raised the pay.</summary>
    public void ShowRank(int level)
    {
        if (level == RankShown)
        {
            return;
        }

        RankShown = level;
        if (pins == null)
        {
            pins = new Sprite2D { Centered = false, TextureFilter = TextureFilterEnum.Nearest, Position = sprite.Position + new Vector2(3f, 26f) };
            AddChild(pins);
        }

        pins.Texture = ContractArt.RankPins(level).ToTexture();
    }

    /// <summary>Gets how many pay crates stand at the foot of the board.</summary>
    public int CrateCount => crates.Count;

    /// <summary>Gets how many cards of wanted goods hang beside the board.</summary>
    public int WantedCount => wanted.Count;

    /// <summary>Hangs a slip over the board for each job still open, up to three; every machine mirrors the board.</summary>
    public void ShowOpen(int open)
    {
        int count = Math.Clamp(open, 0, ContractRules.MaxActive);
        if (count == shownOpen)
        {
            return;
        }

        shownOpen = count;
        if (slips == null)
        {
            slips = new Sprite2D { Centered = false };
            AddChild(slips);
        }

        Texture2D texture = ContractArt.SlipLine(count).ToTexture();
        slips.Texture = texture;
        slips.Position = new Vector2(-(texture.GetWidth() / 2), sprite.Position.Y - texture.GetHeight() + 2f);
    }

    /// <summary>Gets the chalk strokes on the tally slate, one row for each counting job taken, joined by dots.</summary>
    public string TallyShown { get; private set; } = string.Empty;

    /// <summary>Chalks how far each taken counting job has come on a slate over the board.</summary>
    public void ShowTally(IReadOnlyList<int> rows)
    {
        string key = string.Join('.', rows);
        if (key == TallyShown)
        {
            return;
        }

        TallyShown = key;
        if (tally == null)
        {
            tally = new Sprite2D { Centered = false, TextureFilter = TextureFilterEnum.Nearest };
            AddChild(tally);
        }

        tally.Visible = rows.Count > 0;
        if (rows.Count > 0)
        {
            tally.Texture = AmountArt.TallySlate(rows);
            // Over the slips and no wider than the board, so it never hangs across a wall beside it.
            tally.Position = new Vector2(-(tally.Texture.GetWidth() / 2), sprite.Position.Y - (slips?.Texture?.GetHeight() ?? 0) - tally.Texture.GetHeight());
        }
    }

    /// <summary>Pins a note of the goods each taken job asks for over the lower half of the board.</summary>
    public void ShowWanted(IReadOnlyList<(string Item, int Count)> goods)
    {
        string key = string.Join(',', goods.Select(g => $"{g.Item}x{g.Count}"));
        if (key == shownWanted)
        {
            return;
        }

        shownWanted = key;
        foreach (Sprite2D card in wanted)
        {
            card.QueueFree();
        }

        wanted.Clear();
        for (int i = 0; i < Math.Min(goods.Count, 2); i++)
        {
            Texture2D texture = DeliverableArt.PinnedWant(goods[i].Item, goods[i].Count);
            Sprite2D card = new() { Texture = texture, Centered = false, Position = new Vector2((i == 0 ? -11f : 11f) - (texture.GetWidth() / 2f), -texture.GetHeight() - 3f) };
            AddChild(card);
            wanted.Add(card);
        }
    }

    /// <summary>Sets the pay crates from the number of jobs handed in, which every machine mirrors: one crate for each of the last few jobs paid out, set down beside the board.</summary>
    public void ShowPayouts(int completed)
    {
        int count = ContractRules.PayoutCrates(completed);
        if (count == shownCrates)
        {
            return;
        }

        shownCrates = count;
        foreach (Sprite2D crate in crates)
        {
            crate.QueueFree();
        }

        crates.Clear();
        (float X, float Y)[] spots = [(-17f, 9f), (-2f, 11f), (13f, 8f)];
        for (int i = 0; i < count; i++)
        {
            Texture2D texture = ContractArt.PayoutCrate((completed - i) % 3).ToTexture();
            Sprite2D crate = new() { Texture = texture, Centered = false, Position = new Vector2(spots[i].X - (texture.GetWidth() / 2f), spots[i].Y - texture.GetHeight()) };
            AddChild(crate);
            crates.Add(crate);
        }
    }
}

/// <summary>The survivor an escort walks, drawn like any survivor and following the host.</summary>
public sealed partial class ContractEscortNode : Node2D
{
    private readonly ActorSprite sprite = new();

    private bool moving;

    private readonly CarriedCandle candle = new() { Visible = false };

    /// <summary>Gets the lantern the walker carries, burnt down as the job's time goes.</summary>
    public CarriedCandle Candle => candle;

    public ContractEscortNode(SurvivorLook look)
    {
        AddChild(sprite);
        AddChild(candle);
        sprite.ShowSurvivor(look, WeaponStyle.None);
    }

    /// <summary>Sets where the escort stands and whether it walks.</summary>
    public void Follow(Vector2 position, bool right, bool walking)
    {
        candle.Position = new Vector2(right ? -6f : 6f, -17f);
        Position = Position.DistanceTo(position) > 80f ? position : Position.Lerp(position, 0.35f);
        sprite.Face(right);
        if (walking != moving)
        {
            moving = walking;
            sprite.Play(walking ? AnimClip.Walk : AnimClip.Idle);
        }
    }

    public override void _Process(double delta)
        => sprite.Step((float)delta);
}
