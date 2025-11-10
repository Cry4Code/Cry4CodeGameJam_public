using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGM : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    private void OnDisable()
    {
        audioSource.Stop();
    }
}
