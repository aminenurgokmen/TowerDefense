using System.Collections.Generic;
using UnityEngine;

public class EnemyWaveManager : MonoBehaviour
{
    public static EnemyWaveManager instance;

    [System.Serializable]
    public class SpawnConfig
    {
        public int spawnPointIndex;      // PathManagerMerged içindeki spawns list index
        public Color lineColor;          // UI veya debug için
        public List<GameObject> enemies; // Bu wave için çıkacak enemy prefabs
    }

    [System.Serializable]
    public class Wave
    {
        public string waveName = "Wave";
        public List<SpawnConfig> spawns = new List<SpawnConfig>();
    }

    [Header("Wave List")] 
    public List<Wave> waves = new List<Wave>();

    private int currentWaveIndex = -1;
    private bool waveRunning = false;

    private PathManager pathManager => PathManager.instance;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        // P tuşuna basınca bir sonraki wave başlasın
        if (Input.GetKeyDown(KeyCode.P))
        {
            StartNextWave();
        }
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


    private System.Collections.IEnumerator RunWave(int index)
    {
        waveRunning = true;

        Wave wave = waves[index];
        Debug.Log($"--- {wave.waveName} başladı ---");

        foreach (var spawn in wave.spawns)
        {
            if (spawn.enemies.Count == 0) continue;

            // Spawnpoint doğrulama
            if (spawn.spawnPointIndex < 0 || spawn.spawnPointIndex >= pathManager.spawns.Count)
            {
                Debug.LogError("Spawn point index geçersiz!");
                continue;
            }

            var spawnPoint = pathManager.spawns[spawn.spawnPointIndex];
            var path = spawnPoint.path;

            if (path == null || path.Count == 0)
            {
                Debug.LogWarning("Bu spawn point için path yok! Enemy spawn olmaz.");
                continue;
            }

            // Enemy spawn döngüsü
            for (int i = 0; i < spawn.enemies.Count; i++)
            {
                GameObject prefab = spawn.enemies[i];
                Vector3 worldPos = new Vector3(spawnPoint.cell.x, 0.5f, spawnPoint.cell.y);

                GameObject enemy = Instantiate(prefab, worldPos, Quaternion.identity);
                EnemyScript mover = enemy.GetComponent<EnemyScript>();

                if (mover != null)
                    mover.SetPath(path);

                yield return new WaitForSeconds(0.4f); // spawn arası delay
            }
        }

        Debug.Log($"--- {wave.waveName} tamamlandı ---");
        waveRunning = false;
    }
}