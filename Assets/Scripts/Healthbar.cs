using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Healthbar : Bar
{
    void OnEnable()
    {
        CombatEventManager.OnHealthChange += UpdateHealth;
    }

    void OnDisable()
    {
        CombatEventManager.OnHealthChange -= UpdateHealth;
    }

    void UpdateHealth(Health health)
    {
        if (health.transform == this.transform.parent.parent)
        {
            Debug.Log(transform.parent.parent.name + " is taking damage!");
            
            GetForeground().transform.localScale = new Vector3((float)health.GetCurrentHealth()/health.GetMaxHealth(),1f,1f);
        }

        
    }
}
