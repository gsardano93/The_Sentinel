using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : EnemyBase
{

    [SerializeField] float rotationSpeed;
    [SerializeField] Transform cannonTransform;
    [SerializeField] Transform firePoint;
    [SerializeField] Transform bulletPrefab;
    [SerializeField] float shootTimerMax;
    [SerializeField] float radiusCheck;
    [SerializeField] Transform destroyedCannon;
    [SerializeField] int shootsFired = 3;
    [SerializeField] Sprite[] cannonSprites;
    float shootTimer;
    bool isShooting;
    bool isCharging=true;
    protected override void Start()
    {
        base.Start();
        shootTimer = shootTimerMax;
    }


    private void Update()
    {
        Aim();
    }

    private void Aim()
    {
        if (isShooting)
            return;
        if (!Physics2D.OverlapCircle(transform.position, radiusCheck, whatIsPlayer))
            return;
        Vector3 direction = (PlayerMovement.Instance.transform.position - new Vector3(0, 2, 0) - transform.position).normalized;
        cannonTransform.up = Vector3.Lerp(cannonTransform.up, direction, rotationSpeed * Time.deltaTime);
        shootTimer -= Time.deltaTime;
        if (isCharging)
        {
            isCharging = false;
            StartCoroutine(ChargeRoutine());
        }

        if (shootTimer < 0)
            StartCoroutine(ShootRoutine());


    }
    private IEnumerator ChargeRoutine()
    {
        for (int i = 1; i < cannonSprites.Length; i++)
        {
            cannonTransform.GetComponent<SpriteRenderer>().sprite = cannonSprites[i];
            AudioManager.Instance.PlaySpecialClick(transform.position);
            yield return new WaitForSeconds(shootTimer / 3);
        }
    }
    private IEnumerator ShootRoutine()
    {
        isShooting = true;
        for (int i = 0; i < shootsFired; i++)
        {
            AudioManager.Instance.PlayShoot(transform.position);
            Shoot();
            yield return new WaitForSeconds(0.3f);
        }
        cannonTransform.GetComponent<SpriteRenderer>().sprite = cannonSprites[0];
        yield return new WaitForSeconds(2f);
        isCharging = true;
        shootTimer = shootTimerMax;
        isShooting = false;
    }

    private void Shoot()
    {
        Transform bulletTransform = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Bullet bullet = bulletTransform.GetComponent<Bullet>();
        bullet.SetDirection(cannonTransform.eulerAngles.z + 90);
    }
    public override void TakeDamage(int damage)
    {
        hitPoints -= damage;
        if (hitPoints <= 0)
        {
            if (waveTrigger != null)
            {
                waveTrigger.EliminateEnemy();
            }
            Instantiate(deathParticles, cannonTransform.position, Quaternion.identity);
            BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
            boxCollider.enabled = false;
            cannonTransform.gameObject.SetActive(false);
            destroyedCannon.gameObject.SetActive(true);
            AudioManager.Instance.PlayExplosion(transform.position);
            GameManager.Instance.IncreaseScore(score);
            enabled = false;
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, radiusCheck);
    }
}
