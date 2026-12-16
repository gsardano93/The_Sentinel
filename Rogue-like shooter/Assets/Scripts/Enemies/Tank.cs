using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank : EnemyBase
{
    [SerializeField] Transform[] shootPointFirstGun;
    [SerializeField] Transform[] shootPointSecondGun;
    protected override void Start()
    {
        base.Start();
        StartCoroutine(ShootRoutine());
    }
    void ShootAnimEventFirstGun()
    {
        foreach (Transform transform in shootPointFirstGun)
        {
            InstantiateBullett(180, transform);
        }
    }
    void ShootAnimEventSecondGun()
    {
        foreach (Transform transform in shootPointSecondGun)
        {
            InstantiateBullett(180, transform);
        }
    }
    void InstantiateBullett(float moveDir, Transform instantiationPosition)
    {
        Transform bullet = Instantiate(projectilePrefab, instantiationPosition.position, Quaternion.identity);
        Bullet gunBullet = bullet.GetComponent<Bullet>();
        gunBullet.SetDirection(moveDir);
    }
    IEnumerator ShootRoutine()
    {
        while (true)
        {
            animator.SetBool("IsShooting", true);
            yield return new WaitForSeconds(3f);
            animator.SetBool("IsShooting", false);
            yield return new WaitForSeconds(3f);
        }
    }
}
