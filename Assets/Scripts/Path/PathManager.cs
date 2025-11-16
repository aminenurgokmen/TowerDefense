using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class PathManager : MonoBehaviour
{
    public static PathManager instance;

    [Header("Spawn Points (Multiple Allowed)")]
    public List<Transform> spawnObjects = new List<Transform>();

    [Header("Goal Point (Single Base)")]
    public Transform goalObject;

    [Header("Calculated Grid Cells")]
    public List<Vector2Int> spawnCells = new List<Vector2Int>();
    public Vector2Int goalCell;

    [Header("Paths (One Per Spawn)")]
    public List<List<Vector2Int>> paths = new List<List<Vector2Int>>();

    private ShaderGridMovement grid => ShaderGridMovement.instance;


    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (grid == null) return;

        // Spawn hücrelerini doldur
        spawnCells.Clear();
        foreach (var s in spawnObjects)
        {
            if (s != null)
                spawnCells.Add(WorldToCell(s.position));
        }

        // Goal hücresini hesapla
        if (goalObject != null)
            goalCell = WorldToCell(goalObject.position);
    }


    // 🔥 Tüm spawn noktaları için path hesapla (real occupied)
    public void RecalculateAllPaths()
    {
        if (grid == null) return;

        paths.Clear();

        foreach (var start in spawnCells)
        {
            var p = GridPathfinding.FindPath(grid.occupied, start, goalCell);
            paths.Add(p);
        }

#if UNITY_EDITOR
        UnityEditor.SceneView.RepaintAll();
#endif
    }


    // 🔥 Drag sırasında geçici grid ile hesaplama
    public void RecalculateTemporaryPaths(TetrisObject t)
    {
        if (grid == null || t == null) return;

        bool[,] tempGrid = grid.GetTemporaryGridWith(t);

        paths.Clear();
        foreach (var start in spawnCells)
        {
            var p = GridPathfinding.FindPath(tempGrid, start, goalCell);
            paths.Add(p);
        }

#if UNITY_EDITOR
        UnityEditor.SceneView.RepaintAll();
#endif
    }


    // World → Cell dönüşümü
    private Vector2Int WorldToCell(Vector3 pos)
    {
        float size = grid.cellSize;
        return new Vector2Int(
            Mathf.RoundToInt(pos.x / size),
            Mathf.RoundToInt(pos.z / size)
        );
    }


    // 🔵 Gizmos — tüm spawn'ların path'ını çiz
    private void OnDrawGizmos()
    {
        if (paths == null || paths.Count == 0) return;

        Color[] colors = { Color.cyan, Color.yellow, Color.magenta, Color.green, Color.red, Color.blue };

        for (int i = 0; i < paths.Count; i++)
        {
            var path = paths[i];
            if (path == null || path.Count < 2) continue;

            Gizmos.color = colors[i % colors.Length];

            for (int j = 0; j < path.Count - 1; j++)
            {
                Vector3 a = new Vector3(path[j].x, 0.1f, path[j].y);
                Vector3 b = new Vector3(path[j + 1].x, 0.1f, path[j + 1].y);

                Gizmos.DrawLine(a, b);
                Gizmos.DrawSphere(a, 0.08f);
            }

            Gizmos.DrawSphere(
                new Vector3(path[^1].x, 0.1f, path[^1].y),
                0.08f
            );
        }
    }
}
