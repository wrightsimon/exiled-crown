using UnityEngine;

public class PlayerInteractionController : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRadius = 1.5f;
    [SerializeField] private bool showDebugVisuals = true;
    [SerializeField] private Transform interactionPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        var hitColliders = Physics.OverlapSphere(interactionPoint.position, detectionRadius);
        foreach (var hit in hitColliders)
        {
            if (hit.gameObject.tag == "NPC")
            {
                Debug.Log("Player is within range of NPC");
            }
        }
    }
    
    private void OnDrawGizmos()
    {
        if (!showDebugVisuals || this.enabled == false) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(interactionPoint.position, detectionRadius);

    }
}
