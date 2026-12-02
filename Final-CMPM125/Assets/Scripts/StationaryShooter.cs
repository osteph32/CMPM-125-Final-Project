using UnityEngine;

public class StationaryShooter : MonoBehaviour
{
    public Transform firePoint;
    public EnemyBullet bulletPrefab;
    public Collider playerCollider;

    public float fireInterval = 2f;
    public float range = 30f;

    private float timer;

    void Start()
    {
        timer = fireInterval;
    }

    void Update()
    {
        if (PauseMenu.IsPaused) return;

        if (firePoint == null ||
            bulletPrefab == null ||
            playerCollider == null)
        {
            return;
        }

        Vector3 target = playerCollider.bounds.center;
        Vector3 toPlayer = target - transform.position;

        if (toPlayer.magnitude > range)
        {
            timer = fireInterval;
            return;
        }

        Vector3 facing = toPlayer;
        facing.y = 0f;

        if (facing.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(facing);
        }

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = fireInterval;

        // Only shoot when the player is visible.
        if (!Physics.Linecast(
            firePoint.position,
            target,
            out RaycastHit hit,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            return;
        }

        if (hit.collider.GetComponentInParent<PlayerHealth>() == null)
        {
            return;
        }

        Vector3 direction = target - firePoint.position;

        Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.LookRotation(direction));
    }
}