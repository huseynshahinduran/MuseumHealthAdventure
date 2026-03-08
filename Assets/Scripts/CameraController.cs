using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform targetObj;

    [SerializeField] private float smoothValue;
    [SerializeField] private float minPosX, minPosY;
    [SerializeField] private float maxPosX, maxPosY;

    private void LateUpdate()
    {
        if(transform.position != targetObj.position)
        {
            Vector3 targetPos = new Vector3(targetObj.position.x, targetObj.position.y, transform.position.z);

            targetPos.x = Mathf.Clamp(targetPos.x, minPosX, maxPosX);
            targetPos.y = Mathf.Clamp(targetPos.y, minPosY, maxPosY);

            transform.position = Vector3.Lerp(transform.position, targetPos, smoothValue);
        }
    }

    public void SetTarget(Transform newTarget)
    {
        targetObj = newTarget;
    }
}
