using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// PropData들을 관리하는 데이터베이스 스크립터블 오브젝트
/// </summary>
[CreateAssetMenu(fileName = "PropDatabase", menuName = "ScriptableObjects/Props/PropsDatabase")]
public class PropDatabase : ScriptableObject
{
    public List<PropData> AllProps => propDataList;

    [SerializeField] private List<PropData> propDataList = new ();

    // 가중치 아이템을 담을 간단한 헬퍼 클래스
    private class WeightedProp
    {
        public PropData prop;
        public float weight;

        public WeightedProp(PropData prop, float weight)
        {
            this.prop = prop;
            this.weight = weight;
        }
    }

    public PropData GetRandomPropData()
    {
        return propDataList[Random.Range(0, propDataList.Count)];
    }

    /// <summary>
    /// 현재 게임 단계(Phase)에 맞는 PropData를 가중치 랜덤으로 반환
    /// </summary>
    public PropData GetRandomPropData(int gamePhase)
    {
        List<WeightedProp> spawnList = new List<WeightedProp>();

        // normalBox 찾기
        List<PropData> normalBoxes = new List<PropData>();
        foreach (PropData p in propDataList)
        {
            if (p.propType == PropType.Cube && p.effectType == PropEffectType.None)
            {
                normalBoxes.Add(p);
            }
        }

        // colorBoxes 찾기
        List<PropData> colorBoxes = new List<PropData>();
        foreach (PropData p in propDataList)
        {
            if (p.propType == PropType.Cube && p.effectType == PropEffectType.DestroySameColor)
            {
                colorBoxes.Add(p);
            }
        }

        PropData airplane = GetPropDataByType(PropType.Plane);
        PropData weight = GetPropDataByType(PropType.Weight);
        PropData cannon = GetPropDataByType(PropType.Cannon);
        PropData sphere = GetPropDataByType(PropType.Sphere);

        switch (gamePhase)
        {
            case 1: // 박스 오브젝트만 생성
                AddToList(spawnList, normalBoxes, 1f);
                break;

            case 2: // 박스 : 컬러박스 = 9 : 1
                AddToList(spawnList, normalBoxes, 9f);
                AddToList(spawnList, colorBoxes, 1f); // 컬러박스 리스트(빨강, 파랑 등) 전체 가중치 1
                break;

            case 3: // 박스 : 컬러박스 : 비행기 = 9 : 0.5 : 0.5
                AddToList(spawnList, normalBoxes, 9f);
                AddToList(spawnList, colorBoxes, 0.5f);
                if (airplane != null) spawnList.Add(new WeightedProp(airplane, 0.5f));
                break;

            case 4: // 6 : 2 : 0.25 : 1.25 : 0.25 : 0.25
                AddToList(spawnList, normalBoxes, 6f);
                AddToList(spawnList, colorBoxes, 2f);
                if (airplane != null) spawnList.Add(new WeightedProp(airplane, 0.25f));
                if (weight != null) spawnList.Add(new WeightedProp(weight, 0.25f));
                if (cannon != null) spawnList.Add(new WeightedProp(cannon, 1.25f));
                if (sphere != null) spawnList.Add(new WeightedProp(sphere, 0.25f));
                break;
        }

        return GetWeightedRandom(spawnList);
    }

    // List<PropData>의 아이템들을 가중치를 나눠서 spawnList에 추가
    private void AddToList(List<WeightedProp> spawnList, List<PropData> props, float totalWeight)
    {
        if (props == null || props.Count == 0)
        {
            return;
        }

        float weightPerProp = totalWeight / props.Count;
        foreach (PropData prop in props)
        {
            if (prop != null)
            {
                spawnList.Add(new WeightedProp(prop, weightPerProp));
            }
        }
    }

    // 가중치 랜덤 로직
    private PropData GetWeightedRandom(List<WeightedProp> weightedList)
    {
        if (weightedList == null || weightedList.Count == 0)
        {
            return null;
        }

        float totalWeight = 0;
        foreach (var item in weightedList)
        {
            totalWeight += item.weight;
        }

        float randomValue = Random.Range(0, totalWeight);
        float cumulativeWeight = 0;

        foreach (var item in weightedList)
        {
            cumulativeWeight += item.weight;
            if (randomValue <= cumulativeWeight)
            {
                return item.prop;
            }
        }

        return weightedList[weightedList.Count - 1].prop;
    }

    public PropData GetPropDataByType(PropType type)
    {
        return propDataList.Find(propData => propData.propType == type);
    }
    
    // public PropData GetAnItemIdByDropRate()
    // {
    //     return default;
    // }
    
#if UNITY_EDITOR
    [ContextMenu("Reset Props Data List")]
    private void ResetList()
    {
        propDataList.Clear();
    }
    
    [ContextMenu("Auto Populate Effects")]
    private void AutoPopulateItems()
    {
        propDataList.Clear();
        string[] guids = AssetDatabase.FindAssets("t:PropData", new[] { "Assets/09. ScriptableObjects/Props" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            PropData propDataData = AssetDatabase.LoadAssetAtPath<PropData>(path);
            if (propDataData != null && !propDataList.Contains(propDataData))
            {
                propDataList.Add(propDataData);
            }
        }
        EditorUtility.SetDirty(this);

        Debug.Log($"Auto populated {propDataList.Count} effects.");
    }

#endif
}
