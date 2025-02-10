using UnityEngine;

public class EnemyMeleeHandler : MonoBehaviour
{

    [SerializeField] Collider meleeCollider;
    [SerializeField] int dmgMin = 5;
    [SerializeField] int dmgMax = 10;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<Health>() != null)
        {
            InflictDamage(other.gameObject.GetComponent<Health>());
        }
    }

    void InflictDamage(Health enemy)
    {
        int dmg = Random.Range(dmgMin, dmgMax);
        enemy.TakeDamage(dmg);
    }
}
