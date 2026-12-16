using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBase : MonoBehaviour, IDamageable
{
    [SerializeField] protected int hitPointsMax;
    protected int hitPoints;
    [SerializeField] protected Transform projectilePrefab;

    [SerializeField] protected Transform deathParticles;
    [SerializeField] protected LayerMask whatIsPlayer;
    [SerializeField] protected WaveTrigger waveTrigger;
    [SerializeField] protected int score;
    protected Rigidbody2D rb;
    protected Animator animator;
    protected bool playerDetected;
    [SerializeField] protected float speed = 5f;
    virtual protected void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        waveTrigger = GetComponentInParent<WaveTrigger>();
        if (waveTrigger != null)
            gameObject.SetActive(false);
    }

    virtual protected void Start()
    {
        hitPoints = hitPointsMax;
    }
    virtual public void TakeDamage(int damage)
    {
        hitPoints -= damage;
        if (hitPoints <= 0)
        {
            if (waveTrigger != null)
            {
                waveTrigger.EliminateEnemy();
            }
            Instantiate(deathParticles, transform.position, Quaternion.identity);
            AudioManager.Instance.PlayHurt(transform.position);
            GameManager.Instance.IncreaseScore(score);
            Destroy(gameObject);
        }
    }
    public void SetPlayerDetected(bool detected) => playerDetected = detected;

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerHealth>() != null)
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            playerHealth.TakeDamage(1);
        }
    }

}
