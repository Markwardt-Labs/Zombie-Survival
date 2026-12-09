namespace Markwardt.ZombieSurvival;

public sealed partial class ZombieActor
{
    private int alertStage;

    private float waryTime;

    private bool alertLocked;

    /// <summary>Gets the alert stage of the zombie, as the host works it out and as clients get it in the snapshot.</summary>
    public int AlertStage => IsPuppet ? ZombieAlertRules.Unpack(syncedBits) : alertStage;

    private bool Halted => ZombieAlertRules.Halts(alertStage, waryTime);

    // Sets the alert stage from what the scan for a target found (host only): someone just outside the notice makes it wary and turns it to face them.
    private void NoteAlert(bool chasing, bool edge, float edgeDelta)
    {
        if (alertLocked)
        {
            return;
        }

        alertStage = ZombieAlertRules.Stage(chasing, Lured, State == ZombieState.Wander && giveUpTimer > 0f, edge && State == ZombieState.Wander);
        waryTime = alertStage == ZombieAlertRules.Wary ? waryTime + 0.25f : 0f;
        if (alertStage == ZombieAlertRules.Wary && Halted)
        {
            sprite.Face(edgeDelta >= 0f);
        }
    }

    private FigurePosture AlertPosture(FigurePosture posture)
        => ZombieAlertRules.Adjust(posture, AlertStage, Time.GetTicksMsec() / 1000f, world.EventDetect);
}
