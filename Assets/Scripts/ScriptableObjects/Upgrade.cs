using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Upgrade", order = 1)]
public class Upgrade : ScriptableObject
{
    [SerializeField] public string upgradeName;
    [TextArea] public string description;

    [SerializeField] public Sprite icon;

    [SerializeField] enum MoteType { Reverie, Unrest, Resolve, Cunning }
    [SerializeField] MoteType currencyType;
    [SerializeField] int cost;

    // Upgrade effects
    [SerializeField] enum StatTarget { Insight, Focus, Clarity, Might, Fortitude, Vigor, Presence, Conviction, Harmony, None }
    [SerializeField] StatTarget targetStat;
    [SerializeField] int statIncreaseAmount;

    [SerializeField] bool isPassiveEffect;
    [SerializeField] string passiveEffectID; // for effect manager to hook into

    [SerializeField] bool isPurchased;
}
