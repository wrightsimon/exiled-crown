using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/SecretSkills/StatBuffSecretSkill", order = 1)]
public class StatBuffSecretSkill : SecretSkill
{
    [Header("Stat Increase Amounts")]
    [Header("Mind")]
    [SerializeField] public int insightIncreaseAmount;
    [SerializeField] public int focusIncreaseAmount;
    [SerializeField] public int clarityIncreaseAmount;
    [Header("Body")]
    [SerializeField] public int mightIncreaseAmount;
    [SerializeField] public int fortitudeIncreaseAmount;
    [SerializeField] public int vigorIncreaseAmount;
    [Header("Soul")]
    [SerializeField] public int presenceIncreaseAmount;
    [SerializeField] public int convictionIncreaseAmount;
    [SerializeField] public int harmonyIncreaseAmount;

    CharacterStatManager characterStatManager;
    CharacterStats originalStats;

    public override void Activate(GameObject activator)
    {
        base.Activate(activator);

        // get the character's stats
        if (activator.TryGetComponent<CharacterStatManager>(out characterStatManager))
        {
            // get the player's stats
            CharacterStats characterStats = characterStatManager.characterStats;

            // save a copy of them for deactivation
            originalStats.insight = characterStats.insight;
            originalStats.focus = characterStats.focus;
            originalStats.clarity = characterStats.clarity;
            originalStats.might = characterStats.might;
            originalStats.fortitude = characterStats.fortitude;
            originalStats.vigor = characterStats.vigor;
            originalStats.presence = characterStats.presence;
            originalStats.conviction = characterStats.conviction;
            originalStats.harmony = characterStats.harmony;

            // get other required information
            float presencePowerModifier = activator.GetComponent<PlayerSecretSkillManager>().presencePowerModifier;
            int presenceIncreaseAdjuster = (int)Mathf.Floor(presencePowerModifier * characterStats.presence);

            // increase them by the increase amount
            characterStats.insight += insightIncreaseAmount + presenceIncreaseAdjuster;
            characterStats.focus += focusIncreaseAmount + presenceIncreaseAdjuster;
            characterStats.clarity += clarityIncreaseAmount + presenceIncreaseAdjuster;
            characterStats.might += mightIncreaseAmount + presenceIncreaseAdjuster;
            characterStats.fortitude += fortitudeIncreaseAmount + presenceIncreaseAdjuster;
            characterStats.vigor += vigorIncreaseAmount + presenceIncreaseAdjuster;
            characterStats.presence += presenceIncreaseAmount + presenceIncreaseAdjuster;
            characterStats.conviction += convictionIncreaseAmount + presenceIncreaseAdjuster;
            characterStats.harmony += harmonyIncreaseAmount + presenceIncreaseAdjuster;

            Debug.Log(characterStats.insight + " " + characterStats.focus + " " + characterStats.clarity);
            Debug.Log(characterStats.might + " " + characterStats.fortitude + " " + characterStats.vigor);
            Debug.Log(characterStats.presence + " " + characterStats.conviction + " " + characterStats.harmony);
        }
    }

    public override void Deactivate()
    {
        base.Deactivate();

        // check if we have access to the player's stat manager
        if (characterStatManager)
        {
            // set the player's stats back to the saved copy
            CharacterStats characterStats = characterStatManager.characterStats;

            characterStats.insight = originalStats.insight;
            characterStats.focus = originalStats.focus;
            characterStats.clarity = originalStats.clarity;
            characterStats.might = originalStats.might;
            characterStats.fortitude = originalStats.fortitude;
            characterStats.vigor = originalStats.vigor;
            characterStats.presence = originalStats.presence;
            characterStats.conviction = originalStats.conviction;
            characterStats.harmony = originalStats.harmony;
            
            Debug.Log(characterStatManager.characterStats.insight + " " + characterStatManager.characterStats.focus + " " + characterStatManager.characterStats.clarity);
            Debug.Log(characterStatManager.characterStats.might + " " + characterStatManager.characterStats.fortitude + " " + characterStatManager.characterStats.vigor);
            Debug.Log(characterStatManager.characterStats.presence + " " + characterStatManager.characterStats.conviction + " " + characterStatManager.characterStats.harmony);
        }
        else
        {
            Debug.Log(skillName + " no longer has access to character's stats.");
        }
    }
}
