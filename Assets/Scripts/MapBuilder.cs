using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Starting from the Map's Exit Plane,
// Place planes/rooms for each Entry Point tag
public class MapBuilder : MonoBehaviour
{
    [SerializeField] int minPlaneNo = 8;
    [SerializeField] int maxPlaneNo = 64;
    int currentPlaneCt = 0;
    //[SerializeField] PlanesSet[] planesSets;
    [SerializeField] GameObject[] exitPlanes;
    GameObject exitPlane;
    [SerializeField] GameObject[] northEntryPlanes;
    [SerializeField] GameObject[] eastEntryPlanes;
    [SerializeField] GameObject[] southEntryPlanes;
    [SerializeField] GameObject[] westEntryPlanes;
    
    [SerializeField] GameObject[] northMapEntryPlanes;
    [SerializeField] GameObject[] eastMapEntryPlanes;
    [SerializeField] GameObject[] southMapEntryPlanes;
    [SerializeField] GameObject[] westMapEntryPlanes;

    [SerializeField] GameObject m_Filler;
    List<Transform> entryPoints = new List<Transform>();

    List<GameObject> m_instantiatedPlanes = new List<GameObject>();
    
    bool shouldStopSpawning = false;
    bool shouldSpawnEntry = false;
    bool spawningEntry = false;
    bool entrySpawned = false;

    // Start is called before the first frame update
    void Start()
    {
        CreateMap();
        ConnectSurroundingRooms();
    }

    void CreateMap()
    {
        exitPlane = exitPlanes[Random.Range(0, exitPlanes.Length-1)];
        Object.Instantiate(exitPlane, this.gameObject.transform);

        if (exitPlane != null)
        {   
            // Start by getting all the entry points already in the map
            GameObject[] entries = GameObject.FindGameObjectsWithTag("Entry Point");
            foreach (GameObject ep in entries)
            {
                entryPoints.Add(ep.transform);
                //Debug.Log("Adding " + ep.name + " to entries");
            }

            // then, for each entry point in the scene, spawn a plane
            for (int i = 0; i < entryPoints.Count; i++)
            {
                Transform ep = entryPoints[i];
                Vector3 entryPosition = ep.position;
                //Debug.Log("Now working on " + ep.gameObject.name + entryPosition);
                Vector3 spawnPos = Vector3.zero;
                GameObject chosenPlane = null;
                
                // check if we should try to spawn map entry
                if (currentPlaneCt >= minPlaneNo && !entrySpawned)
                {
                    // create a chance of adding a map entry point
                    // or if this is the last remainining entry point
                    int r = Random.Range(0, currentPlaneCt);
                    if (r >= minPlaneNo || entryPoints.Count-1 == 0)
                    {
                        //Debug.Log("Allowing entrance spawn. Current remaining entry points: " + entryPoints.Count);
                        shouldSpawnEntry = true;
                    } 
                }

                // check if we should stop trying to spawn planes
                if (currentPlaneCt >= maxPlaneNo && entrySpawned)
                {
                    shouldStopSpawning = true;
                }

                // first check name of current entry point
                // then choose a random plane from the applicable lists
                if (ep.gameObject.name == "North Entry") 
                { 
                    spawnPos = new Vector3(0,0,5); 
                    
                    if (shouldSpawnEntry && !entrySpawned)
                    {
                        //Debug.Log(ep.parent.name + " spawning South-entry Entrance plane.");
                        chosenPlane = southMapEntryPlanes[Random.Range(0,southMapEntryPlanes.Length-1)];
                        spawningEntry = true;
                    } else if (shouldStopSpawning) {
                        chosenPlane = southEntryPlanes[0];
                    } else {
                        chosenPlane = southEntryPlanes[Random.Range(1,southEntryPlanes.Length-1)];
                    }
                }
                else if (ep.gameObject.name == "East Entry") 
                { 
                    spawnPos = new Vector3(5,0,0); 
                        
                    if (shouldSpawnEntry && !entrySpawned)
                    {
                        //Debug.Log(ep.parent.name + " spawning West-entry Entrance plane.");
                        chosenPlane = westMapEntryPlanes[Random.Range(0,westMapEntryPlanes.Length-1)];
                        spawningEntry = true;
                    } else if (shouldStopSpawning) {
                        chosenPlane = westEntryPlanes[0];    
                    } else {
                        chosenPlane = westEntryPlanes[Random.Range(1,westEntryPlanes.Length-1)];
                    }
                }
                else if (ep.gameObject.name == "South Entry") 
                { 
                    spawnPos = new Vector3(0,0,-5); 
                    
                    if (shouldSpawnEntry && !entrySpawned)
                    {
                        //Debug.Log(ep.parent.name + " spawning North-entry entrance plane.");
                        chosenPlane = northMapEntryPlanes[Random.Range(0,northMapEntryPlanes.Length-1)];
                        spawningEntry = true;
                    } else if (shouldStopSpawning) {
                        chosenPlane = northEntryPlanes[0];    
                    } else {
                        chosenPlane = northEntryPlanes[Random.Range(1,northEntryPlanes.Length-1)];
                    }
                }
                else if (ep.gameObject.name == "West Entry") 
                { 
                    spawnPos = new Vector3(-5,0,0); 
                    
                    if (shouldSpawnEntry && !entrySpawned)
                    {
                        //Debug.Log(ep.parent.name + " spawning East-entry entrance plane.");
                        chosenPlane = eastMapEntryPlanes[Random.Range(0,eastMapEntryPlanes.Length-1)];
                        spawningEntry = true;
                    } else if (shouldStopSpawning) {
                        chosenPlane = eastEntryPlanes[0];    
                    } else {
                        chosenPlane = eastEntryPlanes[Random.Range(1,eastEntryPlanes.Length-1)];
                    }
                }

                
                
                // finally, instantiate the plane if there isn't one there already
                spawnPos = spawnPos + entryPosition;
                //Debug.Log("Checking this location for colliders: " + spawnPos);
                if (Physics.OverlapSphere(spawnPos, 0.05f).Length >= 1) 
                {
                    //Debug.Log("There's something at this location.");
                    if (spawningEntry && !entrySpawned) 
                    { 
                        //Debug.Log("Attempting to spawn an entry, but there is something in the way. Resetting.");
                        spawningEntry = false;
                    }
                } else {
                    GameObject instantiatedPlane = Object.Instantiate(chosenPlane, spawnPos, Quaternion.identity);
                    instantiatedPlane.transform.SetParent(this.gameObject.transform);

                    // add instantiated plane to the list
                    m_instantiatedPlanes.Add(instantiatedPlane);
                    
                    //Debug.Log("Connecting " + instantiatedPlane.name + instantiatedPlane.transform.position + " to " + ep.transform.parent.gameObject.name + entryPosition);
                    currentPlaneCt++;
                    if (spawningEntry && !entrySpawned) 
                    {
                        //Debug.Log("Successfully spawned entry.");
                        entrySpawned = true;
                    }
                
                    // add new entry points to entrypoints list
                    Transform t = instantiatedPlane.transform;
                    foreach (Transform tr in t)
                    {
                        if (tr.tag == "Entry Point")
                        {
                            //Debug.Log("Distance between " + tr.name + " and " + ep.name + " is " + Vector3.Distance(tr.position, ep.position));
                            if (Vector3.Distance(tr.position, ep.position) >= 1)
                            {
                                //Debug.Log("Adding " + tr.gameObject.name + tr.gameObject.transform.position + " to entryPoints.");
                                entryPoints.Add(tr);
                            } else {
                                //Debug.Log("Prevented adding " + tr.gameObject.name + " to entryPoints.");
                            }
                        }
                    }

                }
            }
        }
    }

