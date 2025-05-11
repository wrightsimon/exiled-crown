using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "SummonOffCooldown", story: "[SummonCooldown] is [equal] to zero", category: "Custom", id: "6c391b62007d267226656450e4401b5c")]
public partial class SummonOffCooldownCondition : Condition
{
    [SerializeReference] public BlackboardVariable<float> SummonCooldown;
    [Comparison(comparisonType: ComparisonType.All)]
    [SerializeReference] public BlackboardVariable<ConditionOperator> Equal;

    public override bool IsTrue()
    {
        return true;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
