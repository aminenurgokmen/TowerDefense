using System.Collections.Generic;
using UnityEngine;

public class PathManager : MonoBehaviour
{
    public static PathManager instance;
    public List<SpawnPoint> spawns = new List<SpawnPoint>();
    public Transform goalObject;
    [HideInInspector] public Vector2Int goalCell;


    private ShaderGridMovement grid => ShaderGridMovement.instance;


    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        CreateLineRenderers();
        RecalculateAllPaths();
    }


    void Update()
    {
        RecalculateAllPaths();
        if (grid == null) return;
        foreach (var s in spawns)
        {
            if (s.sphere != null)
            {
                s.cell = WorldToCell(s.sphere.position);
            }
        }
        if (goalObject != null)
            goalCell = WorldToCell(goalObject.position);
    }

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


    // ------------------------------------------------------
    //  Line Renderer oluşturma
    // ------------------------------------------------------
    void CreateLineRenderers()
    {
        foreach (var s in spawns)
        {
            if (s.line == null)
            {
                GameObject obj = new GameObject("Line_" + s.sphere.name);
                obj.transform.SetParent(transform);

                LineRenderer lr = obj.AddComponent<LineRenderer>();
                lr.material = new Material(s.lineMaterial);
                lr.widthMultiplier = 0.08f;
                lr.positionCount = 0;

                s.line = lr;
            }
        }
    }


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
            Vector3 pos = new Vector3(s.path[i].x, 0.15f, s.path[i].y);
            s.line.SetPosition(i, pos);
        }
    }


    // ------------------------------------------------------
    //  Helper: world → grid cell
    // ------------------------------------------------------
    private Vector2Int WorldToCell(Vector3 pos)
    {
        float size = grid.cellSize;
        return new Vector2Int(
            Mathf.RoundToInt(pos.x / size),
            Mathf.RoundToInt(pos.z / size)
        );
    }
    [System.Serializable]
    public class SpawnPoint
    {
        public Transform sphere;         
        public Material lineMaterial;   
        [HideInInspector] public Vector2Int cell;  
        [HideInInspector] public LineRenderer line; 
        [HideInInspector] public List<Vector2Int> path; 
    }

}
