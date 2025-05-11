using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth;
    int currentHealth;
    bool m_canHurt = true;

    [SerializeField] AudioClip[] m_HurtNoises;
    [SerializeField] AudioClip[] m_DeathNoises;

    // animation strings
    [SerializeField] string m_HurtAnimationString;
    [SerializeField] string m_DeadAnimationString = "Death_b";

    // animation IDs
    private int _animIDHurt;
    private int _animIDDead;

    private Animator _animator;
    private bool _hasAnimator;

    // Start is called before the first frame update
    void Start()
    {
        _hasAnimator = TryGetComponent(out _animator);

        currentHealth = maxHealth;

        AssignAnimationIDs();
    }

    private void AssignAnimationIDs()
    {
        _animIDHurt = Animator.StringToHash(m_HurtAnimationString);
        _animIDDead = Animator.StringToHash(m_DeadAnimationString);
    }

    public void TakeDamage(int dmg) 
    {
        if (!m_canHurt) { return; }
        Debug.Log(this.name + " took " + dmg + " damage.");
        
        // check if damage would reduce health to less than 0
        // if so, reduce to 0
        // if not, reduce by damage amount.
        if (currentHealth - dmg <= 0)
        {
            currentHealth = 0;
        } else {
            currentHealth -= dmg;
        }

        // play a hurt soundeffect
        PlayRandomSoundEffect(m_HurtNoises);

        // inform the eventmanager this Pawn has been hit
        CombatEventManager.HealthChanged(this);

        if (_hasAnimator)
        {
            Debug.Log("Activating hurt animation.");
            _animator.ResetTrigger(_animIDHurt);
            _animator.SetTrigger(_animIDHurt);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (_hasAnimator)
        {
            Debug.Log("Activating Death animation");
            _animator.SetBool(_animIDDead, true);
        }

        // play a death sound effect
        PlayRandomSoundEffect(m_DeathNoises);

        // inform the eventmanager this Pawn has died
        CombatEventManager.CharacterDied(this);

        Debug.Log(this.name + " died.");
        //GetComponent<Collider>().enabled = false;
        Destroy(this.gameObject, 2f);
    }

    void PlayRandomSoundEffect(AudioClip[] SFXList)
    {
        if (SFXList.Length <= 0) { return; }

        int clip = Random.Range(0, SFXList.Length - 1);

        AudioSource.PlayClipAtPoint(SFXList[clip], transform.position);
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
