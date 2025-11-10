using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoRemoteState : BasePlayerState
{
    private AnimatorStateInfo stateInfo;
    
    private float currentAngle;
    private float targetAngle = 0f;  

    private bool startDown = false;
    private bool isDownDone = false;
    
    public override eTransitionType ChangableStates { get; } = eTransitionType.IdleState;
    public override void Enter(RobotArmController controller)
    {
        currentAngle = controller.transform.rotation.eulerAngles.y;
        targetAngle = controller.ConvayorRotationAngle;
        
        startDown = false;
        isDownDone = false;
    }

    public override void LogicUpdate(RobotArmController controller)
    {
        currentAngle = controller.Body.localRotation.eulerAngles.y;
        // Debug.Log($"[RobotArm] StartDown : {startDown}, isDownDone : {isDownDone}, TargetAngle : {targetAngle}, CurrentAngle : {currentAngle}");
        
        if(!isDownDone) // 내리고 나서 원래 각도 (-90)으로 돌리기 전
        {
            if (!startDown) // 내리기 시작도 안함
            {

                bool reachedConvayor = controller.IsSameAngle(targetAngle, currentAngle);
                
                if (reachedConvayor) // 컨베이어 벨트에 도착함
                {
                    startDown = true;
                    controller.ClawAnimator.SetTrigger(RobotArmTriggers.Release);
                }
                else // 컨베이어 벨트로 이동 중
                {
                    float delta = controller.GetSpeed() * Time.deltaTime;
                    float nextAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, delta);
                    controller.Body.localRotation = Quaternion.Euler(0, nextAngle, 0);
                }
            }
            else // 내리기 시작
            {
                stateInfo = controller.ClawAnimator.GetCurrentAnimatorStateInfo(0);

                if (stateInfo.IsName("Release"))
                {
                    if (stateInfo.normalizedTime >= 1f)
                    {
                        controller.Checker.ReleaseArm();
                        isDownDone = true;
                    }
                }
                else return;
            }
            
        }
        else // 내리고 나서 원래 각도로 돌아가기
        {
            // 원래 각도로 돌아갔으면 Idle로 
            if (controller.IsSameAngle(currentAngle, controller.BodyInitialRotation))
            {
                TryChangeState(eTransitionType.IdleState, controller);
                return;
            }
            
            float delta = controller.GetSpeed() * Time.deltaTime;
            float nextAngle = Mathf.MoveTowardsAngle(currentAngle, controller.BodyInitialRotation, delta);
            controller.Body.localRotation = Quaternion.Euler(0f, nextAngle, 0f);
        }
    }

    public override void Exit(RobotArmController controller)
    {
        
    }
}
