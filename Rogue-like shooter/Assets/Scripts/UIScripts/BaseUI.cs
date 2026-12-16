using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BaseUI : MonoBehaviour
{
    [SerializeField] protected GameObject fadePanel;
    protected Button[] buttons;

    virtual protected void Awake()
    {
        buttons = GetComponentsInChildren<Button>(true);
        foreach (Button button in buttons)
            button.gameObject.AddComponent<HoveringButton>();
    }
    virtual protected IEnumerator FadeRoutine(float fadeStart, float fadeEnd)
    {
        float duration = 1f;
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(fadeStart, fadeEnd, timer / duration);
            Color fadePanelColor = fadePanel.GetComponent<Image>().color;
            fadePanel.GetComponent<Image>().color = new Color(fadePanelColor.r, fadePanelColor.g, fadePanelColor.b, alpha);
            yield return null;
        }
    }
    virtual protected void DisableAllButtons()
    {
        foreach (Button button in buttons)
            button.gameObject.SetActive(false);
    }
}
