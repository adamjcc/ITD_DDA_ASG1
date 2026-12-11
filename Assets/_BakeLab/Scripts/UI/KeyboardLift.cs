using TMPro;
using UnityEngine;

/// <summary>
/// Slides the login card up while the phone keyboard is open, so the field you're typing in
/// isn't hidden behind the keyboard. Slides back down when the keyboard closes.
///
/// WHERE: on BakeLab_UI › LoginPage. 'targets' = Card and CardShadow (moved together).
///
/// HOW, every frame:
///   1. Which input field is focused? None -> the card should sit at its normal place (lift 0).
///   2. Where is the top of the keyboard, and where is the bottom of that field (in screen pixels)?
///   3. If the field is below the keyboard top, lift = the difference (+ a small gap).
///   4. Move a little towards that lift each frame (Lerp) so it slides instead of jumping.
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
    private float lift;   // how far the card is pushed up right now, in canvas units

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
            // Where the field's bottom WOULD be with no lift (remove the lift we already applied).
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

    // Keyboard top in screen pixels, measured from the bottom of the screen. 0 = no keyboard.
    private float KeyboardTopPixels()
    {
        if (!Application.isMobilePlatform) return 0f;          // no on-screen keyboard in the Editor
        float h = TouchScreenKeyboard.area.height;            // some phones report 0
        return h > 0f ? h : Screen.height * fallbackKeyboardFraction;
    }

    private float BottomPixels(RectTransform rect)
    {
        var corners = new Vector3[4];
        rect.GetWorldCorners(corners);                         // [0] = bottom-left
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
