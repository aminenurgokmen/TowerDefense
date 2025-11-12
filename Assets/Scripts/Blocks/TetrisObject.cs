using System.Collections.Generic;
using UnityEngine;

public class TetrisObject : MonoBehaviour
{
    public int tetrisID;
    public GridSystem gridSystem;
    public int attackRange = 3;
    private List<Vector2Int> previousCells = new List<Vector2Int>();
    public Material visualMaterial;
    public Material ghostMaterial;
    public bool locked = false;
    public Material invalidPlacementMaterial;

    void Start()
    {
        SetColor(ghostMaterial);
    }
    void SetColor(Material mat)
    {
        foreach (Transform cube in transform.GetChild(0))
        {
            var renderer = cube.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = mat;
            }
        }
    }
    public bool PlaceOnGrid()
    {
        if (gridSystem == null) return false;

        // Önce önceki hücreleri boşalt
        foreach (var cell in previousCells)
        {
            if (gridSystem.IsInsideGrid(cell.x, cell.y))
                gridSystem.SetCellOccupied(cell.x, cell.y, false);
        }
        previousCells.Clear();

        bool canPlace = true;

        // Her cube’un altındaki grid hücresini bul
        foreach (Transform cube in transform.GetChild(0))
        {
            Grid cell = gridSystem.GetGridFromWorldPosition(cube.position);
            if (cell != null)
            {
                if (cell.isObstacle || cell.occupied)
                {
                    canPlace = false;
                    Debug.Log($"🚫 {cell.name} dolu veya obstacle, yerleştirme iptal!");
                    break;
                }
            }
        }
        // Tetris object yerleştirilemediğinde highlight kırmızı renk olur
        if (!canPlace)
        {
            if (gridSystem != null)
            {
                // Aktif bloğun merkezi
                Vector3 center = transform.position;
                Grid centerCell = gridSystem.GetGridFromWorldPosition(center);
                if (centerCell != null)
                {
                    gridSystem.HighlightRange(centerCell.x, centerCell.y, attackRange, gridSystem.invalidHighlightMaterial);
                }
            }

            return false;
        }

        // Yerleştirme serbest
        foreach (Transform cube in transform.GetChild(0))
        {
            Grid cell = gridSystem.GetGridFromWorldPosition(cube.position);
            if (cell != null)
            {
                gridSystem.SetCellOccupied(cell.x, cell.y, true);
                previousCells.Add(new Vector2Int(cell.x, cell.y));
            }
        }

        SetColor(ghostMaterial);
        return true;
    }
    public bool CanPlaceHere()
    {
        if (gridSystem == null) return false;

        foreach (Transform cube in transform.GetChild(0))
        {
            Grid cell = gridSystem.GetGridFromWorldPosition(cube.position);
            if (cell == null || cell.isObstacle || cell.occupied)
                return false;
        }

        return true;
    }

    //Drag olduğu zaman tetris objectlerin occupied true olan cell'lerini false yapar
    public void ClearPreviousCells()
    {
        if (gridSystem == null) return;

        foreach (var cell in previousCells)
        {
            if (gridSystem.IsInsideGrid(cell.x, cell.y))
                gridSystem.SetCellOccupied(cell.x, cell.y, false);
        }
        previousCells.Clear();
    }

    public void LockOnGrid()
    {
        SetColor(visualMaterial);
        locked = true;
        transform.GetChild(1).gameObject.SetActive(false);
        // PlaceOnGrid();

        if (UIManager.instance != null)
        {
            UIManager.instance.RemoveCardByID(tetrisID);
        }

        // Yeni eklenen objelerin tagı obstacle ise listeye eklensin
        ObstacleManager obstacleManager = FindObjectOfType<ObstacleManager>();
        if (obstacleManager != null)
        {
            obstacleManager.RegisterObstacle(gameObject);
            Debug.Log($"🟫 {gameObject.name} grid'e yerleşti, obstacle olarak kaydedildi!");
        }
    }

}