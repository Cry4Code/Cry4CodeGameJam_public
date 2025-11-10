using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DownState : BasePlayerState
{
    private AnimatorStateInfo stateInfo;
    
    public override eTransitionType ChangableStates { get; } = eTransitionType.PickState | eTransitionType.IdleState;
    public override void Enter(RobotArmController controller)
    {
        controller.ClawAnimator.SetTrigger(RobotArmTriggers.TryGrip);
        controller.CanDown = false;
        controller.audioSource.PlayOneShot(controller.audioSource.clip);
    }

    public override void LogicUpdate(RobotArmController controller)
    {
        stateInfo = controller.ClawAnimator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("Grip"))
        {
            if (stateInfo.normalizedTime >= 1)
            {
                if (controller.SuccessGrip)
                {
                    controller.Checker.GripArm();
                    TryChangeState(eTransitionType.PickState, controller);
                    return;
                }
                else
                {
                    controller.ClawAnimator.SetTrigger(RobotArmTriggers.FailGrip);
                    TryChangeState(eTransitionType.IdleState, controller);
                    return;
                }
            }
        }
    }

    public override void Exit(RobotArmController controller)
    {
        controller.SuccessGrip = false;
    }
}
