using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MainMenuController : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    [Header("Navigation")]
    [SerializeField] private string playSceneName = "LevelSelect";

    private void Awake()
    {
        // The menu UI is placed in MainMenu.unity; this script only hooks up behavior.
        EnsureEventSystem();
        AssignFallbackFonts();
        FindMissingButtons();
        ConfigureButtonListeners();
    }

    private void OnDestroy()
    {
        // Remove listeners so duplicated callbacks are not kept if the object is recreated.
        if (playButton != null)
        {
            playButton.onClick.RemoveListener(LoadLevelSelect);
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveListener(QuitGame);
        }
    }

    public void LoadLevelSelect()
    {
        SceneManager.LoadScene(playSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        Debug.Log("Quit requested from the main menu.");
#else
        Application.Quit();
#endif
    }

    private void ConfigureButtonListeners()
    {
        if (playButton != null)
        {
            playButton.onClick.RemoveListener(LoadLevelSelect);
            playButton.onClick.AddListener(LoadLevelSelect);
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveListener(QuitGame);
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    private void FindMissingButtons()
    {
        // Name-based fallback keeps the scene usable if a button reference is cleared by accident.
        if (playButton == null)
        {
            playButton = FindButton("Play Button");
        }

        if (quitButton == null)
        {
            quitButton = FindButton("Quit Button");
        }
    }

    private Button FindButton(string objectName)
    {
        var buttonObject = GameObject.Find(objectName);
        return buttonObject != null ? buttonObject.GetComponent<Button>() : null;
    }

    private void AssignFallbackFonts()
    {
        // Scene text remains editable; this only fills in a missing font reference at runtime.
        var menuFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ??
            Resources.GetBuiltinResource<Font>("Arial.ttf");

        foreach (var text in FindObjectsByType<Text>(FindObjectsSortMode.None))
        {
            if (text.font == null)
            {
                text.font = menuFont;
            }
        }
    }

    private void EnsureEventSystem()
    {
        // Scene menus need an EventSystem so UI buttons can receive pointer and keyboard input.
        var existingEventSystem = FindFirstObjectByType<EventSystem>();
        if (existingEventSystem != null)
        {
            if (existingEventSystem.GetComponent<InputSystemUIInputModule>() == null)
            {
                existingEventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
            }

            return;
        }

        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }
}
