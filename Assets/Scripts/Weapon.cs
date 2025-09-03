using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] int dmgMin = 8;
    [SerializeField] int dmgMax = 12;
    [SerializeField] float mightModifier = 0.1f;
    [SerializeField] float knockbackStrength = 1.0f;
    [SerializeField] WeaponType weaponType;

    int characterMight;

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
            InflictDamage(other.GetComponent<Health>());
            ApplyKnockback(other.GetComponent<Rigidbody>());
        }
    }

    void InflictDamage(Health enemy)
    {
        int dmg = (int)Mathf.Floor(Random.Range(dmgMin, dmgMax) * mightModifier * characterMight);

        enemy.TakeDamage(dmg);
    }

    void ApplyKnockback(Rigidbody enemy)
    {
        enemy.AddForce(transform.forward * -1 * knockbackStrength, ForceMode.Impulse);
    }

    public int GetWeaponType()
    {
        return (int)weaponType;
    }

    public void SetCharacterMight(int might)
    {
        characterMight = might;
    }
}

public enum WeaponType {Stabbing = 0, Slashing = 1, Crushing = 2}
