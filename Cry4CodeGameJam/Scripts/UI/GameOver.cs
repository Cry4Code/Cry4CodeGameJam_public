using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    [SerializeField] private Button retryButton;
    [SerializeField] private Button exitButton;

    [SerializeField] private string sceneToLoad = "InGameScene";
    [SerializeField] private TextMeshProUGUI bestScoreText;



    private void OnEnable()
    {
        retryButton.onClick.AddListener(RestartGame);
        exitButton.onClick.AddListener(ExitGame);

        bestScoreText.text = PlayerPrefs.GetInt("BestScore").ToString();
    }


    private void OnDisable()
    {
        retryButton.onClick.RemoveListener(RestartGame);
        exitButton.onClick.RemoveListener(ExitGame);
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(sceneToLoad);
    }

    private void ExitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #endif
        Application.Quit();
    }

}
