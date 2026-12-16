using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlienSoldier : EnemyBase
{
    [SerializeField] float attackTimerMax = 2f;
    [SerializeField] float radiusCheck;
    [SerializeField] Transform shootPoint;
    [SerializeField] float patrolDistance;
    float borderPatrol;
    [SerializeField] bool isMovingRight = true;
    bool isInAnEncounter;
    float timeBeforeWalk;
    float originalDirection;
    public enum State
    {
        Walk,
        Shoot
    }
    State state;
    float attackTimer;

    protected override void Awake()
    {
        base.Awake();
        state = State.Walk;
    }
    protected override void Start()
    {
        base.Start();
        attackTimer = attackTimerMax;
        isInAnEncounter = WaveManager.Instance.IsInAnEncounter();
        if (isMovingRight)
            borderPatrol = transform.position.x + patrolDistance;
        else
            borderPatrol = transform.position.x - patrolDistance;
    }

    void Update()
    {
        animator.SetBool("IsWalking", rb.velocity.x != 0);
        switch (state)
        {
            case State.Walk:
                Walk();
                break;
            case State.Shoot:
                Shoot();
                break;
        }

    }
    void Walk()
    {
        timeBeforeWalk = 1f;
        rb.velocity = new Vector2(speed * transform.localScale.x, rb.velocity.y);
        if (!isInAnEncounter)
        {
            Patrol();
            if (playerDetected)
            {
                originalDirection = transform.localScale.x;
                state = State.Shoot;
            }
        }
        else
            if (transform.position.x < WaveManager.Instance.GetMaxBoundary().x - 2f && transform.position.x > WaveManager.Instance.GetMinBoundary().x + 2f)
            {
                originalDirection = transform.localScale.x;
                state = State.Shoot;
            }
    }
    void Shoot()
    {
        rb.velocity = new Vector2(0, rb.velocity.y);

        if (!playerDetected)
        {
            timeBeforeWalk -= Time.deltaTime;
            if (timeBeforeWalk < 0)
            {
                transform.localScale = new Vector3(originalDirection, 1, 1);
                state = State.Walk;
            }
        }
        if (PlayerMovement.Instance == null)
            return;
        attackTimer -= Time.deltaTime;
        if (attackTimer < 0)
        {

            if (PlayerMovement.Instance.transform.position.x <= transform.position.x)
                transform.localScale = new Vector3(-1, 1, 1);
            else
                transform.localScale = new Vector3(1, 1, 1);

            if (transform.localScale.x == 1)
                InstantiateBullett(0, shootPoint);
            else if (transform.localScale.x == -1)
                InstantiateBullett(180, shootPoint);
            attackTimer = attackTimerMax;
            animator.SetTrigger("Shoot");
            timeBeforeWalk = 1f;
        }
    }
    private void Patrol()
    {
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

    }

    void InstantiateBullett(float moveDir, Transform instantiationPosition)
    {
        AudioManager.Instance.PlayShoot(transform.position);
        Transform bullet = Instantiate(projectilePrefab, instantiationPosition.position, Quaternion.identity);
        Bullet gunBullet = bullet.GetComponent<Bullet>();
        gunBullet.SetDirection(moveDir);
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, radiusCheck);
    }
}
