using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Upgrade", order = 1)]
public class Upgrade : ScriptableObject
{
    [SerializeField] public string upgradeName;
    [TextArea] public string description;

    [SerializeField] public Sprite icon;

    [SerializeField] public enum MoteType { Reverie, Unrest, Resolve, Cunning }
    [SerializeField] public MoteType currencyType;
    [SerializeField] public int cost;

    // Upgrade effects
    [SerializeField] public enum StatTarget { Insight, Focus, Clarity, Might, Fortitude, Vigor, Presence, Conviction, Harmony, None }
    [SerializeField] public StatTarget targetStat;
    [SerializeField] public int statIncreaseAmount;

    [SerializeField] public bool isPassiveEffect;
    [SerializeField] string passiveEffectID; // for effect manager to hook into

    [SerializeField] bool isPurchased;
}
