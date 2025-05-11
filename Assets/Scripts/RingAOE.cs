using UnityEngine;

public class RingAOE : MonoBehaviour
{
    public float innerRadius = 1.5f;
    public float outerRadius = 2.5f;
    public float maxRadius = 6f;
    public float expansionSpeed = 5f;
    public float heightThreshold = 1.5f; // Player must jump above this Y height to avoid
    public int damage = 25;

    private float currentRadius = 0.5f;
    private float lifetime = 2f;
    private float age = 0f;

    void Update()
    {
        age += Time.deltaTime;
        currentRadius += expansionSpeed * Time.deltaTime;

        // Scale visual (optional)
        transform.localScale = new Vector3(currentRadius * 2f, 0.1f, currentRadius * 2f);

        if (currentRadius > maxRadius || age > lifetime)
            Destroy(gameObject);
    }

    void OnCollisionEnter(Collision other)
    {
        Debug.Log("A collision has been had.");
        if (other.gameObject.tag == "Player")
        {
            Debug.Log("A collision has been had with the player.");
            other.collider.gameObject.GetComponent<Health>().TakeDamage(damage);
        }
    }
}
