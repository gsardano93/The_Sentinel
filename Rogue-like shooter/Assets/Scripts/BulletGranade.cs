using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletGranade : MonoBehaviour
{
    [SerializeField] Sprite sprite1;
    [SerializeField] Sprite sprite2;
    [SerializeField] SpriteRenderer currentSprite;
    [SerializeField] GameObject enemyBulletPrefab;
    [SerializeField] int numberOfBlluetsSpawned;
    [SerializeField] float countdown;
    float flickeringTimer;
    int n = 3;
    Rigidbody2D myRigidbody;
    bool isActive;
    void Awake()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        currentSprite.sprite = sprite2;
    }
    void Start()
    {
        StartCoroutine(BombTriggeredRoutine());
    }


    void Update()
    {
        if (isActive)
        {
            if (myRigidbody.velocity.y < 0)
            {
                myRigidbody.gravityScale = 0;
                myRigidbody.velocity = Vector2.zero;
            }
            flickeringTimer += Time.deltaTime;
            if (flickeringTimer > countdown / n)
            {
                SwitchSprite();
                flickeringTimer = 0;
                n += 4;
            }
        }
    }

    private void SwitchSprite()
    {
        AudioManager.Instance.PlayNeutralClick2(transform.position);
        if (currentSprite.sprite == sprite1)
        {
            Debug.Log("called1");
            currentSprite.sprite = sprite2;
            return;
        }
        if (currentSprite.sprite == sprite2)
        {
            Debug.Log("called2");
            currentSprite.sprite = sprite1;
            return;
        }
    }
    IEnumerator BombTriggeredRoutine()
    {
        isActive = true;
        myRigidbody.AddForce(Vector2.up * 15f, ForceMode2D.Impulse);
        yield return new WaitForSeconds(countdown);
        ReleaseBullets();

    }

    private void ReleaseBullets()
    {
        float step = 360 / numberOfBlluetsSpawned;
        float angle = 0;
        for (int i = 0; i < numberOfBlluetsSpawned; i++)
        {
            GameObject enemyBulletObject = Instantiate(enemyBulletPrefab, transform.position, Quaternion.identity);
            Bullet enemyBullet = enemyBulletObject.GetComponent<Bullet>();
            enemyBullet.SetDirection(angle);
            angle += step;
        }
        AudioManager.Instance.PlayExplosion(transform.position);
        Destroy(gameObject);
    }
}
