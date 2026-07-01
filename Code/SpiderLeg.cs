using UnityEngine;
using System.Collections;

public class SpiderLeg : MonoBehaviour
{
    [Header("Configuration")]
    public Transform ikTarget;       
    public LayerMask groundLayer;    
    
    [Header("Réglages Marche")]
    public float stepDistance = 0.5f;     
    public float stepHeight = 0.3f;   
    public float stepDuration = 0.2f; 
    public float stepOvershoot = 0.2f; 

    private bool isMoving = false;
    
    public bool IsMoving { get { return isMoving; } } 

    void Start()
    {
        ProjectToGround();
    }

    void Update()
    {
        if (isMoving) return;

        Vector3 idealPos = GetGroundPosition();

        float currentDist = Vector3.Distance(ikTarget.position, idealPos);

        if (currentDist > stepDistance)
        {
            Vector3 targetPos = idealPos + (idealPos - ikTarget.position).normalized * stepOvershoot;
            
            StartCoroutine(MoveLeg(targetPos));
        }
    }

    Vector3 GetGroundPosition()
    {
        RaycastHit hit;
        Vector3 origin = transform.position + Vector3.up * 3.0f; 
        
        if (Physics.Raycast(origin, Vector3.down, out hit, 10.0f, groundLayer))
        {
            return hit.point;
        }
        
        return ikTarget.position; 
    }

    void ProjectToGround()
    {
        ikTarget.position = GetGroundPosition();
    }

    void OnDrawGizmos()
    {
        if (ikTarget != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, ikTarget.position);
        }
    }

    IEnumerator MoveLeg(Vector3 destination)
    {
        isMoving = true;
        
        Vector3 startPos = ikTarget.position;
        float elapsed = 0f;

        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime / stepDuration;
            
            Vector3 currentPos = Vector3.Lerp(startPos, destination, elapsed);
            
            currentPos.y += Mathf.Sin(elapsed * Mathf.PI) * stepHeight;

            ikTarget.position = currentPos;

            yield return null;
        }

        ikTarget.position = destination;
        isMoving = false;
    }
}