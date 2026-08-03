using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LevelAttemptManager : MonoBehaviour
{
    [Header("Level Limits")]
    [SerializeField] private int maxBalls = 5;
    [SerializeField] private int goldThrows = 1;
    [SerializeField] private int silverThrows = 3;

    [Header("HUD")]
    [SerializeField] private Color panelColor = new Color(0.05f, 0.07f, 0.1f, 0.78f);
    [SerializeField] private Color accentColor = new Color(1f, 0.86f, 0.32f);

    private Text ballsText;
    private Text statusText;
    private Text resultText;
    private GameObject resultPanel;
    private GameObject pausePanel;
    private Font hudFont;
    private int ballsUsed;
    private bool levelEnded;
    private bool isPaused;

    public bool IsLevelEnded => levelEnded;
    public bool CanThrow => !levelEnded && !isPaused && ballsUsed < maxBalls;

    public static string GetMedalPrefsKey(string sceneName)
    {
        // One PlayerPrefs key per scene keeps medal progress separate between levels.
        return "LevelMedal_" + sceneName;
    }

    private void Awake()
    {
        // Each level can override ball limits and medal thresholds by scene name.
        ConfigureForActiveScene();
        hudFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ??
            Resources.GetBuiltinResource<Font>("Arial.ttf");

        EnsureEventSystem();
        BuildHud();
        UpdateHud("Pull back and release. Get the ball to Sallie.");
    }

    private void Update()
    {
        if (levelEnded)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetPaused(!isPaused);
        }
    }

    public void RegisterLauncher(FetchBallLauncher launcher)
    {
        if (launcher == null)
        {
            return;
        }

        UpdateHud("Pull back and release. Get the ball to Sallie.");
    }

    public bool TryUseBall()
    {
        // A ball is spent only when the player successfully launches a shot.
        if (levelEnded || isPaused)
        {
            return false;
        }

        if (ballsUsed >= maxBalls)
        {
            ShowOutOfBalls();
            return false;
        }

        ballsUsed++;
        UpdateHud("Shot " + ballsUsed + " launched.");
        return true;
    }

    public bool ResolveMiss()
    {
        // Called after hazards, falling, or settling; returns whether the player can keep trying.
        if (levelEnded)
        {
            return false;
        }

        if (ballsUsed >= maxBalls)
        {
            ShowOutOfBalls();
            return false;
        }

        UpdateHud("Miss! Try a different angle.");
        return true;
    }

    public void CompleteLevel()
    {
        if (levelEnded)
        {
            return;
        }

        Time.timeScale = 1f;
        isPaused = false;
        levelEnded = true;

        var medalRank = GetMedalRank();
        var medal = GetMedalName(medalRank);
        // Save only the best medal so replaying with a worse score does not erase progress.
        var improved = SaveBestMedal(medalRank);

        UpdateHud("Level complete!");
        resultText.text = medal + " Medal\n" + ballsUsed + " / " + maxBalls + " balls used" +
            (improved ? "\nNew best!" : "\nBest saved.") + "\nPress R to replay.";
        resultPanel.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = isPaused ? 0f : 1f;
        pausePanel.SetActive(isPaused);
        UpdateHud(isPaused ? "Paused." : "Pull back and release. Get the ball to Sallie.");
    }

    private void ShowOutOfBalls()
    {
        Time.timeScale = 1f;
        isPaused = false;
        levelEnded = true;
        UpdateHud("Out of balls!");
        resultText.text = "Out of Balls\nPress R to retry.";
        resultPanel.SetActive(true);
    }

    private int GetMedalRank()
    {
        if (ballsUsed <= goldThrows)
        {
            return 3;
        }

        if (ballsUsed <= silverThrows)
        {
            return 2;
        }

        return 1;
    }

    private string GetMedalName(int medalRank)
    {
        switch (medalRank)
        {
            case 3:
                return "Gold";
            case 2:
                return "Silver";
            default:
                return "Bronze";
        }
    }

    private bool SaveBestMedal(int medalRank)
    {
        var sceneName = SceneManager.GetActiveScene().name;
        var key = GetMedalPrefsKey(sceneName);
        var previousBest = PlayerPrefs.GetInt(key, 0);

        if (medalRank <= previousBest)
        {
            return false;
        }

        PlayerPrefs.SetInt(key, medalRank);
        PlayerPrefs.Save();
        return true;
    }

    private void ConfigureForActiveScene()
    {
        switch (SceneManager.GetActiveScene().name)
        {
            case "Level2":
                maxBalls = 6;
                goldThrows = 2;
                silverThrows = 4;
                break;
            case "Level3":
                maxBalls = 7;
                goldThrows = 3;
                silverThrows = 5;
                break;
            default:
                maxBalls = 5;
                goldThrows = 1;
                silverThrows = 3;
                break;
        }
    }

    private void BuildHud()
    {
        // The HUD is still runtime-generated because it is gameplay feedback, not level layout.
        var canvasObject = new GameObject("Level HUD Canvas");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        ballsText = CreateText(canvasObject.transform, "Balls Text", 28, TextAnchor.UpperRight);
        ballsText.rectTransform.anchorMin = new Vector2(1f, 1f);
        ballsText.rectTransform.anchorMax = new Vector2(1f, 1f);
        ballsText.rectTransform.pivot = new Vector2(1f, 1f);
        ballsText.rectTransform.anchoredPosition = new Vector2(-32f, -24f);
        ballsText.rectTransform.sizeDelta = new Vector2(420f, 70f);

        statusText = CreateText(canvasObject.transform, "Status Text", 24, TextAnchor.UpperLeft);
        statusText.rectTransform.anchorMin = new Vector2(0f, 1f);
        statusText.rectTransform.anchorMax = new Vector2(0f, 1f);
        statusText.rectTransform.pivot = new Vector2(0f, 1f);
        statusText.rectTransform.anchoredPosition = new Vector2(32f, -26f);
        statusText.rectTransform.sizeDelta = new Vector2(860f, 90f);

        BuildResultPanel(canvasObject.transform);
        BuildPausePanel(canvasObject.transform);
    }

    private void BuildResultPanel(Transform parent)
    {
        var panelImage = new GameObject("Result Panel").AddComponent<Image>();
        resultPanel = panelImage.gameObject;
        panelImage.transform.SetParent(parent, false);
        panelImage.color = panelColor;
        panelImage.raycastTarget = false;
        panelImage.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        panelImage.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        panelImage.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        panelImage.rectTransform.anchoredPosition = Vector2.zero;
        panelImage.rectTransform.sizeDelta = new Vector2(760f, 280f);

        resultText = CreateText(resultPanel.transform, "Result Text", 42, TextAnchor.MiddleCenter);
        resultText.rectTransform.anchorMin = Vector2.zero;
        resultText.rectTransform.anchorMax = Vector2.one;
        resultText.rectTransform.offsetMin = Vector2.zero;
        resultText.rectTransform.offsetMax = Vector2.zero;
        resultText.color = accentColor;
        resultPanel.SetActive(false);
    }

    private void BuildPausePanel(Transform parent)
    {
        var panelImage = new GameObject("Pause Panel").AddComponent<Image>();
        pausePanel = panelImage.gameObject;
        panelImage.transform.SetParent(parent, false);
        panelImage.color = panelColor;
        panelImage.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        panelImage.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        panelImage.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        panelImage.rectTransform.anchoredPosition = Vector2.zero;
        panelImage.rectTransform.sizeDelta = new Vector2(620f, 430f);

        var title = CreateText(pausePanel.transform, "Pause Title", 48, TextAnchor.MiddleCenter);
        title.text = "Paused";
        title.color = accentColor;
        title.rectTransform.anchorMin = new Vector2(0.5f, 1f);
        title.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.anchoredPosition = new Vector2(0f, -36f);
        title.rectTransform.sizeDelta = new Vector2(520f, 70f);

        CreateButton(pausePanel.transform, "Resume", new Vector2(0f, -135f), () => SetPaused(false));
        CreateButton(pausePanel.transform, "Retry", new Vector2(0f, -220f), RestartLevel);
        CreateButton(pausePanel.transform, "Main Menu", new Vector2(0f, -305f), LoadMainMenu);

        pausePanel.SetActive(false);
    }

    private Button CreateButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        var buttonObject = new GameObject(label + " Button");
        buttonObject.transform.SetParent(parent, false);

        var image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.18f, 0.42f, 0.72f);

        var button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        var rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(360f, 64f);

        var text = CreateText(buttonObject.transform, "Label", 28, TextAnchor.MiddleCenter);
        text.text = label;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = Vector2.zero;
        text.rectTransform.offsetMax = Vector2.zero;
        return button;
    }

    private Text CreateText(Transform parent, string name, int size, TextAnchor alignment)
    {
        var text = new GameObject(name).AddComponent<Text>();
        text.transform.SetParent(parent, false);
        text.font = hudFont;
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private void UpdateHud(string status)
    {
        if (ballsText != null)
        {
            ballsText.text = "Balls: " + (maxBalls - ballsUsed) + " / " + maxBalls;
        }

        if (statusText != null)
        {
            statusText.text = status + "\nGold: " + goldThrows + "  Silver: " + silverThrows + "  Bronze: finish";
        }
    }

    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }
}
