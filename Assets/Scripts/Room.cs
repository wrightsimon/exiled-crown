using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    bool isEntrance;
    Transform entrance;
    bool isExit;
    Transform exit;

    // Start is called before the first frame update
    void Start()
    {
        if (isEntrance) { entrance = gameObject.transform.Find("Map Entrance"); }
        if (isExit) { exit = gameObject.transform.Find("Map Exit"); }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
