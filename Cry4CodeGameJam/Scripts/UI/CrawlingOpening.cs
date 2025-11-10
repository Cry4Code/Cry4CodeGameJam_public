using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(RectTransform))]
public class CrawlingOpening : MonoBehaviour
{
    public float speed = 20f;              // 스크롤 속도 (유닛/초)
    public float startDelay = 1f;          // 시작 지연
    public float endOffset = 2000f;        // 화면 밖으로 나갈 때까지 이동 거리 (텍스트 길이에 맞춰 조절)
    public AnimationCurve speedCurve = AnimationCurve.Linear(0,1,1,1); // 속도 보정
    public bool autoCalculateOffset = true; // 텍스트 높이에 따라 자동으로 endOffset 계산

    RectTransform rt;
    float totalDistance;
    float traveled = 0f;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
    }

    void Start()
    {

        if (autoCalculateOffset)
        {
            totalDistance = Mathf.Max(endOffset, rt.rect.height * 3f + 1000f);
        }
        else
        {
            totalDistance = endOffset;
        }

        StartCoroutine(ScrollRoutine());
    }

    IEnumerator ScrollRoutine()
    {
        if (startDelay > 0f) yield return new WaitForSeconds(startDelay);

        while (traveled < totalDistance)
        {
            float t = traveled / totalDistance;
            float curveMul = speedCurve.Evaluate(t);
            float delta = speed * curveMul * Time.deltaTime;

            rt.localPosition += new Vector3(0, delta, 0); // 월드 대신 로컬로 이동. Canvas가 기울어져 있으므로 카메라에는 위로 가는 것처럼 보임.
            traveled += delta;
            yield return null;
        }

        OnCrawlComplete();
    }

    void OnCrawlComplete()
    {
        SceneManager.LoadScene("TitleScene");
    }
}
