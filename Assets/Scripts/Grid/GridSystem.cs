using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class GridSystem : MonoBehaviour
{
    public int width = 10;
    public int height = 10;
    public float cellSize = 1f;
    public GameObject cellPrefab;

    [HideInInspector] public Grid[,] gridVisuals;

    [Header("Highlight Materials")]
    public Material validHighlightMaterial;
    public Material invalidHighlightMaterial;

    void Awake()
    {
        // 🔹 Oyun başlarken eğer grid sahnede varsa diziyi yeniden doldur
        RebuildGridReferences();
    }

    // 🔹 Sahnedeki mevcut hücreleri bulup diziye doldur
    public void RebuildGridReferences()
    {
        gridVisuals = new Grid[width, height];
        foreach (Transform child in transform)
        {
            Grid g = child.GetComponent<Grid>();
            if (g != null && g.x < width && g.y < height)
            {
                gridVisuals[g.x, g.y] = g;
                g.gridSystem = this;
            }
        }
    }

    public void CreateGrid()
    {
        RebuildGridReferences();
        ClearGrid();
        gridVisuals = new Grid[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = new Vector3(x * cellSize, 0, y * cellSize);
                GameObject cellObj = Instantiate(cellPrefab, pos, Quaternion.identity, transform);
                cellObj.name = $"Cell ({x},{y})";

                Grid grid = cellObj.GetComponent<Grid>();
                if (grid != null)
                {
                    grid.x = x;
                    grid.y = y;
                    grid.gridSystem = this;
                    grid.occupied = false;
                }

                gridVisuals[x, y] = grid;
            }
        }

        float gridOffsetX = (width * cellSize) / 2 - cellSize / 2;
        float gridOffsetZ = (height * cellSize) / 2 - cellSize / 2;
        transform.position = new Vector3(-gridOffsetX, 0, -gridOffsetZ);

        Debug.Log($"Grid oluşturuldu: {width}x{height}");

        for (int x = 4; x < 6; x++)
        {
            for (int y = 4; y < 6; y++)
            {
                if (gridVisuals[x, y] != null)
                    gridVisuals[x, y].SetAsObstacle();
            }
        }
    }

    public void ClearGrid()
    {
        //  transform.position = Vector3.zero;  
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                DestroyImmediate(transform.GetChild(i).gameObject);
            else
                Destroy(transform.GetChild(i).gameObject);
#else
            Destroy(transform.GetChild(i).gameObject);
#endif
        }

        gridVisuals = null;
        Debug.Log("🧹 Grid temizlendi.");
    }

    public bool IsCellOccupied(int x, int y)
    {
        if (!IsInsideGrid(x, y)) return false;
        return gridVisuals[x, y] != null && gridVisuals[x, y].occupied;
    }

    public void SetCellOccupied(int x, int y, bool occupied)
    {
        if (IsInsideGrid(x, y) && gridVisuals[x, y] != null)
        {
            gridVisuals[x, y].occupied = occupied;
            gridVisuals[x, y].SetOccupied(occupied);
        }
    }

    //Grid dışına cell çıkmasın diye
    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }
    
    public Vector3 GetWorldPosition(int x, int y)
    {
        return new Vector3(x * cellSize, 0, y * cellSize);
    }

    public void HighlightRange(int centerX, int centerY, int radius, Material material)
    {
        if (gridVisuals == null) return;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float dist = Vector2Int.Distance(new Vector2Int(centerX, centerY), new Vector2Int(x, y));
                if (dist <= radius && IsInsideGrid(x, y))
                    gridVisuals[x, y].Highlight(material);
                else
                    gridVisuals[x, y].ResetHighlight();
            }
        }
    }

    //Drag bittikten sonra highlightları siler(BlockDragHandler buradan referans alıyor)
    public void ClearHighlights()
    {
        if (gridVisuals == null) return;

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                gridVisuals[x, y].ResetHighlight();
    }

    //Tetris objelerin ve highlightların mouse poziyonuna göre doğru pozisyonda bulunması için
    public Grid GetGridFromWorldPosition(Vector3 worldPos)
    {
        // Grid’in pozisyonunu değil, child grid’lerin world pozisyonlarını baz al
        float minDist = float.MaxValue;
        Grid nearest = null;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var cell = gridVisuals[x, y];
                if (cell == null) continue;

                float dist = Vector3.Distance(worldPos, cell.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = cell;
                }
            }
        }
        return nearest;
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(GridSystem))]
public class GridSystemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

GridSystem gridSystem = (GridSystem)target;

//  GUILayout.Space(10);
GUILayout.Label("\nKodu bozuk, butona iki defa bas", EditorStyles.boldLabel);
GUILayout.BeginHorizontal();
if (GUILayout.Button("Create Grid"))
    gridSystem.CreateGrid();

        //  if (GUILayout.Button("🧹 Clear Grid"))
        //      gridSystem.ClearGrid();

        GUILayout.EndHorizontal();

        // if (GUILayout.Button("♻️ Rebuild Grid References"))

    }
}
#endif
