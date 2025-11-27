using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathManager : MonoBehaviour
{
    public static PathManager instance;

    [HideInInspector] public List<SpawnPoint> spawns = new List<SpawnPoint>();
    public Transform goalObject;

    [HideInInspector] public Vector2Int goalCell;

    private ShaderGridMovement grid => ShaderGridMovement.instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // ✅ Obstacle'ların grid'i doldurmasını beklemek için Coroutine kullan
        StartCoroutine(InitializePathsAfterObstacles());
    }

    // 🆕 Obstacle'lar grid'i doldurduktan sonra path hesapla
    private IEnumerator InitializePathsAfterObstacles()
    {
        // 1 frame bekle - bu sürede tüm Start() metodları çalışmış olur
        yield return null;

        CollectSpawnPointsFromEnemyWaveManager();
        CreateLineRenderers();

        if (goalObject != null)
            goalCell = WorldToCell(goalObject.position);

        UpdateSpawnCells();
        RecalculateAllPaths();
    }

    void Update()
    {
        if (grid == null) return;

        if (goalObject != null)
            goalCell = WorldToCell(goalObject.position);

        UpdateSpawnCells();
    }
    
    public void RecalculateAllPaths()
    {
        if (grid == null) return;

        HashSet<Vector2Int> allPreviousPaths = new HashSet<Vector2Int>();

        foreach (var spawn in spawns)
        {
            var path = GridPathfinding.FindPath(grid.occupied, spawn.cell, goalCell, allPreviousPaths);
            spawn.path = path;

            if (path != null)
            {
                foreach (var cell in path)
                {
                    allPreviousPaths.Add(cell);
                }
            }

            UpdateSingleLine(spawn);
        }
    }
    
    public void RecalculateTemporaryPaths(TetrisObject t)
    {
        if (grid == null || t == null) return;

        bool[,] tempGrid = grid.GetTemporaryGridWith(t);

        HashSet<Vector2Int> allPreviousPaths = new HashSet<Vector2Int>();

        foreach (var spawn in spawns)
        {
            var path = GridPathfinding.FindPath(tempGrid, spawn.cell, goalCell, allPreviousPaths);
            spawn.path = path;

            if (path != null)
            {
                foreach (var cell in path)
                {
                    allPreviousPaths.Add(cell);
                }
            }

            UpdateSingleLine(spawn);
        }
    }

    void CreateLineRenderers()
    {
        foreach (var s in spawns)
        {
            GameObject obj = new GameObject("Line_" + s.sphere.name);
            obj.transform.SetParent(transform);

            LineRenderer lr = obj.AddComponent<LineRenderer>();
            lr.widthMultiplier = 0.08f;
            lr.positionCount = 0;

            // ✅ Başlangıç material'ını EnemyWaveManager'dan al
            if (EnemyWaveManager.instance != null && EnemyWaveManager.instance.idleLineMaterial != null)
            {
                lr.material = new Material(EnemyWaveManager.instance.idleLineMaterial);
            }

            lr.useWorldSpace = true;
            lr.numCapVertices = 4;
            lr.numCornerVertices = 4;

            s.line = lr;
        }
    }

    void UpdateSingleLine(SpawnPoint s)
    {
        if (s.line == null || s.path == null)
        {
            if (s.line != null)
                s.line.positionCount = 0;

            return;
        }

        if (s.path.Count < 2)
        {
            s.line.positionCount = 0;
            return;
        }

        s.line.positionCount = s.path.Count;

        for (int i = 0; i < s.path.Count; i++)
        {
            Vector3 pos = new Vector3(s.path[i].x, 0.25f, s.path[i].y);
            s.line.SetPosition(i, pos);
        }
    }

    private Vector2Int WorldToCell(Vector3 pos)
    {
        float size = grid.cellSize;
        return new Vector2Int(
            Mathf.RoundToInt(pos.x / size),
            Mathf.RoundToInt(pos.z / size)
        );
    }

    void CollectSpawnPointsFromEnemyWaveManager()
    {
        spawns.Clear();

        if (EnemyWaveManager.instance == null)
        {
            Debug.LogError("EnemyWaveManager bulunamadı!");
            return;
        }

        HashSet<Transform> added = new HashSet<Transform>();

        foreach (var wave in EnemyWaveManager.instance.waves)
        {
            foreach (var s in wave.spawns)
            {
                if (s.spawnTransform == null)
                    continue;

                if (!added.Add(s.spawnTransform))
                    continue;

                // ✅ lineMaterial kaldırıldı - artık SpawnPoint'te sadece sphere var
                SpawnPoint sp = new SpawnPoint
                {
                    sphere = s.spawnTransform
                };

                spawns.Add(sp);
            }
        }
    }

    void UpdateSpawnCells()
    {
        foreach (var s in spawns)
            s.cell = WorldToCell(s.sphere.position);
    }

    [System.Serializable]
    public class SpawnPoint
    {
        public Transform sphere;
        // ✅ lineMaterial kaldırıldı - artık EnemyWaveManager'dan alınıyor
        public Vector2Int cell;
        public LineRenderer line;
        public List<Vector2Int> path;
    }
}