using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InGameUI : BaseUI
{
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI gameOverText;
    [SerializeField] TextMeshProUGUI totalScoreText;
    [SerializeField] GameObject continueObject;

    [SerializeField] GameObject startEncounterUI;
    [SerializeField] GameObject endEncounterUI;
    [SerializeField] GameObject pauseUI;
    [SerializeField] GameObject textBoxObject;
    PlayerController inputActions;
    bool isPaused = false;
    bool isExitingTheGame;

    protected override void Awake()
    {
        base.Awake();
        inputActions = new PlayerController();
        inputActions.UI.PauseGame.performed += _ => PauseGame();
    }
    public GameObject GetTextObject() => textBoxObject;
    private void PauseGame()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            pauseUI.SetActive(true);
            Time.timeScale = 0;
        }
        else
        {
            pauseUI.SetActive(false);
            Time.timeScale = 1;
        }
    }

    void Start()
    {
        StartCoroutine(AudioManager.Instance.FadeInTrackRoutine(AudioManager.Instance.GetMainGameTheme()));
        StartCoroutine(FadeRoutine(1, 0));
        UpdateLivesText();
        UpdateTotalScore();
    }
    public void FadeOut()
    {
        StartCoroutine(FadeRoutine(0, 1));
    }
    public void ResumeGame()
    {
        isPaused = !isPaused;
        pauseUI.SetActive(false);
        Time.timeScale = 1;
    }
    public void QuitGame()
    {
        GameManager.Instance.OverTheGame();
        StartCoroutine(QuitGameRoutine());
    }

    public void ShowStartEncounterUI()
    {
        startEncounterUI.SetActive(true);
    }
    public void ShowEndEncounterUI()
    {
        endEncounterUI.SetActive(true);
    }

    public void UpdateTotalScore()
    {
        totalScoreText.text = GameManager.Instance.GetTotalScore().ToString();
    }
    public void UpdateLivesText()
    {
        livesText.text = GameManager.Instance.GetLives().ToString();
    }
    public void ShowGameOverMessage()
    {
        gameOverText.gameObject.SetActive(true);
    }
    public void ShowContinueObject()
    {
        continueObject.SetActive(true);
    }
    public void ChooseToContinue()
    {
        continueObject.SetActive(false);
        GameManager.Instance.RestartGame();
    }
    public void ChooseToDontCOntinue()
    {
        continueObject.SetActive(false);
        GameManager.Instance.OverTheGame();
        StartCoroutine(GameOverRoutine());
    }
    private IEnumerator QuitGameRoutine()
    {
        Button[] buttons = FindObjectsOfType<Button>();
        foreach (Button button in buttons)
            button.gameObject.SetActive(false);
        Time.timeScale = 1;
        isExitingTheGame = true;
        StartCoroutine(AudioManager.Instance.FadeOutTrackRoutine());
        yield return StartCoroutine(FadeRoutine(0, 1));
        SceneManager.LoadScene(0);
    }
    private IEnumerator GameOverRoutine()
    {
        Button[] buttons = FindObjectsOfType<Button>();
        foreach (Button button in buttons)
            button.gameObject.SetActive(false);
        yield return new WaitForSeconds(1f);
        gameOverText.gameObject.SetActive(true);
        yield return new WaitForSeconds(3f);
        StartCoroutine(AudioManager.Instance.FadeOutTrackRoutine());
        yield return StartCoroutine(FadeRoutine(0, 1));
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(0);
    }
    public bool IsExitingTheGame() => isExitingTheGame;
    public bool GameIsPaused() => isPaused;
    private void OnEnable()
    {
        inputActions.Enable();
    }
    private void OnDestroy()
    {
        inputActions.Dispose();
    }
}
