using UnityEngine;

public class PlayerHealthBar : Bar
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
        if (health.transform.tag == "Player")
        {
            Debug.Log("Player is taking damage.");
            
            GetForeground().transform.localScale = new Vector3((float)health.GetCurrentHealth()/health.GetMaxHealth(),1f,1f);
        }
    }
}
