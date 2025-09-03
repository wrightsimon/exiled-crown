using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEquippedManager : MonoBehaviour
{
    [SerializeField] Transform _mainHandSocket;
    [SerializeField] Transform _offHandSocket;
    [SerializeField] Weapon _weapon;
    [SerializeField] GameObject _shield;

    private Animator _animator;
    private CharacterStatManager characterStatManager;
    private bool _hasAnimator;

    Weapon instantiatedWeapon;

    void Awake()
    {
        _hasAnimator = TryGetComponent(out _animator);

        if (_hasAnimator && _weapon)
        {
            // set the layer weight based on the type of weapon equipped.
            _animator.SetLayerWeight(_weapon.GetWeaponType(), 1);
            
        }

        if (TryGetComponent(out characterStatManager))
        {
            Debug.Log("Connected " + characterStatManager.characterStats + " to " + name);
        }

        ConnectWeaponsToSockets();
    }

    void ConnectWeaponsToSockets() 
    {
        if (_weapon)
        {
            instantiatedWeapon = Object.Instantiate(_weapon, _mainHandSocket);
            instantiatedWeapon.SetCharacterMight(characterStatManager.characterStats.might);

            // if the weapon is Slashing (Sword and Shield)
            // instantiate the off-hand
            if (_weapon.GetWeaponType() == 1)
            {
                Object.Instantiate(_shield, _offHandSocket);
            }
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
