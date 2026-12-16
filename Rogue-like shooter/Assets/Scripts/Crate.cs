using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crate : MonoBehaviour, IDamageable
{
    [SerializeField] Transform deathParticles;
    [SerializeField] Transform reward;
    [SerializeField] float upwardForce;
    [SerializeField] int score;
    public void TakeDamage(int damage)
    {
        if (reward != null)
        {
            Transform rewardTransform = Instantiate(reward, transform.position, Quaternion.identity);
            rewardTransform.GetComponent<Rigidbody2D>().AddForce(Vector2.up * upwardForce, ForceMode2D.Impulse);
        }
        Instantiate(deathParticles, transform.position, Quaternion.identity);
        AudioManager.Instance.PlayHurt(transform.position);
        GameManager.Instance.IncreaseScore(score);
        Destroy(gameObject);
    }
}
