using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : BaseUI
{
    [SerializeField] string[] messages;
    [SerializeField] TextMeshProUGUI introText;
    [SerializeField] GameObject menuObjects;
    [SerializeField] GameObject introObjects;
    float timerTyping;
    void Start()
    {
        StartCoroutine(AudioManager.Instance.FadeInTrackRoutine(AudioManager.Instance.GetMainMenuTheme()));
        StartCoroutine(FadeRoutine(1, 0));
        if (!GameManager.Instance.IntroHasBeenPlayed())
            StartCoroutine(IntroRoutine());
        else
            menuObjects.SetActive(true);
    }

    private void Update()
    {
        if (DialogManager.IsTyping())
        {
            timerTyping += Time.deltaTime;
            if (timerTyping > 0.1f)
            {
                AudioManager.Instance.PlayNeutralClick();
                timerTyping = 0;
            }
        }
    }

    IEnumerator IntroRoutine()
    {
        yield return new WaitForSeconds(2.5f);
        introObjects.gameObject.SetActive(true);
        yield return StartCoroutine(DialogManager.PerformLines(messages, introText));
        introObjects.SetActive(false);
        yield return new WaitForSeconds(1f);
        menuObjects.SetActive(true);
        GameManager.Instance.SetIntroHasBeenPlayed(true);
    }

    public void StartGame()
    {
        GameManager.Instance.OverTheGame();
        DisableAllButtons();
        StartCoroutine(StartGameRoutine());
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    IEnumerator StartGameRoutine()
    {
        StartCoroutine(AudioManager.Instance.FadeOutTrackRoutine());
        yield return StartCoroutine(FadeRoutine(0,1));
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(1);
    }

}
