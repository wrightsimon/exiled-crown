using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    [SerializeField]bool isEntrance;
    Transform entrance;
    [SerializeField]bool isExit;
    Transform exit;
    [SerializeField]float spawnerChance = 0.7f;
    [SerializeField] Spawner spawner;

    // Start is called before the first frame update
    void Start()
    {
        if (isEntrance) { entrance = gameObject.transform.Find("Map Entrance"); }
        if (isExit) { exit = gameObject.transform.Find("Map Exit"); }

        if (!isEntrance && !isExit)
        {
            // decide randomly if there will be a spawner
            float rand = Random.Range(0f,1f);
            if (rand >= spawnerChance && spawner)
            {
                Object.Instantiate(spawner, this.transform);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
