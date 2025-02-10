using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    GameObject entrance;
    [SerializeField] GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        entrance = GameObject.FindWithTag("Map Entry");

        if (entrance != null)
        {
            Instantiate(player, entrance.transform);
        } else {
            Debug.Log("Could not find Map Entrance. Player not spawning.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
