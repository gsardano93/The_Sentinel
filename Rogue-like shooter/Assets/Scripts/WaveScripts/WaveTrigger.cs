using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using UnityEngine;

public class WaveTrigger : MonoBehaviour
{
    [Serializable]
    public struct EnemyInWave
    {
        public GameObject enemyObject;
        public int numberOfWave;
    }

    [SerializeField] float lineCheck;

    [SerializeField] LayerMask whatIsPlayer;
    //[SerializeField] GameObject[] enemies;
    [SerializeField] List<EnemyInWave> enemyInWaveList;
    [SerializeField] int totalWaves;
    int numberOfWave;
    int enemyPerWave;
    int enemyCounter;
    bool hasBeenActivated;
    void Awake()
    {
        //????
        /* foreach(EnemyInWave enemyInWave in enemyInWaveList)
         {
             if(totalWaves<enemyInWave.numberOfWave)
                 totalWaves = enemyInWave.numberOfWave;
         }*/
        totalWaves = enemyInWaveList.Max(x => x.numberOfWave) + 1;
        Debug.Log(totalWaves);
    }
    void Update()
    {
        if (Physics2D.Raycast(transform.position, Vector2.down, lineCheck, whatIsPlayer) ||
        Physics2D.Raycast(transform.position, Vector2.up, lineCheck, whatIsPlayer))
        {
            if (!hasBeenActivated)
                StartCoroutine(StartWavesRoutine());
        }
    }

    private void NextWave()
    {
        foreach (EnemyInWave enemyInWave in enemyInWaveList)
        {
            if (enemyInWave.numberOfWave == numberOfWave)
            {
                enemyInWave.enemyObject.SetActive(true);
                enemyPerWave++;
            }
        }
        if (numberOfWave == totalWaves)
            StartCoroutine(EndEncounterRoutine());
    }
    private IEnumerator EndEncounterRoutine()
    {
        WaveManager.Instance.SetEncounter(false);
        WaveManager.Instance.ExitEncounter();
        Time.timeScale = 0.5f;
        yield return new WaitForSecondsRealtime(0.5f);
        Time.timeScale = 1f;
        for (int i = 0; i < 3; i++)
        {
            FindObjectOfType<InGameUI>().ShowEndEncounterUI();
            AudioManager.Instance.PlayPositiveClick();
            yield return new WaitForSeconds(0.9f);
        }
        Destroy(gameObject);
    }

    public void EliminateEnemy()
    {
        enemyCounter++;
        if (enemyCounter == enemyPerWave)
        {
            enemyCounter = 0;
            numberOfWave++;
            enemyPerWave = 0;
            NextWave();
        }
    }
    private IEnumerator StartWavesRoutine()
    {
        WaveManager.Instance.EnterEncounter();
        WaveManager.Instance.SetEncounter(true);
        CinemachineVirtualCamera camera = FindObjectOfType<CinemachineVirtualCamera>();
        camera.Follow = transform;
        hasBeenActivated = true;
        FindObjectOfType<InGameUI>().ShowStartEncounterUI();
        AudioManager.Instance.PlayAlarmSound();
        yield return new WaitForSeconds(1f);
        NextWave();
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -lineCheck));
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, lineCheck));
    }
}
