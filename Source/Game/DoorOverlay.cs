namespace Markwardt.ZombieSurvival;

/// <summary>Draws planks nailed over a building's door, or the splintered hole once it has been broken.</summary>
public partial class DoorOverlay : Node2D
{
    private readonly DoorState door;

    private readonly int doorWidth;

    private int lastBarricade = -1;

    private bool lastBroken;

    public DoorOverlay(DoorState door, int doorWidth)
    {
        this.door = door;
        this.doorWidth = doorWidth;
    }

    public override void _Process(double delta)
    {
        if (door.Barricade != lastBarricade || door.Broken != lastBroken)
        {
            lastBarricade = door.Barricade;
            lastBroken = door.Broken;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        float half = doorWidth / 2f;
        if (door.Broken)
        {
            DrawRect(new Rect2(-half + 1, -45, doorWidth - 2, 45), new Color(0.04f, 0.03f, 0.04f));
            DrawRect(new Rect2(-half + 1, -45, doorWidth - 2, 3), new Color(0.2f, 0.12f, 0.08f));
            for (int i = 0; i < 6; i++)
            {
                float x = -half + 2 + (i * (doorWidth - 6) / 6f);
                DrawRect(new Rect2(x, -45 + ((i * 7) % 11), 2, 6 + (i % 3 * 3)), new Color(0.45f, 0.3f, 0.16f));
                DrawRect(new Rect2(x + 3, -8 - ((i * 5) % 9), 3, 5), new Color(0.38f, 0.25f, 0.13f));
            }

            DrawRect(new Rect2(-half - 3, -40, doorWidth + 6, 4), new Color(0.5f, 0.34f, 0.18f));
            DrawRect(new Rect2(-half + 4, -4, 9, 3), new Color(0.35f, 0.22f, 0.12f));
            return;
        }

        for (int i = 0; i < door.Barricade; i++)
        {
            float y = -10 - (i * 13) - ((i % 2) * 2);
            Color wood = i % 2 == 0 ? new Color(0.55f, 0.38f, 0.2f) : new Color(0.48f, 0.32f, 0.17f);
            DrawRect(new Rect2(-half - 4, y, doorWidth + 8, 6), new Color(0.15f, 0.09f, 0.06f));
            DrawRect(new Rect2(-half - 3, y + 1, doorWidth + 6, 4), wood);
            DrawRect(new Rect2(-half - 3, y + 1, doorWidth + 6, 1), wood.Lightened(0.2f));
            DrawRect(new Rect2(-half, y + 2, 2, 2), new Color(0.75f, 0.75f, 0.78f));
            DrawRect(new Rect2(half - 2, y + 2, 2, 2), new Color(0.75f, 0.75f, 0.78f));
        }
    }
}
