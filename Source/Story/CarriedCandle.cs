namespace Markwardt.ZombieSurvival;

/// <summary>The little tin lantern a walking survivor carries while something of theirs is on a clock: the candle in it is shorter the less time is left. A request for medicine ties a red cross rag under it.</summary>
public sealed partial class CarriedCandle : Node2D
{
    private PointLight2D? light;

    /// <summary>Gets the stage of the candle, from a stub (0) to a whole one (4), or minus one with none.</summary>
    public int Stage { get; private set; } = -1;

    /// <summary>Gets whether the red cross rag hangs under the lantern.</summary>
    public bool Medicine { get; private set; }

    /// <summary>Sets what burns in the lantern.</summary>
    public void Set(int stage, bool medicine)
    {
        if (stage == Stage && medicine == Medicine)
        {
            return;
        }

        Stage = stage;
        Medicine = medicine;
        if (light == null && stage >= 0)
        {
            light = new PointLight2D { Texture = LightTextures.Radial, TextureScale = 30f / 64f, Color = new Color(1f, 0.74f, 0.36f), Energy = 0.55f };
            AddChild(light);
        }

        if (light != null)
        {
            light.Enabled = stage >= 0;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        if (Stage < 0)
        {
            return;
        }

        Color edge = new(0.08f, 0.07f, 0.07f);
        Color tin = new(0.56f, 0.59f, 0.64f);
        int tall = 1 + Math.Clamp(Stage, 0, AmountShowRules.CandleStages - 1);
        DrawRect(new Rect2(-1f, -7f, 2f, 2f), tin);
        DrawRect(new Rect2(-4f, -5f, 8f, 11f), edge);
        DrawRect(new Rect2(-3f, -4f, 6f, 1f), tin);
        DrawRect(new Rect2(-3f, -3f, 6f, 7f), new Color(0.36f, 0.25f, 0.13f));
        DrawRect(new Rect2(-1f, 4f - tall, 2f, tall), new Color(0.93f, 0.88f, 0.72f));
        DrawRect(new Rect2(-1f, 2f - tall, 1f, 2f), new Color(1f, 0.72f, 0.22f));
        DrawRect(new Rect2(-3f, 4f, 6f, 1f), tin);
        if (Medicine)
        {
            DrawRect(new Rect2(-3f, 6f, 6f, 6f), edge);
            DrawRect(new Rect2(-2f, 7f, 5f, 5f), new Color(0.93f, 0.9f, 0.84f));
            DrawRect(new Rect2(0f, 8f, 1f, 3f), new Color(0.8f, 0.1f, 0.1f));
            DrawRect(new Rect2(-1f, 9f, 3f, 1f), new Color(0.8f, 0.1f, 0.1f));
        }
    }
}
