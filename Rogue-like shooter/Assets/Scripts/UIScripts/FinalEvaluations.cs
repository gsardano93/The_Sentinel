using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalEvaluations : BaseUI
{
    [SerializeField] TextMeshProUGUI scoresText;
    [SerializeField] TextMeshProUGUI finalGradeText;
    [SerializeField] GameObject mainMenuButton;
    float time;
    int minutes;
    int seconds;
    string finalGrade;
    void Start()
    {
        time = GameManager.Instance.GetGameTime();
        minutes = (int)time / 60;
        seconds = (int)time - minutes * 60;
        CalculateFinalGrade();
        StartCoroutine(ShowEvaluationsRoutine());
    }

    private void CalculateFinalGrade()
    {
        int totalScore = GameManager.Instance.GetTotalScore();
        if (totalScore <= 1000)
        {
            finalGrade = "D";
            return;
        }
        if (totalScore > 1000 && totalScore <= 2000)
        {
            finalGrade = "C";
            return;
        }
        if (totalScore > 2000 && totalScore <= 3000)
        {
            finalGrade = "B";
            return;
        }
        if (totalScore > 3000 && totalScore <= 5000)
        {
            finalGrade = "A";
            return;
        }
        if (totalScore > 5000)
        {
            finalGrade = "S";
            return;
        }

    }

    private IEnumerator ShowEvaluationsRoutine()
    {
        StartCoroutine(AudioManager.Instance.FadeInTrackRoutine(AudioManager.Instance.GetEndTheme()));
        yield return StartCoroutine(FadeRoutine(1, 0));
        yield return new WaitForSeconds(2f);
        scoresText.text += minutes + " : " + seconds;
        AudioManager.Instance.PlayNeutralClick();
        yield return new WaitForSeconds(0.5f);
        scoresText.text += "\n" + GameManager.Instance.GetTotalScore().ToString();
        AudioManager.Instance.PlayNeutralClick();
        yield return new WaitForSeconds(0.5f);
        scoresText.text += "\n" + GameManager.Instance.GetTotalDeaths().ToString();
        AudioManager.Instance.PlayNeutralClick();
        yield return new WaitForSeconds(1f);
        finalGradeText.gameObject.SetActive(true);
        finalGradeText.text = finalGrade.ToString();
        AudioManager.Instance.PlayExplosion(Vector3.zero);
        yield return new WaitForSeconds(1f);
        mainMenuButton.SetActive(true);
    }

    public void BackToMainMenu()
    {
        StartCoroutine(BackToMainMenuRoutine());
    }

    private IEnumerator BackToMainMenuRoutine()
    {
        DisableAllButtons();
        StartCoroutine(AudioManager.Instance.FadeOutTrackRoutine());
       yield return StartCoroutine(FadeRoutine(0, 1));
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(0);
    }
}
