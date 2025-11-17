using UnityEngine;

public class TurretSpawner : MonoBehaviour
{
    public static TurretSpawner instance;
    
    [Header("Tower Settings")]
    public GameObject towerPrefab;
    public Vector3 spawnPosition = new Vector3(5f, 0f, 5f);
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
            Debug.LogError("Tower prefab atanmamış!");
            return;
        }

        if (!unlimitedSpawns && towersSpawned >= maxTowers)
        {
            Debug.Log($"Maksimum kule sayısına ulaşıldı ({maxTowers})");
            return;
        }

        GameObject tower = Instantiate(towerPrefab, spawnPosition, Quaternion.identity);
        towersSpawned++;
        
        Debug.Log($"Kule yerleştirildi! ({towersSpawned}/{maxTowers})");
    }

    public void SpawnTowerAt(Vector3 position)
    {
        if (towerPrefab == null)
        {
            Debug.LogError("Tower prefab atanmamış!");
            return;
        }

        if (!unlimitedSpawns && towersSpawned >= maxTowers)
        {
            Debug.Log($"Maksimum kule sayısına ulaşıldı ({maxTowers})");
            return;
        }

        GameObject tower = Instantiate(towerPrefab, position, Quaternion.identity);
        towersSpawned++;
        
        Debug.Log($"Kule yerleştirildi! ({towersSpawned}/{maxTowers})");
    }
}