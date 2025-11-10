using UnityEngine;

public enum PropType
{
    None,
    Cube,
    Plane,
    Weight,
    Cannon,
    Sphere
}

public enum PropEffectType
{
    None,
    DestroySameColor,
    BbolBbolSpeedUp,
    RobotArmSpeedDown,
    DestroyAll,
    BbolbbolCargoUp
}

/// <summary>
/// 생성하기 위해 필요한 Prop의 데이터 스크립터블 오브젝트
/// Prop자체의 데이터는 PickableProp에서 관리합니다.
/// </summary>
[CreateAssetMenu(fileName = "PropsData", menuName = "ScriptableObjects/Props/PropsData")]
public class PropData: ScriptableObject
{
    public PropType propType;
    public PropEffectType effectType;

    public string propName;
    public string path; //Resources 폴더 내 경로
    public int maxSpawnCount;
    //생성구간	3 구간 이후
    public int spawnSection;
    // public float spawnProbability; //0~1 사이 값 todo. 랜덤생성할때 필요하면 PropDatabase에서 구현할때 사용.

    public Color propColor = Color.white;

    [Tooltip("스폰 시 최소 스케일 (x,y,z 동일 적용)")]
    public float minScale = 1.0f;
    [Tooltip("스폰 시 최대 스케일 (x,y,z 동일 적용)")]
    public float maxScale = 1.0f;

#if UNITY_EDITOR
    public GameObject prefab;
    
    private void OnValidate()
    {
        this.propName = prefab.name;
        this.path = UnityEditor.AssetDatabase.GetAssetPath(prefab).Replace("Assets/Resources/", "").Replace($"/{prefab.name}.prefab", "/");
    }
#endif
}