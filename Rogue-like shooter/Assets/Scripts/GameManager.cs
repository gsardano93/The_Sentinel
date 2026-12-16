using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Cinemachine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    bool introHasBeenPlayed;
    [SerializeField] int lives = 3;
   [SerializeField] int totalScore;
   [SerializeField] float gameTime;
    bool canCountGameTime;
    [SerializeField]int deathCounts;
    [SerializeField] Transform playerPrefab;
    [SerializeField] Transform powerUp;
    CinemachineVirtualCamera virtualCamera;
    InGameUI inGameUI;
    float scalingTimeMax = 0.5f;
    void Update()
    {
        if (canCountGameTime)
            gameTime += Time.deltaTime;
    }
    public void CanCountGameTime(bool enabled) => canCountGameTime = enabled;
    public void RespawnPlayer(Vector2 lastPos)
    {
        if (SceneManager.GetActiveScene().buildIndex == 1)
            StartCoroutine(RespawnRoutine(lastPos));
    }
    public void IncreaseScore(int scoreToAdd)
    {
        inGameUI = FindObjectOfType<InGameUI>();
        totalScore += scoreToAdd;
        inGameUI.UpdateTotalScore();
    }
    public void IncreaseDeathCounter() => deathCounts++;
    public int GetTotalScore()
    {
        return totalScore;
    }
    public void RestartGame()
    {
        StartCoroutine(RestartGameRoutine());
    }
    public int GetLives()
    {
        return lives;
    }
    public void OverTheGame()
    {
        totalScore = 0;
        deathCounts = 0;
        gameTime = 0;
        canCountGameTime = false;
    }

    IEnumerator RestartGameRoutine()
    {
        Instantiate(powerUp, (Vector2)Camera.main.transform.position + new Vector2(4, 0), Quaternion.identity);
        lives = 3;
        inGameUI = FindObjectOfType<InGameUI>();
        inGameUI.UpdateLivesText();
        IncreaseScore(-totalScore);
        Transform player = Instantiate(playerPrefab, (Vector2)Camera.main.transform.position, Quaternion.identity);
        if (!WaveManager.Instance.IsInAnEncounter())
        {
            virtualCamera = FindObjectOfType<CinemachineVirtualCamera>();
            virtualCamera.Follow = player;
        }
        else
            WaveManager.Instance.EnterEncounter();
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        playerHealth.ActiveInvincibilityInterval();
        float scalingTime = 0;
        while (scalingTime < scalingTimeMax)
        {
            scalingTime += Time.deltaTime;
            player.localScale = Vector3.Lerp(new Vector3(0, 1, 1), new Vector3(1, 1, 1), scalingTime / scalingTimeMax);
            yield return null;
        }
    }
    IEnumerator RespawnRoutine(Vector2 lastpos)
    {
        yield return new WaitForSeconds(1.25f);
        if (lives > 0)
        {
            Transform player = Instantiate(playerPrefab, lastpos + new Vector2(0, 3f), Quaternion.identity);
            if (!WaveManager.Instance.IsInAnEncounter())
            {
                virtualCamera = FindObjectOfType<CinemachineVirtualCamera>();
                virtualCamera.Follow = player;
                Debug.Log(virtualCamera);
            }
            else
                WaveManager.Instance.EnterEncounter();
            lives--;
            inGameUI = FindObjectOfType<InGameUI>();
            inGameUI.UpdateLivesText();
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            playerHealth.ActiveInvincibilityInterval();
            float scalingTime = 0;
            while (scalingTime < scalingTimeMax)
            {
                scalingTime += Time.deltaTime;
                player.localScale = Vector3.Lerp(new Vector3(0, 1, 1), new Vector3(1, 1, 1), scalingTime / scalingTimeMax);
                yield return null;
            }
        }
        else
        {
            inGameUI = FindObjectOfType<InGameUI>();
            inGameUI.ShowContinueObject();
        }
    }

    public void SetIntroHasBeenPlayed(bool enable) => introHasBeenPlayed = enable;
    public bool IntroHasBeenPlayed() => introHasBeenPlayed;
    public float GetGameTime() => gameTime;
    public int GetTotalDeaths()=>deathCounts;
}
