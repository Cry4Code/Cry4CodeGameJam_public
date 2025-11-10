using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private RobotArmController armController;
    [SerializeField] private Tutorial tutorialUI;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private TextMeshProUGUI ScoreText;

    private bool isNewPlayer = false;
    public int Score = 0;
    public int BestScore = 0;
    public int TrashCount = 0;
    private PropDatabase propDatabase;

    private float gameTimer;

    private int currentGamePhase = 1;
    private bool isBbolBbol2Active = false;
    private float spawnInterval;
    
    public BbolBbolController bbolBbolController;
    public BbolBbolController bbolBbolController2;

    public List<PickableProp> activeProps = new List<PickableProp>();
    public List<PickableProp> dropProps = new List<PickableProp>();

    // 버프 중첩 관리를 위한 카운터
    private int activeSpeedBuffs = 0;
    private int activeCargoBuffs = 0;

    private bool isGameOver = false;

    public override void Reinit()
    {

    }

    private async void Start()
    {
        Time.timeScale = 1f;

        propDatabase = await ResourceManager.Instance.LoadAssetAsync<PropDatabase>("PropDatabase", "SO/");
        if (propDatabase == null)
        {
            Debug.LogError("GameManager: PropDatabase가 할당되지 않았습니다!");
            return;
        }

        foreach (var propData in propDatabase.AllProps)
        {
            // PropData에 있는 propName과 path 사용
            if (!string.IsNullOrEmpty(propData.propName))
            {
                await ObjectPoolManager.Instance.RegisterPoolAsync(propData.propName, propData.path);
            }
        }

        Debug.Log("모든 쓰레기 Prop이 오브젝트 풀에 등록되었습니다.");

        // 뽈뽈이 컨트롤러 참조 설정
        bbolBbolController.OnLoadRequested += HandleLoadRequest;
        bbolBbolController2.OnLoadRequested += HandleLoadRequest;
        
        if (PlayerPrefs.GetInt("BestScore") != 0)
        {
            BestScore = PlayerPrefs.GetInt("BestScore");
            isNewPlayer = false;
        }
        else
        {
            PlayerPrefs.SetInt("BestScore", BestScore);
            isNewPlayer = true;
        }

        
        tutorialUI.gameObject.SetActive(isNewPlayer);

    }

    private void OnEnable()
    {
        bbolBbolController2.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        bbolBbolController.OnLoadRequested -= HandleLoadRequest;
        bbolBbolController2.OnLoadRequested -= HandleLoadRequest;
    }

    private void Update()
    {
        if (isGameOver)
        {
            return;
        }

        if (TrashCount >= StageSettings.TRASH_LIMIT)
        {
            isGameOver = true;
            GameOver();
            return;
        }

        gameTimer += Time.deltaTime;

        // 게임 단계(Phase) 결정
        if (currentGamePhase == 1 && gameTimer > StageSettings.GAME_PHASE1_END_TIME) // 30초
        {
            currentGamePhase = 2;
            SpawnBbolBbol(isFirst: false); // 2번째 뽈뽈이 스폰 (또는 활성화)
            Debug.Log("Game Phase 2 시작");

            ShowTutorial();
        }
        else if (currentGamePhase == 2 && gameTimer > StageSettings.GAME_PHASE2_END_TIME) // 50초
        {
            currentGamePhase = 3;
            Debug.Log("Game Phase 3 시작");
            
            ShowTutorial();
        }
        else if (currentGamePhase == 3 && gameTimer > StageSettings.GAME_PHASE3_END_TIME) // 90초
        {
            currentGamePhase = 4;
            Debug.Log("Game Phase 4 시작");
            
            ShowTutorial();
        }


        // 현재 단계에 맞는 스폰 간격 설정
        switch (currentGamePhase)
        {
            case 1: spawnInterval = StageSettings.GAME_PHASE1_CARRY_INTERVAL; // 10초
                break;
            case 2:
            case 3: spawnInterval = StageSettings.GAME_PHASE2_CARRY_INTERVAL; // 8초
                break;
            case 4: spawnInterval = StageSettings.GAME_PHASE4_CARRY_INTERVAL; // 6초
                break;
        }

        // 뽈뽈이 컨트롤러들에게 현재 페이즈에 맞는 행동 주기(interval) 전달
        if (bbolBbolController != null && bbolBbolController.gameObject.activeSelf)
        {
            bbolBbolController.SetLoadRequestInterval(spawnInterval);
        }

        // 2호기가 활성화되었다면 2호기에도 동일한 간격 설정
        if (isBbolBbol2Active && bbolBbolController2 != null && bbolBbolController2.gameObject.activeSelf)
        {
            bbolBbolController2.SetLoadRequestInterval(spawnInterval);
        }
    }

    private void ShowTutorial()
    {
        if (isNewPlayer)
        {
            tutorialUI.SetMaxPageByStage(currentGamePhase);
            tutorialUI.gameObject.SetActive(true);
        }
    }
    private void SpawnBbolBbol(bool isFirst)
    {
        if(isFirst)
        {
            bbolBbolController.gameObject.SetActive(true);
        }
        else
        {
            bbolBbolController2.gameObject.SetActive(true);
        }
    }

    private void HandleLoadRequest(BbolBbolController bbolbbol)
    {
        Debug.Log("GameManager: 뽈뽈이 쓰레기 로드 요청 처리");

        int minProps;
        int maxProps;

        // 현재 게임 페이즈에 따라 적재할 화물(Prop)의 최소/최대 개수 결정
        switch (currentGamePhase)
        {
            case 1: // 1구간 (0~30초)
                minProps = 1;
                maxProps = 3;
                break;
            case 2: // 2구간 (30~50초)
                minProps = 1;
                maxProps = 3;
                break;
            case 3: // 3구간 (50~90초)
                minProps = 2;
                maxProps = 5;
                break;
            case 4: // 4구간 (90초~)
                minProps = 3;
                maxProps = 5;
                break;
            default:
                // 예외 처리: 기본값 설정
                Debug.LogWarning($"HandleLoadRequest: 유효하지 않은 currentGamePhase({currentGamePhase})입니다. 기본값 1~3개로 설정.");
                minProps = 1;
                maxProps = 3;
                break;
        }

        // 화물 증가 버프 적용
        if (activeCargoBuffs > 0)
        {
            int bonusCargo = Random.Range(1, 3); // 1 또는 2
            minProps += bonusCargo;
            maxProps += bonusCargo;
            Debug.Log($"구체 효과 적용! 추가 화물 {bonusCargo}개 (현재 범위: {minProps}~{maxProps})");
        }

        // 해당 범위 내에서 랜덤한 개수 결정
        int propsToLoadCount = Random.Range(minProps, maxProps + 1);

        List<PickableProp> propsToLoad = new List<PickableProp>();
        Debug.Log($"Phase {currentGamePhase}: {propsToLoadCount}개 ({minProps}~{maxProps}) 쓰레기 로드 시도.");

        // 결정된 개수만큼 Prop을 생성하여 리스트에 추가
        for (int i = 0; i < propsToLoadCount; i++)
        {
            PropData data = propDatabase.GetRandomPropData(currentGamePhase);

            if (data == null)
            {
                Debug.LogWarning($"Phase {currentGamePhase}에 해당하는 PropData를 찾을 수 없습니다. (로드 시도: {i + 1}/{propsToLoadCount})");
                continue; // 다음 Prop 로드를 시도
            }

            PickableProp prop = GetProp(data);
            if (prop != null)
            {
                propsToLoad.Add(prop);
            }
            else
            {
                Debug.LogError($"GetProp({data.propName})이 null을 반환했습니다.");
            }
        }

        // 뽈뽈이 컨트롤러에 완성된 쓰레기 리스트 로드 요청
        bbolbbol.LoadProps(propsToLoad);
    }

    private PickableProp GetProp(PropData data)
    {
        var trash = ObjectPoolManager.Instance.GetObject(
            data.propName,
            data.path);

        PickableProp propComponent = trash.GetComponent<PickableProp>();
        if (propComponent != null)
        {
            // PickableProp의 PropData 속성에 스폰할 데이터 주입
            propComponent.PropData = data;

            // 활성 리스트에 추가(효과 발동 및 관리용)
            activeProps.Add(propComponent);
        }
        else
        {
            Debug.LogError($"'{data.propName}' 프리팹에 PickableProp 컴포넌트가 없습니다!");
        }

        return propComponent;
    }

    public void OnPropDestroyed(PickableProp prop)
    {
        if (dropProps.Contains(prop))
        {
            dropProps.Remove(prop);
        }

        TrashCount--;
        Debug.Log($"쓰레기 파괴! (현재: {TrashCount}개)");

        Score++;
        Debug.Log($"[GameManager] Score :  {Score}");

        ScoreText.text = Score.ToString();
        ObjectPoolManager.Instance.ReleaseObject(prop.PropData.propName, prop.PropData.path, prop.gameObject);
    }

    public void DestroyAllProps()
    {
        Debug.Log("캐논 효과: 모든 쓰레기 파괴!");
        List<PickableProp> propsToDestroy = new List<PickableProp>(dropProps);

        foreach (PickableProp prop in propsToDestroy)
        {
            OnPropDestroyed(prop);
        }
    }

    public void DestroyPropsByColor(Color color)
    {
        Debug.Log($"컬러 박스 효과: {color} 색상 쓰레기 파괴!");
        List<PickableProp> propsToDestroy = new List<PickableProp>(dropProps);

        foreach (PickableProp prop in propsToDestroy)
        {
            // PropData의 색상과 비교
            if (prop.PropData != null && prop.PropData.propColor == color)
            {
                OnPropDestroyed(prop);
            }
        }
    }

    public void SpeedUpBbolBbols(float duration)
    {
        Debug.Log($"비행기 효과: 뽈뽈이 속도 증가 ({duration}초)");
        
        StartCoroutine(SpeedBuffCoroutine(duration));
    }

    private IEnumerator SpeedBuffCoroutine(float duration)
    {
        activeSpeedBuffs++;

        // 첫 번째 버프인 경우(중첩이 아닌 시작)에만 속도를 변경
        if (activeSpeedBuffs == 1)
        {
            if (bbolBbolController.gameObject.activeSelf)
                bbolBbolController.SetMoveSpeed(StageSettings.BBOL_BBOL_BUFF_SPEED);
            if (isBbolBbol2Active && bbolBbolController2.gameObject.activeSelf)
                bbolBbolController2.SetMoveSpeed(StageSettings.BBOL_BBOL_BUFF_SPEED);
        }

        yield return new WaitForSeconds(duration);

        activeSpeedBuffs--;

        // 마지막 버프가 끝난 경우(활성 버프 0)에만 속도 원복
        if (activeSpeedBuffs == 0)
        {
            if (bbolBbolController.gameObject.activeSelf)
                bbolBbolController.SetMoveSpeed(StageSettings.BBOL_BBOL_BASE_SPEED);
            if (isBbolBbol2Active && bbolBbolController2.gameObject.activeSelf)
                bbolBbolController2.SetMoveSpeed(StageSettings.BBOL_BBOL_BASE_SPEED);
        }
    }

    public void DecreaseRobotArmSpeed(float duration)
    {
        Debug.Log($"무게추 효과: 로봇팔 속도 감소 ({duration}초)");

        armController.SpeedDebuff(duration);
    }

    public void IncreaseBbolbbolCargo(float duration)
    {
        Debug.Log("구체 효과: 뽈뽈이 운반 화물 수 증가!");

        StartCoroutine(CargoBuffCoroutine(duration));
    }

    private IEnumerator CargoBuffCoroutine(float duration)
    {
        activeCargoBuffs++;
        yield return new WaitForSeconds(duration);
        activeCargoBuffs--;
    }

    public void GameOver()
    {
        Debug.Log("GameOver");

        Debug.Log($"최종 점수: {Score} / 기존 최고 점수: {BestScore}");
        if(Score > BestScore)
        {
            BestScore = Score;
            PlayerPrefs.SetInt("BestScore", BestScore);
            Debug.Log($"최고 점수 갱신! {BestScore}");
        }
        
        Time.timeScale = 0f;

        if (gameOver != null)
        {
            gameOver.gameObject.SetActive(true);
        }
    }
}
