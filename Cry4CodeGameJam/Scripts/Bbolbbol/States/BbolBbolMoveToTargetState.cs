using UnityEngine;
using UnityEngine.AI;

public class BbolBbolMoveToTargetState : IState
{
    private readonly BbolBbolController controller;
    private Vector3 target;
    private NavMeshAgent agent;
    private bool hasTarget;
    private bool destinationSet;

    private float maximumMoveTime = 30f;
    private float moveEnteredTime = 0f;

    public BbolBbolMoveToTargetState(BbolBbolController controller)
    {
        this.controller = controller;
    }

    // 재사용을 위해 타겟을 설정하는 메서드
    public void SetTarget(Vector3 newTarget)
    {
        target = newTarget;
        hasTarget = true;

        // 이미 활성 상태라면 즉시 목적지 갱신
        if (agent != null)
        {
            agent.isStopped = false;
            agent.stoppingDistance = controller.MoveTolerance;
            agent.SetDestination(target);
            destinationSet = true;
        }
    }

    public void ClearTarget()
    {
        hasTarget = false;
        destinationSet = false;
    }

    public void Enter()
    {
        Debug.Log($"{controller.gameObject.name} entered: MoveToTarget State. (target: {target.x}, {target.y}, {target.z})");
        
        agent = controller.Agent;
        if (agent == null)
        {
            Debug.LogError("NavMeshAgent null in MoveToTargetState");
            controller.SetState(controller.IdleState);
            return;
        }

        agent.isStopped = false;
        agent.stoppingDistance = controller.MoveTolerance;

        if (!hasTarget)
        {
            Debug.LogWarning("MoveToTargetState Entered without a target");
            controller.SetState(controller.IdleState);
            return;
        }

        moveEnteredTime = Time.time;
        agent.SetDestination(target);
        destinationSet = true;
    }

    public void Tick()
    {
        if (agent == null || !destinationSet) return;

        if (agent.pathPending) return;

        if (agent.pathStatus == NavMeshPathStatus.PathInvalid)
        {
            agent.isStopped = true;
            controller.SetState(controller.IdleState);
            return;
        }

        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            // 도착 알림 (컨트롤러가 Drop 상태로 전환)
            controller.OnArrivedAtTarget(target);
        }
        
        if(Time.time - moveEnteredTime > maximumMoveTime)
        {
            Debug.LogWarning("MoveToTargetState timed out.");
            agent.isStopped = true;
            controller.SetState(controller.IdleState);
            return;
        }
    }

    public void Exit()
    {
        destinationSet = false;
        // agent 유지 (캐싱 상태에서는 agent는 재사용 가능)
    }
}
