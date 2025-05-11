using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Spawn GameObject", story: "[Agent] spawns [Amount] [Spawn]", category: "Action", id: "668e78e965716f00f5cb64b1d2d11c68")]
public partial class SpawnGameObjectAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<int> Amount;
    [SerializeReference] public BlackboardVariable<GameObject> Spawn;
    protected override Status OnStart()
    {
        return Status.Running;

        for (int i = 0; i <= Amount.Value; i++)
        {
            UnityEngine.Object.Instantiate(Spawn.Value, new Vector3(Agent.Value.transform.position.x + UnityEngine.Random.Range(-5f,5f), Agent.Value.transform.position.y, Agent.Value.transform.position.z + UnityEngine.Random.Range(-5f,5f)), Agent.Value.transform.rotation);
        }
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

