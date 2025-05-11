using UnityEngine;
using Unity.Behavior;
using Unity.Behavior.GraphFramework;

public class SkeletonKingBehaviorSetup : MonoBehaviour
{
    BehaviorGraphAgent _agent;
    Health _health;
    GameObject _player;

    void Awake()
    {
        _agent = GetComponent<BehaviorGraphAgent>();
        _health = GetComponent<Health>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetCurrentHealth();
    }

    void SetCurrentHealth()
    {
        SerializableGUID id;
        _agent.GetVariableID("CurrentHealth", out id);
        //bool varSuccess = _agent.SetVariableValue(id, _health.GetCurrentHealth);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
