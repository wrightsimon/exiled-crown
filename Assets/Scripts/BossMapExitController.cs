using UnityEngine;

public class BossMapExitController : MapExitController
{
    Collider _collider;
    [SerializeField] Enemy bossOfRoom;

    void Start()
    {
        _collider = GetComponent<Collider>();
        if (_collider.enabled == true) { _collider.enabled = false; }
    }

    void OnEnable()
    {
        CombatEventManager.OnCharacterDeath += CheckIfBossDeath;
    }

    void OnDisable()
    {
        CombatEventManager.OnCharacterDeath -= CheckIfBossDeath;
    }

    void CheckIfBossDeath(Health health)
    {
        if (health.gameObject == bossOfRoom.gameObject)
        {
            EnableTrigger();
        }
    }

    void EnableTrigger()
    {
        Debug.Log("Trigger enabled. Player may now leave.");
        _collider.enabled = true;
    }
}
