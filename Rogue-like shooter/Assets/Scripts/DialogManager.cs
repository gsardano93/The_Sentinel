using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogManager : MonoBehaviour
{
    static bool isTyping;
    public static IEnumerator PerformLines(string[] lines, TextMeshProUGUI boxText)
    {
        foreach (string line in lines)
        {
            isTyping = true;
            boxText.text = "";
            char[] chars = line.ToCharArray();
            foreach (char letter in chars)
            {
                boxText.text += letter;
                yield return new WaitForSeconds(0.025f);
            }
            isTyping = false;
            yield return new WaitForSeconds(1.4f);
        }
        boxText.text = "";
    }
    public static bool IsTyping() => isTyping;
}
