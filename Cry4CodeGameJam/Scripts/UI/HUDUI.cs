using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDUI : MonoBehaviour
{
    [SerializeField] private Button openTutorialBtn;
    [SerializeField] private GameObject tutorial;



    private void OnEnable()
    {
        openTutorialBtn.onClick.AddListener(OpenTutorial);
    }

    private void OnDisable()
    {
        openTutorialBtn.onClick.RemoveListener(OpenTutorial);
    }



    private void OpenTutorial()
    {
        if (!tutorial.activeSelf)
        {
            tutorial.SetActive(true);
        }
    }


}
