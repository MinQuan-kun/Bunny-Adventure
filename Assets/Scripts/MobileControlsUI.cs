using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Provides responsive on-screen touch controls (Left, Right, Jump, Pause)
/// for mobile devices and Unity Editor testing. Automatically attaches to a Canvas
/// and hides movement controls when the game is paused or ended.
/// </summary>
public class MobileControlsUI : MonoBehaviour
{
    [Header("Visibility")]
    [SerializeField] private bool showInEditor = false;
    [SerializeField] private bool showOnDesktop = false;

    [Header("Layout")]
    [SerializeField] private float moveButtonSize = 165f;
    [SerializeField] private float jumpButtonSize = 195f;
    [SerializeField] private float pauseButtonSize = 105f;
    [SerializeField] private float edgePadding = 56f;
    [SerializeField] private float buttonSpacing = 28f;

    public static bool UsesTouch => Application.isMobilePlatform || (Application.platform == RuntimePlatform.WebGLPlayer && Input.touchSupported);
    public float HorizontalInput { get; private set; }
    private bool jumpQueued;
    private TouchHoldButton jumpButton;
    public bool JumpHeld => jumpButton && jumpButton.IsPressed;

    private GameObject controlsRoot;
    private GameObject movementGroup;
    private TouchHoldButton leftButton;
    private TouchHoldButton rightButton;
    private PauseMenu pauseMenu;

    private static Sprite roundedSprite;

    public static MobileControlsUI EnsureInstance()
    {
        MobileControlsUI existing = FindAnyObjectByType<MobileControlsUI>();
        if (existing != null)
            return existing;

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return null;

        GameObject host = new GameObject("MobileControlsRoot", typeof(RectTransform), typeof(SafeAreaFitter), typeof(MobileControlsUI));
        host.transform.SetParent(canvas.transform, false);
        RectTransform rt = host.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        return host.GetComponent<MobileControlsUI>();
    }

    private void Awake()
    {
        pauseMenu = FindAnyObjectByType<PauseMenu>();
        BuildControlsIfNeeded();
        UpdateVisibility();
    }

    private void Update()
    {
        UpdateVisibility();

        if (leftButton == null || rightButton == null)
            return;

        float h = 0f;
        if (leftButton.IsPressed) h -= 1f;
        if (rightButton.IsPressed) h += 1f;
        HorizontalInput = h;
    }

    public bool ConsumeJumpPressed()
    {
        if (!jumpQueued)
            return false;

        jumpQueued = false;
        return true;
    }

    private void UpdateVisibility()
    {
        bool shouldShowTouch = UsesTouch
            || (Application.isEditor && showInEditor)
            || showOnDesktop;

        if (controlsRoot != null && controlsRoot.activeSelf != shouldShowTouch)
            controlsRoot.SetActive(shouldShowTouch);

        // Hide movement/jump buttons while paused or on Win/Lose overlay
        if (movementGroup != null)
        {
            bool playing = Time.timeScale > 0.01f;
            if (!playing) jumpQueued = false;
            if (movementGroup.activeSelf != playing)
                movementGroup.SetActive(playing);
        }
    }

    private void BuildControlsIfNeeded()
    {
        if (controlsRoot != null)
            return;

        controlsRoot = new GameObject("TouchControls", typeof(RectTransform));
        controlsRoot.transform.SetParent(transform, false);
        RectTransform rootRt = controlsRoot.GetComponent<RectTransform>();
        rootRt.anchorMin = Vector2.zero;
        rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero;
        rootRt.offsetMax = Vector2.zero;

        movementGroup = new GameObject("MovementGroup", typeof(RectTransform));
        movementGroup.transform.SetParent(controlsRoot.transform, false);
        RectTransform moveGroupRt = movementGroup.GetComponent<RectTransform>();
        moveGroupRt.anchorMin = Vector2.zero;
        moveGroupRt.anchorMax = Vector2.one;
        moveGroupRt.offsetMin = Vector2.zero;
        moveGroupRt.offsetMax = Vector2.zero;

        // Bottom-left: Left & Right hold buttons
        leftButton = CreateHoldButton(
            "LeftButton",
            movementGroup.transform,
            new Vector2(0f, 0f),
            new Vector2(edgePadding, edgePadding),
            new Vector2(moveButtonSize, moveButtonSize),
            "<",
            72f
        );

        rightButton = CreateHoldButton(
            "RightButton",
            movementGroup.transform,
            new Vector2(0f, 0f),
            new Vector2(edgePadding + moveButtonSize + buttonSpacing, edgePadding),
            new Vector2(moveButtonSize, moveButtonSize),
            ">",
            72f
        );

        // Bottom-right: Jump button
        jumpButton = CreateHoldButton(
            "JumpButton",
            movementGroup.transform,
            new Vector2(1f, 0f),
            new Vector2(-edgePadding, edgePadding),
            new Vector2(jumpButtonSize, jumpButtonSize),
            "JUMP",
            40f
        );
        jumpButton.OnDown += () => jumpQueued = true;

        // Top-right: Pause while playing
        CreateClickButton(
            "MobilePauseButton",
            movementGroup.transform,
            new Vector2(1f, 1f),
            new Vector2(-edgePadding, -edgePadding),
            new Vector2(pauseButtonSize, pauseButtonSize),
            "II",
            46f,
            OnPauseClicked
        );
    }

