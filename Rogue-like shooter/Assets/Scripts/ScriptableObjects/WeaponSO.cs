using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "WeaponSO")]
public class WeaponSO : ScriptableObject
{
    public string weaponsName;
    public GameObject weaponVisuals;
    public float weaponCooldown;
    public Transform bulletPrefab;
    public bool hasInfiniteAmmo;
    public int ammo;
}
