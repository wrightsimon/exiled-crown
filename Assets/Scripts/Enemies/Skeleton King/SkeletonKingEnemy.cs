using UnityEngine;

public class SkeletonKingEnemy : Enemy
{
    void SpawnAOE(GameObject aoeToSpawn)
    {
        Instantiate(aoeToSpawn, transform.position, transform.rotation);
    }
}
