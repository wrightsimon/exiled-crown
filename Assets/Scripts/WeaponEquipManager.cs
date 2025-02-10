using UnityEngine;

public class WeaponEquipManager : MonoBehaviour
{
    [SerializeField] Transform m_MainHandSocket;
    [SerializeField] Transform m_OffHandSocket;
    [SerializeField] Weapon m_Weapon;
    Weapon instantiatedWeapon;

    // required component refs
    Animator m_Animator;

    // required component bools
    bool m_HasAnimator;

    void Awake()
    {
        ConnectWeaponsToSockets();

        m_HasAnimator = TryGetComponent(out m_Animator);
        if (m_HasAnimator)
        {
            //Debug.Log("Setting up weapon type for " + name);
            m_Animator.SetInteger("MeleeType_int", m_Weapon.GetWeaponType());
        }
    }

    void ConnectWeaponsToSockets() 
    {
        if (m_Weapon)
        {
            instantiatedWeapon = Instantiate(m_Weapon, m_MainHandSocket.transform.position, m_MainHandSocket.transform.rotation, m_MainHandSocket);
        }
    }

    public void ActivateCollider()
    {
        // if we have an instantiated weapon, activate the collider
        instantiatedWeapon?.ActivateCollider();
    }

    public void DeactivateCollider() 
    {
        // if we have an instantiated weapon, deactivate the collider
        instantiatedWeapon?.DeactivateCollider();
    }
}
