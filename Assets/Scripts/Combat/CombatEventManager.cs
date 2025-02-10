using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatEventManager : MonoBehaviour
{
    public delegate void HealthChangeHandler(Health health);
    public static event HealthChangeHandler OnHealthChange;

    public static void HealthChanged(Health health)
    {
        if (OnHealthChange != null)
        {
            OnHealthChange(health);
        }
    }

    public delegate void CharacterDeathHandler(Health health);
    public static event CharacterDeathHandler OnCharacterDeath;

    public static void CharacterDied(Health health)
    {
        if (OnCharacterDeath != null)
        {
            OnCharacterDeath(health);
        }
    }
}
