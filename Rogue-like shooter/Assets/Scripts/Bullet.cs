
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed = 20f;
    [SerializeField] int damage;
    [SerializeField] float rotationRange;
    Rigidbody2D rb;
    float startRotation;
    [SerializeField] bool isExplosive;
    [SerializeField] Transform explosionAnimation;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        float additiveRotation = Random.Range(-rotationRange, rotationRange);
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, startRotation + additiveRotation));
        //rb.velocity = new Vector2(moveDir.x * speed, moveDir.y * speed);
        Destroy(gameObject, 1.2f);
    }

    void Update()
    {
        rb.velocity = transform.right * speed;
    }
    public void SetDirection(float startRotation)
    {
        this.startRotation = startRotation;
    }

    private void DestroyBullet()
    {
        if (isExplosive)
        {
            AudioManager.Instance.PlayExplosion(transform.position);
            Instantiate(explosionAnimation, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Ground")
            DestroyBullet();


        if (other.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(damage);
            DestroyBullet();
        }
    }


}
