using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackHoleCore : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    
   private void OnCollisionEnter(Collision other)
   {
       if (!other.gameObject.CompareTag("Props")) return;
       if (!other.gameObject.TryGetComponent(out PickableProp pp)) return;
      
       GameManager.Instance.OnPropDestroyed(pp);
       audioSource.PlayOneShot(audioSource.clip);
   }
}
