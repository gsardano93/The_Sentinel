using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] PlayerAttack primaryWeapon;
    [SerializeField] PlayerAttack secondaryWeapon;

    PlayerController inputActions;
    private void Awake()
    {
        inputActions = new PlayerController();
        inputActions.Player.ChangeWeapon.performed += _ => ChangeWeapon();
    }
     private void OnEnable()
    {
        inputActions.Enable();
    }
    private void OnDestroy()
    {
        inputActions.Dispose();
    }


    void ChangeWeapon() {
        if (primaryWeapon.gameObject.activeInHierarchy)
        {
            primaryWeapon.gameObject.SetActive(false);
            secondaryWeapon.gameObject.SetActive(true);
        }
        else
        {
              primaryWeapon.gameObject.SetActive(true);
            secondaryWeapon.gameObject.SetActive(false);
        }
    }
}
