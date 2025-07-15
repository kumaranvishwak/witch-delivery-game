using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanguageSelector : MonoBehaviour
{
    public void SetLanguageEnglish()
    {
        LanguageManager.Instance.SetLanguageEnglish();
    }

    public void SetLanguageGerman()
    {
        LanguageManager.Instance.SetLanguageGerman();
    }
}
