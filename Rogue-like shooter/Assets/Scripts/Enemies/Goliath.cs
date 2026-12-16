using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goliath : EnemyBase
{
    float attackTimer;
    [SerializeField] float attackTimerMax = 5f;
    [SerializeField] Transform shootPoint;
    [SerializeField] float groundLineCheck;
    [SerializeField] float wallLineCheck;
    [SerializeField] LayerMask whatIsGround;
    bool isGrounded;
    bool wallDetected;
    enum State
    {
        Patrol,
        Shoot,
        Fall
    }
    [SerializeField] State state;
    private void Update()
    {
        CollisionChecks();
        animator.SetBool("IsWalking", rb.velocity.x != 0);
        switch (state)
        {
            case State.Fall:
                Fall();
                break;
            case State.Patrol:
                Idle();
                break;
            case State.Shoot:
                Shoot();
                break;
        }
    }

    private void Fall()
    {
        if (isGrounded)
            state = State.Patrol;
    }

    private void Idle()
    {       
        if (playerDetected)
        {
            attackTimer = attackTimerMax;
            state = State.Shoot;
            rb.velocity = Vector2.zero;
        }
    }

    void Shoot()
    {
        if (PlayerMovement.Instance != null)
        {
            if (PlayerMovement.Instance.transform.position.x < transform.position.x)
                transform.localScale = new Vector3(-1, 1, 1);
            if (PlayerMovement.Instance.transform.position.x > transform.position.x)
                transform.localScale = new Vector3(1, 1, 1);
        }
        attackTimer -= Time.deltaTime;
        if (attackTimer < 0)
        {
            InstantiateBullett(shootPoint);
            attackTimer = attackTimerMax;
            animator.SetTrigger("Shoot");
        }
        if (!playerDetected)
            state = State.Patrol;
    }

    void InstantiateBullett(Transform instantiationPosition)
    {
        Transform bullet = Instantiate(projectilePrefab, instantiationPosition.position, Quaternion.identity);
        RollingBomb rollingBomb = bullet.GetComponent<RollingBomb>();
        rollingBomb.SetDirection(new Vector2(transform.localScale.x, 0));
    }

    private void CollisionChecks()
    {
        isGrounded = Physics2D.Raycast(transform.position + new Vector3(2 * transform.localScale.x, 0, 0), Vector2.down, groundLineCheck, whatIsGround);
        wallDetected = Physics2D.Raycast(transform.position, new Vector3(transform.localScale.x, 0, 0), wallLineCheck, whatIsGround);
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position + new Vector3(2 * transform.localScale.x, 0, 0), transform.position + new Vector3(2 * transform.localScale.x, 0, 0) + new Vector3(0, -groundLineCheck));
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(wallLineCheck, 0, 0));
    }
}
