using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crawler : EnemyBase
{
    SpriteRenderer spriteRenderer;
    float startGravity;
    [SerializeField] float patrolDistance;
    [SerializeField] LayerMask whatIsGround;
    [Header("Collision detectors")]
    [SerializeField] float groundLineCheck;
    [SerializeField] float wallLineCheck;
    float borderPatrol;
    [SerializeField] bool isMovingRight = true;
    bool isGrounded;
    bool wallDetected;
    enum State
    {
        Patrol,
        Chase
    }
    State state;
    protected override void Awake()
    {
        base.Awake();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.flipY = true;
        startGravity = rb.gravityScale;
        rb.gravityScale = -startGravity;
        if (isMovingRight)
            borderPatrol = transform.position.x + patrolDistance;
        else
            borderPatrol = transform.position.x - patrolDistance;

    }
    protected override void Start()
    {
        base.Start();
        state = State.Patrol;
    }

    void Update()
    {

        CollisionChecks();
        if (rb.velocity.y != 0)
            return;

        switch (state)
        {
            case State.Patrol:
                Patrol();
                break;
            case State.Chase:
                Chase();
                break;
        }
    }

    private void Chase()
    {
        if (!isGrounded)
            rb.velocity = new Vector2(0, rb.velocity.y);
        else
            rb.velocity = new Vector2(speed * transform.localScale.x, rb.velocity.y);
        if (wallDetected || !isGrounded)
            transform.localScale = new Vector3(-transform.localScale.x, 1, 1);

    }


    private void Patrol()
    {
        rb.velocity = new Vector2(speed * transform.localScale.x, rb.velocity.y);
        if (transform.position.x > borderPatrol && isMovingRight)
        {
            transform.position = new Vector3(borderPatrol, transform.position.y, 0);
            borderPatrol = transform.position.x - patrolDistance;
            isMovingRight = false;
            transform.localScale = new Vector3(-1, 1, 1);
        }
        if (transform.position.x < borderPatrol && !isMovingRight)
        {
            transform.position = new Vector3(borderPatrol, transform.position.y, 0);
            borderPatrol = transform.position.x + patrolDistance;
            isMovingRight = true;
            transform.localScale = new Vector3(1, 1, 1);
        }

        if (playerDetected)
        {
            spriteRenderer.flipY = false;
            rb.gravityScale = startGravity;
            speed *= 1.5f;
            state = State.Chase;
        }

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
