using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] int dmgMin = 8;
    [SerializeField] int dmgMax = 12;
    [SerializeField] WeaponType weaponType;

    public void ActivateCollider()
    {
        if (GetComponent<Collider>() != null)
        {
            //Debug.Log("Activating collider on " + name);
            GetComponent<Collider>().enabled = true;
        }
    }
    
    public void DeactivateCollider()
    {
        if (GetComponent<Collider>() != null)
        {
            //Debug.Log("Deactivating collider on " + name);
            GetComponent<Collider>().enabled = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Health>()) 
        {
            //Debug.Log(name + " hit " + other.name);
            InflictDamage(other.GetComponent<Health>());}
    }

    void InflictDamage(Health enemy)
    {
        int dmg = Random.Range(dmgMin, dmgMax);
        
        enemy.TakeDamage(dmg);
    }

    public int GetWeaponType()
    {
        return (int)weaponType;
    }
}

public enum WeaponType {Stabbing = 0, Slashing = 1, Crushing = 2}
