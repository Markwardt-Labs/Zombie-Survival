namespace Markwardt.ZombieSurvival;

/// <summary>A sweep of broken glass lying flat on the ground, with a shard catching the light now and then.</summary>
public sealed partial class GlassNode : Node2D
{
    private readonly GlassPatch patch;

    private float age;

    public GlassNode(GlassPatch patch)
    {
        this.patch = patch;
        Name = $"Glass{patch.Id}";
        Position = patch.Position;
        ZIndex = -1;
        // The glints are drawn with their own light, so a shard still winks in the dark; the sprite under them takes the night.
        Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        AddChild(new Sprite2D { Texture = HazardArt.Glass(patch.HalfWidth, patch.Seed), ShowBehindParent = true, UseParentMaterial = false });
        age = patch.Seed % 17 * 0.21f;
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        // A few edges that always show, so the patch can be picked out in the dark.
        for (int i = 0; i < patch.HalfWidth / 3; i++)
        {
            float x = (FigureMath.Hash(patch.Seed, i, 41) - 0.5f) * patch.HalfWidth * 1.8f;
            float y = (FigureMath.Hash(patch.Seed, i, 42) - 0.5f) * StreetHazardRules.GlassHalfDepth * 1.6f;
            DrawRect(new Rect2((int)x, (int)y, 1, 1), new Color(0.7f, 0.86f, 0.95f, 0.38f));
        }

        for (int i = 0; i < 3; i++)
        {
            float phase = ((age * 0.35f) + (i * 0.37f)) % 1f;
            if (phase > 0.16f)
            {
                continue;
            }

            int turn = (int)((age * 0.35f) + (i * 0.37f));
            float x = (FigureMath.Hash(patch.Seed, turn, i) - 0.5f) * patch.HalfWidth * 1.6f;
            float y = (FigureMath.Hash(patch.Seed, turn, i + 9) - 0.5f) * StreetHazardRules.GlassHalfDepth * 1.4f;
            float alpha = MathF.Sin(phase / 0.16f * MathF.PI);
            DrawRect(new Rect2((int)x, (int)y, 2, 1), new Color(1f, 1f, 1f, alpha));
        }
    }
}
