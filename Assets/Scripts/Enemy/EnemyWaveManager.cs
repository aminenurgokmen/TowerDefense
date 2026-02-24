using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWaveManager : MonoBehaviour
{
    public static EnemyWaveManager instance;
    public List<Wave> waves = new List<Wave>();
    private int currentWaveIndex = -1;
    public bool waveRunning = false;
    private PathManager pathManager => PathManager.instance;
    
    [Header("Line Materials")]
    public Material idleLineMaterial;
    public Material activeLineMaterial;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip allWavesCompletedClip;
    public int addMoney = 25;
    
    private HashSet<EnemyScript> activeEnemiesSet = new HashSet<EnemyScript>();
    private bool baseDestroyed = false; // 🚨 Base yıkıldı mı?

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
        StartCoroutine(InitializeLineColors());
    }

    private IEnumerator InitializeLineColors()
    {
        yield return null;
        UpdateLineColorsForCurrentWave();
    }

    private void UpdateLineColorsForCurrentWave()
    {
        if (pathManager == null || pathManager.spawns == null) return;
        
        int nextWaveIndex = currentWaveIndex + 1;
        
        if (nextWaveIndex >= waves.Count || nextWaveIndex < 0)
        {
            foreach (var spawnPoint in pathManager.spawns)
            {
                if (spawnPoint.line != null && idleLineMaterial != null)
                    spawnPoint.line.material = idleLineMaterial;
            }
            Debug.Log("🏁 Tüm wave'ler bitti veya henüz başlamadı - Line'lar idle");
            return;
        }

        Wave nextWave = waves[nextWaveIndex];
        Debug.Log($"📋 Line renkleri güncelleniyor: {nextWave.waveName} için hazırlanıyor");

        foreach (var spawnPoint in pathManager.spawns)
        {
            if (spawnPoint.line != null && idleLineMaterial != null)
                spawnPoint.line.material = idleLineMaterial;
        }

        foreach (var spawnConfig in nextWave.spawns)
        {
            if (spawnConfig.spawnTransform == null) continue;
            
            int enemyCount = 0;
            foreach (var enemyData in spawnConfig.enemySpawns)
            {
                enemyCount += enemyData.count;
            }

            if (enemyCount > 0)
            {
                var spawnPoint = pathManager.spawns.Find(s => s.sphere == spawnConfig.spawnTransform);
                if (spawnPoint != null && spawnPoint.line != null && activeLineMaterial != null)
                {
                    spawnPoint.line.material = activeLineMaterial;
                    Debug.Log($"✅ {spawnConfig.spawnTransform.name} line'ı ACTIVE olarak ayarlandı ({enemyCount} düşman)");
                }
            }
        }
    }

    public void StartNextWave()
    {
        if (waveRunning) return;
        
        // 🚨 Base yıkıldıysa yeni wave başlatma
        if (baseDestroyed || (BaseScript.instance != null && BaseScript.instance.IsDestroyed()))
        {
            Debug.Log("❌ Base yıkıldı, yeni wave başlatılamıyor!");
            return;
        }

        currentWaveIndex++;
        if (currentWaveIndex >= waves.Count)
        {
            Debug.Log("🎉 TÜÜÜM WAVELER BİTTİ!");
            // 🚨 Base hala ayaktaysa WIN
            if (!baseDestroyed && BaseScript.instance != null && !BaseScript.instance.IsDestroyed())
            {
                PlayAllWavesCompletedAudio();
            }
            return;
        }

        // Wave UI güncelle (ilk wave hariç, çünkü zaten 1 olarak başlıyor)
        if (currentWaveIndex > 0)
        {
            GameManager.instance.currentWave = currentWaveIndex + 1;
            GameManager.instance.totalWaves = waves.Count;
            GameManager.instance.UpdateWaveText();
        }

        StartCoroutine(RunWave(currentWaveIndex));
    }

    private IEnumerator RunWave(int index)
    {
        waveRunning = true;
        activeEnemiesSet.Clear();

        // Wave başladığında butonları devre dışı bırak
        if (UIManager.instance != null)
            UIManager.instance.SetWaveButtonsInteractable(false);

        Wave wave = waves[index];
        Debug.Log($"--- {wave.waveName} başladı ---");

        List<Coroutine> runningSpawns = new List<Coroutine>();

        foreach (var spawn in wave.spawns)
        {
            if (spawn.spawnTransform == null)
            {
                Debug.LogError("Spawn transform null!");
                continue;
            }

            if (spawn.enemySpawns.Count == 0)
                continue;
                
            Coroutine c = StartCoroutine(SpawnLoop(spawn));
            runningSpawns.Add(c);
        }
        
        foreach (var c in runningSpawns)
            yield return c;

        Debug.Log($"✅ Tüm düşmanlar spawn oldu. Toplam: {activeEnemiesSet.Count}");

        // 🚨 Düşmanlar ölene kadar bekle VEYA base yıkılana kadar
        while (activeEnemiesSet.Count > 0)
        {
            // Base yıkıldıysa döngüden çık
            if (baseDestroyed || (BaseScript.instance != null && BaseScript.instance.IsDestroyed()))
            {
                Debug.Log("💥 Base wave sırasında yıkıldı - Wave sonlandırılıyor");
                waveRunning = false;
                yield break; // Wave'i sonlandır
            }
            
            activeEnemiesSet.RemoveWhere(enemy => enemy == null);
            yield return null;
        }

        Debug.Log($"--- {wave.waveName} tamamlandı (tüm düşmanlar öldü) ---");

        waveRunning = false;

        // Wave bittiğinde butonları tekrar aktif et
        if (UIManager.instance != null)
            UIManager.instance.SetWaveButtonsInteractable(true);

        // 🚨 Wave bittikten sonra base kontrolü - ÖNCELİK 1
        if (baseDestroyed || (BaseScript.instance != null && BaseScript.instance.IsDestroyed()))
        {
            Debug.Log("💀 Base yıkıldı - LOSE!");
            // Lose müziği BaseScript'te zaten çalıyor
            yield break;
        }
        else
        {
            Debug.Log("🏰 Base ayakta - Devam edilebilir");
            UIManager.instance.waveDone.SetActive(true);
            //parayı arttır
            MoneyManager.instance.money += addMoney;
            MoneyManager.instance.UpdateUI();
            BaseScript.instance.Heal(15);
            
        }

        // 🎊 Tüm wave'ler bitti mi kontrolü - ÖNCELİK 2
        if (currentWaveIndex >= waves.Count - 1)
        {
            Debug.Log("🎊 TÜM WAVELER TAMAMLANDI - WIN!");
            PlayAllWavesCompletedAudio();
            if (UIManager.instance != null)
                UIManager.instance.ShowSuccessScreen();
        }
        else
        {
            UpdateLineColorsForCurrentWave();
        }
    }
    
    private IEnumerator SpawnLoop(SpawnConfig spawn)
    {
        var spawnPoint = pathManager.spawns.Find(s => s.sphere == spawn.spawnTransform);

        if (spawnPoint == null)
        {
            Debug.LogError("PathManager bu spawn'ı bulamadı!");
            yield break;
        }

        var path = spawnPoint.path;
        if (path == null || path.Count == 0)
        {
            Debug.LogWarning("Bu spawn için path yok.");
            yield break;
        }
        
        foreach (var enemyData in spawn.enemySpawns)
        {
            // Başlangıç gecikmesi (son düşmandan kaç saniye sonra)
            if (enemyData.startDelay > 0f)
                yield return new WaitForSeconds(enemyData.startDelay);

            for (int i = 0; i < enemyData.count; i++)
            {
                // 🚨 Base yıkıldıysa spawn'ı durdur
                if (baseDestroyed || (BaseScript.instance != null && BaseScript.instance.IsDestroyed()))
                {
                    Debug.Log("⚠️ Base yıkıldı - Spawn durduruldu");
                    yield break;
                }

                Vector3 pos = spawn.spawnTransform.position;
                GameObject enemyObj = Instantiate(enemyData.enemyPrefab, pos, Quaternion.identity);

                var enemyScript = enemyObj.GetComponent<EnemyScript>();
                if (enemyScript != null)
                {
                    activeEnemiesSet.Add(enemyScript);
                    enemyScript.SetPath(path);
                }

                if (i < enemyData.count - 1)
                    yield return new WaitForSeconds(enemyData.duration);
            }
        }
    }

    // 🚨 BaseScript'ten çağrılacak metod
    public void OnBaseDestroyed()
    {
        baseDestroyed = true;
        Debug.Log("🚨 EnemyWaveManager: Base yıkıldı sinyali alındı!");
        
        // Ana müziği durdur (opsiyonel)
        if (GameManager.instance != null)
        {
            AudioSource mainMusic = GameManager.instance.GetComponent<AudioSource>();
            if (mainMusic != null && mainMusic.isPlaying)
            {
                mainMusic.Stop();
            }
        }
        
        // Win müziğini çalma çünkü kaybettik
        // Lose müziği zaten BaseScript'te çalıyor
    }

    // 🎵 Tüm wave'ler bittiğinde müzik çal (sadece kazanırsa)
    private void PlayAllWavesCompletedAudio()
    {
        // 🚨 Base yıkıldıysa müzik çalma
        if (baseDestroyed || (BaseScript.instance != null && BaseScript.instance.IsDestroyed()))
        {
            Debug.Log("⚠️ Base yıkık - Win müziği çalmıyor");
            return;
        }
        
        // Ana müziği durdur (opsiyonel)
        if (GameManager.instance != null)
        {
            AudioSource mainMusic = GameManager.instance.GetComponent<AudioSource>();
            if (mainMusic != null && mainMusic.isPlaying)
            {
                mainMusic.Stop();
            }
        }
        
        if (audioSource != null && allWavesCompletedClip != null)
        {
            audioSource.PlayOneShot(allWavesCompletedClip);
            Debug.Log("🎵 Kazanma müziği çalıyor!");
        }
        else
        {
            Debug.LogWarning("⚠️ AudioSource veya AudioClip atanmamış!");
        }
    }

    [System.Serializable]
    public class EnemySpawnData
    {
        public GameObject enemyPrefab;
        public int count = 1;
        public float duration = 1f;      // Her düşman arası bekleme süresi
        public float startDelay = 0f;     // Son düşmandan kaç saniye sonra başlasın
    }

    [System.Serializable]
    public class SpawnConfig
    {
        public Transform spawnTransform;
        public List<EnemySpawnData> enemySpawns = new List<EnemySpawnData>();
    }

    [System.Serializable]
    public class Wave
    {
        public string waveName = "Wave";
        public List<SpawnConfig> spawns = new List<SpawnConfig>();
    }
}