using UnityEngine;
using UnityEngine.InputSystem;

// References:
// https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/Mouse.html
// https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Rigidbody.AddForce.html
// https://docs.unity3d.com/6000.0/Documentation/ScriptReference/TrailRenderer.html

public class SimplePushPull : MonoBehaviour
{
    public Camera playerCamera;
    public Transform holdPoint;

    public float pullRange = 10f;
    public float pullStrength = 20f;
    public float damping = 8f;
    public float pushStrength = 20f;
    public float extraDistance = 1f; // Distance to hold the object away from the Player

    [Header("Throw Juice")]
    public AudioClip throwSound;
    [Range(0f, 1f)] public float throwVolume = 0.5f;
    public AudioSource pullHum;
    public Material trailMaterial;     
    public float trailTime = 0.25f;    
    public float trailWidth = 0.3f;

    private Rigidbody pulledObject;
    private bool pulling;
    private bool keyboardHolding;
    public Rigidbody heldObject => pulledObject;

    private void Update()
    {
        // Clicks belong to the pause menu while the game is paused.
        if (PauseMenu.IsPaused)
        {
            if(pullHum != null && pullHum.isPlaying)
                pullHum.Stop();
            return;
        }


        if (playerCamera == null || holdPoint == null)
            return;

        var mouse = Mouse.current;
        var keyboard = Keyboard.current;

        // E toggles between grabbing and dropping.
        if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
        {
            if (pulledObject != null)
            {
                ReleaseObject();
            }
            else
            {
                PullObject();
                keyboardHolding = pulledObject != null;
            }
        }
        // Original mouse controls still work.
        else if (mouse != null && mouse.leftButton.wasPressedThisFrame && pulledObject == null)
        {
            PullObject();
        }

        // F or right click throws the held object.
        bool throwPressed =
            (keyboard != null && keyboard.fKey.wasPressedThisFrame) ||
            (mouse != null && mouse.rightButton.wasPressedThisFrame);

        if (throwPressed && pulledObject != null)
        {
            ThrowObject();
            return;
        }

        // Releasing the mouse only drops held objects.
        if (!keyboardHolding &&
            (mouse == null || !mouse.leftButton.isPressed))
        {
            ReleaseObject();
        }

        // Play hum only when pulling an object
        bool isPulling = pulledObject != null && pulling;
        if (pullHum != null)
        {
            if (isPulling && !pullHum.isPlaying)
                pullHum.Play();
            else if (!isPulling && pullHum.isPlaying)
                pullHum.Stop();
        }
    }

    // Recovery can release the magnet before returning the cube to a safe point.
    public void ReleaseObject()
    {
        pulling = false;
        pulledObject = null;
        keyboardHolding = false;
    }

    private void FixedUpdate()
    {
        // Keep pulling the object toward the HoldPoint
        if (!pulling || pulledObject == null || pulledObject.isKinematic)
            return;

        UpdateHoldPoint();

        Vector3 force =
            (holdPoint.position - pulledObject.worldCenterOfMass) * pullStrength;

        // Reduce movement as the object approaches the HoldPoint
        force -= pulledObject.linearVelocity * damping;

        // Compensate for gravity while pulling
        if (pulledObject.useGravity)
            force -= Physics.gravity;

        pulledObject.AddForce(force, ForceMode.Acceleration);
    }

    private void PullObject()
    {
        // Find the closest object in front of the camera
        RaycastHit closestHit = FindClosestObject();

        // Check whether the object has a Pullable component
        Pullable pullable = closestHit.collider != null
            ? closestHit.collider.GetComponentInParent<Pullable>()
            : null;

        if (pullable == null)
            return;

        // Find the object's Rigidbody
        pulledObject = pullable.GetComponent<Rigidbody>();

        if (pulledObject == null)
            pulledObject = pullable.GetComponentInParent<Rigidbody>();

        if (pulledObject == null || pulledObject.isKinematic)
        {
            pulledObject = null;
            return;
        }

        pulling = true;

        // Calculate the HoldPoint based on the object's size
        UpdateHoldPoint();
    }

    private RaycastHit FindClosestObject()
    {
        // Shoot a ray through the center of the camera
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        RaycastHit[] hits = Physics.RaycastAll(ray, pullRange);

        RaycastHit closestHit = new RaycastHit();
        float closestDistance = pullRange;

        // Find the closest object, ignoring the Player
        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
                continue;

            if (hit.distance < closestDistance)
            {
                closestHit = hit;
                closestDistance = hit.distance;
            }
        }

        return closestHit;
    }

    private void UpdateHoldPoint()
    {
        // Get the object's collider
        Collider objectCollider = pulledObject.GetComponentInChildren<Collider>();

        if (objectCollider == null)
            return;

        // Calculate the distance from the center to a corner of the bounding box
        float objectSize = objectCollider.bounds.extents.magnitude;

        // Get the direction the Player is facing
        Vector3 direction = transform.forward;

        // Calculate the position in front of the Player
        Vector3 targetPosition = transform.position
            + direction * (extraDistance + objectSize);

        // Keep the object's height
        targetPosition.y = holdPoint.position.y;

        holdPoint.position = targetPosition;
    }

    private void ThrowObject()
    {
        Vector3 throwDirection = playerCamera.transform.forward;

        // Add the ThrownObject component if it doesn't already exist
        if (pulledObject.GetComponent<ThrownObject>() == null)
            pulledObject.gameObject.AddComponent<ThrownObject>();

        // Launch the object
        pulledObject.AddForce(
            throwDirection * pushStrength,
            ForceMode.Impulse
        );

        // Throw Juice!!!

        // Sound
        if (throwSound != null)
            AudioSource.PlayClipAtPoint(throwSound, transform.position, throwVolume);

        // Small camera kick
        if (CameraFollow.Instance != null)
            CameraFollow.Instance.Shake(0.12f, 0.15f);

        // Trail behind the flying object (added once, reused on later throws)
        TrailRenderer trail = pulledObject.GetComponent<TrailRenderer>();
        if (trail == null)
        {
            trail = pulledObject.gameObject.AddComponent<TrailRenderer>();
            trail.time = trailTime;
            trail.startWidth = trailWidth;
            trail.endWidth = 0f;
            trail.material = trailMaterial;
        }
        trail.Clear();           // remove old trail points so it doesn't streak from the last spot
        trail.emitting = true;

        // Stop pulling the object
        ReleaseObject();
    }
}