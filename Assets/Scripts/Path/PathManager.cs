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
        CollectSpawnPointsFromEnemyWaveManager();
        CreateLineRenderers();

        // goalCell'i hesapla
        if (goalObject != null)
            goalCell = WorldToCell(goalObject.position);

        //  spawn hücrelerini hesapla
        UpdateSpawnCells();

        //  şimdi path’leri hesapla
        RecalculateAllPaths();
    }

    void Update()
    {
        if (grid == null) return;

        if (goalObject != null)
            goalCell = WorldToCell(goalObject.position);

        UpdateSpawnCells();
    }

    // --------------------------------------------------
    // 🔥 Spawnları EnemyWaveManager'dan çek
    // --------------------------------------------------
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
            foreach (var spawnCfg in wave.spawns)
            {
                if (spawnCfg.spawnTransform == null)
                    continue;

                if (!added.Add(spawnCfg.spawnTransform))
                    continue;

                SpawnPoint s = new SpawnPoint
                {
                    sphere = spawnCfg.spawnTransform,
                    lineMaterial = spawnCfg.lineMaterial
                };

                spawns.Add(s);
            }
        }

        Debug.Log($"PathManager → {spawns.Count} spawn point yüklendi.");
    }

    // --------------------------------------------------
    void UpdateSpawnCells()
    {
        foreach (var s in spawns)
            s.cell = WorldToCell(s.sphere.position);
    }

    // --------------------------------------------------
    // 🔥 Path hesaplama sadece çağrıldığında
    // --------------------------------------------------
    public void RecalculateAllPaths()
    {
        if (grid == null) return;

        foreach (var s in spawns)
        {
            s.path = GridPathfinding.FindPath(grid.occupied, s.cell, goalCell);
            UpdateSingleLine(s);
        }
    }

    public void RecalculateTemporaryPaths(TetrisObject t)
    {
        if (grid == null || t == null) return;

        bool[,] tempGrid = grid.GetTemporaryGridWith(t);

        foreach (var s in spawns)
        {
            s.path = GridPathfinding.FindPath(tempGrid, s.cell, goalCell);
            UpdateSingleLine(s);
        }
    }

    // --------------------------------------------------
    // Çizgi oluşturma
    // --------------------------------------------------
    void CreateLineRenderers()
    {
        foreach (var s in spawns)
        {
            GameObject obj = new GameObject("Line_" + s.sphere.name);
            obj.transform.SetParent(transform);

            LineRenderer lr = obj.AddComponent<LineRenderer>();
            lr.widthMultiplier = 0.08f;
            lr.positionCount = 0;

            // 🔥 EnemyWaveManager → SpawnConfig → lineMaterial
            if (s.lineMaterial != null)
            {
                lr.material = new Material(s.lineMaterial);
            }
            lr.useWorldSpace = true;
            lr.numCapVertices = 4;
            lr.numCornerVertices = 4;

            s.line = lr;
        }
    }

    // --------------------------------------------------
    // Çizgi güncelleme
    // --------------------------------------------------
    void UpdateSingleLine(SpawnPoint s)
    {
        if (s.line == null || s.path == null)
        {
            if (s.line != null) s.line.positionCount = 0;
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
    //sadece lock ve drag anı değil upta da çağırmak için
    public void RefreshTemporaryPathsWithCurrentBlock(TetrisObject t)
    {
        if (grid == null || t == null) return;

        bool[,] tempGrid = grid.GetTemporaryGridWith(t);

        foreach (var s in spawns)
        {
            s.path = GridPathfinding.FindPath(tempGrid, s.cell, goalCell);
            UpdateSingleLine(s);
        }
    }


    [System.Serializable]
    public class SpawnPoint
    {
        public Transform sphere;
        public Material lineMaterial;
        public Vector2Int cell;
        public LineRenderer line;
        public List<Vector2Int> path;
    }
}