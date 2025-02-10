using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] int dmgMin = 2;
    [SerializeField] int dmgMax = 5;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Health>() != null)
        {
            // deal damage
            InflictDamage(collision.gameObject.GetComponent<Health>());
        }

        // destroy self
    }

    void InflictDamage(Health enemy)
    {
        int dmg = Random.Range(dmgMin, dmgMax);
        enemy.TakeDamage(dmg);
    }
}
