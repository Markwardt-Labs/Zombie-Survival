namespace Markwardt.ZombieSurvival;

/// <summary>Every prop is painted at its catalog size, so anything drawn past an edge is a part of the thing that never shows: a missing foot, tire or table end. What is mounted on a prop stays joined to it, so no lamp or lever hangs in the air.</summary>
public class SpriteSpillTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void EveryRoomPropLookFitsItsSprite()
    {
        List<string> cut = [];
        foreach (PropDef def in PropCatalog.All)
        {
            for (int look = 0; look < InteriorArt.Variants(def.Id); look++)
            {
                if (InteriorArt.Prop(def.Id, look).Spilled > 0)
                {
                    cut.Add($"{def.Id} {look}");
                }
            }
        }

        cut.ShouldBeEmpty();
    }

    [Test]
    public void EveryStreetPropLookFitsItsSprite()
    {
        List<string> cut = [];
        foreach (StreetPropDef def in StreetPropCatalog.All)
        {
            for (int look = 0; look < StreetArt.Variants(def.Id); look++)
            {
                if (StreetArt.Prop(def.Id, look).Spilled > 0)
                {
                    cut.Add($"{def.Id} {look}");
                }
            }
        }

        cut.ShouldBeEmpty();
    }

    [Test]
    public void MountedPartsAreJoinedToWhatHoldsThem()
    {
        List<string> loose = [];
        foreach (BaseProp prop in new[] { BaseProp.Turret, BaseProp.LabBench, BaseProp.Lookout, BaseProp.Mast, BaseProp.NetworkMast })
        {
            for (int stage = 0; stage < BasePropArt.Stages(prop); stage++)
            {
                if (Pieces(BasePropArt.Paint(prop, 0, stage)) > 1)
                {
                    loose.Add($"{prop} {stage}");
                }
            }
        }

        foreach (string id in new[] { "overturned_chair", "stamping_press" })
        {
            for (int look = 0; look < InteriorArt.Variants(id); look++)
            {
                if (Pieces(InteriorArt.Prop(id, look)) > 1)
                {
                    loose.Add($"{id} {look}");
                }
            }
        }

        loose.ShouldBeEmpty();
    }

    // The separate pieces of a picture, where pixels at most two apart belong together.
    private static int Pieces(PixelCanvas canvas)
    {
        HashSet<Vector2I> left = [];
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                if (canvas.Get(x, y).A > 0.5f)
                {
                    left.Add(new Vector2I(x, y));
                }
            }
        }

        int pieces = 0;
        Stack<Vector2I> open = new();
        while (left.Count > 0)
        {
            Vector2I start = left.First();
            left.Remove(start);
            open.Push(start);
            pieces++;
            while (open.Count > 0)
            {
                Vector2I at = open.Pop();
                for (int dy = -2; dy <= 2; dy++)
                {
                    for (int dx = -2; dx <= 2; dx++)
                    {
                        Vector2I next = at + new Vector2I(dx, dy);
                        if (left.Remove(next))
                        {
                            open.Push(next);
                        }
                    }
                }
            }
        }

        return pieces;
    }

}
