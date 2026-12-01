using UnityEngine;

// Patrolling enemy. Attach to an enemy prefab.
//
//   Patrol: walks between patrol points, or stands still and sweeps 180 degrees.
//   Chase:  walks at the player while the vision cone sees them, then gives up.
//
// The 3D cone child is the detection volume: its length is the range and its width is the
// angle. It is hidden while playing. The flat cone child is what the player sees on the floor.
public class PatrolEnemy : MonoBehaviour
{
    [Header("Cones")]
    [Tooltip("3D cone child. Its size defines the vision range and angle, and it is hidden in play.")]
    public Renderer visionCone;
    [Tooltip("Flat cone child lying on the ground. Turns red while chasing.")]
    public Renderer groundCone;

    [Header("Sight")]
    [Tooltip("Only used when visionCone is empty.")]
    public float viewDistance = 8f;
    [Tooltip("Only used when visionCone is empty.")]
    [Range(10f, 170f)] public float viewAngle = 90f;
    public float eyeHeight = 0.5f;
    public LayerMask sightBlockers = ~0;

    [Header("Indicator")]
    public Color calmColor = new Color(1f, 0.15f, 0.15f, 0.25f);
    public Color alertColor = new Color(1f, 0.05f, 0.05f, 0.6f);
    public float groundOffset = 0.02f;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 4f;
    public float turnSpeed = 180f;
    public float waitTime = 1.5f;
    [Tooltip("Half of the idle sweep in degrees (90 = a 180 degree sweep).")]
    public float scanAngle = 90f;
    public float scanSpeed = 45f;

    private Transform player;
    private int pointIndex;
    private float waitTimer;
    private float sweep;
    private float sweepDirection = 1f;
    private float homeYaw;
    private Vector3 lastSeen;
    private float searchTimer;
    private bool chasing;
    private bool alertTint;

    void Start()
    {
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null)
        {
            body.isKinematic = true;
            body.useGravity = false;
        }

        SnapToGround();
        SetVisionFromCone();
        BuildGroundCone();

        homeYaw = transform.eulerAngles.y;
        lastSeen = transform.position;

        if (visionCone != null)
            visionCone.enabled = false;

        // Prefer the health component, but fall back to the movement script so the
        // enemy still detects a player in scenes that have no health bar yet.
        PlayerHealth health = FindFirstObjectByType<PlayerHealth>();
        if (health != null)
            player = health.transform;
        else
        {
            PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
            if (movement != null)
                player = movement.transform;
        }

