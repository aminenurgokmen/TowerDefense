using UnityEngine;

public class TurretSpawner : MonoBehaviour
{
    public static TurretSpawner instance;
    
    [Header("Tower Settings")]
    public GameObject towerPrefab;
    public KeyCode spawnKey = KeyCode.Q;
    
    [Header("Spawn Limits")]
    public bool unlimitedSpawns = false;
    public int maxTowers = 5;
    private int towersSpawned = 0;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (Input.GetKeyDown(spawnKey))
        {
            SpawnTower();
        }
    }

    public void SpawnTower()
    {
        if (towerPrefab == null)
        {
            return;
        }

        if (!unlimitedSpawns && towersSpawned >= maxTowers)
        {
            Debug.Log($"Maksimum kule sayısına ulaşıldı ({maxTowers})");
            return;
        }

        // TurretController üzerinden spawn et
        if (TurretController.instance != null)
        {
            TurretController.instance.SpawnTurret(towerPrefab);
            towersSpawned++;
            Debug.Log($"Kule çağrıldı ({towersSpawned}/{maxTowers})");
        }
        else
        {
            Debug.LogError("TurretController bulunamadı!");
        }
    }
}