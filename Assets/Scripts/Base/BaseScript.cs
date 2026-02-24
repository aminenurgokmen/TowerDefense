using UnityEngine;
using UnityEngine.UI;

public class BaseScript : MonoBehaviour
{
    public static BaseScript instance;
    public int maxHealth = 100;
    private int currentHealth;
    public Slider healthBarSlider;
    public Transform attackPoint;
    
    [Header("Fire Bar")]
     // 🔥 Ateş barının fill image'ı
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip loseAudioClip;
    
    public bool isDestroyed = false;

    void Awake()
    {
        instance = this;
        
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
        
        // 🔥 Fill image'ı da başlat (1 = dolu)
        if (UIManager.instance.healthFillImage != null)
        {
            UIManager.instance.healthFillImage.fillAmount = 1f;
        }
    }

    public void Heal(int amount)
    {
        if (isDestroyed) return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthText(currentHealth);

        if (healthBarSlider != null)
            healthBarSlider.value = currentHealth;

        if (UIManager.instance.healthFillImage != null)
            UIManager.instance.healthFillImage.fillAmount = (float)currentHealth / maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (isDestroyed) return;
        
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthText(currentHealth);  
        GetComponent<AudioSource>()?.Play();

        Debug.Log($"Base took {amount} damage! Current health: {currentHealth}");

        if (CamController.instance != null)
            CamController.instance.Shake();

        // Slider'ı güncelle
        if (healthBarSlider != null)
            healthBarSlider.value = currentHealth;
        
        // 🔥 Fill image'ı güncelle (0-1 arası değer)
        if (UIManager.instance.healthFillImage != null)
        {
            UIManager.instance.healthFillImage.fillAmount = (float)currentHealth / maxHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    private void UpdateHealthText(int current)
    {
        if (UIManager.instance.healthText != null)
        {
            UIManager.instance.healthText.text = $"{current}";
        }
    }
private void TriggerSoftHaptic()
{
#if UNITY_ANDROID && !UNITY_EDITOR
    try
    {
        using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");

            if (vibrator != null)
            {
                // 25ms çok kısa ve soft bir titreşim
                vibrator.Call("vibrate", 25);
            }
        }
    }
    catch { }
#elif UNITY_IOS && !UNITY_EDITOR
    Handheld.Vibrate();
#endif
}
    void Die()
    {
        if (isDestroyed) return;

        isDestroyed = true;
        Debug.Log("💥 BASE DESTROYED!");
TriggerSoftHaptic();
        if (EnemyWaveManager.instance != null)
        {
            EnemyWaveManager.instance.OnBaseDestroyed();
        }

        if (CamController.instance != null)
            CamController.instance.StopShake();

        PlayLoseAudio();

        if (UIManager.instance != null)
        {
            UIManager.instance.ShowFailScreen();
        }

        Time.timeScale = 0f;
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
    
    public bool IsDestroyed()
    {
        return isDestroyed;
    }
}