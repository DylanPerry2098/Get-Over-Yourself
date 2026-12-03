using UnityEngine;

public class InteractState : State
{
    public override void Enter()
    {
        base.Enter();
        player.velocity = Vector3.zero;
        inputHandler.AllowMouseMovement(false);
        player.CancelLookForDialogue();
    }

    public override void StateUpdate()
    {
        if (!player.isInteracting)
        {
            inputHandler.AllowMouseMovement(true);
            stateMachine.ChangeState(player.idleState);
        }
    }
}
