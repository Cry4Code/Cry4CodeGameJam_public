using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickState : BasePlayerState
{
    private AnimatorStateInfo stateInfo;
    public override eTransitionType ChangableStates { get; } = eTransitionType.AutoRemoteState;
    public override void Enter(RobotArmController controller)
    {
        controller.ClawAnimator.SetTrigger(RobotArmTriggers.SuccessGrip);
        controller.audioSource.PlayOneShot(controller.audioSource.clip);
    }

    public override void LogicUpdate(RobotArmController controller)
    {
        stateInfo = controller.ClawAnimator.GetCurrentAnimatorStateInfo(0);
        
        if (stateInfo.IsName("GrippedMove"))
        {
            if (stateInfo.normalizedTime >= 1)
            {
                TryChangeState(eTransitionType.AutoRemoteState, controller);
                return;
            }
        }
    }

    public override void Exit(RobotArmController controller)
    {
        
    }
}
