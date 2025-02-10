using UnityEngine;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Behavior.GraphFramework;

public class BehaviorAgentSetup : MonoBehaviour
{
    BehaviorGraphAgent _agent;
    GameObject _player;
    List<GameObject> waypoints = new List<GameObject>();
    [SerializeField] int numberOfWaypoints = 4;
    [SerializeField] float waypointRadius;

    void Awake()
    {
        _agent = GetComponent<BehaviorGraphAgent>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetupWaypoints();
    }

    void SetupWaypoints()
    {
        for (int i = 0; i < numberOfWaypoints; i++)
        {
            Vector3 newPos = new Vector3(Random.Range(transform.position.x-waypointRadius, transform.position.x+waypointRadius), 
                Random.Range(transform.position.y-waypointRadius, transform.position.y+waypointRadius), 
                transform.position.z);
            
            GameObject waypoint = Object.Instantiate(new GameObject("waypoint"), newPos, Quaternion.identity, this.transform);
            waypoints.Add(waypoint);
        }

        SerializableGUID id;
        _agent.GetVariableID("Patrol Points", out id);
        bool varSuccess = _agent.SetVariableValue(id, waypoints);
    }

    void OnEnable()
    {
        CombatEventManager.OnCharacterDeath += CheckIfSelf;
    }

    void OnDisable()
    {
        CombatEventManager.OnCharacterDeath -= CheckIfSelf;
    }

    void CheckIfSelf(Health health)
    {
        if (health == GetComponent<Health>())
        {
            SetDeathBoolean(true);
        }
    }

    void SetDeathBoolean(bool b)
    {
        _agent.SetVariableValue("Is Dead", b);
    }

}
