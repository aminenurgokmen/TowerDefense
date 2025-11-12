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
    public void PlaceOnGrid()
    {
        if (gridSystem == null) return;

        // 1️⃣ önce önceki hücreleri boşalt
        foreach (var cell in previousCells)
        {
            if (gridSystem.IsInsideGrid(cell.x, cell.y))
                gridSystem.SetCellOccupied(cell.x, cell.y, false);
        }
        previousCells.Clear();

        // 2️⃣ sonra yeni hücreleri doldur
        foreach (Transform cube in transform.GetChild(0))
        {
            Vector3 pos = cube.position;
            int x = Mathf.RoundToInt(pos.x / gridSystem.cellSize);
            int y = Mathf.RoundToInt(pos.z / gridSystem.cellSize);

            if (gridSystem.IsInsideGrid(x, y))
            {
                gridSystem.SetCellOccupied(x, y, true);
                previousCells.Add(new Vector2Int(x, y));
            }
        }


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
    }

}