using TMPro;
using UnityEngine;

public class LocalizedText : MonoBehaviour
{
    public string englishText;
    public string germanText;

    private void Update()
    {
        TextMeshProUGUI tmp = GetComponent<TextMeshProUGUI>();
        if (LanguageManager.Instance.currentLanguage == Language.German)
            tmp.text = germanText;
        else
            tmp.text = englishText;
    }
}
