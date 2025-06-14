using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/CharacterStats", order = 1)]
public class CharacterStats : ScriptableObject
{
    [Header("Mind")]
    /*
    [SerializeField] Statistic insight = new Statistic("Insight", "Power of Mind", 10);
    [SerializeField] Statistic focus = new Statistic("Focus", "Longevity of Mind", 10);
    [SerializeField] Statistic clarity = new Statistic("Clarity", "Recovery of Mind", 10);
    */
    [SerializeField] public int insight;
    [SerializeField] public int focus;
    [SerializeField] public int clarity;
    

    [Header("Body")]
    /*
    [SerializeField] Statistic might = new Statistic("Might", "Power of Body", 10);
    [SerializeField] Statistic fortitude = new Statistic("Fortitude", "Longevity of Body", 10);
    [SerializeField] Statistic vigor = new Statistic("Vigor", "Recovery of Body", 10);
    */
    [SerializeField] public int might;
    [SerializeField] public int fortitude;
    [SerializeField] public int vigor;
    

    [Header("Soul")]
    /*
    [SerializeField] Statistic presence = new Statistic("Presence", "Power of Soul", 10);
    [SerializeField] Statistic conviction = new Statistic("Conviction", "Longevity of Soul", 10);
    [SerializeField] Statistic harmony = new Statistic("Harmony", "Recovery of Soul", 10);
    */
    [SerializeField] public int presence;
    [SerializeField] public int conviction;
    [SerializeField] public int harmony;
    
}

[System.Serializable]
public class Statistic
{
    string name;
    string description;
    int amount;

    public Statistic(string name, string description, int amount)
    {
        this.name = name;
        this.description = description;
        this.amount = amount;
    }
}
