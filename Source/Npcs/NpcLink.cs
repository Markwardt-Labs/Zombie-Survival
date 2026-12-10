namespace Markwardt.ZombieSurvival;

/// <param name="world">The world.</param>
/// <param name="owner">The node of the figure; its sprite is moved inside it while the person is not calm.</param>
/// <param name="sprite">The body drawn.</param>
/// <param name="key">The key of the person.</param>
/// <param name="rest">The clip the figure shows when calm again.</param>
/// <summary>Ties a figure that idles by itself (a trader, the person of a place, a stranger, a person of an encounter, a recruit at work) to the simulated person behind it. While the person is calm the figure does as it always did; while they fight, run or lie dead the figure follows their <see cref="NpcState"/>, so every machine sees the same.</summary>
public sealed class NpcLink(GameWorld world, Node2D owner, ActorSprite sprite, int key, AnimClip rest = AnimClip.Idle)
{
    private byte serial;

    private bool followed;

    // The seconds the figure has been watched: one dead within the first of them was dead before it stood here, as for someone who joins and hears of it with the first snapshot.
    private float watched;

    private bool lying;

    private DownedSigns? signs;

    private float downClock;

    /// <summary>Gets the key of the person.</summary>
    public int Key => key;

    /// <summary>Gets whether the person is dead and the figure only lies there.</summary>
    public bool Dead => lying;

    /// <summary>Gets whether the person lies knocked down for a while.</summary>
    public bool Down { get; private set; }

    /// <summary>Gets how far from the owner the person is while their body drives the figure, and nothing while they are at their post.</summary>
    public Vector2 Offset => followed ? sprite.Position : Vector2.Zero;

    /// <summary>Follows the person for a frame. Returns true when the figure is driven by them and must not idle by itself.</summary>
    public bool Follow(float dt)
    {
        sprite.StoopsWhenHurt = true;
        sprite.SetWounds(world.NpcHealthOf(key), key);
        NpcState? state = world.NpcStateOf(key);
        bool appeared = watched < 1f;
        watched += dt;
        sprite.ShowAlight(dt, state is { Dead: false } && world.InBurningFuel(state.Zone, state.Position));
        if (state == null)
        {
            if (world.Survivors.HasFallen(key))
            {
                sprite.Visible = false;
                lying = true;
                return true;
            }

            ShowDowned(null, dt);
            if (followed)
            {
                followed = false;
                sprite.Position = Vector2.Zero;
                sprite.Play(rest);
            }

            return false;
        }

        if (!followed)
        {
            followed = true;
            serial = (byte)(state.Serial - 1);
            sprite.PrepareSwings();
        }

        // The sprite moves inside the owner, so a stall or a work station stays where it stands when its person runs.
        Vector2 offset = state.Position - owner.Position;
        sprite.Position = world.IsHost ? offset : sprite.Position.Lerp(offset, Math.Min(1f, dt * 12f));
        sprite.Face(state.FacingRight);
        if (state.Dead)
        {
            if (!lying)
            {
                lying = true;
                sprite.Play(AnimClip.Die, true);

                // A body that was there before the figure was does not fall again.
                if (appeared)
                {
                    sprite.Step(2f);
                }
            }

            ShowDowned(null, dt);
            return true;
        }

        lying = false;
        bool fresh = state.Serial != serial;
        serial = state.Serial;
        if (state.Clip is AnimClip.Attack or AnimClip.Hurt or AnimClip.Rise or AnimClip.Die)
        {
            if (fresh || sprite.Clip != state.Clip)
            {
                sprite.AttackDuration = 0.45f;
                if (state.Clip == AnimClip.Attack)
                {
                    // The count of what the person did is the same everywhere, so every machine sees the same way of striking.
                    sprite.Strike(state.Serial);
                }
                else
                {
                    sprite.Play(state.Clip, true);
                    if (state.Clip == AnimClip.Die && SurvivorDefenseRules.LiesAlready(state.Down, state.DownFor))
                    {
                        sprite.Step(2f);
                    }
                }
            }
        }
        else if (sprite.Clip is not (AnimClip.Attack or AnimClip.Hurt) || sprite.Finished)
        {
            sprite.Play(state.Clip);
        }

        ShowDowned(state, dt);
        return true;
    }

    // Poses a knocked down person for the time they have lain. Snapshots carry whole seconds, so the figure counts between them.
    private void ShowDowned(NpcState? state, float dt)
    {
        bool down = state is { Down: true };
        if (down)
        {
            downClock = !Down || Math.Abs(downClock - state!.DownFor) > 1.5f ? state!.DownFor : downClock + dt;
        }

        Down = down;
        if (!down)
        {
            signs?.Show(false, 0f, sprite.FacingRight, SurvivorDefenseRules.DownSeconds);
            return;
        }

        signs ??= DownedSigns.Under(sprite);
        signs.Show(true, downClock, sprite.FacingRight, SurvivorDefenseRules.DownSeconds);
        (int up, int breath) = PartyRules.DownPosture(downClock, SurvivorDefenseRules.DownSeconds);
        sprite.Sprawl(up, breath);
    }
}
