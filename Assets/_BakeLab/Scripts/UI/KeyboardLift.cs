using TMPro;
using UnityEngine;

/// <summary>
/// slides the login card up while the phone keyboard is open so the field youre typing in isnt hidden behind it
/// every frame: find the focused field, if its bottom is below the keyboard top lift the card by the difference, lerp so it slides
/// </summary>
public class KeyboardLift : MonoBehaviour
{
    [SerializeField] private RectTransform[] targets;
    [Tooltip("Used when the phone doesn't report the keyboard size: fraction of the screen height.")]
    [SerializeField] private float fallbackKeyboardFraction = 0.42f;
    [SerializeField] private float gapPixels = 40f;

    private TMP_InputField[] fields;
    private Vector2[] startPositions;
    private Canvas canvas;
    private float lift;   // how far the card is pushed up right now (canvas units)

    private void Awake()
    {
        fields = GetComponentsInChildren<TMP_InputField>(true);
        canvas = GetComponentInParent<Canvas>();
        startPositions = new Vector2[targets.Length];
        for (int i = 0; i < targets.Length; i++) startPositions[i] = targets[i].anchoredPosition;
    }

    private void OnDisable()
    {
        lift = 0f;   // leave the page tidy for next time
        Apply();
    }

    private void Update()
    {
        float goal = 0f;
        TMP_InputField focused = FocusedField();
        float keyboardTop = KeyboardTopPixels();
        if (focused != null && keyboardTop > 0f)
        {
            float scale = canvas != null ? canvas.scaleFactor : 1f;
            // where the fields bottom would be with no lift (take off the lift we already did)
            float fieldBottom = BottomPixels((RectTransform)focused.transform) - lift * scale;
            float needPixels = keyboardTop + gapPixels - fieldBottom;
            goal = Mathf.Max(0f, needPixels / scale);   // pixels -> canvas units
        }
        lift = Mathf.Lerp(lift, goal, 12f * Time.unscaledDeltaTime);
        Apply();
    }

    private TMP_InputField FocusedField()
    {
        foreach (TMP_InputField field in fields)
        {
            if (field != null && field.isFocused) return field;
        }
        return null;
    }

    // keyboard top in screen pixels from the bottom, 0 = no keyboard
    private float KeyboardTopPixels()
    {
        if (!Application.isMobilePlatform) return 0f;   // no on screen keyboard in the editor
        float h = TouchScreenKeyboard.area.height;   // some phones report 0
        return h > 0f ? h : Screen.height * fallbackKeyboardFraction;
    }

    private float BottomPixels(RectTransform rect)
    {
        var corners = new Vector3[4];
        rect.GetWorldCorners(corners);   // [0] = bottom left
        Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        return RectTransformUtility.WorldToScreenPoint(cam, corners[0]).y;
    }

    private void Apply()
    {
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null) targets[i].anchoredPosition = startPositions[i] + new Vector2(0f, lift);
        }
    }
}
