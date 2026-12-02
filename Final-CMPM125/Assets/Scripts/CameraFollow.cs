using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    public float distance = 5f;
    public float height = 2f;
    public const float DefaultSensitivity = 0.10f;

    public float sensitivity = DefaultSensitivity; // Set sens to the default value

    // Camera shake (juice)
    public static CameraFollow Instance;   // lets other scripts call CameraFollow.Instance.Shake()
    private float shakeTimeLeft;
    private float shakeDuration;
    private float shakeStrength;

    private float vertRotation;
    private float horRotation = 15f;

    void Awake()
    {
        Instance = this;
    }

    // Call this from other scripts to shake the camera
    public void Shake(float duration = 0.15f, float strength = 0.2f)
    {
        shakeDuration = duration;
        shakeTimeLeft = duration;
        shakeStrength = strength;
    }

    void Start()
    {
        // Load the saved mouse sensitivity
        sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", DefaultSensitivity);

        Debug.Log("Loaded mouse sensitivity: " + sensitivity);

        // Start facing the same direction as the player
        horRotation = player.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate() // We want the camera to update after the player has moved, so we use LateUpdate
    {
        // timeScale does not stop LateUpdate, so pause the look explicitly.
        if (PauseMenu.IsPaused)
            return;

        if (player == null || Mouse.current == null)
            return;

        // Get mouse movement
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        // Rotate camera horizontally and vertically
        horRotation += mouseDelta.x * sensitivity;
        vertRotation -= mouseDelta.y * sensitivity;

        vertRotation = Mathf.Clamp(vertRotation, -20f, 70f);

        // Rotate the player to match the camera's horizontal direction
        player.rotation = Quaternion.Euler(0, horRotation, 0);

        //Calculate camera position relative to player based on rotation and distance
        Quaternion rotation = Quaternion.Euler(vertRotation, horRotation, 0);
        Vector3 targetPosition = player.position + Vector3.up * height;
        Vector3 offset = rotation * new Vector3(0, 0, -distance);

        transform.position = targetPosition + offset; // Set camera position behind the player

        // Make camera look at the player
        transform.LookAt(targetPosition);

        // Shake AFTER positioning, so nothing overwrites it this frame
        if (shakeTimeLeft > 0f)
        {
            float fade = shakeTimeLeft / shakeDuration;   // goes from 1 to 0 as the shake ends
            transform.position += Random.insideUnitSphere * shakeStrength * fade;
            shakeTimeLeft -= Time.deltaTime;
        }
    }
}