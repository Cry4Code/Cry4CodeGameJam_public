using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ResourceManager : Singleton<ResourceManager>
{
    private Dictionary<string, Object> assetPool = new Dictionary<string, Object>();
    
    public override void Reinit()
    {
        return; //ResourceManager에서는 초기화 작업이 필요없음
    }
    
    public T LoadAsset<T>(string assetName,string path) where T : Object
    {
        string assetPath = path + assetName;

        if (assetPool.TryGetValue(assetPath, out Object cached)
            && cached is T cachedT)
        {
            return cachedT;
        }
        
        var asset = Resources.Load<T>(assetPath);
        if (asset == null)
        {
            Debug.LogWarning($"{assetPath} 를 불러오기에 실패했습니다.");
            return default;
        }
        
        assetPool[assetPath] = asset;
        return asset;
    }

    public async UniTask<T> LoadAssetAsync<T>(string assetName, string path) where T : Object
    {
        string assetPath = path + assetName;

        // 캐시된 에셋이 있는지 확인
        if(assetPool.TryGetValue(assetPath, out Object cachedAsset)
           && cachedAsset is T cachedAssetT)
        {
            return cachedAssetT;
        }
        
        // 캐시된 에셋이 없으면 비동기 로드
        var op = Resources.LoadAsync<T>(assetPath);
        await UniTask.WaitUntil(() => op.isDone);

        var obj = op.asset as T;
        if (obj == null)
        {
            Debug.LogWarning($"{assetPath} 를 불러오기에 실패했습니다.");
            return default;
        }
        
        assetPool[assetPath] = obj;
        return obj;
    }

    /// <summary>
    /// 간단하게 풀을 정리합니다.
    /// todo. 추후 비동기 클리어, 특정 에셋만 클리어 등 기능을 추가해야합니다.
    /// </summary>
    public void ClearPool()
    {
        assetPool.Clear();
        Resources.UnloadUnusedAssets();
    }
}