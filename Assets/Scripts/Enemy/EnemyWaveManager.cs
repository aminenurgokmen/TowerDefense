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
    public Material idleLineMaterial;  // Beyaz - düşman yoksa
    public Material activeLineMaterial; // Kırmızı - düşman varsa
    
    // ✅ Wave'deki tüm düşmanları takip etmek için liste
    private HashSet<EnemyScript> activeEnemiesSet = new HashSet<EnemyScript>(); // 🔥 HashSet ile takip

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // ✅ PathManager'ın spawn'ları toplaması için bekle
        StartCoroutine(InitializeLineColors());
    }

    private IEnumerator InitializeLineColors()
    {
        // 🔥 1 frame bekle - PathManager spawn'ları toplasın
        yield return null;
        
        // ✅ İlk wave için line'ları ayarla
        UpdateLineColorsForCurrentWave();
    }

    // 🔥 SADECE MEVCUT WAVE'E GÖRE LINE RENKLERİNİ GÜNCELLE
    private void UpdateLineColorsForCurrentWave()
    {
        if (pathManager == null || pathManager.spawns == null) return;
        
        // 🔥 Bir sonraki wave'in index'ini hesapla
        int nextWaveIndex = currentWaveIndex + 1;
        
        // Eğer wave index geçersizse, tüm line'ları idle yap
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

        // 🔥 BİR SONRAKİ WAVE'İ AL
        Wave nextWave = waves[nextWaveIndex];
        Debug.Log($"📋 Line renkleri güncelleniyor: {nextWave.waveName} için hazırlanıyor");

        // Önce tüm spawn noktalarını beyaz yap
        foreach (var spawnPoint in pathManager.spawns)
        {
            if (spawnPoint.line != null && idleLineMaterial != null)
                spawnPoint.line.material = idleLineMaterial;
        }

        // 🔥 SADECE BU WAVE'DEKİ SPAWN POINTLERİ YEŞİL YAP
        foreach (var spawnConfig in nextWave.spawns)
        {
            if (spawnConfig.spawnTransform == null) continue;
            
            // Bu spawn'da düşman var mı kontrol et
            int enemyCount = 0;
            foreach (var enemyData in spawnConfig.enemySpawns)
            {
                enemyCount += enemyData.count;
            }

            // Eğer düşman varsa, bu spawn'ın line'ını yeşil yap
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

        currentWaveIndex++;
        if (currentWaveIndex >= waves.Count)
        {
            Debug.Log("TÜÜM WAVELER BİTTİ!");
            return;
        }

        StartCoroutine(RunWave(currentWaveIndex));
    }

    private IEnumerator RunWave(int index)
    {
        waveRunning = true;
        activeEnemiesSet.Clear(); // 🔥 HashSet'i temizle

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
        
        // ✅ Tüm spawn işlemleri bitene kadar bekle
        foreach (var c in runningSpawns)
            yield return c;

        Debug.Log($"✅ Tüm düşmanlar spawn oldu. Toplam: {activeEnemiesSet.Count}");

        // 🔥 HashSet boşalana kadar bekle - null kontrolü otomatik
        while (activeEnemiesSet.Count > 0)
        {
            // 🔥 Null olanları temizle (destroyed düşmanlar)
            activeEnemiesSet.RemoveWhere(enemy => enemy == null);
            
            yield return null; // Frame bekle
        }

        Debug.Log($"--- {wave.waveName} tamamlandı (tüm düşmanlar öldü) ---");
        
        waveRunning = false;

        // Wave bittikten sonra BİR SONRAKİ WAVE'İN line renklerini güncelle
        UpdateLineColorsForCurrentWave();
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
        
        // ✅ Her EnemySpawnData için döngü
        foreach (var enemyData in spawn.enemySpawns)
        {
            // ✅ Belirtilen sayı kadar spawn et
            for (int i = 0; i < enemyData.count; i++)
            {
                Vector3 pos = spawn.spawnTransform.position;
                GameObject enemyObj = Instantiate(enemyData.enemyPrefab, pos, Quaternion.identity);

                // 🔥 EnemyScript referansını HashSet'e ekle
                var enemyScript = enemyObj.GetComponent<EnemyScript>();
                if (enemyScript != null)
                {
                    activeEnemiesSet.Add(enemyScript);
                    enemyScript.SetPath(path);
                }

                yield return new WaitForSeconds(spawn.duration);
            }
        }
    }

    // 🔥 KALDIRILDI - Artık gerek yok, HashSet otomatik temizliyor
    // public void OnEnemyKilled() { ... }

    // ✅ YENİ SINIF: Enemy Type + Count
    [System.Serializable]
    public class EnemySpawnData
    {
        public GameObject enemyPrefab;
        public int count = 1;
    }

    [System.Serializable]
    public class SpawnConfig
    {
        public Transform spawnTransform;
        public List<EnemySpawnData> enemySpawns = new List<EnemySpawnData>();
        public float duration = 1f;
    }

    [System.Serializable]
    public class Wave
    {
        public string waveName = "Wave";
        public List<SpawnConfig> spawns = new List<SpawnConfig>();
    }
}