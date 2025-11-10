using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blackhole : MonoBehaviour
{
    public Transform absorbCenter;

    public float pullForce = 10f;
    public float maxSpeed = 15f;
    public float minSize = 0.2f;

    public float absorbDistance = 0.5f;
    public float effectStartDistance = 5f; // 크기 감소가 시작되는 거리
    
    
    private void OnTriggerStay(Collider other)
    {
        Debug.Log("[Blackhole] OnTriggerStay");
        //  props 태그가 아니면 무시
        if (!other.CompareTag("Props"))
            return;

        //  Rigidbody 없으면 무시
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null)
            return;

        //  아직 로봇 팔에 붙어 있는 중이면 무시
        if (rb.isKinematic)
            return;

        // 중심 방향으로 힘 적용
        Vector3 direction = (absorbCenter.position - other.transform.position).normalized;
        float distance = Vector3.Distance(absorbCenter.position, other.transform.position);

        
        // 속도 늘리기
        if (rb.velocity.magnitude < maxSpeed)
        {
            float distanceFactor = Mathf.Clamp01(1f / Mathf.Max(distance, 0.1f));
            rb.AddForce(direction * pullForce * distanceFactor, ForceMode.Acceleration);
        }
        
        // 크기 줄이기
        if (distance < effectStartDistance)
        {
            // 거리 비율 (0=가까움, 1=멀리)
            float t = Mathf.InverseLerp(effectStartDistance, absorbDistance, distance);

            // 스케일 보간 (멀리 있을 땐 1, 가까울수록 minSize)
            float scaleFactor = Mathf.Lerp(1f, minSize, t);
            other.transform.localScale = Vector3.one * scaleFactor;
        }
        
        
    }
}
