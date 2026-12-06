using UnityEngine;

public class IdleState : State
{
    
    public override void Enter()
    {
        base.Enter();
        player.velocity = Vector3.zero;
        player.direction = Vector3.zero;
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public override void StateUpdate()
    {
        base.StateUpdate();
        
        if (isGrounded)
        {
            player.LookForDialogue();
        }
        
        if (inputHandler.WantsToJump() && isGrounded)
        {
            stateMachine.ChangeState(player.jumpState);
            return;
        }

        if (!isGrounded)
        {
            stateMachine.ChangeState(player.fallState);
            return;
        }
        
        if (inputHandler.GetMovement().magnitude > 0)
        {
            stateMachine.ChangeState(player.moveState);
            return;
        }
        
        // Keeps player grounded with downwards force
        player.controller.Move(Vector3.up * (groundingForce * Time.deltaTime));

    
    }
}
