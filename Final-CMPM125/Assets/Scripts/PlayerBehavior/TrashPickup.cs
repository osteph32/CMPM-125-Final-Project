using UnityEngine;

// Pull or throw this into the trash bin to deposit it. Doesn't count if the player is holding the bin.
public class TrashPickup : MonoBehaviour
{
    public GameObject pickupEffect;
    public AudioClip pickupSound;
    [Range(0f, 1f)] public float pickupVolume = 0.6f;

    private static SimplePushPull magnet;
    private TrashRoom room;
    private bool collected;

    void Start()
    {
        if (magnet == null)
            magnet = FindFirstObjectByType<SimplePushPull>();

        room = GetComponentInParent<TrashRoom>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collected) return;

        TrashBin bin = collision.collider.GetComponentInParent<TrashBin>();
        if (bin == null) return;

        if (magnet != null && magnet.heldObject != null &&
            magnet.heldObject.gameObject == bin.gameObject) return;

        collected = true;
        bin.AddTrash(room);

        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, pickupVolume);

        Destroy(gameObject);
    }
}