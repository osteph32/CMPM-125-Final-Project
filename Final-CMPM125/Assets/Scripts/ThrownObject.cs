using UnityEngine;

public class ThrownObject : MonoBehaviour
{
    private Rigidbody rb;
    private bool hasStartedMoving = false;
    private bool hitBreakable = false;   // so TooLight only plays once per throw

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        Breakable breakable = collision.collider.GetComponentInParent<Breakable>();

        if (breakable != null && !hitBreakable)
        {
            hitBreakable = true;
            TrashBin bin = GetComponent<TrashBin>();

            if (!breakable.needsFullBin || (bin != null && bin.IsFull))
                breakable.Break();
            else
                breakable.TooLight();
        }

        rb.linearVelocity *= 0.3f;
        rb.angularVelocity *= 0.3f;
    }

    void FixedUpdate()
    {
        if (rb.linearVelocity.magnitude > 0.1f)
            hasStartedMoving = true;

        // Stopped moving: turn off the trail and remove this component
        if (hasStartedMoving && rb.linearVelocity.magnitude < 0.1f)
        {
            TrailRenderer trail = GetComponent<TrailRenderer>();
            if (trail != null)
                trail.emitting = false;

            Destroy(this);
        }
    }
}