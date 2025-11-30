using UnityEngine;
using UnityEngine.UI;

public class BaseScript : MonoBehaviour
{
    public static BaseScript instance;
    public int maxHealth = 100;
    private int currentHealth;
    public Slider healthBarSlider;
    public Transform attackPoint;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip loseAudioClip;
    
    private bool isDestroyed = false;

    void Awake()
    {
        instance = this;
        
        // AudioSource yoksa otomatik ekle
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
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
        if (isDestroyed) return; // Zaten yıkıldıysa tekrar hasar alma
        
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
        if (isDestroyed) return; // Tekrar ölmeyi engelle
        
        isDestroyed = true;
        Debug.Log("💥 BASE DESTROYED!");
        
        // 🚨 EnemyWaveManager'a base yıkıldı sinyali gönder
        if (EnemyWaveManager.instance != null)
        {
            EnemyWaveManager.instance.OnBaseDestroyed();
        }
        
        // 🎵 Kaybetme müziğini çal
        PlayLoseAudio();
        
        // TODO: Buraya oyun bitiş animasyonu, UI paneli vs. ekleyebilirsin
    }
    
    private void PlayLoseAudio()
    {
        if (audioSource != null && loseAudioClip != null)
        {
            audioSource.PlayOneShot(loseAudioClip);
            Debug.Log("🎵 Kaybetme müziği çalıyor!");
        }
        else
        {
            Debug.LogWarning("⚠️ AudioSource veya LoseAudioClip atanmamış!");
        }
    }
    
    // Dışarıdan kontrol için
    public bool IsDestroyed()
    {
        return isDestroyed;
    }
}