using UnityEngine;

public abstract class  Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    private static T _instance;

    // 애플리케이션 종료 상태를 확인하기 위한 플래그 
    private static bool isShuttingDown = false;

    public static T Instance
    {
        get 
        {
            // 애플리케이션 종료 중이면 null 반환하여 객체 생성 막음 
            if (isShuttingDown)
            {
                return null;
            }

            if (_instance == null)
            {
                T[] objects = FindObjectsByType<T>(FindObjectsSortMode.None) as T[];
                if (objects.Length > 0)
                {
                    _instance = objects[0];
                    for (int i = 1; i < objects.Length; i++)
                    { 
#if UNITY_EDITOR
                        DestroyImmediate(objects[i].gameObject); //매니저가 다음프레임까지 남아있지 않게 하기 위해서 DestroyImmediate를 사용
#else
                        Destroy(objects[i].gameObject); //런타임에서는 성능을 위해 일반 Destroy 사용
#endif
                    }
                }
                else
                {
                    _instance = Create();
                }
                _instance.Reinit();
            }
            return _instance;
        }
    }

    /// <summary>
    /// 싱글톤 생성시 초기화를 하려면 Awake를 오버라이드 하지 말고 Reinit을 오버라이드 해야합니다.
    /// </summary>
    protected void Awake()
    {
        if (_instance == null)
        {
            // 아직 static 인스턴스가 할당되지 않았다면 현재 인스턴스 할당
            _instance = this as T;
            //DontDestroyOnLoad(gameObject);
            Reinit();
        }
        else if (_instance != this)
        {
            // 그 외의 경우는 모두 중복이므로 현재 게임 오브젝트 파괴
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 싱글톤 인스턴스 초기화 메서드
    /// 싱글톤이 처음 생성되었거나, 필요에 의해 누락된 멤버를 다시 초기화할 때 호출됩니다.
    /// 반복 호출될 수 있으므로, 중복 초기화를 방지하는 로직을 포함해야 합니다.
    /// </summary>
    public abstract void Reinit();

    // OnApplicationQuit 이벤트가 발생하면 종료 플래그 true 설정
    protected virtual void OnApplicationQuit()
    {
        isShuttingDown = true;
    }

    private static T Create()
    {
        GameObject go = new GameObject(typeof(T).Name);
        T result = go.AddComponent<T>();
        
        //DontDestroyOnLoad(go);
        
        return result;
    }
}
