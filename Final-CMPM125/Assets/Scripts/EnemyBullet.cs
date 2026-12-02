using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyBullet : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 5f;
    public int damage = 1;

    private bool hasHit;

    void Start()
    {
        Rigidbody body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;
        hasHit = true;
        PlayerHealth health =
            collision.collider.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}