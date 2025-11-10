using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Flags]
public enum eTransitionType
{
    None = 0,
    IdleState = 1 << 0,
    MoveState = 1 << 1,
    DownState =  1 << 2,
    PickState = 1 << 3,
    AutoRemoteState = 1 << 4,
}

public class RobotArmController : MonoBehaviour
{
    // 로봇 관리용
    [Header("Robot Arm")] 
    public Rigidbody BodyRb;
    public Transform Body;
    public Transform Arm;
    public Transform Hand;
    public float ConvayorRotationAngle;
    public float BodyRotationSpeed;
    public Animator ClawAnimator;

    
    // 속도 디버프 관리용
    public bool hasSpeedDebuff = false;
    public float speedDebuffValue = 0.4f; // 40% 감소
    private Coroutine speedDebuffCoroutine;

    [Header("Robot Arm Initial Value")] 
    public float BodyInitialRotation;
    
    
    
    // StateMachine 관리용 
    private Dictionary<System.Type, BasePlayerState> states; // 상태 저장용
    public Dictionary<string, System.Type> stringStateTypes;
    private BasePlayerState currentState;
    [HideInInspector] public bool CanDown = true;
    [HideInInspector] public bool SuccessGrip = false;
    
    // 파사드 패턴용
    [field: Header("Pacade")]
    [field : SerializeField] public RobotArmChecker Checker { get; private set; }
    [HideInInspector] public RobotArmAction Inputs { get; private set; }
    [SerializeField] public AudioSource audioSource;

    private void Awake()
    {
        Inputs = new RobotArmAction();
        
        stringStateTypes = new  Dictionary<string, System.Type>()
        {
            { "IdleState", typeof(IdleState)},
            { "MoveState", typeof(MoveState)},
            { "DownState", typeof(DownState)},
            { "PickState", typeof(PickState)},
            { "AutoRemoteState", typeof(AutoRemoteState)},
        };
        
        
        states = new Dictionary<System.Type, BasePlayerState>
        {
            { typeof(IdleState), new IdleState() },
            { typeof(MoveState), new MoveState() },
            { typeof(DownState), new DownState() },
            { typeof(PickState), new PickState() },
            { typeof(AutoRemoteState), new AutoRemoteState() }
        };

    }

    private void Start()
    {
        Checker.Init(this);
        ChangeState<IdleState>();
    }

    private void OnEnable()
    {
        Inputs.Enable();
    }

    private void OnDisable()
    {
        Inputs.Disable();
        audioSource.Stop();
    }
    
    private void Update()
    {
        // Debug.Log($"[RobotArm] Current State : {currentState.GetType()}");
        currentState.HandleInput(this);
        currentState.LogicUpdate(this);
    }


    public void ChangeState<T>() where T : BasePlayerState
    {
        currentState?.Exit(this);

        currentState = states[typeof(T)];
        currentState.Enter(this);
    }

    public void ChangeState(Type type)
    {
        currentState?.Exit(this);

        currentState = states[type];
        currentState.Enter(this);
    }

    public bool IsCurrentState<T>() where T : BasePlayerState
    {
        return currentState is T;
    }
    
    
    /// <summary>
    /// 두 각 a, b가 실질적으로 같은 각을 나타내고 있는지 여부
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <param name="tolerance">오차 허용 범위</param>
    /// <returns></returns>
    public bool IsSameAngle(float a, float b, float tolerance = 0.1f)
    {
        a = Mathf.DeltaAngle(0f, a);
        b = Mathf.DeltaAngle(0f, b);
        Debug.Log($"[RobotArm] a : {a}, b : {b}");
    
        return Mathf.Abs(Mathf.DeltaAngle(a, b)) <= tolerance;
    }

    
    /// <summary>
    /// 특정 시간동안 속도 디버프 킴
    /// </summary>
    /// <param name="duration">특정 시간</param>
    public void SpeedDebuff(float duration)
    {
        if (speedDebuffCoroutine != null)
        {
            StopCoroutine(speedDebuffCoroutine);
        }

        speedDebuffCoroutine = StartCoroutine(SpeedDebuffRoutine(duration));
    }

    public IEnumerator SpeedDebuffRoutine(float duration)
    {
        hasSpeedDebuff = true;
        yield return new WaitForSeconds(duration);
        hasSpeedDebuff = false;
    }

    public float GetSpeed()
    {
        return BodyRotationSpeed * (hasSpeedDebuff ? speedDebuffValue : 1f);
    }
}
