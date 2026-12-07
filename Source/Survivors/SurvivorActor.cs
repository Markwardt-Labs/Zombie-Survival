namespace Markwardt.ZombieSurvival;

/// <summary>A survivor waiting in a building: stands idle, turns toward whoever is near and cowers while zombies still hold the building.</summary>
public partial class SurvivorActor : Node2D
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private float checkTimer;

    private bool cowering;

    public SurvivorActor(GameWorld world, SurvivorEncounter encounter)
    {
        this.world = world;
        Encounter = encounter;
        Name = $"Survivor{encounter.Id}";
        Position = encounter.Position;
        AddChild(sprite);
        sprite.SetFrames(ArtLibrary.Survivor(encounter.Look, WeaponStyle.None));
        sprite.Face(encounter.Id % 2 == 0);
        sprite.Step(encounter.Id * 0.37f);
        ZIndex = world.ActorLayer(encounter.Zone, Position);
    }

    /// <summary>Gets the survivor this figure shows.</summary>
    public SurvivorEncounter Encounter { get; }

    public override void _Process(double delta)
    {
        sprite.Step((float)delta);
        checkTimer -= (float)delta;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.4f;
            cowering = world.BuildingHeld(Encounter.Home);
            sprite.Play(cowering ? AnimClip.Hurt : AnimClip.Idle);
            if (world.Local.Zone == Encounter.Zone && world.Local.Position.DistanceTo(Position) < 140f)
            {
                sprite.Face(world.Local.Position.X >= Position.X);
            }
        }
    }
}
