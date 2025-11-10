using UnityEngine;

public class BbolBbolDropState : IState
{
    private readonly BbolBbolController controller;
    private Vector3 dropTarget;
    private bool hasTarget;

    public BbolBbolDropState(BbolBbolController controller)
    {
        this.controller = controller;
    }

    public void SetTarget(Vector3 target)
    {
        dropTarget = target;
        hasTarget = true;
    }

    public void ClearTarget()
    {
        hasTarget = false;
    }

    public void Enter()
    {
        Debug.Log($"{controller.gameObject.name} entered: Drop State. (target: {dropTarget.x}, {dropTarget.y}, {dropTarget.z})");
        if (!hasTarget)
        {
            Debug.LogWarning("DropState Entered without a target");
            controller.SetState(controller.IdleState);
            return;
        }

        // 로봇암 바라보기
        Vector3 lookAt = controller.RobotArm.position;
        lookAt.y = controller.Transform.position.y;
        controller.Transform.LookAt(lookAt);

        // 실제 하차 처리 호출
        DropCarryPropsAt(dropTarget);

        // 하차 후 대기 상태로 전환
        controller.SetState(controller.IdleState);
    }

    public void Tick() { }

    public void Exit()
    {
        hasTarget = false;
    }
    
    // 실제 하차 로직: carryProps 처리 등
    public void DropCarryPropsAt(Vector3 dropPosition)
    {
        var carryProps = controller.CarryProps;
        if (carryProps == null || carryProps.Count == 0)
        {
            return;
        }

        float spreadRadius = 0.5f;
        float layerOffset = 0.05f;

        for (int i = 0; i < carryProps.Count; i++)
        {
            var p = carryProps[i];
            if (p == null || p.gameObject == null) continue;

            // 부모 해제
            p.transform.SetParent(null, true);

            // 물리 복원
            if (p.Rb != null)
            {
                p.Rb.isKinematic = false;
                p.Rb.velocity = Vector3.zero;
                p.Rb.angularVelocity = Vector3.zero;
            }

            // 충돌체 복원
            var col = p.GetComponent<Collider>();
            if (col != null) col.enabled = true;

            // NavMeshObstacle 복원(있다면)
            if (p.NavObstacle != null) p.NavObstacle.enabled = true;

            // 활성화 보장
            p.gameObject.SetActive(true);

            // 쓰레기 카운트 증가(GameOver 조건)
            GameManager.Instance.TrashCount++;
            if (GameManager.Instance.activeProps.Contains(p))
            {
                GameManager.Instance.activeProps.Remove(p);
            }

            GameManager.Instance.dropProps.Add(p);
        }

        // 내부 리스트 정리
        carryProps.Clear();
    }
}