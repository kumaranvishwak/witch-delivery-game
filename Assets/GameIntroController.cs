using TMPro;
using UnityEngine;

public class GameIntroController : MonoBehaviour
{
    public Camera mainCamera;

    public Vector3 startPosition = new Vector3(9.83f, 2.43f, -2.87f);
    public Vector3 targetPosition = new Vector3(0f, 10f, -25.7f);

    public Vector3 targetRotationEuler = new Vector3(20f, 0f, 0f);

    public GameObject introCanvas;
    public GameObject germanIntroCanvas;
    public GameObject gameManager;
    public GameObject planeManager;
    public GameObject collectibleSpawner;
    public GameObject gameUI;
    public GameObject pauseBtn;
    public MonoBehaviour airplanceScript;

    public TextMeshProUGUI countdownText;  // ⬅️ Add this (assign from UI)
    public float transitionDuration = 2f;
    public float gameStartDelay = 5f;       // 5 second countdown

    private bool started = false;

    void Start()
    {
        //// Reset environment lighting to normal
        //RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
        //RenderSettings.ambientLight = Color.white;
        //RenderSettings.ambientIntensity = 1f;
        //RenderSettings.reflectionIntensity = 1f;

        //// Force Unity to re-update lighting environment
        //DynamicGI.UpdateEnvironment();

        if (LanguageManager.Instance.currentLanguage == Language.German)
        {
            germanIntroCanvas.SetActive(true);
            introCanvas.SetActive(false);
        }
        else
        {
            introCanvas.SetActive(true);
            germanIntroCanvas.SetActive(false);
        }

        mainCamera.transform.position = startPosition;
        mainCamera.transform.rotation = Quaternion.Euler(0f, -90f, 0f);

        gameManager.SetActive(false);
        planeManager.SetActive(false);
        gameUI.SetActive(false);
        countdownText.gameObject.SetActive(false);  // Hide at start
    }

    void Update()
    {
        if (!started)
        {
#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0))
#else
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
#endif
            {
                started = true;
                StartCoroutine(AnimateCameraAndStartGame());
            }
        }
    }

    private System.Collections.IEnumerator AnimateCameraAndStartGame()
    {
        introCanvas.SetActive(false);
        germanIntroCanvas.SetActive(false);

        Vector3 initialPos = mainCamera.transform.position;
        Quaternion initialRot = mainCamera.transform.rotation;
        Quaternion targetRot = Quaternion.Euler(targetRotationEuler);

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / transitionDuration;
            mainCamera.transform.position = Vector3.Lerp(initialPos, targetPosition, t);
            mainCamera.transform.rotation = Quaternion.Slerp(initialRot, targetRot, t);
            yield return null;
        }

        // Show countdown
        countdownText.gameObject.SetActive(true);
        float countdown = gameStartDelay;

        while (countdown > 0)
        {
            if (LanguageManager.Instance.currentLanguage == Language.German)
            {
                countdownText.text = "Spiel startet in: " + Mathf.Ceil(countdown).ToString();
            }
            else
            {
                countdownText.text = "Game starts in: " + Mathf.Ceil(countdown).ToString();
            }
            countdown -= Time.deltaTime;
            yield return null;
        }

        countdownText.gameObject.SetActive(false);

        // Start game after countdown
        gameManager.SetActive(true);
        planeManager.SetActive(true);
        gameUI.SetActive(true);
        airplanceScript.enabled = true;
        collectibleSpawner.SetActive(true);
        pauseBtn.SetActive(true);
    }
}
