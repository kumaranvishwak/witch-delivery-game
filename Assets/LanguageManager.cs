using UnityEngine;

public enum Language { English, German }

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;
    public Language currentLanguage = Language.English;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // persists across scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetLanguage(Language lang)
    {
        currentLanguage = lang;
    }

    public void SetLanguageEnglish()
    {
        LanguageManager.Instance.SetLanguage(Language.English);
    }

    public void SetLanguageGerman()
    {
        LanguageManager.Instance.SetLanguage(Language.German);
    }
}
