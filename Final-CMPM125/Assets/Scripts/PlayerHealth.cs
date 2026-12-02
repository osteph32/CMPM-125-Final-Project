using UnityEngine;
using UnityEngine.UI;
public class PlayerHealth : MonoBehaviour
{

    [SerializeField] private int maxHealth = 10; // PLAYER MAX HEALTH
    [SerializeField] private Slider healthBar; // Reference to health bar slider
    [SerializeField] private float invincibilityDuration = 1f;
    private float nextDamageTime = 0f;
    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthBar.maxValue = maxHealth;

        // Health only follows the player here when a level's ending zone sent them.
        // Main menu, level select, and restarts all begin at full health.
        if (LevelTransition.HasCarriedHealth)
            currentHealth = Mathf.Clamp(LevelTransition.TakeCarriedHealth(), 1, maxHealth);
        else
            currentHealth = maxHealth;

        updateHealthBar();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void TakeDamage(int damage)
    {
        // Ignore damage if the player is currently invincible.
        if (Time.time < nextDamageTime)
        {
            return;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);
        updateHealthBar(); // Update the health bar after taking damage.

        nextDamageTime = Time.time + invincibilityDuration; // Set the next time the player can take damage.

        if (currentHealth <= 0) // Handle death
        {
            die();
        }
    }

    public void resetHealth()
    {
        currentHealth = maxHealth;
        updateHealthBar();
    }

    private void die()
    {
        Debug.Log("Player has died");
        LevelTransition.LoadScene("Main Menu");
    }
    private void updateHealthBar()
    {
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }
}
