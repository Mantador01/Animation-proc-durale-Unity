using UnityEngine;

public class CharacterLook : MonoBehaviour
{
    [Header("Cible")]
    public Transform target; 

    [Header("Réglages")]
    [Range(0, 1)] public float globalWeight = 1.0f; 
    [Range(0, 1)] public float bodyWeight = 0.2f;   
    [Range(0, 1)] public float headWeight = 1.0f;
    
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnAnimatorIK(int layerIndex)
    {
        if (animator == null || target == null) return;

        animator.SetLookAtWeight(globalWeight, bodyWeight, headWeight, 1.0f, 0.5f);

        animator.SetLookAtPosition(target.position);
    }
}