using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Behavior;

public class Enemy : MonoBehaviour
{
    // required components references
    CapsuleCollider m_collider;
    Rigidbody m_rb;
    RangeDetector m_rd;
    LineOfSightDetector m_losd;
    BehaviorGraphAgent m_bga;
    BehaviorAgentSetup m_bas;
    Health m_health;
    WeaponEquipManager m_wem;

    // required components bools
    bool m_HasCollider;
    bool m_HasRigidbody;
    bool m_HasRangeDetector;
    bool m_HasLineOfSightDetector;
    bool m_HasBehaviorGraphAgent;
    bool m_HasBehaviorAgentSetup;
    bool m_HasHealth;
    bool m_HasWeaponEquipManager;

    [SerializeField] Item lootToDrop;

    void Awake()
    {
        m_HasCollider = TryGetComponent(out m_collider);
        m_HasRigidbody = TryGetComponent(out m_rb);
        m_HasRangeDetector = TryGetComponent(out m_rd);
        m_HasLineOfSightDetector = TryGetComponent(out m_losd);
        m_HasBehaviorGraphAgent = TryGetComponent(out m_bga);
        m_HasBehaviorAgentSetup = TryGetComponent(out m_bas);
        m_HasHealth = TryGetComponent(out m_health);
        m_HasWeaponEquipManager = TryGetComponent(out m_wem);
    }

    void OnEnable()
    {
        // subscribe to events
        CombatEventManager.OnCharacterDeath += DropLoot;
    }

    void OnDisable()
    {
        // unsubscribe to events
        CombatEventManager.OnCharacterDeath -= DropLoot;
    }

    void DropLoot(Health health)
    {
        if (health.gameObject == this.gameObject)
        {
            Object.Instantiate(lootToDrop, this.transform.position, this.transform.rotation);
        }
    }
}
