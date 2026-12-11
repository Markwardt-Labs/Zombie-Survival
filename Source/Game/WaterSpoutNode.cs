namespace Markwardt.ZombieSurvival;

/// <summary>The picture over a water source that shows its water: it asks the world how the source stands and repaints when that or the frame changes. It lies on the piece's own sprite, so it moves, mirrors and sorts with it.</summary>
public sealed partial class WaterSpoutNode : Sprite2D
{
    private static readonly float frameSeconds = 0.18f;

    private static readonly Dictionary<(string, int, int, int, int, bool, bool, int), Texture2D> textures = [];

    private readonly GameWorld world;

    private readonly WaterSpot spot;

    private readonly int width;

    private readonly int height;

    private float clock;

    private int tick = -1;

    private (int, int, bool, bool, int)? shown;

    public WaterSpoutNode(GameWorld world, WaterSpot spot, Sprite2D piece)
    {
        this.world = world;
        this.spot = spot;
        width = piece.Texture.GetWidth();
        height = piece.Texture.GetHeight();
        Centered = false;
        Position = piece.Position;
        FlipH = piece.FlipH;
        // Pieces do not drip in step.
        clock = (spot.Seed % 100) * 0.07f;
        Paint();
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree())
        {
            return;
        }

        clock += (float)delta;
        // The state is only looked at as often as a frame can change.
        if ((int)(clock / frameSeconds) != tick)
        {
            tick = (int)(clock / frameSeconds);
            Paint();
        }
    }

    private void Paint()
    {
        WaterState state = world.WaterStateOf(spot);
        int frame = WaterArt.Animates(spot.PropId, state.Left, state.Foul) ? (int)(clock / frameSeconds) % WaterArt.Frames : 0;
        (int, int, bool, bool, int) now = (state.Capacity, state.Left, state.Foul, state.Used, frame);
        if (shown == now)
        {
            return;
        }

        shown = now;
        Texture = Painted(spot.PropId, width, height, spot.Look, state, frame);
    }

    private static Texture2D Painted(string propId, int width, int height, int look, WaterState state, int frame)
    {
        (string, int, int, int, int, bool, bool, int) key = (propId, width, look, state.Capacity, state.Left, state.Foul, state.Used, frame);
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            textures[key] = texture = WaterArt.Paint(propId, width, height, look, state.Capacity, state.Left, state.Foul, state.Used, frame).ToTexture();
        }

        return texture;
    }
}
