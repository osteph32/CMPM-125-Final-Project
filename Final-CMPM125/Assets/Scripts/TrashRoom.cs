using UnityEngine;

// Put on an empty parent object. Every TrashPickup under it belongs to this room.
public class TrashRoom : MonoBehaviour
{
    public int remaining { get; private set; }
    public bool isClean => remaining <= 0;

    void Awake()
    {
        remaining = GetComponentsInChildren<TrashPickup>().Length;
    }

    public void Collect()
    {
        remaining--;
    }
}