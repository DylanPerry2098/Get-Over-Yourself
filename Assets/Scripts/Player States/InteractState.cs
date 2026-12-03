using UnityEngine;

public class InteractState : State
{
    public override void Enter()
    {
        base.Enter();
        player.velocity = Vector3.zero;
    }

    public override void StateUpdate()
    {
        if (!player.isInteracting)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