    void ConnectSurroundingRooms()
    {
        foreach (GameObject go in m_instantiatedPlanes)
        {
            // if room to the north has no south wall, 
            // destroy the north wall
            // or if there's no room to the north, 
            // spawn a filler room
            if (go.transform.Find("North Wall"))
            {
                Collider[] northConnectedRooms = Physics.OverlapSphere(go.transform.position + new Vector3(0, 0, 10), 0.05f);
                if (northConnectedRooms.Length >= 1)
                {

                    if (!northConnectedRooms[0].gameObject.transform.parent.Find("South Wall"))
                    {
                        //Debug.Log("Detected " + northConnectedRooms[0].gameObject.name + " does not have a South Wall. " + go.name + " destroying northern wall.");
                        Destroy(go.transform.Find("North Wall").gameObject);
                    }

                } else {
                    GameObject instantiatedWall = Instantiate(m_Filler, go.transform.position + new Vector3(0, 0, 10), Quaternion.identity);
                    instantiatedWall.transform.SetParent(this.gameObject.transform);
                }
            }

            // if room to the east has no west wall, 
            // destroy the east wall
            // or if there's no room to the east, 
            // spawn a filler room
            if (go.transform.Find("East Wall"))
            {
                Collider[] eastConnectedRooms = Physics.OverlapSphere(go.transform.position + new Vector3(10, 0, 0), 0.05f);
                if (eastConnectedRooms.Length >= 1)
                {

                    if (!eastConnectedRooms[0].gameObject.transform.parent.Find("West Wall"))
                    {
                        //Debug.Log("Detected " + eastConnectedRooms[0].gameObject.name + " does not have a West Wall. " + go.name + " destroying eastern wall.");
                        Destroy(go.transform.Find("East Wall").gameObject);
                    }

                } else {
                    GameObject instantiatedWall = Instantiate(m_Filler, go.transform.position + new Vector3(10, 0, 0), Quaternion.identity);
                    instantiatedWall.transform.SetParent(this.gameObject.transform);
                }
            }

            // if room to the south has no north wall, 
            // destroy the south wall
            // or if there's no room to the south, 
            // spawn a filler room
            if (go.transform.Find("South Wall"))
            {
                Collider[] southConnectedRooms = Physics.OverlapSphere(go.transform.position + new Vector3(0, 0, -10), 0.05f);
                if (southConnectedRooms.Length >= 1)
                {

                    if (!southConnectedRooms[0].gameObject.transform.parent.Find("North Wall"))
                    {
                        //Debug.Log("Detected " + southConnectedRooms[0].gameObject.name + " does not have a North Wall. " + go.name + " destroying southern wall.");
                        Destroy(go.transform.Find("South Wall").gameObject);
                    }

                } else {
                    GameObject instantiatedWall = Instantiate(m_Filler, go.transform.position + new Vector3(0, 0, -10), Quaternion.identity);
                    instantiatedWall.transform.SetParent(this.gameObject.transform);
                }
            }

            // if room to the west has no east wall, 
            // destroy the west wall
            // or if there's no room to the west, 
            // spawn a filler room
            if (go.transform.Find("West Wall"))
            {
                Collider[] westConnectedRooms = Physics.OverlapSphere(go.transform.position + new Vector3(-10, 0, 0), 0.05f);
                if (westConnectedRooms.Length >= 1)
                {

                    if (!westConnectedRooms[0].gameObject.transform.parent.Find("East Wall"))
                    {
                        //Debug.Log("Detected " + westConnectedRooms[0].gameObject.name + " does not have an East Wall. " + go.name + " destroying western wall.");
                        Destroy(go.transform.Find("West Wall").gameObject);
                    }

                } else {
                    GameObject instantiatedWall = Instantiate(m_Filler, go.transform.position + new Vector3(-10, 0, 0), Quaternion.identity);
                    instantiatedWall.transform.SetParent(this.gameObject.transform);
                }
            }

            // if there's no room to the northeast,
            // spawn a filler room
            Collider[] northeastConnectedRooms = Physics.OverlapSphere(go.transform.position + new Vector3(10, 0, 10), 0.05f);
            if (northeastConnectedRooms.Length <= 0)
            {
                GameObject instantiatedWall = Instantiate(m_Filler, go.transform.position + new Vector3(10, 0, 10), Quaternion.identity);
                instantiatedWall.transform.SetParent(this.gameObject.transform);
            }

            // if there's no room to the northwest,
            // spawn a filler room
            Collider[] northwestConnectedRooms = Physics.OverlapSphere(go.transform.position + new Vector3(-10, 0, 10), 0.05f);
            if (northwestConnectedRooms.Length <= 0)
            {
                GameObject instantiatedWall = Instantiate(m_Filler, go.transform.position + new Vector3(-10, 0, 10), Quaternion.identity);
                instantiatedWall.transform.SetParent(this.gameObject.transform);
            }

            // if there's no room to the southwest,
            // spawn a filler room
            Collider[] southwestConnectedRooms = Physics.OverlapSphere(go.transform.position + new Vector3(-10, 0, -10), 0.05f);
            if (southwestConnectedRooms.Length <= 0)
            {
                GameObject instantiatedWall = Instantiate(m_Filler, go.transform.position + new Vector3(-10, 0, -10), Quaternion.identity);
                instantiatedWall.transform.SetParent(this.gameObject.transform);
            }

            // if there's no room to the southeast,
            // spawn a filler room
            Collider[] southeastConnectedRooms = Physics.OverlapSphere(go.transform.position + new Vector3(10, 0, -10), 0.05f);
            if (southeastConnectedRooms.Length <= 0)
            {
                GameObject instantiatedWall = Instantiate(m_Filler, go.transform.position + new Vector3(10, 0, -10), Quaternion.identity);
                instantiatedWall.transform.SetParent(this.gameObject.transform);
            }
        }
    }
}

