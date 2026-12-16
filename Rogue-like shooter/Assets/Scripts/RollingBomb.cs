using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RollingBomb : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float moveSpeed;
    [SerializeField] Transform explosionAnimation;
    [SerializeField] private float distanceDetection;
    [SerializeField] LayerMask ground;
    Vector2 direction;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb.AddForce(direction * moveSpeed, ForceMode2D.Impulse);
    }
    private void Update()
    {
        Invoke(nameof(CollisionDetection), 1f);
    }

    public void SetDirection(Vector2 direction)
    {
        this.direction = direction;
    }
    private void CollisionDetection()
    {
        Transform parent = GetComponentInParent<Transform>();
        bool somethingDetected = Physics2D.Raycast(transform.position, Vector2.right, distanceDetection, ground);
        bool somethingElseDetected = Physics2D.Raycast(transform.position, Vector2.left, distanceDetection, ground);
        if (somethingDetected || somethingElseDetected)
            Explode();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.GetComponent<PlayerMovement>())
        {
            IDamageable damageable = other.collider.GetComponent<IDamageable>();
            damageable.TakeDamage(0);
            Explode();
        }
    }

    private void Explode()
    {
        AudioManager.Instance.PlayExplosion(transform.position);
        Instantiate(explosionAnimation, transform.position + new Vector3(0, 0.5f), Quaternion.identity);
        Destroy(gameObject);
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(distanceDetection, 0));
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(-distanceDetection, 0));
    }
}