        Tint(calmColor);
        alertTint = false;
    }

    // Drops the enemy so its collider rests on whatever is underneath it.
    void SnapToGround()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
            return;

        Vector3 origin = transform.position + Vector3.up * (col.bounds.extents.y + 0.5f);
        RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, 50f, ~0, QueryTriggerInteraction.Ignore);

        float nearest = float.MaxValue;
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].transform.IsChildOf(transform))
                continue;   // our own colliders
            if (hits[i].distance < nearest)
                nearest = hits[i].distance;
        }

        if (nearest == float.MaxValue)
            return;

        float floorY = origin.y - nearest;
        transform.position = new Vector3(transform.position.x, floorY + col.bounds.extents.y, transform.position.z);

        // Park the ground cone on the floor, whatever offset the child was given.
        if (groundCone != null)
            groundCone.transform.position = new Vector3(transform.position.x, floorY + groundOffset, transform.position.z);
    }

    // The 3D cone is the source of truth: length along +Z is the range, half width is the angle.
    void SetVisionFromCone()
    {
        if (visionCone == null)
            return;

        MeshFilter filter = visionCone.GetComponent<MeshFilter>();
        if (filter == null || filter.sharedMesh == null)
            return;

        Bounds bounds = filter.sharedMesh.bounds;
        Vector3 scale = visionCone.transform.lossyScale;

        float length = bounds.max.z * scale.z;
        float radius = Mathf.Max(Mathf.Abs(bounds.max.x), Mathf.Abs(bounds.min.x)) * Mathf.Max(scale.x, scale.y);

        if (length < 0.01f || radius < 0.01f)
            return;

        viewDistance = length;
        viewAngle = 2f * Mathf.Atan2(radius, length) * Mathf.Rad2Deg;
    }

    // Replaces the squashed 3D cone with a true flat triangle, so the floor can never
    // poke through it. Double-sided and no shadow, so it reads from any angle.
    void BuildGroundCone()
    {
        if (groundCone == null)
            return;

        MeshFilter filter = groundCone.GetComponent<MeshFilter>();
        if (filter == null)
            filter = groundCone.gameObject.AddComponent<MeshFilter>();

        float halfAngle = viewAngle * 0.5f * Mathf.Deg2Rad;
        float radius = Mathf.Tan(halfAngle) * viewDistance;

        Mesh mesh = new Mesh();
        mesh.name = "FlatSightCone";
        mesh.vertices = new Vector3[]
        {
            Vector3.zero,
            new Vector3(-radius, 0f, viewDistance),
            new Vector3(radius, 0f, viewDistance),
        };
        mesh.triangles = new int[] { 0, 1, 2, 0, 2, 1 };   // front and back
        mesh.normals = new Vector3[] { Vector3.up, Vector3.up, Vector3.up };
        mesh.RecalculateBounds();

        filter.sharedMesh = mesh;
        groundCone.transform.localScale = Vector3.one;
        groundCone.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        groundCone.receiveShadows = false;
    }

    void Update()
    {
        if (PauseMenu.IsPaused)
            return;

        bool seen = CanSeePlayer();

        if (seen)
        {
            chasing = true;
            lastSeen = player.position;
            searchTimer = 3f;
        }
        else if (chasing)
        {
            searchTimer -= Time.deltaTime;
            if (searchTimer <= 0f)
                chasing = false;
        }

        SetAlert(chasing);

        if (chasing)
            Chase(seen);
        else
            Patrol();
    }

    // Walks at the player, or at the place they were last seen until the timer runs out.
    void Chase(bool seen)
    {
        if (seen)
        {
            MoveTowards(player.position, chaseSpeed);
            return;
        }

        if (MoveTowards(lastSeen, chaseSpeed))
            searchTimer = 0f;
    }

    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            Sweep();
            return;
        }

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            Sweep();   // scan while resting at a point
            return;
        }

        Transform point = patrolPoints[pointIndex];
        if (point == null)
        {
            pointIndex = (pointIndex + 1) % patrolPoints.Length;
            return;
        }

        if (MoveTowards(point.position, patrolSpeed))
        {
            pointIndex = (pointIndex + 1) % patrolPoints.Length;
            waitTimer = waitTime;
            homeYaw = transform.eulerAngles.y;
            sweep = 0f;
        }
    }

    // Walks straight at target and turns to face it. Returns true on arrival.
    bool MoveTowards(Vector3 target, float speed)
    {
        Vector3 flat = target - transform.position;
        flat.y = 0f;

        if (flat.sqrMagnitude < 0.09f)
            return true;

        Vector3 direction = flat.normalized;
        transform.position += direction * speed * Time.deltaTime;

        Quaternion look = Quaternion.LookRotation(direction, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
        return false;
    }

    // Turns back and forth over 2 * scanAngle, centred on homeYaw.
    void Sweep()
    {
        sweep += sweepDirection * scanSpeed * Time.deltaTime;
        if (Mathf.Abs(sweep) >= scanAngle)
            sweepDirection = -Mathf.Sign(sweep);

        Quaternion look = Quaternion.Euler(0f, homeYaw + sweep, 0f);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, scanSpeed * 2f * Time.deltaTime);
    }

    bool CanSeePlayer()
    {
        if (player == null)
            return false;

        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 target = player.position + Vector3.up * 0.5f;
        Vector3 toPlayer = target - eye;

        if (toPlayer.magnitude > viewDistance)
            return false;

        if (Vector3.Angle(transform.forward, toPlayer) > viewAngle * 0.5f)
            return false;

        RaycastHit hit;
        if (!Physics.Linecast(eye, target, out hit, sightBlockers, QueryTriggerInteraction.Ignore))
            return true;

        // The player's own collider does not block the view of the player.
        return hit.transform.IsChildOf(player);
    }

    void SetAlert(bool alert)
    {
        if (alert == alertTint)
            return;

        alertTint = alert;
        Tint(alert ? alertColor : calmColor);
    }

    void Tint(Color color)
    {
        if (groundCone == null)
            return;

        // URP materials use _BaseColor, built-in ones use _Color.
        Material material = groundCone.material;
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
    }
}
