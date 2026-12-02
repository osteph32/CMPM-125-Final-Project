using UnityEngine;

// Anything with this component can be smashed by a thrown object.
public class Breakable : MonoBehaviour
{
    public GameObject breakEffect;      // particle prefab spawned on break
    public AudioClip breakSound;
    public float shakeDuration = 0.2f;
    public float shakeStrength = 0.3f;

    public void Break()
    {
        if (breakEffect != null)
            Instantiate(breakEffect, transform.position, Quaternion.identity);

        if (breakSound != null)
            AudioSource.PlayClipAtPoint(breakSound, transform.position);

        if (CameraFollow.Instance != null)
            CameraFollow.Instance.Shake(shakeDuration, shakeStrength);

        Destroy(gameObject);
    }
}