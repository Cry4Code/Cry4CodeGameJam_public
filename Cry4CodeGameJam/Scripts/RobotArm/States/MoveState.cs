using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveState : BasePlayerState
{

    public Vector3 RotationAxis = Vector3.up;
    private float currentAngle = 0f; 
    private float targetAngle = 0f;  
    public override eTransitionType ChangableStates { get; } = eTransitionType.IdleState | eTransitionType.DownState;
    public override void Enter(RobotArmController controller)
    {
        currentAngle = controller.Body.localRotation.eulerAngles.y;
        targetAngle = currentAngle;
    }

    public override void HandleInput(RobotArmController controller)
    {
        // A, D 키 입력 (axisInput) 기준으로 목표 회전 각도 변경
        if (axisInput != 0)
        {
            float deltaAngle = axisInput * controller.GetSpeed() * Time.deltaTime;
            targetAngle += deltaAngle;
            
        }
        
        base.HandleInput(controller);
    }

    public override void LogicUpdate(RobotArmController controller)
    {
        currentAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, controller.GetSpeed() * 0.5f); // 보간
        Debug.Log($"[RobotArm] TargetAngle: {targetAngle},  CurrentAngle: {currentAngle}");
        controller.Body.localRotation = Quaternion.AngleAxis(currentAngle, RotationAxis);
    }

    public override void Exit(RobotArmController controller)
    {
        
    }
}
