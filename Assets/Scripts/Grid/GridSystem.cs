using UnityEngine;


public class GridSystem : MonoBehaviour
{
    public int width = 10;
    public int height = 10;
    public float cellSize = 1f;
    public GameObject cellPrefab;
    private GridCellData[,] cells;
    private Grid[,] gridVisuals;
    void Start()
    {
        CreateGrid();
    }
    void CreateGrid()
    {
        cells = new GridCellData[width, height];
        gridVisuals = new Grid[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                cells[x, y] = new GridCellData(x, y);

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
    public bool IsCellOccupied(int x, int y)
    {
        return IsInsideGrid(x, y) && cells[x, y].isOccupied;
    }
      public void SetCellOccupied(int x, int y, bool occupied)
    {
        if (IsInsideGrid(x, y))
        {
            cells[x, y].isOccupied = occupied;

            // Hücreye ait Grid script'ini de bilgilendir
            if (gridVisuals[x, y] != null)
                gridVisuals[x, y].SetOccupied(occupied);
        }
    }


    public Vector3 GetWorldPosition(int x, int y)
    {
        return new Vector3(x * cellSize, 0, y * cellSize);
    }
    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }
}

