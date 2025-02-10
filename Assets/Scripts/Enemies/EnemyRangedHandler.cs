using UnityEngine;

public class EnemyRangedHandler : MonoBehaviour
{
    [SerializeField] GameObject projectile;
    [SerializeField] Transform spawnPosition;
    [SerializeField] float thrust = 20f;

    public void SpawnProjectile()
    {
        GameObject spawnedProjectile = Object.Instantiate(projectile, transform.position, Quaternion.identity);
        if (spawnedProjectile.GetComponent<Rigidbody>() == null) { spawnedProjectile.AddComponent<Rigidbody>(); }

        spawnedProjectile.GetComponent<Rigidbody>().AddForce(transform.forward * thrust);
    }
}
