using UnityEngine;
using System.Collections;

public class PlayerSecretSkillManager : MonoBehaviour
{
    SecretSkill currentSecretSkill;
    [SerializeField] SecretSkill[] secretSkills;

    [SerializeField] public float presencePowerModifier = 0.1f;
    [SerializeField] float convictionDurationModifier = 0.1f;
    [SerializeField] float harmonyCooldownModifier = 0.1f;

    Animator animator;
    CharacterStats characterStats;

    void Awake()
    {
        animator = GetComponent<Animator>();
        characterStats = GetComponent<CharacterStatManager>().characterStats;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // For testing purposes.
        // TODO: Remove this when proper logic added.
        ChangeSecretSkill(0);

    }

    void ChangeSecretSkill(int skillId)
    {
        currentSecretSkill = secretSkills[skillId];
    }

    public void ActivateSecretSkill()
    {
        if (!currentSecretSkill.onCooldown)
        {
            // activate the skill, then run cooldown coroutine
            currentSecretSkill.Activate(this.gameObject);
            animator.Play(currentSecretSkill.animationHash);
            currentSecretSkill.onCooldown = true;
            StartCoroutine("CooldownCoroutine");

            // if this secret skill has a duration
            if (currentSecretSkill.duration > 0)
            {
                // run duration coroutine
                StartCoroutine("DurationCoroutine");
            }
        }
        else
        {
            Debug.Log(currentSecretSkill.skillName + " is on cooldown.");
        }
    }

    void DeactivateSecretSkill()
    {
        currentSecretSkill.Deactivate();
    }

    IEnumerator DurationCoroutine()
    {
        yield return new WaitForSeconds(currentSecretSkill.duration - convictionDurationModifier * characterStats.conviction);
        DeactivateSecretSkill();
    }

    IEnumerator CooldownCoroutine()
    {
        yield return new WaitForSeconds(currentSecretSkill.cooldown - harmonyCooldownModifier * characterStats.harmony);
        currentSecretSkill.onCooldown = false;
    }
}
