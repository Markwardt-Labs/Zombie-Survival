namespace Markwardt.ZombieSurvival;

/// <summary>The bust of a speaker in a plain dark frame: the same figure the world draws, enlarged and cropped to the head and chest, breathing in its idle clip. The frame is the same whatever the speaker feels.</summary>
public sealed partial class PanelPortrait : Control
{
    private readonly ActorSprite actor = new() { NightLift = false };

    private readonly float zoom;

    private readonly float height;

    /// <summary>Creates a portrait of a look in a box of a size; the figure is enlarged by <paramref name="zoom"/>.</summary>
    public PanelPortrait(SurvivorLook look, Vector2 size, float zoom)
    {
        this.zoom = zoom;
        CustomMinimumSize = size;
        ClipContents = true;
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        actor.Scale = new Vector2(zoom, zoom);
        AddChild(actor);
        FigureFrames frames = ArtLibrary.Survivor(look, WeaponStyle.None);
        // Elders, teens and the trader under their pack stand lower than others, so the crop follows the top of this figure.
        height = frames.Feet.Y - frames.Idle[0].GetImage().GetUsedRect().Position.Y;
        actor.SetFrames(frames, 22);
        actor.Play(AnimClip.Idle);
        AddChild(new PortraitRim());
    }

    public override void _Process(double delta)
    {
        actor.Step((float)delta);
        // The origin of a figure is at its feet, so the head sits a few units under the top of the box.
        actor.Position = new Vector2(Size.X / 2f, 4f + (height * zoom));
    }

    public override void _Draw()
    {
        Rect2 area = new(Vector2.Zero, Size);
        DrawRect(area, new Color(0.085f, 0.077f, 0.07f));
        DrawRect(new Rect2(0f, Size.Y * 0.55f, Size.X, Size.Y * 0.45f), new Color(0.12f, 0.105f, 0.092f));
    }
}

/// <summary>The rim of a portrait, drawn over the figure so the crop never cuts it.</summary>
public sealed partial class PortraitRim : Control
{
    /// <summary>Creates a rim that fills its parent.</summary>
    public PortraitRim()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), MenuTheme.Rust.Darkened(0.2f), false, 2f);
        DrawRect(new Rect2(Vector2.One * 2f, Size - (Vector2.One * 4f)), new Color(0f, 0f, 0f, 0.55f), false, 1f);
        foreach (Vector2 corner in new[] { new Vector2(0f, 0f), new Vector2(Size.X - 3f, 0f), new Vector2(0f, Size.Y - 3f), new Vector2(Size.X - 3f, Size.Y - 3f) })
        {
            DrawRect(new Rect2(corner, new Vector2(3f, 3f)), MenuTheme.Brass);
        }
    }
}
