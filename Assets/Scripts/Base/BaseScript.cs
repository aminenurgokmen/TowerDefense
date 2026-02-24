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

        TriggerSoftHaptic();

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
                using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    int sdkInt = version.GetStatic<int>("SDK_INT");
                    if (sdkInt >= 26)
                    {
                        // API 26+ — VibrationEffect kullan
                        using (AndroidJavaClass vibrationEffect = new AndroidJavaClass("android.os.VibrationEffect"))
                        {
                            int defaultAmplitude = vibrationEffect.GetStatic<int>("DEFAULT_AMPLITUDE");
                            AndroidJavaObject effect = vibrationEffect.CallStatic<AndroidJavaObject>("createOneShot", (long)25, defaultAmplitude);
                            vibrator.Call("vibrate", effect);
                        }
                    }
                    else
                    {
                        // API 25 ve altı
                        vibrator.Call("vibrate", (long)25);
                    }
                }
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