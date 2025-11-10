using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class Tutorial : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button nextBtn;
    [SerializeField] private Button prevBtn;
    [SerializeField] private Button closeBtn;
    [Header("Pages")]

    [SerializeField] private GameObject[] pages;
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI pageLabel; // "1 / N" 표기


    protected int pageNum = 0;
    private int maxPageCount = 2;     // 현재 열린 최대 페이지 수 (기본: 1~2페이지)


    private void OnEnable()
    {
        nextBtn.onClick.AddListener(NextPage);
        prevBtn.onClick.AddListener(PrevPage);
        closeBtn.onClick.AddListener(CloseTutorial);

        closeBtn.gameObject.SetActive(false);

        // maxPageCount가 이상한 값이면 기본값 보정
        if (maxPageCount <= 0)
            maxPageCount = 2; // 시작은 1,2 페이지만 열려 있다고 가정

        maxPageCount = Mathf.Clamp(maxPageCount, 1, pages.Length);

        // 현재 pageNum이 범위를 벗어나지 않도록 보정
        pageNum = Mathf.Clamp(pageNum, 0, maxPageCount - 1);

        //pageNum = 0;

        ShowOnly(pageNum);
        UpdateButtonState();
        UpdatePageLabel();

        Time.timeScale = 0f;

    }

    private void OnDisable()
    {
        nextBtn.onClick.RemoveListener(NextPage);
        prevBtn.onClick.RemoveListener(PrevPage);
        closeBtn.onClick.RemoveListener(CloseTutorial);

        Time.timeScale = 1f;
    }

    private void UpdateButtonState()
    {
        // 첫 페이지 → Prev 비활성화
        prevBtn.interactable = (pageNum > 0);

        // 현재 구조에서 마지막 페이지 = maxPageCount - 1
        bool isLast = (pageNum >= maxPageCount - 1);

        // 마지막 페이지면 Next 숨기고 Close 버튼 켜기
        nextBtn.gameObject.SetActive(!isLast);
        closeBtn.gameObject.SetActive(isLast);
    }

    private void ShowOnly(int index)
    {
        if (pages == null || pages.Length == 0)
            return; // 페이지 배열이 비어있으면 그냥 아무것도 안 함

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] == null) continue;          // null인 페이지는 무시
            pages[i].SetActive(i == index);          // index번째 페이지만 true로 켜기
        }
    }

    private void ChangePage(int direction)
    {
        int newPage = pageNum + direction;

        // 0 ~ maxPageCount-1 까지만 허용
        if (newPage < 0 || newPage >= maxPageCount)
            return;

        ShowOnly(newPage);
        pageNum = newPage;

        UpdateButtonState();
        UpdatePageLabel();

    }

    private void UpdatePageLabel()// 다름
    {
        if (pageLabel != null && maxPageCount > 0)
            pageLabel.text = $"{pageNum + 1} / {maxPageCount}";
    }

    private void NextPage()
    {
        ChangePage(+1);
    }

    private void PrevPage()
    {
        ChangePage(-1);
    }
    private void CloseTutorial()
    {

        gameObject.SetActive(false);
    }

    /// <summary>
    /// 스테이지(또는 게임 페이즈)에 따라 "열 수 있는 최대 페이지"를 갱신.
    /// GameManager에서 스테이지 변경 시 호출.
    /// </summary>
    public void SetMaxPageByStage(int stage)
    {
        int targetMax;

        switch (stage)
        {
            case 1:
                targetMax = 2; // 1~2페이지
                break;

            case 2:
                targetMax = 3; // 1~3페이지
                break;

            case 3:
                targetMax = 4; // 1~4페이지
                break;

            case 4:
            default:
                targetMax = 5; // 1~5페이지
                break;
        }

        targetMax = Mathf.Clamp(targetMax, 1, pages.Length);

        // 스테이지가 진행될수록 maxPageCount는 "늘어나기만" 하게 (줄어들지 않게)
        maxPageCount = Mathf.Max(maxPageCount, targetMax);

        // 현재 보고 있던 페이지가 새 범위 밖이면 마지막 페이지로 맞춤
        if (pageNum >= maxPageCount)
            pageNum = maxPageCount - 1;

        // 튜토리얼이 현재 열려있다면 즉시 UI 갱신
        if (gameObject.activeInHierarchy)
        {
            ShowOnly(pageNum);
            UpdateButtonState();
            UpdatePageLabel();
        }
    }
}
