using UnityEngine;
using System.Collections;

// Tracks collected trash and swaps to the full model at maxTrash.
public class TrashBin : MonoBehaviour
{
    public GameObject emptyModel;
    public GameObject fullModel;
    public int maxTrash = 3;

    [Header("Full Juice")]
    public GameObject swapEffect;
    public AudioClip fullSound;
    [Range(0f, 1f)] public float fullVolume = 0.7f;
    public float popScale = 1.3f;
    public float popTime = 0.2f;

    public int TrashCount { get; private set; }

    public void AddTrash()
    {
        if (TrashCount >= maxTrash) return;

        TrashCount++;

        if (TrashCount >= maxTrash)
            BecomeFull();
    }

    private void BecomeFull()
    {
        emptyModel.SetActive(false);
        fullModel.SetActive(true);

        if (swapEffect != null)
            Instantiate(swapEffect, transform.position, Quaternion.identity);

        if (fullSound != null)
            AudioSource.PlayClipAtPoint(fullSound, transform.position, fullVolume);

        StartCoroutine(Pop(fullModel.transform));
    }

    // Scales the model up then back down. Visual only; the collider is unchanged.
    private IEnumerator Pop(Transform model)
    {
        Vector3 normal = model.localScale;
        Vector3 big = normal * popScale;
        float half = popTime / 2f;

        for (float t = 0; t < half; t += Time.deltaTime)
        {
            model.localScale = Vector3.Lerp(normal, big, t / half);
            yield return null;
        }
        for (float t = 0; t < half; t += Time.deltaTime)
        {
            model.localScale = Vector3.Lerp(big, normal, t / half);
            yield return null;
        }
        model.localScale = normal;
    }

    void Update()
    {
        // TEMP: press T to add trash. Remove before submitting.
        if (UnityEngine.InputSystem.Keyboard.current.tKey.wasPressedThisFrame)
            AddTrash();
    }
}