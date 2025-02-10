using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEquippedManager : MonoBehaviour
{
    [SerializeField] Transform _rightHandSocket;
    [SerializeField] Transform _leftHandSocket;
    [SerializeField] Weapon _weapon;
    [SerializeField] GameObject _shield;
    [SerializeField] bool _swordAndShieldEquipped;
    [SerializeField] bool _axeEquipped;

    private Animator _animator;
    private bool _hasAnimator;

    Weapon instantiatedWeapon;

    void Start()
    {
        _hasAnimator = TryGetComponent(out _animator);

        if (_hasAnimator)
        {
            if (_swordAndShieldEquipped) {_animator.SetLayerWeight(_animator.GetLayerIndex("Sword and Shield"), 1); }
            else if (_axeEquipped) {_animator.SetLayerWeight(_animator.GetLayerIndex("Axe"), 1); }
        }

        ConnectWeaponsToSockets();
    }

    void ConnectWeaponsToSockets() 
    {
        if (_weapon)
        {
            instantiatedWeapon = Object.Instantiate(_weapon, _rightHandSocket);
        }

        if (_swordAndShieldEquipped)
        {
            Object.Instantiate(_shield, _leftHandSocket);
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
