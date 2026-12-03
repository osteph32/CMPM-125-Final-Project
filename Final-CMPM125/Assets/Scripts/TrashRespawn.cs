using UnityEngine;

// Returns this trash to its start spot if it comes to rest anywhere else (a missed shot).
[RequireComponent(typeof(Rigidbody))]
public class TrashRespawn : MonoBehaviour
{
    public float restDelay = 1f;      // seconds it must sit still before respawning
    public float killY = -10f;        // respawn right away if it falls below this height
    public AudioClip respawnSound;
    [Range(0f, 1f)] public float respawnVolume = 0.6f;

    private Rigidbody rb;
    private Vector3 startPos;
    private Quaternion startRot;
    private float restTimer;
    private static SimplePushPull magnet;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        startRot = transform.rotation;

        if (magnet == null)
            magnet = FindFirstObjectByType<SimplePushPull>();
    }

    void Update()
    {
        if (transform.position.y < killY)
        {
            Respawn();
            return;
        }

        bool held = magnet != null && magnet.heldObject == rb;
        bool away = Vector3.Distance(transform.position, startPos) > 1f;

        if (!held && away && rb.linearVelocity.magnitude < 0.1f)
            restTimer += Time.deltaTime;
        else
            restTimer = 0f;

        if (restTimer > restDelay)
            Respawn();
    }

    private void Respawn()
    {
        restTimer = 0f;

        if (magnet != null && magnet.heldObject == rb)
            magnet.ReleaseObject();

        ThrownObject thrown = GetComponent<ThrownObject>();
        if (thrown != null) Destroy(thrown);

        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.emitting = false;
            trail.Clear();
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = startPos;
        rb.rotation = startRot;

        if (respawnSound != null)
            AudioSource.PlayClipAtPoint(respawnSound, startPos, respawnVolume);
    }
}