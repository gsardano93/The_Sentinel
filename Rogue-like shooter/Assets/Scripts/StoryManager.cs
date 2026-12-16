using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StoryManager : MonoBehaviour
{
    InGameUI inGameUI;
    [SerializeField] string[] introLines;
    [SerializeField] string[] outroLines;
    private float timerTyping;
    TextMeshProUGUI textBox;

    void Awake()
    {
        inGameUI = FindObjectOfType<InGameUI>();
        textBox = inGameUI.GetTextObject().GetComponentInChildren<TextMeshProUGUI>();
        StartCoroutine(PlayIntroRoutine());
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
    private IEnumerator PlayIntroRoutine()
    {
        SetPlayerControllable(false);
        yield return new WaitForSeconds(2f);
        inGameUI.GetTextObject().SetActive(true);        
        yield return StartCoroutine(DialogManager.PerformLines(introLines, textBox));
        inGameUI.GetTextObject().SetActive(false);
        SetPlayerControllable(true);
        GameManager.Instance.CanCountGameTime(true);
    }
    public void PlayOutro()
    {
        StartCoroutine(PlayOutroRoutine());
    }
    private IEnumerator PlayOutroRoutine()
    {
        GameManager.Instance.CanCountGameTime(false);
        SetPlayerControllable(false);
        yield return new WaitForSeconds(1f);
        inGameUI.GetTextObject().SetActive(true);
        yield return StartCoroutine(DialogManager.PerformLines(outroLines, textBox));
        inGameUI.GetTextObject().SetActive(false);
        yield return new WaitForSeconds(1f);
        inGameUI.FadeOut();
        AudioManager.Instance.FadeOutTrackRoutine();
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(2);
    }
    private void SetPlayerControllable(bool enable)
    {
        FindObjectOfType<PlayerMovement>().SetCanMove(enable);
        FindObjectOfType<PlayerAttack>().SetCanMove(enable);
    }
}
