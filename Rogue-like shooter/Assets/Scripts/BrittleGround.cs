using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrittleGround : MonoBehaviour, IDamageable
{
    [SerializeField] ParticleSystem particles;
    public void TakeDamage(int damage)
    {
        Instantiate(particles, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }


}
