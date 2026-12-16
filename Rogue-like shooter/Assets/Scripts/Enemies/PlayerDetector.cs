using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDetector : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerMovement>() != null)
        {
            EnemyBase enemy = GetComponentInParent<EnemyBase>();
            enemy.SetPlayerDetected(true);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
         if (collision.GetComponent<PlayerMovement>() != null)
        {
            EnemyBase enemy = GetComponentInParent<EnemyBase>();
            enemy.SetPlayerDetected(false);
        }
    }
}
