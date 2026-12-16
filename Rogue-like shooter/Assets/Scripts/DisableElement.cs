using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableElement : MonoBehaviour
{
    public void Disable() => gameObject.SetActive(false);
}
