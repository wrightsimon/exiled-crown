using UnityEngine;

public class PlayerInteractionController : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRadius = 1.5f;
    [SerializeField] private bool showDebugVisuals = true;

    [SerializeField] private Transform interactionPoint;
    [SerializeField] private float timeToForget = 1f;
    private float currentTime = 0f;
    GameObject closestInteractable;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        var hitColliders = Physics.OverlapSphere(interactionPoint.position, detectionRadius);
        float shortestDistance = 5f;
        foreach (var hit in hitColliders)
        {
            if (hit.gameObject.tag == "NPC")
            {
                //Debug.Log("Player is within range of NPC");
                // check the distance
                float dist = (transform.position - hit.gameObject.transform.position).magnitude;
                // if smaller than current shortestdistance, 
                // enable image and store reference
                if (dist <= shortestDistance)
                {
                    shortestDistance = dist;
                    closestInteractable = hit.gameObject;
                    closestInteractable.GetComponent<Interactable>().EnableImage();
                    currentTime = timeToForget;
                }
            }
        }

        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
        }
        else if (currentTime <= 0 && closestInteractable != null)
        {
            UIEventManager.InteractionEnded(closestInteractable.GetComponent<Interactable>());
            closestInteractable = null;
        }
    }

    private void OnDrawGizmos()
    {
        if (!showDebugVisuals || this.enabled == false) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(interactionPoint.position, detectionRadius);

    }

    public void Interact()
    {
        if (closestInteractable != null)
        {
            //Debug.Log("Interacting with " + closestInteractable.name);
            closestInteractable.GetComponent<Interactable>().OnInteract();
        }
    }
}
