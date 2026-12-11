namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<IndoorCreature> creatures = [];

    private readonly List<MothSwarm> moths = [];

    private readonly List<Vector2> creatureThreats = [];

    private bool indoorBuilt;

    private int indoorNoise;

    /// <summary>Gets the animals of this floor, for automated runs.</summary>
    public IReadOnlyList<IndoorCreature> Creatures => creatures;

    /// <summary>Gets the moths at the lamps of this floor.</summary>
    public IReadOnlyList<MothSwarm> Moths => moths;

    /// <summary>Shows or clears away the flies, which gather over what somebody left lying and go with it when the building is moved into.</summary>
    public void ShowFlies(bool shown)
    {
        foreach (IndoorCreature creature in creatures.Where(c => c.Spot.Kind == IndoorKind.Flies))
        {
            creature.Visible = shown;
        }
    }

    public override void _Process(double delta)
    {
        if (!Zone.IsRoom || !IsVisibleInTree())
        {
            return;
        }

        // Added once the view is in the tree, so the sight of rooms tracks them like everything else that moves.
        if (!indoorBuilt)
        {
            BuildIndoorLife();
        }

        creatureThreats.Clear();
        creatureThreats.AddRange(world.PlayersInZone(Zone.Id).Where(p => !p.Dead && !p.IsHiding).Select(p => p.Position));
        creatureThreats.AddRange(world.Zombies.Values.Where(z => z.Zone == Zone.Id && z.State is not (ZombieState.Dead or ZombieState.Dormant)).Select(z => z.Position));
        IReadOnlyList<LoudSound> bangs = world.LoudSoundsSince(indoorNoise);
        indoorNoise = world.LoudSoundStamp;
        foreach (IndoorCreature creature in creatures)
        {
            foreach (LoudSound bang in bangs)
            {
                creature.Hear(bang);
            }

            creature.Step((float)delta, creatureThreats);
            if (creature.TakeSound() is { } made)
            {
                world.PlaySound(made.Name, creature.Position, Zone.Id, made.Volume);
            }
        }

        foreach (MothSwarm swarm in moths)
        {
            swarm.Step((float)delta);
        }
    }

    private void BuildIndoorLife()
    {
        indoorBuilt = true;

        // Decor added late still counts as decor built here: the view stays droppable and the next one builds it again.
        void Add(Node2D node)
        {
            Entities.AddChild(node);
            built.Add(node);
        }

        indoorNoise = world.LoudSoundStamp;
        if (RoomBuilding() is not { IsManor: false } building)
        {
            return;
        }

        bool kept = world.IsPlaceBuilding(building.Id) || world.Campaign.Base == building.Id;
        foreach (IndoorSpot spot in IndoorLife.Plan(Zone, building.Type, building.Ruin, kept))
        {
            if (spot.Kind == IndoorKind.Mouse)
            {
                // The hole stays in the wall while its tenant is out, so it is a piece of its own.
                Node2D hole = new() { Position = spot.At };
                hole.AddChild(new Sprite2D { Texture = IndoorArt.HoleTexture(), Centered = false, Position = new Vector2(-5f, -9f) });
                Add(hole);
            }

            IndoorCreature creature = new(spot, Zone);
            creatures.Add(creature);
            Add(creature);
        }

        foreach (RoomLamp lamp in roomLamps.Where(l => l.Kind is RoomLightKind.Candle or RoomLightKind.Lantern or RoomLightKind.Lamp or RoomLightKind.Tube))
        {
            Vector2 source = Entities.ToLocal(lamp.SourcePoint);
            if (!MothSwarm.Drawn(lamp.Seed))
            {
                continue;
            }

            MothSwarm swarm = new(lamp, source);
            moths.Add(swarm);
            Add(swarm);
        }
    }
}
