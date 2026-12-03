using UnityEngine;

// Can be smashed by a thrown object. If needsFullBin is on, only a full trash bin breaks it.
public class Breakable : MonoBehaviour
{
    public bool needsFullBin = true;
    public GameObject breakEffect;
    public AudioClip breakSound;
    public AudioClip tooLightSound;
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

    // Feedback so the player knows the bin isn't heavy enough yet.
    public void TooLight()
    {
        if (tooLightSound != null)
            AudioSource.PlayClipAtPoint(tooLightSound, transform.position);

        if (CameraFollow.Instance != null)
            CameraFollow.Instance.Shake(0.08f, 0.08f);
    }
}