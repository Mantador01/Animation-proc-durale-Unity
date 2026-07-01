using UnityEngine;

public class SpiderBodyBalancer : MonoBehaviour
{
    [Header("Les 4 Cibles au Sol")]
    public Transform targetFL; 
    public Transform targetFR; 
    public Transform targetBL; 
    public Transform targetBR; 

    [Header("Réglages")]
    public float bodyHeight = 1.5f; 
    public float smoothTime = 10.0f; 
    void Update()
    {
        AdjustBodyPosition();
        AdjustBodyRotation();
    }

    void AdjustBodyPosition()
    {
        Vector3 averageFootPosition = (targetFL.position + targetFR.position + targetBL.position + targetBR.position) / 4.0f;

        Vector3 targetPosition = averageFootPosition + Vector3.up * bodyHeight;

        Vector3 finalPos = new Vector3(transform.position.x, targetPosition.y, transform.position.z);

        transform.position = Vector3.Lerp(transform.position, finalPos, Time.deltaTime * smoothTime);
    }

    void AdjustBodyRotation()
    {
        Vector3 v1 = targetFR.position - targetBL.position;
        Vector3 v2 = targetFL.position - targetBR.position;
        Vector3 surfaceNormal = Vector3.Cross(v1, v2).normalized;

        if (surfaceNormal == Vector3.zero) surfaceNormal = Vector3.up;

        Vector3 forwardOnSlope = Vector3.ProjectOnPlane(transform.forward, surfaceNormal).normalized;

        Quaternion targetRotation = Quaternion.LookRotation(forwardOnSlope, surfaceNormal);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * smoothTime);
    }
}