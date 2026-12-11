namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of --auto=varietygallery --part=barriers: for each barrier a run of its plain and special pieces with an alley gap, and the long pictures of the road and the sidewalks.</summary>
    private bool AddBarrierItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "barriers":
                foreach (BarrierStyle style in Enum.GetValues<BarrierStyle>())
                {
                    Image run = Image.CreateEmpty(32 * StreetBarrierPlan.Variants, 44, false, Image.Format.Rgba8);
                    run.Fill(new Color(0.24f, 0.24f, 0.28f));
                    for (int i = 0; i < StreetBarrierPlan.Variants; i++)
                    {
                        Image piece = ArtLibrary.FenceTile(new BarrierPiece(style, i, StreetBarrierPlan.HasPost(style, i))).GetImage();
                        run.BlendRect(piece, new Rect2I(0, 0, 32, 44), new Vector2I(i * 32, 0));
                    }

                    Image gap = Image.CreateEmpty(80, 44, false, Image.Format.Rgba8);
                    gap.Fill(new Color(0.24f, 0.24f, 0.28f));
                    gap.BlendRect(ArtLibrary.FenceGapAlley(7, style).GetImage(), new Rect2I(0, 0, 80, 44), Vector2I.Zero);
                    items.Add((style.ToString(), [run, gap]));
                }

                return true;
            case "paving":
                items.Add(("asphalt", [ArtLibrary.Ground.Asphalt.GetImage()]));
                for (int style = 0; style < GroundDetail.SidewalkStyles; style++)
                {
                    items.Add(($"sidewalk {style}", [ArtLibrary.GroundSidewalk(style).GetImage()]));
                }

                return true;
            default:
                return false;
        }
    }
}
