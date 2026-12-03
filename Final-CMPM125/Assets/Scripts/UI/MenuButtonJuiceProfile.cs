using UnityEngine;

// One asset holds every tunable for the button feedback that shows up across
// the menus. Every button reads this profile at runtime, so the whole game can
// be retuned from a single place instead of per scene or per button.
[CreateAssetMenu(fileName = "MenuButtonJuiceProfile", menuName = "Scrap Escape/Menu Button Juice Profile")]
public class MenuButtonJuiceProfile : ScriptableObject
{
    public const string ResourceName = "MenuButtonJuiceProfile";

    [Header("Hover / Focus")]
    [Tooltip("Scale multiplier while the pointer or gamepad focus is on the button.")]
    public float hoverScale = 1.055f;

    [Tooltip("Pixels the button leans to the right while focused.")]
    public float hoverShift = 12f;

    [Header("Press")]
    [Tooltip("Overall scale multiplier while the button is held down.")]
    public float pressScale = 0.96f;

    [Tooltip("Extra width added on press so the button squashes wider than it is tall.")]
    public float pressStretch = 1.04f;

    [Tooltip("Height multiplier on press; smaller than 1 squashes the button.")]
    public float pressSquash = 0.9f;

    [Tooltip("Pixels the button drops while held down.")]
    public float pressDrop = 3f;

    [Header("Motion")]
    [Tooltip("How quickly the button follows its target. Higher is snappier.")]
    public float followSpeed = 18f;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color highlightColor = new Color(1f, 0.89f, 0.62f, 1f);
    public Color pressedColor = new Color(0.76f, 0.73f, 0.68f, 1f);
    public Color disabledColor = new Color(0.78f, 0.78f, 0.78f, 0.5f);
    public float colorFadeDuration = 0.08f;

    private static MenuButtonJuiceProfile cached;

    // Loaded from Resources so it is available in every scene and in builds.
    // If the asset is missing we fall back to in-memory defaults, so buttons
    // still react instead of failing.
    public static MenuButtonJuiceProfile Instance
    {
        get
        {
            if (cached == null)
            {
                cached = Resources.Load<MenuButtonJuiceProfile>(ResourceName);

                if (cached == null)
                {
                    cached = CreateInstance<MenuButtonJuiceProfile>();
                    cached.name = ResourceName + " (defaults)";
                }
            }

            return cached;
        }
    }
}
