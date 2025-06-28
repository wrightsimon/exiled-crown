using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/SecretSkills/SpawnerSecretSkill", order = 1)]
public class SpawnerSecretSkill : SecretSkill
{
    [SerializeField] GameObject gameObjectToSpawn;
    [SerializeField] float spawnPointVarianceRadius = 0.5f;
    GameObject spawnedGameObject;

    public override void Activate(GameObject activator)
    {
        base.Activate(activator);

        Vector3 spawnPoint = new Vector3(
            Random.Range(activator.transform.position.x - spawnPointVarianceRadius, activator.transform.position.x + spawnPointVarianceRadius),
            Random.Range(activator.transform.position.y - spawnPointVarianceRadius, activator.transform.position.y + spawnPointVarianceRadius),
            0);
        spawnedGameObject = Instantiate(gameObjectToSpawn, spawnPoint, activator.transform.rotation);
    }

    public override void Deactivate()
    {
        base.Deactivate();

        Destroy(spawnedGameObject);
    }
}
