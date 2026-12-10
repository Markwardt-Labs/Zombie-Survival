namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float groundWet;

    // The bodies and marks of a save, put down once the world is up.
    private List<CorpseSave> loadedCorpses = [];

    private GroundData? loadedGround;

    /// <summary>Gets how wet the streets are, from zero to one: it rises quickly in rain and dries over half a minute, whether anyone stands there or not.</summary>
    public float GroundWetness => groundWet;

    /// <summary>Soaks the streets at once, as for someone who comes out into rain that has been falling.</summary>
    public void SoakGround()
        => groundWet = 1f;

    /// <summary>Gathers the wet, the snow, the stains and the footprints this machine shows.</summary>
    public GroundData GroundToData()
        => new()
        {
            Wet = groundWet,
            Snow = groundSnow,
            Marks = [.. groundMarks],
            Stains = BurstEffect.StainsToSave(this),
            Prints = [.. trails.Where(t => GodotObject.IsInstanceValid(t.Value)).SelectMany(t => t.Value.ToSave(t.Key))],
            LostPacks = [.. LostPacks.Select(s => s.ToSave())],
        };

    /// <summary>Puts the ground back as it was. Marks of a zone that has no view yet wait until the view is built.</summary>
    public void LoadGround(GroundData data)
    {
        groundWet = Math.Clamp(data.Wet, 0f, 1f);
        groundSnow = Math.Clamp(data.Snow, 0f, 1f);
        for (int i = 0; i < groundMarks.Length && i < data.Marks.Count; i++)
        {
            groundMarks[i] = Math.Clamp(data.Marks[i], 0f, 1f);
        }

        foreach (StainSave stain in data.Stains.TakeLast(BloodStainRules.MaxStains))
        {
            if (stain.Zone >= 0 && stain.Zone < City.Zones.Count && BloodStainRules.Alpha(stain.Age) > 0f)
            {
                HoldParent(stain.Zone).AddChild(BurstEffect.Restore(stain));
            }
        }

        foreach (LostPackSave spill in data.LostPacks.TakeLast(LostPackRules.Most))
        {
            if (LostPackValid(spill.Kinds))
            {
                LayLostPack(spill.Zone, new Vector2(spill.X, spill.Y), (LostKinds)spill.Kinds, spill.Look, spill.Age);
            }
        }

        foreach (PrintSave print in data.Prints)
        {
            if (print.Zone < 0 || print.Zone >= City.Zones.Count || print.Surface is < 0 or > byte.MaxValue || !Enum.IsDefined((PrintSurface)(byte)print.Surface))
            {
                continue;
            }

            if (!trails.TryGetValue(print.Zone, out FootprintTrail? trail) || !GodotObject.IsInstanceValid(trail))
            {
                trail = new FootprintTrail();
                HoldParent(print.Zone).AddChild(trail);
                trails[print.Zone] = trail;
            }

            trail.Restore(print);
        }
    }

    // Where something that lay in a zone before goes: into its view, or aside until the view is built, so loading builds no rooms nobody is in.
    private Node2D HoldParent(int zone)
    {
        if (views.TryGetValue(zone, out ZoneView? view))
        {
            return view.Entities;
        }

        dropped.Add(zone);
        return Waiting(zone);
    }

    // The bodies worth keeping: those near someone first, then the freshest (host only).
    private List<CorpseSave> CorpsesToSave()
    {
        bool Near(int zone, Vector2 position)
            => Players.Values.Any(p => p.Zone == zone && Math.Abs(p.Position.X - position.X) < CorpseRules.KeptNear);

        IEnumerable<(CorpseSave Corpse, bool Near)> zombies = Zombies.Values.Where(z => !z.Alive).Select(z => (z.ToCorpse(), Near(z.Zone, z.Position)));
        IEnumerable<(CorpseSave Corpse, bool Near)> hostiles = Hostiles.Values.Where(h => !h.Alive).Select(h => (h.ToCorpse(), Near(h.Zone, h.Position)));
        return CorpseRules.Keep(zombies.Concat(hostiles));
    }

    // Takes the bodies and marks of a save and keeps new ids clear of the saved ones.
    private void LoadRemains(IEnumerable<CorpseSave> corpses, GroundData ground)
    {
        loadedCorpses = [.. corpses.Take(CorpseRules.KeptCorpses)];
        loadedGround = ground;
        foreach (CorpseSave corpse in loadedCorpses)
        {
            if (corpse.Hostile)
            {
                nextHostileId = Math.Max(nextHostileId, corpse.Id + 1);
            }
            else
            {
                nextZombieId = Math.Max(nextZombieId, corpse.Id + 1);
            }
        }
    }

    // Lays the loaded bodies and marks in the world (host only).
    private void PlaceRemains()
    {
        if (loadedGround != null)
        {
            LoadGround(loadedGround);
            loadedGround = null;
        }

        foreach (CorpseSave corpse in loadedCorpses)
        {
            if (corpse.Zone >= 0 && corpse.Zone < City.Zones.Count && corpse.Age >= 0f && corpse.Age < ZombieActor.CorpseLifetime)
            {
                PlaceCorpse(corpse);
            }
        }

        loadedCorpses = [];
    }

    private void PlaceCorpse(CorpseSave corpse)
    {
        Vector2 at = new(corpse.X, corpse.Y);
        if (corpse.Hostile)
        {
            if (corpse.Kind is < 0 or > byte.MaxValue || !Enum.IsDefined((HostileKind)corpse.Kind) || Hostiles.ContainsKey(corpse.Id))
            {
                return;
            }

            HostileActor hostile = new(this, corpse.Id, (HostileKind)corpse.Kind, corpse.Variant, corpse.Zone, false, ZombieGroup) { Position = at };
            Hostiles[corpse.Id] = hostile;
            HoldParent(corpse.Zone).AddChild(hostile);
            hostile.Position = at;
            hostile.RestoreAsCorpse(corpse);
            return;
        }

        if (corpse.Kind is < 0 or > byte.MaxValue || !Enum.IsDefined((ZombieKind)corpse.Kind) || Zombies.ContainsKey(corpse.Id))
        {
            return;
        }

        ZombieActor zombie = new(this, corpse.Id, (ZombieKind)corpse.Kind, corpse.Variant, corpse.Zone, false, ZombieGroup) { Position = at };
        Zombies[corpse.Id] = zombie;
        HoldParent(corpse.Zone).AddChild(zombie);
        zombie.Position = at;
        zombie.RestoreAsCorpse(corpse);
    }
}
