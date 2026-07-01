using UnityEngine;

public class HeadLook : MonoBehaviour
{
    [Header("Configuration")]
    public Transform target;      
    public Transform body;  
    
    [Header("Réglages")]
    public float turnSpeed = 5.0f;      
    public float maxAngle = 60.0f;  
    
    [Header("Ajustement")]
    public Vector3 rotationOffset = Vector3.zero; 

    void LateUpdate()
    {
        if (target == null || body == null) return;

        LookAtTarget();
    }

    void LookAtTarget()
    {
        Vector3 directionToTarget = target.position - transform.position;

        float angle = Vector3.Angle(body.forward, directionToTarget);

        if (angle < maxAngle)
        {
            Quaternion targetRot = Quaternion.LookRotation(directionToTarget);
            
            targetRot *= Quaternion.Euler(rotationOffset);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * turnSpeed);
        }
        else
        {
            Quaternion bodyRot = Quaternion.LookRotation(body.forward);
            
            bodyRot *= Quaternion.Euler(rotationOffset);

            transform.rotation = Quaternion.Slerp(transform.rotation, bodyRot, Time.deltaTime * turnSpeed);
        }
    }
}