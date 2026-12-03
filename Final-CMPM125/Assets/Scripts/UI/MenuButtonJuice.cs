using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Shared feedback for every menu button: it leans toward the pointer, grows a
// little, squashes when pressed and settles back on release. Keyboard/gamepad
// focus gets the same treatment, and it keeps animating while the game is
// paused because it runs on unscaled time.
//
// All tuning and colors come from MenuButtonJuiceProfile, so no scene or button
// needs its own copy of these values.
[RequireComponent(typeof(RectTransform))]
public class MenuButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
    private MenuButtonJuiceProfile profile;
    private RectTransform rect;
    private Selectable selectable;
    private Vector2 restingPosition;
    private Vector3 restingScale;
    private bool hovered;
    private bool selected;
    private bool pressed;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        selectable = GetComponent<Selectable>();
        restingPosition = rect.anchoredPosition;
        restingScale = rect.localScale;

        profile = MenuButtonJuiceProfile.Instance;
        ApplyPalette();
    }

    // Pulls the shared colors onto this button's ColorTint so the highlight and
    // press states match everywhere.
    private void ApplyPalette()
    {
        Button button = selectable as Button;
        if (button == null || profile == null)
            return;

        ColorBlock colors = button.colors;
        colors.normalColor = profile.normalColor;
        colors.highlightedColor = profile.highlightColor;
        colors.selectedColor = profile.highlightColor;
        colors.pressedColor = profile.pressedColor;
        colors.disabledColor = profile.disabledColor;
        colors.colorMultiplier = 1f;
        colors.fadeDuration = profile.colorFadeDuration;
        button.colors = colors;
    }

    void Update()
    {
        if (rect == null || profile == null)
            return;

        // Pointer hover and keyboard/gamepad selection both count as focus.
        bool focused = hovered || selected;
        bool active = focused && (selectable == null || selectable.IsInteractable());

        Vector3 targetScale = restingScale;
        Vector2 targetPosition = restingPosition;

        if (active)
        {
            targetScale = restingScale * profile.hoverScale;
            targetPosition += Vector2.right * profile.hoverShift;

            if (pressed)
            {
                // Squash: a little wider and shorter, pushed down into the panel.
                targetScale = new Vector3(
                    restingScale.x * profile.pressScale * profile.pressStretch,
                    restingScale.y * profile.pressScale * profile.pressSquash,
                    restingScale.z * profile.pressScale);
                targetPosition += Vector2.down * profile.pressDrop;
            }
        }

        float t = 1f - Mathf.Exp(-profile.followSpeed * Time.unscaledDeltaTime);
        rect.localScale = Vector3.Lerp(rect.localScale, targetScale, t);
        rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, targetPosition, t);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovered = false;
        pressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pressed = false;
    }

    public void OnSelect(BaseEventData eventData)
    {
        selected = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        selected = false;
        pressed = false;
    }
}
