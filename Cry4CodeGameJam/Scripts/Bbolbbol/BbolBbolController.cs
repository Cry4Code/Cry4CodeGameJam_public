using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class BbolBbolController : MonoBehaviour
{
    [Header("Condition")] 
    [SerializeField] private float intervalToRequestLoad = 10f;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float lastTimeLoadRequested = 0f;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private Transform RobotArmTransform;
    [SerializeField] private LayerMask propLayerMask;
    [SerializeField] private float placementDistanceFromArm;
    [SerializeField] private float itemSizeRadius;
    [SerializeField] private float moveTolerance;

    // Load (스테이지에서 물건을 요청하고 받을 때) 관련 설정
    [SerializeField] private float loadForwardOffset = 0.6f;
    [SerializeField] private float stackVerticalSpacing = 0.1f;

    // 자동 이동용 목적지(인스펙터에서 설정)
    [SerializeField] private float placementHalfAngle = 120f; //
    [SerializeField] private Transform pickupStationTransform;
    [SerializeField] private Transform dropTargetTransform;
    [SerializeField] private float defaultDropDistance = 5f;
    
    private List<PickableProp> carryProps;
    public List<PickableProp> CarryProps => carryProps;
    private IState currentState;

    private bool isFirstRun = true;

    // 캐싱된 상태들
    public BbolBbolIdleState IdleState { get; private set; }
    public BbolBbolMoveToTargetState MoveState { get; private set; }
    public BbolBbolDropState DropState { get; private set; }
    public BbolBbolLoadState LoadState { get; private set; }

    // 외부로 로드 요청을 알리는 이벤트 (StageController/StageManager가 구독하여 물건 리스트를 전달)
    public event System.Action<BbolBbolController> OnLoadRequested;

    // 픽업 도착시 자동으로 로드 요청을 하기 위한 플래그
    private bool pendingLoadOnArrival = false;

    // 외부/상태에서 접근할 프로퍼티
    public NavMeshAgent Agent => navMeshAgent;
    public float MoveTolerance => moveTolerance;
    public float ItemSizeRadius => itemSizeRadius;
    public Transform RobotArm => RobotArmTransform;
    public Transform Transform => transform;

    private void Awake()
    {
        if (navMeshAgent == null) navMeshAgent = GetComponent<NavMeshAgent>();
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        if (navMeshAgent != null)
        {
            navMeshAgent.autoRepath = false;
            navMeshAgent.updatePosition = true;
            navMeshAgent.updateRotation = true;
            navMeshAgent.stoppingDistance = moveTolerance;
        }
        
        IdleState = new BbolBbolIdleState(this);
        MoveState = new BbolBbolMoveToTargetState(this);
        DropState = new BbolBbolDropState(this);
        LoadState = new BbolBbolLoadState(this);

        SetMoveSpeed(moveSpeed);
        lastTimeLoadRequested = 0f;

        SetState(IdleState);
    }

    private void Update()
    {
        currentState?.Tick();
        AutoDecideWhenIdle();
    }

    public void SetState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }

    // 자동 결정: Idle 상태일 때만 동작.
    private void AutoDecideWhenIdle()
    {
        if (currentState != IdleState) return;

        // 첫 번째 실행이 아닐 경우에만 시간 간격(타이머) 체크
        if (!isFirstRun)
        {
            // 마지막 로드 요청 시간으로부터 intervalToRequestLoad만큼 시간이 경과했는지 확인
            if (Time.time - lastTimeLoadRequested < intervalToRequestLoad)
            {
                // 아직 다음 사이클(로드) 시간이 아님
                return;
            }
        }

        isFirstRun = false;

        if (carryProps == null || carryProps.Count == 0)
        {
            // 물건이 없으면 픽업 스테이션으로 이동
            if (pickupStationTransform != null)
            {
                MoveToPickupStation();
            }
            else
            {
                Debug.LogError($"{gameObject.name}: 픽업 스테이션이 설정되지 않았습니다.");
                // SetState(LoadState);
            }
        }
        else
        {
            // 물건이 있으면 드롭 지점으로 이동
            MoveToDropPosition();
        }
    }

    private Vector3 ComputeDropPosition()
    {
        if (dropTargetTransform != null) return dropTargetTransform.position;
        // 기본 드롭은 전면으로 defaultDropDistance 만큼 이동한 지점
        return this.Transform.position + this.Transform.forward * defaultDropDistance;
    }

    private void MoveToPickupStation()
    {
        if (pickupStationTransform == null) return;
        pendingLoadOnArrival = true;
        MoveState.SetTarget(pickupStationTransform.position);
        SetState(MoveState);
    }

    private void MoveToDropPosition()
    {
        Vector3 dropPos;
        
        if(dropTargetTransform != null) dropPos = dropTargetTransform.position;
        else
        {
            TryFindPlacement(out dropPos);
        }
        // Vector3 dropPos = ComputeDropPosition();
        MoveState.SetTarget(dropPos);
        SetState(MoveState);
    }

    // 스테이지에게 로드 요청을 보냄
    public void RequestLoadFromStage()
    {
        // 로드를 요청하는 시점에 마지막 요청 시간 갱신
        // 타이머 리셋
        lastTimeLoadRequested = Time.time;

        OnLoadRequested?.Invoke(this);
    }

    // 스테이지/매니저가 전달한 아이템 리스트를 BbolBbol 전면에 수직으로 쌓아 들고 이동 준비
    public void LoadProps(List<PickableProp> items)
    {
        if (items == null || items.Count == 0)
        {
            Debug.LogWarning("ReceiveItemsToLoad: 전달된 아이템이 없습니다.");
            return;
        }

        // 전면 기준 기본 위치
        Vector3 basePos = this.Transform.position + this.Transform.forward * loadForwardOffset;
        
        // 누적 스택 꼭대기(y 좌표) 시작점: 바닥 기준(컨트롤러 위치 기준)
        float stackTop = basePos.y;
        
        // 물리/충돌 비활성화 및 위치/부모 설정
        for (int i = 0; i < items.Count; i++)
        {
            var p = items[i];
            if (p == null || p.gameObject == null) continue;

            // NavMeshObstacle 끄기
            if (p.NavObstacle != null) p.NavObstacle.enabled = false;
            
            
            var col = p.GetComponent<Collider>();
            if (col != null) col.enabled = false;
            
            // 아이템 실제 높이 계산
            float height = (p.height > 0f) ? p.height : Mathf.Max(0.01f, itemSizeRadius * 2f);
            height = height * this.transform.localScale.y;  // 뽈뽈이 스케일 반영
            // 현재 아이템의 중심 Y 좌표: 스택의 꼭대기에서 아이템 절반만큼 올려서 배치
            float centerY = stackTop + height * 0.5f;
            // 월드 위치 계산 (전면 XZ, 계산한 Y)
            Vector3 targetPos = new Vector3(basePos.x, centerY, basePos.z);

            // 부모를 컨트롤러로 설정(월드 위치 유지 후 위치 강제 설정)
            p.transform.SetParent(this.Transform, true);
            p.transform.position = targetPos;
            p.transform.rotation = Quaternion.LookRotation(this.Transform.forward, Vector3.up);

            // 다음 아이템을 위한 스택 꼭대기 갱신 (현재 중심 + 절반 + 간격)
            stackTop = centerY + height * 0.5f + stackVerticalSpacing;
            
            // 물리 끄기
            p.Rb.isKinematic = true;
            
            // 활성화 보장
            p.gameObject.SetActive(true);
        }

        // 내부 carry list로 설정하고 이동/하차 흐름으로 진행
        this.carryProps = new List<PickableProp>(items);
        StartCarryProps(this.carryProps);
    }

    public void StartCarryProps(List<PickableProp> carryProps)
    {
        this.carryProps = carryProps;
        // bool isValidPlacement = false;
      
        // while (!isValidPlacement)
        // {
            var isValidPlacement = TryFindPlacement(out var placement);
            if (isValidPlacement)
            {
                Vector3 dirToArm = (RobotArmTransform.position - placement);
                if (dirToArm.sqrMagnitude < 1e-6f) dirToArm = transform.forward;
                Vector3 directionFromArm = dirToArm.normalized;
                Vector3 stoppingPosition = placement - directionFromArm * itemSizeRadius;

                // MoveState에 타겟 설정 후 재사용
                MoveState.SetTarget(stoppingPosition);
                SetState(MoveState);
            }
            else
            {
                Debug.LogWarning($"{gameObject.name}: 유효한 배치 위치를 찾지 못했습니다.");
                GameManager.Instance.GameOver();
            }
        // }
    }

    private bool TryFindPlacement(out Vector3 targetPosition)
    {
        targetPosition = Vector3.zero;
        if (RobotArmTransform == null) return false;

        int maxAttempts = 20;
        float halfAngle = placementHalfAngle; // todo. 필요하면 serialized field로 노출

        for (int i = 0; i < maxAttempts; i++)
        {
            // 로컬 전방 기준 부채꼴 각도 샘플링 (단위 벡터)
            float angle = Random.Range(-halfAngle, halfAngle);
            Vector3 localDir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;

            // 로컬->월드 변환
            Vector3 worldDir = RobotArmTransform.TransformDirection(localDir);

            Vector3 potential = RobotArmTransform.position + worldDir * placementDistanceFromArm;
            potential.y = RobotArmTransform.position.y;

            if (!Physics.CheckSphere(potential, itemSizeRadius, propLayerMask))
            { 
                targetPosition = potential;
                return true;
            }
        }

        return false;
    }

    // 이동 완료 시 상태 전환 트리거
    public void OnArrivedAtTarget(Vector3 arrivalPosition)
    {
        if (pendingLoadOnArrival)
        {
            pendingLoadOnArrival = false;
            SetState(LoadState);
            return;
        }

        DropState.SetTarget(arrivalPosition);
        SetState(DropState);
    }
    
    // nav ai agent의 속도 조절
    public void SetMoveSpeed(float speed)
    {
        navMeshAgent.speed = speed;
        navMeshAgent.acceleration = speed;
        moveSpeed = speed;
    }
    
    // interval 조절
    public void SetLoadRequestInterval(float interval)
    {
        intervalToRequestLoad = interval;
    }

#if UNITY_EDITOR
// 수정된 OnDrawGizmos (기존 메서드 대체)
    private void OnDrawGizmos()
    {
        if (RobotArmTransform == null) return;

        Handles.color = Color.cyan;
        Vector3 center = RobotArmTransform.position;

        // 시작 방향: 로컬 -halfAngle를 월드로 변환
        Vector3 from = RobotArmTransform.TransformDirection(Quaternion.Euler(0f, -placementHalfAngle, 0f) * Vector3.forward);
        float sweep = placementHalfAngle * 2f;

        Handles.DrawWireArc(center, Vector3.up, from, sweep, placementDistanceFromArm);

        // 양 끝에서 중심으로 선을 그려 범위 강조
        Vector3 left = center + RobotArmTransform.TransformDirection(Quaternion.Euler(0f, -placementHalfAngle, 0f) * Vector3.forward) * placementDistanceFromArm;
        Vector3 right = center + RobotArmTransform.TransformDirection(Quaternion.Euler(0f, placementHalfAngle, 0f) * Vector3.forward) * placementDistanceFromArm;
        Handles.DrawLine(center, left);
        Handles.DrawLine(center, right);
    }
#endif
}