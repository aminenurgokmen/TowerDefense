using System.Collections.Generic;
using UnityEngine;

public class PathManager : MonoBehaviour
{
    public static PathManager instance;

    [HideInInspector] public List<SpawnPoint> spawns = new List<SpawnPoint>();
    public Transform goalObject;
    public Transform intersectionPoint;
    private Transform intersectionStartPoint;

    [HideInInspector] public Vector2Int goalCell ,intersectionStartPointCell;
    public Vector2Int intersectionCell;
    private bool intersectionLockedDuringDrag = false;


    private ShaderGridMovement grid => ShaderGridMovement.instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        intersectionPoint.gameObject.GetComponent<Renderer>().enabled = false;
        CollectSpawnPointsFromEnemyWaveManager();
        CreateLineRenderers();

        if (goalObject != null)
            goalCell = WorldToCell(goalObject.position);

        if (intersectionPoint != null)
        {
            intersectionCell = WorldToCell(intersectionPoint.position);
            intersectionStartPoint = intersectionPoint;
            intersectionStartPointCell = WorldToCell(intersectionStartPoint.position);
        }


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

    private void UpdateIntersectionIfBlocked()
    {
        if (grid == null) return;

        if (!grid.occupied[intersectionCell.x, intersectionCell.y])
            return;

        Vector2Int newPos = FindNearestFreeCell(intersectionCell);
        intersectionCell = newPos;

        if (intersectionPoint != null)
        {
            intersectionPoint.position = new Vector3(
                newPos.x * grid.cellSize,
                0.2f,
                newPos.y * grid.cellSize
            );
        }
    }

    private Vector2Int FindNearestFreeCell(Vector2Int center)
    {
        int w = grid.gridWidth;
        int h = grid.gridHeight;
        bool[,] occ = grid.occupied;

        for (int r = 1; r < 10; r++)
        {
            for (int dx = -r; dx <= r; dx++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    int nx = center.x + dx;
                    int ny = center.y + dy;

                    if (nx < 0 || ny < 0 || nx >= w || ny >= h)
                        continue;

                    if (!occ[nx, ny])
                        return new Vector2Int(nx, ny);
                }
            }
        }

        return center;
    }

    private void UpdateIntersectionIfBlockedTemporary(bool[,] tempGrid)
    {
        if (!tempGrid[intersectionCell.x, intersectionCell.y])
            return;

        Vector2Int newPos = FindNearestFreeCellTemporary(intersectionCell, tempGrid);
        intersectionCell = newPos;

        if (intersectionPoint != null)
        {
            intersectionPoint.position = new Vector3(
                newPos.x * grid.cellSize,
                0.2f,
                newPos.y * grid.cellSize
            );
        }
    }

    private Vector2Int FindNearestFreeCellTemporary(Vector2Int center, bool[,] temp)
    {
        int w = grid.gridWidth;
        int h = grid.gridHeight;

        for (int r = 1; r < 10; r++)
        {
            for (int dx = -r; dx <= r; dx++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    int nx = center.x + dx;
                    int ny = center.y + dy;

                    if (nx < 0 || ny < 0 || nx >= w || ny >= h)
                        continue;

                    if (!temp[nx, ny])
                        return new Vector2Int(nx, ny);
                }
            }
        }

        return center;
    }

    public void RecalculateAllPaths()
    {
        if (grid == null) return;

        UpdateIntersectionIfBlocked();

        foreach (var s in spawns)
        {
            var p1 = GridPathfinding.FindPath(grid.occupied, s.cell, intersectionCell);
            var p2 = GridPathfinding.FindPath(grid.occupied, intersectionCell, goalCell);

            List<Vector2Int> merged = new List<Vector2Int>();

            if (p1 != null) merged.AddRange(p1);

            if (p2 != null)
            {
                if (merged.Count > 0)
                    merged.RemoveAt(merged.Count - 1);

                merged.AddRange(p2);
            }

            s.path = merged;
            UpdateSingleLine(s);
        }
    }
    public void RecalculateTemporaryPaths(TetrisObject t)
{
    if (grid == null || t == null) return;

    bool[,] tempGrid = grid.GetTemporaryGridWith(t);

    // Eğer intersection hücresinde bir blok varsa
    if (tempGrid[intersectionCell.x, intersectionCell.y])
    {
        intersectionLockedDuringDrag = true;
        
        // Eğer Tetris objesi intersection hücresinde değilse, başlangıç pozisyonuna geri dön
        if (!IsTetrisInIntersectionCell(t))
        {
            intersectionCell = new Vector2Int(intersectionStartPointCell.x, intersectionStartPointCell.y); // Başlangıç noktasına dön
            if (intersectionPoint != null)
            {
                intersectionPoint.position = new Vector3(
                    intersectionCell.x * grid.cellSize,
                    0.2f, // Yüksekliği ayarla
                    intersectionCell.y * grid.cellSize
                );
            }
        }
        else
        {
            UpdateIntersectionIfBlockedTemporary(tempGrid); // Eğer blok varsa en yakın boş hücreye git
        }
    }
    else
    {
        intersectionPoint.position = intersectionStartPoint.position; // Eğer intersection hücresinde blok yoksa, başlangıç noktasına geri dön
    }

    // Path hesaplamalarını yap
    foreach (var s in spawns)
    {
        var p1 = GridPathfinding.FindPath(tempGrid, s.cell, intersectionCell);
        var p2 = GridPathfinding.FindPath(tempGrid, intersectionCell, goalCell);

        List<Vector2Int> merged = new List<Vector2Int>();

        if (p1 != null) merged.AddRange(p1);

        if (p2 != null)
        {
            if (merged.Count > 0)
                merged.RemoveAt(merged.Count - 1);
            merged.AddRange(p2);
        }

        s.path = merged;
        UpdateSingleLine(s);
    }
}

// Tetris objesinin intersection hücresinde olup olmadığını kontrol et
private bool IsTetrisInIntersectionCell(TetrisObject t)
{
    Vector2Int tetrisCell = WorldToCell(t.transform.position);
    return tetrisCell == intersectionCell;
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

            if (s.lineMaterial != null)
                lr.material = new Material(s.lineMaterial);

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

                SpawnPoint sp = new SpawnPoint
                {
                    sphere = s.spawnTransform,
                    lineMaterial = s.lineMaterial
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
        public Material lineMaterial;
        public Vector2Int cell;
        public LineRenderer line;
        public List<Vector2Int> path;
    }
}
