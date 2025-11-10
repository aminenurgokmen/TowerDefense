using UnityEngine;


public class GridSystem : MonoBehaviour
{
    public int width = 10;
    public int height = 10;
    public float cellSize = 1f;
    public GameObject cellPrefab;

    private Grid[,] gridVisuals;
    void Start()
    {
        CreateGrid();
    }
    void CreateGrid()
    {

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
    }

    // Hücre doluluğunu kontrol et
    public bool IsCellOccupied(int x, int y)
    {
        if (!IsInsideGrid(x, y)) return false;
        return gridVisuals[x, y] != null && gridVisuals[x, y].occupied;
    }

    // Hücre doluluk durumunu değiştir
    public void SetCellOccupied(int x, int y, bool occupied)
    {
        if (IsInsideGrid(x, y) && gridVisuals[x, y] != null)
        {
            gridVisuals[x, y].occupied = occupied;
            gridVisuals[x, y].SetOccupied(occupied);
        }
    }

    // Grid sınır kontrolü
    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }

  // Grid koordinatını world konumuna çevir
    public Vector3 GetWorldPosition(int x, int y)
    {
        return new Vector3(x * cellSize, 0, y * cellSize);
    }

    public void HighlightRange(int centerX, int centerY, int radius, Material material)
    {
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

    public void ClearHighlights()
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                gridVisuals[x, y].ResetHighlight();
    }

}

