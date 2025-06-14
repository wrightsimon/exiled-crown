using UnityEngine;

public class CharacterStatManager : MonoBehaviour
{
    [SerializeField] public CharacterStats characterStats;

    void OnEnable()
    {
        // subscribe to events
        InventoryEventManager.OnUpgradePurchased += CheckPurchasedUpgrade;
    }

    void OnDisable()
    {
        // unsubscribe from events
        InventoryEventManager.OnUpgradePurchased -= CheckPurchasedUpgrade;
    }

    void CheckPurchasedUpgrade(Upgrade upgrade)
    {
        Debug.Log("Hello from CharacterStatManager.CheckPurchasedUpgrade");
        if (!upgrade.isPassiveEffect)
        {
            switch (upgrade.targetStat)
            {
                case Upgrade.StatTarget.Insight:
                    characterStats.insight += upgrade.statIncreaseAmount;
                    break;
                case Upgrade.StatTarget.Focus:
                    characterStats.focus += upgrade.statIncreaseAmount;
                    break;
                case Upgrade.StatTarget.Clarity:
                    characterStats.clarity += upgrade.statIncreaseAmount;
                    break;
                case Upgrade.StatTarget.Might:
                    characterStats.might += upgrade.statIncreaseAmount;
                    break;
                case Upgrade.StatTarget.Fortitude:
                    characterStats.fortitude += upgrade.statIncreaseAmount;
                    break;
                case Upgrade.StatTarget.Vigor:
                    characterStats.vigor += upgrade.statIncreaseAmount;
                    break;
                case Upgrade.StatTarget.Presence:
                    characterStats.presence += upgrade.statIncreaseAmount;
                    break;
                case Upgrade.StatTarget.Conviction:
                    characterStats.conviction += upgrade.statIncreaseAmount;
                    break;
                case Upgrade.StatTarget.Harmony:
                    characterStats.harmony += upgrade.statIncreaseAmount;
                    break;
            }
        }
    }
}
