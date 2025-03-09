using UnityEngine;

public class EnvironmentPropRandomizer : MonoBehaviour
{
    [SerializeField] bool allowRandomRotation = true;
    [SerializeField] GameObject[] gameObjects;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Quaternion quaternion;

        if (allowRandomRotation)
        {
            quaternion = Quaternion.Euler(0, Random.Range(0,360), 0);
        } else {
            quaternion = Quaternion.identity;
        }
        int r = Random.Range(0, gameObjects.Length);
        GameObject instantiatedObject = Instantiate(
            gameObjects[r], 
            transform.position, 
            quaternion
            );
    }

}
