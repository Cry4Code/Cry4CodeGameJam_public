using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BasePlayerState
{
    protected float axisInput;
    
    public abstract eTransitionType ChangableStates { get; }
    
    public abstract void Enter(RobotArmController controller); // 상태 변화했을 때 돌아감 

    public virtual void HandleInput(RobotArmController controller)  // 입력에 따른 상태 전환 등을 처리
    {
        axisInput = controller.Inputs.RobotArm.Rotation.ReadValue<float>();

        if (axisInput != 0)
        {
            TryChangeState(eTransitionType.MoveState, controller);
            return;
        }
        else if (controller.IsCurrentState<MoveState>())
        {
            TryChangeState(eTransitionType.IdleState, controller);
            return;
        }

        if (controller.Inputs.RobotArm.Picking.triggered && controller.CanDown)
        {
            TryChangeState(eTransitionType.DownState, controller);
            return;
        }
    }
    public abstract void LogicUpdate(RobotArmController controller); // 실제 로직이 돌아가는 부분
    public abstract void Exit(RobotArmController controller); // 상태에서 나갈 때 돌아감
    
    public bool CanChangeTo(eTransitionType next)
    {
        return ChangableStates.HasFlag(next);
    }

    public void TryChangeState(eTransitionType next, RobotArmController controller)
    {
        if (ChangableStates.HasFlag(next))
        {
            System.Type type = controller.stringStateTypes[next.ToString()];
            controller.ChangeState(type);
        }
    }
}
