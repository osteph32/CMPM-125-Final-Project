using UnityEngine;
using System.Collections;

// Fills up as trash is deposited. Becomes full when the trash's room is fully cleaned.
public class TrashBin : MonoBehaviour
{
    public GameObject emptyModel;
    public GameObject fullModel;
    public float growPerTrash = 0.1f;
    public float maxGrow = 1.4f;

    [Header("Full Juice")]
    public GameObject swapEffect;
    public AudioClip fullSound;
    [Range(0f, 1f)] public float fullVolume = 0.7f;
    public float popScale = 1.3f;
    public float popTime = 0.2f;

    public int TrashCount { get; private set; }
    public bool IsFull { get; private set; }

    private TrashRoom currentRoom;
    private Vector3 emptyBaseScale;
    private Vector3 fullBaseScale;

    void Start()
    {
        emptyBaseScale = emptyModel.transform.localScale;
        fullBaseScale = fullModel.transform.localScale;
    }

    public void AddTrash(TrashRoom room)
    {
        // Trash from a new room starts a fresh fill
        if (room != currentRoom)
        {
            ResetBin();
            currentRoom = room;
        }

        TrashCount++;
        if (room != null) room.Collect();

        emptyModel.transform.localScale = emptyBaseScale * GrowFactor();

        if (!IsFull && room != null && room.isClean)
            BecomeFull();
    }

    private float GrowFactor()
    {
        return Mathf.Min(1f + growPerTrash * TrashCount, maxGrow);
    }

    public void ResetBin()
    {
        TrashCount = 0;
        IsFull = false;
        currentRoom = null;
        emptyModel.SetActive(true);
        fullModel.SetActive(false);
        emptyModel.transform.localScale = emptyBaseScale;
        fullModel.transform.localScale = fullBaseScale;
    }

    private void BecomeFull()
    {
        IsFull = true;
        emptyModel.SetActive(false);
        fullModel.SetActive(true);
        fullModel.transform.localScale = fullBaseScale * GrowFactor();

        if (swapEffect != null)
            Instantiate(swapEffect, transform.position, Quaternion.identity);

        if (fullSound != null)
            AudioSource.PlayClipAtPoint(fullSound, transform.position, fullVolume);

        StartCoroutine(Pop(fullModel.transform));
    }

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
}