[System.Serializable]
public class PlanesSet
{
    public string label;
    public GameObject[] exitPlanes;
    public GameObject[] northEntryPlanes;
    public GameObject[] eastEntryPlanes;
    public GameObject[] southEntryPlanes;
    public GameObject[] westEntryPlanes;
    public GameObject[] northMapEntryPlanes;
    public GameObject[] eastMapEntryPlanes;
    public GameObject[] southMapEntryPlanes;
    public GameObject[] westMapEntryPlanes;
    public GameObject m_Filler;

    public PlanesSet(string label, GameObject[] exitPlanes, 
    GameObject[] northEntryPlanes, GameObject[] eastEntryPlanes,
    GameObject[] southEntryPlanes, GameObject[] westEntryPlanes,
    GameObject[] northMapEntryPlanes, GameObject[] eastMapEntryPlanes,
    GameObject[] southMapEntryPlanes, GameObject[] westMapEntryPlanes,
    GameObject m_Filler)
    {
        this.label = label;
        this.exitPlanes = exitPlanes;
        this.northEntryPlanes = northEntryPlanes;
        this.eastEntryPlanes = eastEntryPlanes;
        this.southEntryPlanes = southEntryPlanes;
        this.westEntryPlanes = westEntryPlanes;
        this.northMapEntryPlanes = northMapEntryPlanes;
        this.eastMapEntryPlanes = eastMapEntryPlanes;
        this.southMapEntryPlanes = southMapEntryPlanes;
        this.westMapEntryPlanes = westMapEntryPlanes;
        this.m_Filler = m_Filler;
        
    }
}
