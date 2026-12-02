using UnityEngine;

// Put this on a trigger at the end of a level. When the player steps in, the
// next scene loads (through LevelTransition) and their health follows them.
public class EndingZone : MonoBehaviour
{
    [SerializeField] private string nextScene = ""; // name of the next scene

    private bool triggered;

    private void Awake()
    {
        Collider trigger = GetComponent<Collider>();
        if (trigger == null || !trigger.isTrigger)
            Debug.LogError("EndingZone on '" + name + "' needs a trigger collider.", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) // only trigger once
            return;

        Rigidbody body = other.attachedRigidbody;
        if (body == null)
            return;

        PlayerHealth health = body.GetComponent<PlayerHealth>(); // check for health component on the player so only the player can trigger this
        if (health == null)
            return;

        // Only mark the zone used once the transition actually starts
        if (LevelTransition.FinishLevel(nextScene, health.CurrentHealth))
            triggered = true;
    }
}
