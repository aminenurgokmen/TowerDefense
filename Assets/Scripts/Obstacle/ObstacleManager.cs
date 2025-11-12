using System.Collections.Generic;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    [Header("Sahnedeki Obstacle Objeleri")]
    public List<GameObject> obstacles = new List<GameObject>();

    [Header("Grid Sistemi Referansı")]
    public GridSystem gridSystem;

    void Awake()
    {
        // 🟢 Sahnede "Obstacle" tag'ine sahip tüm objeleri otomatik bul
        obstacles = new List<GameObject>(GameObject.FindGameObjectsWithTag("Obstacle"));
    }

    void Start()
    {
        if (gridSystem == null)
        {
            Debug.LogWarning("⚠️ GridSystem referansı eksik! Obstacle'lar işlenemedi.");
            return;
        }

        if (obstacles.Count == 0)
        {
            Debug.Log("🟡 Obstacle listesi boş, sahnede işaretlenecek obstacle yok.");
            return;
        }

        MarkObstacleCells();
    }

    void MarkObstacleCells()
    {
        foreach (var obs in obstacles)
        {
            if (obs == null) continue;

            // Obstacle'ın boyutunu hesapla
            Bounds bounds;
            if (obs.TryGetComponent<Renderer>(out var rend))
                bounds = rend.bounds;
            else if (obs.TryGetComponent<Collider>(out var col))
                bounds = col.bounds;
            else
                continue; // Renderer veya Collider yoksa atla

            // Grid'teki tüm hücreleri tara
            for (int x = 0; x < gridSystem.width; x++)
            {
                for (int y = 0; y < gridSystem.height; y++)
                {
                    var cell = gridSystem.gridVisuals[x, y];
                    if (cell == null) continue;

                    Vector3 cellPos = cell.transform.position;
                    // Eğer bu hücre obstacle'ın bound'u içindeyse → obstacle olarak işaretle
                    Vector3 flatCell = new Vector3(cellPos.x, bounds.center.y, cellPos.z);
                    if (bounds.Contains(flatCell))
                    {
                        cell.SetAsObstacle();
                    }
                }
            }
        }
    }

    public void RegisterObstacle(GameObject obs)
    {
        if (obs == null || gridSystem == null) return;

        if (!obstacles.Contains(obs))
            obstacles.Add(obs);

        // Bounds hesapla
        Bounds bounds;
        if (obs.TryGetComponent<Renderer>(out var rend))
            bounds = rend.bounds;
        else if (obs.TryGetComponent<Collider>(out var col))
            bounds = col.bounds;
        else
            return;

        // Grid hücrelerini işaretle
        for (int x = 0; x < gridSystem.width; x++)
        {
            for (int y = 0; y < gridSystem.height; y++)
            {
                var cell = gridSystem.gridVisuals[x, y];
                if (cell == null) continue;

                Vector3 cellPos = cell.transform.position;
                Vector3 flatCell = new Vector3(cellPos.x, bounds.center.y, cellPos.z);

                if (bounds.Contains(flatCell))
                {
                    cell.SetAsObstacle();
                }
            }
        }

        Debug.Log($"🟫 Yeni obstacle eklendi: {obs.name}");
    }
}
