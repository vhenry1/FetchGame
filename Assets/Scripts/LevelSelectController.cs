using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LevelSelectController : MonoBehaviour
{
    // These scene names decide which buttons are unlocked and where each button goes.
    [SerializeField] private string menuSceneName = "MainMenu";
    [SerializeField] private string[] levelSceneNames = { "SampleScene", "Level2", "Level3" };
    [SerializeField] private int totalLevelSlots = 6;

    private readonly Color bronzeColor = new Color(0.72f, 0.38f, 0.16f);
    private readonly Color silverColor = new Color(0.78f, 0.82f, 0.86f);
    private readonly Color goldColor = new Color(1f, 0.78f, 0.12f);
    private readonly Color unearnedColor = new Color(0.16f, 0.18f, 0.21f);
    private Sprite medalCircleSprite;
    private Font menuFont;

    private void Awake()
    {
        // The level select UI is generated when the scene opens so medal colors can refresh.
        menuFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ??
            Resources.GetBuiltinResource<Font>("Arial.ttf");
        medalCircleSprite = CreateCircleSprite();

        EnsureEventSystem();
        BuildMenu();
    }

    private void BuildMenu()
    {
        var canvas = CreateCanvas();
        CreateBackground(canvas.transform);
        CreateTitle(canvas.transform);
        CreateLevelGrid(canvas.transform);
        CreateBackButton(canvas.transform);
    }

    private Canvas CreateCanvas()
    {
        var canvasObject = new GameObject("Level Select Canvas");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private void CreateBackground(Transform parent)
    {
        var background = new GameObject("Background").AddComponent<Image>();
        background.transform.SetParent(parent, false);
        background.color = new Color(0.08f, 0.12f, 0.17f);
        StretchToParent(background.rectTransform);
    }

    private void CreateTitle(Transform parent)
    {
        var title = CreateText(parent, "Title", "Select Level", 72, TextAnchor.MiddleCenter);
        title.color = new Color(1f, 0.86f, 0.32f);
        title.rectTransform.anchorMin = new Vector2(0.5f, 1f);
        title.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.anchoredPosition = new Vector2(0f, -95f);
        title.rectTransform.sizeDelta = new Vector2(900f, 110f);
    }

    private void CreateLevelGrid(Transform parent)
    {
        // Empty slots become locked buttons so the menu already has room for future levels.
        var grid = new GameObject("Level Grid").AddComponent<RectTransform>();
        grid.transform.SetParent(parent, false);
        grid.anchorMin = new Vector2(0.5f, 0.5f);
        grid.anchorMax = new Vector2(0.5f, 0.5f);
        grid.pivot = new Vector2(0.5f, 0.5f);
        grid.anchoredPosition = new Vector2(0f, -35f);
        grid.sizeDelta = new Vector2(820f, 480f);

        var slots = Mathf.Max(totalLevelSlots, levelSceneNames.Length);
        for (var i = 0; i < slots; i++)
        {
            var column = i % 3;
            var row = i / 3;
            var position = new Vector2(-270f + column * 270f, -85f - row * 155f);

            if (i < levelSceneNames.Length)
            {
                CreateLevelButton(grid, "Level " + (i + 1), levelSceneNames[i], position);
            }
            else
            {
                CreateLockedButton(grid, "Level " + (i + 1), position);
            }
        }
    }

    private void CreateLevelButton(Transform parent, string label, string sceneName, Vector2 position)
    {
        var button = CreateButton(parent, label, position, new Vector2(220f, 120f), new Color(0.18f, 0.42f, 0.72f));
        button.onClick.AddListener(() => SceneManager.LoadScene(sceneName));
        CreateMedalRow(button.transform, sceneName, true);
    }

    private void CreateLockedButton(Transform parent, string label, Vector2 position)
    {
        var button = CreateButton(parent, label + " Locked", position, new Vector2(220f, 120f), new Color(0.25f, 0.27f, 0.3f));
        button.interactable = false;
        CreateMedalRow(button.transform, string.Empty, false);
    }

    private void CreateMedalRow(Transform parent, string sceneName, bool unlocked)
    {
        // Medal progress is loaded from PlayerPrefs whenever the level select scene opens.
        var medalRank = unlocked ? PlayerPrefs.GetInt(LevelAttemptManager.GetMedalPrefsKey(sceneName), 0) : 0;
        var colors = new[]
        {
            medalRank >= 1 ? bronzeColor : unearnedColor,
            medalRank >= 2 ? silverColor : unearnedColor,
            medalRank >= 3 ? goldColor : unearnedColor
        };

        for (var i = 0; i < colors.Length; i++)
        {
            var medal = new GameObject(GetMedalLabel(i) + " Medal").AddComponent<Image>();
            medal.transform.SetParent(parent, false);
            medal.sprite = medalCircleSprite;
            medal.color = colors[i];
            medal.raycastTarget = false;

            var rect = medal.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(-44f + i * 44f, 28f);
            rect.sizeDelta = new Vector2(28f, 28f);
        }
    }

    private string GetMedalLabel(int index)
    {
        switch (index)
        {
            case 0:
                return "Bronze";
            case 1:
                return "Silver";
            default:
                return "Gold";
        }
    }

    private void CreateBackButton(Transform parent)
    {
        var button = CreateButton(parent, "Back", new Vector2(130f, 75f), new Vector2(210f, 62f), new Color(0.22f, 0.3f, 0.42f));
        var rect = button.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(0f, 0f);
        rect.pivot = new Vector2(0f, 0f);
        button.onClick.AddListener(() => SceneManager.LoadScene(menuSceneName));
    }

    private Button CreateButton(Transform parent, string label, Vector2 position, Vector2 size, Color color)
    {
        var buttonObject = new GameObject(label + " Button");
        buttonObject.transform.SetParent(parent, false);

        var image = buttonObject.AddComponent<Image>();
        image.color = color;

        var button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;

        var rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        var text = CreateText(buttonObject.transform, "Label", label, 28, TextAnchor.MiddleCenter);
        text.color = Color.white;
        text.rectTransform.anchorMin = new Vector2(0f, 0.25f);
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = Vector2.zero;
        text.rectTransform.offsetMax = Vector2.zero;

        return button;
    }

    private Text CreateText(Transform parent, string name, string textValue, int size, TextAnchor alignment)
    {
        var text = new GameObject(name).AddComponent<Text>();
        text.transform.SetParent(parent, false);
        text.text = textValue;
        text.font = menuFont;
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private void StretchToParent(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private Sprite CreateCircleSprite()
    {
        // Runtime-generated circle sprite keeps the medal icons simple and asset-free.
        const int size = 64;
        var texture = new Texture2D(size, size);
        var center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        var radius = size * 0.43f;

        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var distance = Vector2.Distance(new Vector2(x, y), center);
                texture.SetPixel(x, y, distance <= radius ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private void EnsureEventSystem()
    {
        // UI buttons need an EventSystem to receive mouse, touch, and keyboard input.
        if (FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }
}
