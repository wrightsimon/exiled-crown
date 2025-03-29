using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathPanelController : MonoBehaviour
{
    [SerializeField] GameObject deathPanel;

    void Start()
    {
        deathPanel?.SetActive(false);
    }

    void OnEnable()
    {
        CombatEventManager.OnCharacterDeath += EnablePanel;
    }

    void OnDisable()
    {
        CombatEventManager.OnCharacterDeath -=  EnablePanel;
    }

    void EnablePanel(Health health)
    {
        if (health.gameObject.tag == "Player")
        {
            deathPanel?.SetActive(true);
            SceneManager.LoadScene("Hub");
        }
    }
}
