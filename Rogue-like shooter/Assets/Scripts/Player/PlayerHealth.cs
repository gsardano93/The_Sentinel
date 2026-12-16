using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] Transform deathParticles;
    bool isInvicible;

    public void TakeDamage(int damage)
    {
        if (FindObjectOfType<InGameUI>().IsExitingTheGame())
            return;
        if (!isInvicible)
        {
            AudioManager.Instance.PlayDeath();
            Instantiate(deathParticles, transform.position, Quaternion.identity);
            GameManager.Instance.IncreaseDeathCounter();
            GameManager.Instance.RespawnPlayer(transform.position);
            Destroy(gameObject);
        }
    }
    public void SetInvincibility(bool enable) => isInvicible = enable;

    public void ActiveInvincibilityInterval()
    {
        StartCoroutine(InvincibilityRoutine());
    }

    IEnumerator InvincibilityRoutine()
    {
        isInvicible = true;

        yield return new WaitForSeconds(0.7f);
        isInvicible = false;
    }


}
