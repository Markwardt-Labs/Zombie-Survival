namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shows bare zombie figures of several kinds at falling health (full, 70, 45, 20 percent and dead), facing right on the left half and left on the right half, in the clips idle, walk and attack (a shot per clip and two frames), on a plain ground, so the wound marks can be checked against the limbs.</summary>
    private async Task Wounds()
    {
        ColorRect ground = new() { Color = new Color(0.35f, 0.37f, 0.4f), Size = new Vector2(640f, 360f) };
        AddChild(ground);
        float[] fractions = [1f, 0.7f, 0.45f, 0.2f, 0f];
        ZombieKind[] kinds = [ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute, ZombieKind.Bloater, ZombieKind.Riot];
        List<ActorSprite> sprites = [];
        for (int row = 0; row < kinds.Length; row++)
        {
            for (int side = 0; side < 2; side++)
            {
                for (int column = 0; column < fractions.Length; column++)
                {
                    ActorSprite sprite = new() { Position = new Vector2(30f + (side * 320f) + (column * 62f), 62f + (row * 66f)) };
                    sprite.ShowZombie(kinds[row], 1 + column);
                    sprite.Face(side == 0);
                    sprite.SetWounds(fractions[column], 3 + row + column);
                    sprites.Add(sprite);
                    ground.AddChild(sprite);
                }
            }
        }

        await Wait(1.5);
        foreach (AnimClip clip in new[] { AnimClip.Idle, AnimClip.Walk, AnimClip.Attack })
        {
            for (int frame = 0; frame < 2; frame++)
            {
                for (int i = 0; i < sprites.Count; i++)
                {
                    bool dead = fractions[i % fractions.Length] <= 0f;
                    sprites[i].Play(dead ? AnimClip.Die : clip, true);
                    sprites[i].Step(dead ? 2f : 0.12f + (frame * 0.2f));
                }

                await Wait(0.2);
                Shot($"wounds_{clip}_{frame}");
            }
        }
    }
}
