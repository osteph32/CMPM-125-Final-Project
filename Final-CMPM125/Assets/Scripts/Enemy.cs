using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Contact should hurt the player, never shove them. A trigger collider cannot
    // push a rigidbody, so the enemy can overlap the player without moving them.
    // Done in code so every enemy gets it, with no per-prefab setup.
    void Awake()
    {
        Collider[] colliders = GetComponents<Collider>();
        for (int i = 0; i < colliders.Length; i++)
            colliders[i].isTrigger = true;
    }

    void OnTriggerStay(Collider other)
    {
        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>(); //get health component of player

        if (health != null)
        {
            health.TakeDamage(1); //subtract health from player
        }
    }
}
