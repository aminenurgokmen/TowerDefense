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
    
    // ✅ Wave'deki tüm düşmanları takip etmek için liste
    private List<GameObject> activeEnemies = new List<GameObject>();

    void Awake()
    {
        instance = this;
    }

    public void StartNextWave()
    {
        if (waveRunning) return;

        currentWaveIndex++;
        if (currentWaveIndex >= waves.Count)
        {
            Debug.Log("TÜM WAVELER BİTTİ!");
            return;
        }

        StartCoroutine(RunWave(currentWaveIndex));
    }

    private IEnumerator RunWave(int index)
    {
        waveRunning = true;
        activeEnemies.Clear(); // ✅ Yeni wave için listeyi temizle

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

            if (spawn.enemies.Count == 0)
                continue;
                
            Coroutine c = StartCoroutine(SpawnLoop(spawn));
            runningSpawns.Add(c);
        }
        
        // ✅ Tüm spawn işlemleri bitene kadar bekle
        foreach (var c in runningSpawns)
            yield return c;

        Debug.Log($"✅ Tüm düşmanlar spawn oldu. Toplam: {activeEnemies.Count}");

        // ✅ Tüm düşmanlar ölene kadar bekle
        while (activeEnemies.Count > 0)
        {
            // Null (ölmüş) düşmanları temizle
            activeEnemies.RemoveAll(enemy => enemy == null);
            yield return new WaitForSeconds(0.5f); // Her 0.5 saniyede kontrol et
        }

        Debug.Log($"--- {wave.waveName} tamamlandı (tüm düşmanlar öldü) ---");
        waves.RemoveAt(index);
        currentWaveIndex--;
        waveRunning = false;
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
        
        if (spawn.lineMaterial != null)
        {
            if (spawnPoint.line != null)
                spawnPoint.line.material = spawn.lineMaterial;
        }
        
        foreach (var prefab in spawn.enemies)
        {
            Vector3 pos = spawn.spawnTransform.position;
            GameObject enemy = Instantiate(prefab, pos, Quaternion.identity);

            // ✅ Spawn edilen düşmanı listeye ekle
            activeEnemies.Add(enemy);

            var mover = enemy.GetComponent<EnemyScript>();
            if (mover != null)
                mover.SetPath(path);

            yield return new WaitForSeconds(spawn.duration);
        }
    }

    [System.Serializable]
    public class SpawnConfig
    {
        public Transform spawnTransform;
        public Material lineMaterial;
        public List<GameObject> enemies;
        public float duration = 1f;
    }

    [System.Serializable]
    public class Wave
    {
        public string waveName = "Wave";
        public List<SpawnConfig> spawns = new List<SpawnConfig>();
    }
}