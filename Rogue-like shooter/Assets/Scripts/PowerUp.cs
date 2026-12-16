using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    Rigidbody2D parent;
    [SerializeField] WeaponSO weaponSO;
    [SerializeField] Transform powerUpDisappearing;
    void Awake()
    {
        parent = GetComponentInParent<Rigidbody2D>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerMovement>() != null)
        {
            PlayerAttack playerAttack = collision.GetComponentInChildren<PlayerAttack>();
            playerAttack.SwitchWeapon(weaponSO);
            Instantiate(powerUpDisappearing, transform.position, Quaternion.identity);
            AudioManager.Instance.PlayReload(transform.position);
            Destroy(parent.gameObject);
        }
    }
}
