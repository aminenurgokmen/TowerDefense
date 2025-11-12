using UnityEngine;
using UnityEngine.UI;

public class BaseScript : MonoBehaviour
{
    public static BaseScript instance;
    public int maxHealth = 100;
    private int currentHealth;
    public Slider healthBarSlider;
    public Transform attackPoint;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = maxHealth;
            healthBarSlider.value = maxHealth;
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log($"Base took {amount} damage! Current health: {currentHealth}");

        if (healthBarSlider != null)
            healthBarSlider.value = currentHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("💥 Base destroyed!");
        // Buraya oyun bitiş animasyonu veya efekt ekleyebilirsin
    }
}
