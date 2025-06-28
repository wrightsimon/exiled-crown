using UnityEngine;
using Unity.Collections;

public class SecretSkill : ScriptableObject
{
    [SerializeField] public string skillName;
    [SerializeField] string description;
    [SerializeField] float cost;
    [SerializeField] public float cooldown;
    [SerializeField] public float duration;
    [SerializeField] public AnimationClip skillAnimation;
    public int animationHash;
    public bool onCooldown = false;

    float currentTime;

    void OnValidate()
    {
        animationHash = Animator.StringToHash(skillAnimation.name);
    }

    public virtual void Activate(GameObject activator) { Debug.Log(skillName + " activated."); }
    public virtual void Deactivate() { Debug.Log(skillName + " deactivated."); }

}
