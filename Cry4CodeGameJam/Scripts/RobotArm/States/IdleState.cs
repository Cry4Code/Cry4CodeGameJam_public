using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : BasePlayerState
{
    private AnimatorStateInfo stateInfo;
    
    public override eTransitionType ChangableStates { get; } = eTransitionType.MoveState | eTransitionType.DownState;
    public override void Enter(RobotArmController controller)
    {
        

    }

    public override void LogicUpdate(RobotArmController controller)
    {
        if (!stateInfo.IsName("Grip")) controller.CanDown = true;
    }

    public override void Exit(RobotArmController controller)
    {
        
    }
}
