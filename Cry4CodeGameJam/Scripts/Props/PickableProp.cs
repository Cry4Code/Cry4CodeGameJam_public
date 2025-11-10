using UnityEngine;
using UnityEngine.AI;

public class PickableProp : MonoBehaviour
{
    private PropData propData;
    public PropData PropData
    {
        get { return propData; }
        set
        {
            propData = value; // 데이터 저장하고
            ApplyVisualsFromData(); // 데이터에 기반한 시각적 업데이트
        }
    }

    [field: SerializeField] public PropType PropType { get; private set; }
    [field: SerializeField] public float Weight { get; private set; }
    public float height { get; private set; }

    [SerializeField] private Renderer renderer;
    [SerializeField] private int materialIndexToChange = 0;
    private MaterialPropertyBlock propBlock;

    public Rigidbody Rb;
    public NavMeshObstacle NavObstacle;
    public Collider collider;

    private Vector3 initialScale;

    private void Awake()
    {
        if (PropType == PropType.None)
        {
            Debug.LogWarning($"{gameObject.name}의 PickableProp이 초기화되지 않았습니다.");
        }

        if (renderer == null)
        {
            renderer = GetComponent<Renderer>();
        }

        if (Rb == null)
        {
            Rb = GetComponent<Rigidbody>();
        }

        if (NavObstacle == null)
        {
            NavObstacle = GetComponent<NavMeshObstacle>();
        }
        
        if (collider == null)
        {
            collider = GetComponent<Collider>();
        }

        // MaterialPropertyBlock 초기화
        propBlock = new MaterialPropertyBlock();

        initialScale = transform.localScale;
        
        // 스케일이 바뀌었으므로 높이 재계산 (안정성)
        CalculateHeight();
    }

    private void OnDisable()
    {
        // 스케일을 원래 값으로 리셋
        transform.localScale = initialScale;

        // 색상도 리셋
        if (renderer != null && propBlock != null)
        {
            renderer.GetPropertyBlock(propBlock, materialIndexToChange);
            propBlock.SetColor("_BaseColor", Color.white);
            renderer.SetPropertyBlock(propBlock, materialIndexToChange);
        }
        
        // 스케일이 바뀌었으므로 높이 재계산 (안정성)
        CalculateHeight();
    }

    private void ApplyVisualsFromData()
    {
        if (propData == null || renderer == null)
        {
            return;
        }

        // Renderer 색상 변경
        // 머티리얼을 공유하면서 이 오브젝트의 속성만 덮어씀(성능에 유리)
        renderer.GetPropertyBlock(propBlock, materialIndexToChange); // 현재 블록 상태 가져오기
        propBlock.SetColor("_BaseColor", propData.propColor); // "_BaseColor" 속성에 색상 설정
        renderer.SetPropertyBlock(propBlock, materialIndexToChange); // 덮어쓴 블록 적용

        // 스케일 변경
        float scaleMultiplier;
        if (propData.minScale == propData.maxScale)
        {
            scaleMultiplier = propData.minScale; // min/max 같으면 그 값 사용
        }
        else
        {
            // minScale과 maxScale 사이의 랜덤 값 적용
            scaleMultiplier = Random.Range(propData.minScale, propData.maxScale);
        }

        // 원본 스케일에 랜덤 배율 곱함
        // x, y, z 스케일을 동일하게 설정
        transform.localScale = initialScale * scaleMultiplier;
        
        // 스케일이 바뀌었으므로 높이 재계산
        CalculateHeight();
    }

    public void ActivateEffect()
    {
        if (PropData == null)
        {
            return;
        }

        switch (PropData.effectType)
        {
            case PropEffectType.DestroySameColor:
                GameManager.Instance.DestroyPropsByColor(propData.propColor);
                break;
            case PropEffectType.BbolBbolSpeedUp:
                GameManager.Instance.SpeedUpBbolBbols(5f); // 5초간 속업
                break;
            case PropEffectType.RobotArmSpeedDown:
                GameManager.Instance.DecreaseRobotArmSpeed(5f);
                break;
            case PropEffectType.DestroyAll:
                GameManager.Instance.DestroyAllProps();
                break;
            case PropEffectType.BbolbbolCargoUp:
                GameManager.Instance.IncreaseBbolbbolCargo(10f);
                break;
            case PropEffectType.None:
            default:
                // 아무 효과 없음
                break;
        }
    }
    
    private void CalculateHeight()
    {
        float h = 0.01f;

        // Renderer 바운드 우선 (자식 포함)
        var rends = GetComponentsInChildren<Renderer>();
        if (rends != null && rends.Length > 0)
        {
            Bounds b = rends[0].bounds;
            for (int i = 1; i < rends.Length; i++)
            {
                b.Encapsulate(rends[i].bounds);
            }
            h = Mathf.Max(0.01f, b.size.y);
            height = h;
            return;
        }

        // Renderer가 없으면 Collider 바운드 사용
        var col = GetComponentInChildren<Collider>();
        if (col != null)
        {
            h = Mathf.Max(0.01f, col.bounds.size.y);
            height = h;
            return;
        }

        // 둘 다 없으면 로컬 스케일 기준으로 근사
        height = Mathf.Max(0.01f, transform.lossyScale.y);
    }
    
    #if UNITY_EDITOR
    void OnDrawGizmos()
    {
        //높이 시각화
        Gizmos.color = Color.yellow;
        Vector3 basePosition = transform.position;
        Gizmos.DrawLine(basePosition, basePosition + Vector3.up * height);
    }
    #endif
}