    private void OnPauseClicked()
    {
        if (pauseMenu == null)
            pauseMenu = FindAnyObjectByType<PauseMenu>();

        if (pauseMenu != null)
            pauseMenu.TogglePause();
    }

    private TouchHoldButton CreateHoldButton(
        string name,
        Transform parent,
        Vector2 anchorAndPivot,
        Vector2 anchoredPos,
        Vector2 size,
        string label,
        float fontSize)
    {
        GameObject btnObj = CreateButtonBase(name, parent, anchorAndPivot, anchoredPos, size, label, fontSize);
        return btnObj.AddComponent<TouchHoldButton>();
    }

    private void CreateClickButton(
        string name,
        Transform parent,
        Vector2 anchorAndPivot,
        Vector2 anchoredPos,
        Vector2 size,
        string label,
        float fontSize,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject btnObj = CreateButtonBase(name, parent, anchorAndPivot, anchoredPos, size, label, fontSize);
        UnityEngine.UI.Button btn = btnObj.AddComponent<UnityEngine.UI.Button>();
        btn.targetGraphic = btnObj.GetComponent<UnityEngine.UI.Image>();
        btn.onClick.AddListener(onClick);
    }

    private GameObject CreateButtonBase(
        string name,
        Transform parent,
        Vector2 anchorAndPivot,
        Vector2 anchoredPos,
        Vector2 size,
        string label,
        float fontSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorAndPivot;
        rt.anchorMax = anchorAndPivot;
        rt.pivot = anchorAndPivot;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        UnityEngine.UI.Image img = go.GetComponent<UnityEngine.UI.Image>();
        img.sprite = GetOrCreateRoundedSprite();
        img.type = UnityEngine.UI.Image.Type.Sliced;
        img.color = new Color(0.08f, 0.10f, 0.14f, 0.55f);
        img.raycastTarget = true;

        GameObject textObj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObj.transform.SetParent(go.transform, false);
        RectTransform textRt = textObj.GetComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = textObj.GetComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 1f, 1f, 0.92f);
        tmp.raycastTarget = false;

        return go;
    }

    private static Sprite GetOrCreateRoundedSprite()
    {
        if (roundedSprite != null)
            return roundedSprite;

        const int size = 64;
        const int radius = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        Color32 fill = new Color32(255, 255, 255, 255);
        Color32 border = new Color32(255, 255, 255, 255);
        Color32 clear = new Color32(255, 255, 255, 0);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int dx = Mathf.Max(0, Mathf.Max(radius - x, x - (size - 1 - radius)));
                int dy = Mathf.Max(0, Mathf.Max(radius - y, y - (size - 1 - radius)));
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist <= radius)
                    tex.SetPixel(x, y, (dist > radius - 2) ? border : fill);
                else
                    tex.SetPixel(x, y, clear);
            }
        }
        tex.Apply();

        roundedSprite = Sprite.Create(
            tex,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(radius, radius, radius, radius)
        );
        return roundedSprite;
    }
}

/// <summary>
/// Tracks press-and-hold touch state for mobile movement and jump buttons.
/// </summary>
public class TouchHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public bool IsPressed { get; private set; }
    public event System.Action OnDown;

    private UnityEngine.UI.Image graphic;
    private static readonly Color NormalColor = new Color(0.08f, 0.10f, 0.14f, 0.55f);
    private static readonly Color PressedColor = new Color(0.95f, 0.62f, 0.18f, 0.85f);

    private void Awake()
    {
        graphic = GetComponent<UnityEngine.UI.Image>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        IsPressed = true;
        if (graphic != null) graphic.color = PressedColor;
        OnDown?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Release();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Release();
    }

    private void OnDisable()
    {
        Release();
    }

    private void Release()
    {
        IsPressed = false;
        if (graphic != null) graphic.color = NormalColor;
    }
}
