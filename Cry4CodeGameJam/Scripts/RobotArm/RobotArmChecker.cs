using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotArmChecker : MonoBehaviour
{
    public GameObject grippedObject = null;
    public GameObject canGripObject = null;
    private RobotArmController controller;

    public void Init(RobotArmController controller)
    {
        this.controller = controller;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Tags.Props) && controller.IsCurrentState<DownState>() && canGripObject == null)
        {
            Debug.Log($"[RobotArm] Grip Object Ready");
            controller.SuccessGrip = true;
            canGripObject = other.gameObject;
        }
    }

    public void GripArm()
    {
        Debug.Log($"[RobotArm] Start Grip");
        grippedObject = canGripObject;
        grippedObject.transform.SetParent(transform);
        grippedObject.transform.localPosition = Vector3.zero;
        if (grippedObject.TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = true;
        }
        
        canGripObject = null;
    }

    public void ReleaseArm()
    {
        grippedObject.transform.SetParent(null);
        if (grippedObject.TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = false;
        }

        if (grippedObject.TryGetComponent(out PickableProp pp))
        {
            pp.ActivateEffect();
        }
        grippedObject = null;
    }

}
