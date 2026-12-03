using UnityEngine;

// See-through barrier that empties the trash bin when it passes through.
public class BinResetBarrier : MonoBehaviour
{
    public AudioClip resetSound;
    [Range(0f, 1f)] public float resetVolume = 0.6f;

    void OnTriggerEnter(Collider other)
    {
        TrashBin bin = other.GetComponentInParent<TrashBin>();
        if (bin == null || (bin.TrashCount == 0 && !bin.IsFull)) return;

        bin.ResetBin();

        if (resetSound != null)
            AudioSource.PlayClipAtPoint(resetSound, bin.transform.position, resetVolume);
    }
}