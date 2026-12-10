namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private int escortJob = -1;

    private int escortLeader = -1;

    private int escortZone = -1;

    private Vector2 escortPos;

    private bool escortRight = true;

    private bool escortMoving;

    private float escortSwitch;

    private float escortSend;

    private float escortStuck;

    private ContractEscortNode? escortNode;

    private void StartEscort(Contract job, PlayerActor leader)
    {
        escortJob = job.Id;
        escortLeader = leader.PeerId;
        escortZone = leader.Zone;
        escortPos = leader.Position + new Vector2(leader.FacingRight ? -26f : 26f, 3f);
        if (!City.Zones[escortZone].CanStand(escortPos))
        {
            escortPos = leader.Position;
        }

        escortSwitch = 0f;
    }

    // The escort of a job follows its leader through doors and along the street. It is only a figure: zombies ignore it.
    private void TickEscort(float dt)
    {
        if (escortJob < 0 || Contracts.FindActive(escortJob) == null)
        {
            escortJob = -1;
            return;
        }

        PlayerActor? leader = Players.GetValueOrDefault(escortLeader);
        if (leader == null || leader.Dead)
        {
            leader = Players.Values.Where(p => !p.Dead).OrderBy(p => p.Zone == escortZone ? p.Position.DistanceTo(escortPos) : 99999f).FirstOrDefault();
            escortLeader = leader?.PeerId ?? -1;
        }

        escortMoving = false;
        if (leader != null)
        {
            if (leader.Zone != escortZone)
            {
                escortSwitch += dt;
                if (escortSwitch > 0.8f)
                {
                    escortZone = leader.Zone;
                    escortPos = leader.Position + new Vector2(0f, 2f);
                    escortSwitch = 0f;
                }
            }
            else
            {
                escortSwitch = 0f;
                MoveEscort(leader.Position, dt);
            }
        }

        escortSend -= dt;
        if (escortSend <= 0f && HasPeers)
        {
            escortSend = 0.12f;
            Rpc(nameof(RpcEscort), escortZone, escortPos.X, escortPos.Y, escortRight, escortMoving);
        }
    }

    private void MoveEscort(Vector2 target, float dt)
    {
        ZoneInfo zone = City.Zones[escortZone];
        Vector2 delta = target - escortPos;
        float distance = delta.Length();
        if (Math.Abs(delta.X) > 4f)
        {
            escortRight = delta.X > 0f;
        }

        if (distance < 46f)
        {
            escortStuck = 0f;
            return;
        }

        float speed = distance > 260f ? 150f : 74f;
        Vector2 step = delta / distance * Math.Min(distance - 36f, speed * dt);
        Vector2 next = escortPos + step;
        if (zone.CanMoveBody(escortPos, next))
        {
            escortPos = next;
            escortStuck = 0f;
        }
        else if (zone.CanMoveBody(escortPos, escortPos + new Vector2(step.X, 0f)))
        {
            escortPos += new Vector2(step.X, 0f);
        }
        else if (zone.CanMoveBody(escortPos, escortPos + new Vector2(0f, step.Y)))
        {
            escortPos += new Vector2(0f, step.Y);
        }
        else
        {
            escortStuck += dt;
            if (escortStuck > 2.5f && zone.CanStand(target))
            {
                escortPos = target;
                escortStuck = 0f;
            }
        }

        escortMoving = true;
    }

    private void SyncEscortNode()
    {
        Contract? job = Contracts.Active.FirstOrDefault(c => c.Mechanic == ContractKind.Escort && !c.Ready);
        if (job == null || escortZone < 0)
        {
            if (escortNode != null && IsInstanceValid(escortNode))
            {
                escortNode.GetParent()?.RemoveChild(escortNode);
                escortNode.QueueFree();
            }

            escortNode = null;
            return;
        }

        if (escortNode == null || !IsInstanceValid(escortNode))
        {
            escortNode = new ContractEscortNode(SurvivorLook.Decode(job.Look)) { Name = "Escort" };
        }

        Node2D parent = EntityParent(escortZone);
        if (escortNode.GetParent() != parent)
        {
            escortNode.GetParent()?.RemoveChild(escortNode);
            parent.AddChild(escortNode);
            escortNode.Position = escortPos;
        }

        escortNode.Follow(escortPos, escortRight, escortMoving);
        escortNode.Candle.Set(job.Total > 0f ? AmountShowRules.CandleStage(job.Left / job.Total) : -1, false);
        escortNode.Candle.Visible = escortNode.Candle.Stage >= 0;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered, TransferChannel = 2)]
    private void RpcEscort(int zone, float x, float y, bool right, bool moving)
    {
        if (!built || zone < 0 || zone >= City.Zones.Count)
        {
            return;
        }

        escortZone = zone;
        escortPos = new Vector2(x, y);
        escortRight = right;
        escortMoving = moving;
    }
}
