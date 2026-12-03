using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Gives the main menu its idle motion: a slow camera drift, a little mouse
// parallax, bobbing props in the diorama and pulsing accent lights. It also
// fades the menu in on load. Everything is found by name, so the scene needs
// no drag-and-drop references.
public class MainMenuPresentation : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private float driftYaw = 3.5f;
    [SerializeField] private float driftPitch = 1.4f;
    [SerializeField] private float driftSpeed = 0.12f;
    [SerializeField] private float mouseParallax = 0.35f;
    [SerializeField] private float cameraSmoothing = 3f;
    [SerializeField] private float fovBreathing = 1.2f;

    [Header("Diorama")]
    [SerializeField] private float bobHeight = 0.12f;
    [SerializeField] private float bobSpeed = 0.75f;
    [SerializeField] private float spinSpeed = 12f;
    [SerializeField] private float lightPulse = 0.28f;
    [SerializeField] private float lightPulseSpeed = 1.7f;

    [Header("Menu fade")]
    [SerializeField] private float fadeDuration = 0.6f;
    [SerializeField] private float titleSlide = 36f;

    private Camera menuCamera;
    private Vector3 cameraBasePosition;
    private Quaternion cameraBaseRotation;
    private float cameraBaseFov;
    private Vector2 pointerOffset;

    private Transform[] floatingProps;
    private Vector3[] floatingPositions;
    private float[] floatingPhases;

    private Light[] pulseLights;
    private float[] pulseIntensities;
    private float[] pulsePhases;

    private CanvasGroup mainMenuGroup;
    private RectTransform title;
    private RectTransform subtitle;
    private Vector2 titleHome;
    private Vector2 subtitleHome;
    private float fadeAge;
    private bool fadingIn;

    private float clock;

    void Start()
    {
        clock = 0f;

        menuCamera = Camera.main;
        if (menuCamera != null)
        {
            cameraBasePosition = menuCamera.transform.localPosition;
            cameraBaseRotation = menuCamera.transform.localRotation;
            cameraBaseFov = menuCamera.fieldOfView;
        }

        GameObject diorama = GameObject.Find("Diorama");
        if (diorama != null)
        {
            Transform[] all = diorama.GetComponentsInChildren<Transform>(true);
            int count = 0;
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name.StartsWith("Float"))
                    count++;
            }

            floatingProps = new Transform[count];
            floatingPositions = new Vector3[count];
            floatingPhases = new float[count];

            int index = 0;
            for (int i = 0; i < all.Length; i++)
            {
                if (!all[i].name.StartsWith("Float"))
                    continue;

                floatingProps[index] = all[i];
                floatingPositions[index] = all[i].localPosition;
                floatingPhases[index] = index * 1.7f;
                index++;
            }

            Light[] lights = diorama.GetComponentsInChildren<Light>(true);
            int lightCount = 0;
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].name.StartsWith("Pulse"))
                    lightCount++;
            }

            pulseLights = new Light[lightCount];
            pulseIntensities = new float[lightCount];
            pulsePhases = new float[lightCount];

            int lightIndex = 0;
            for (int i = 0; i < lights.Length; i++)
            {
                if (!lights[i].name.StartsWith("Pulse"))
                    continue;

                pulseLights[lightIndex] = lights[i];
                pulseIntensities[lightIndex] = lights[i].intensity;
                pulsePhases[lightIndex] = lightIndex * 2.1f;
                lightIndex++;
            }
        }

        GameObject panel = GameObject.Find("MainMenuPanel");
        if (panel != null)
        {
            mainMenuGroup = panel.GetComponent<CanvasGroup>();
            if (mainMenuGroup == null)
                mainMenuGroup = panel.AddComponent<CanvasGroup>();

            mainMenuGroup.alpha = 0f;
            fadingIn = true;

            Transform titleTransform = panel.transform.Find("Title");
            if (titleTransform != null)
            {
                title = titleTransform as RectTransform;
                titleHome = title.anchoredPosition;
            }

            Transform subtitleTransform = panel.transform.Find("Subtitle");
            if (subtitleTransform != null)
            {
                subtitle = subtitleTransform as RectTransform;
                subtitleHome = subtitle.anchoredPosition;
            }
        }
    }

    void Update()
    {
        clock += Time.unscaledDeltaTime;

        UpdateCamera();
        UpdateFloatingProps();
        UpdateLights();
        UpdateFade();
    }

    private void UpdateCamera()
    {
        if (menuCamera == null)
            return;

        // Ease the pointer toward the centre so the parallax never snaps.
        Vector2 target = Vector2.zero;
        Mouse mouse = Mouse.current;
        if (mouse != null && Screen.width > 0 && Screen.height > 0)
        {
            Vector2 pointer = mouse.position.ReadValue();
            target.x = ((pointer.x / Screen.width) - 0.5f) * 2f;
            target.y = ((pointer.y / Screen.height) - 0.5f) * 2f;
        }

        pointerOffset = Vector2.Lerp(pointerOffset, target, 1f - Mathf.Exp(-cameraSmoothing * Time.unscaledDeltaTime));

        float t = clock * driftSpeed;
        float yaw = Mathf.Sin(t) * driftYaw + pointerOffset.x * mouseParallax;
        float pitch = Mathf.Sin(t * 0.73f + 1.1f) * driftPitch - pointerOffset.y * mouseParallax;

        Quaternion drift = cameraBaseRotation * Quaternion.Euler(pitch, yaw, 0f);
        menuCamera.transform.localRotation = Quaternion.Slerp(menuCamera.transform.localRotation, drift, 1f - Mathf.Exp(-cameraSmoothing * Time.unscaledDeltaTime));

        Vector3 sway = new Vector3(pointerOffset.x * 0.08f, pointerOffset.y * 0.05f, 0f);
        menuCamera.transform.localPosition = Vector3.Lerp(menuCamera.transform.localPosition, cameraBasePosition + sway, 1f - Mathf.Exp(-cameraSmoothing * Time.unscaledDeltaTime));

        float breathe = Mathf.Sin(clock * 0.5f) * fovBreathing;
        menuCamera.fieldOfView = Mathf.Lerp(menuCamera.fieldOfView, cameraBaseFov + breathe, 1f - Mathf.Exp(-cameraSmoothing * Time.unscaledDeltaTime));
    }

    private void UpdateFloatingProps()
    {
        if (floatingProps == null)
            return;

        for (int i = 0; i < floatingProps.Length; i++)
        {
            Transform prop = floatingProps[i];
            if (prop == null)
                continue;

            float phase = clock * bobSpeed + floatingPhases[i];
            prop.localPosition = floatingPositions[i] + Vector3.up * (Mathf.Sin(phase) * bobHeight);
            prop.Rotate(Vector3.up, spinSpeed * Time.unscaledDeltaTime, Space.Self);
        }
    }

    private void UpdateLights()
    {
        if (pulseLights == null)
            return;

        for (int i = 0; i < pulseLights.Length; i++)
        {
            Light light = pulseLights[i];
            if (light == null)
                continue;

            float phase = clock * lightPulseSpeed + pulsePhases[i];
            light.intensity = pulseIntensities[i] * (1f + Mathf.Sin(phase) * lightPulse);
        }
    }

    private void UpdateFade()
    {
        if (!fadingIn || mainMenuGroup == null)
            return;

        fadeAge += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(fadeAge / fadeDuration);
        float eased = 1f - Mathf.Pow(1f - t, 3f);
        mainMenuGroup.alpha = eased;

        if (title != null)
            title.anchoredPosition = Vector2.Lerp(titleHome + Vector2.left * titleSlide, titleHome, eased);
        if (subtitle != null)
            subtitle.anchoredPosition = Vector2.Lerp(subtitleHome + Vector2.left * (titleSlide * 0.7f), subtitleHome, eased);

        if (t >= 1f)
        {
            fadingIn = false;
            mainMenuGroup.alpha = 1f;
        }
    }
}
