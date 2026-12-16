using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Graneider : EnemyBase
{
    [SerializeField] float attackTimerMax = 2f;
    [SerializeField] float speedThrow = 10f;
    [SerializeField] Transform shootPoint;
    private float attackTimer;

    // Start is called before the first frame update
    protected override void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        ThrowGrenade();
    }
    void ThrowGrenade()
    {
        attackTimer -= Time.deltaTime;
        if (attackTimer < 0)
        {      
            attackTimer = attackTimerMax;
            animator.SetTrigger("Shoot");
        }
    }

    public void InstantiateGrenade()
    {
        Transform grenade = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        Rigidbody2D grenadeRb = grenade.GetComponent<Rigidbody2D>();
        Vector2 playerDir = (PlayerMovement.Instance.transform.position-transform.position).normalized;
        grenadeRb.AddForce(playerDir * speedThrow, ForceMode2D.Impulse);
    }
}
