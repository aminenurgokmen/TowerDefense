using System.Collections.Generic;
using UnityEngine;

public class TetrisObject : MonoBehaviour
{
    public GridSystem gridSystem;
    public int attackRange = 3;
    private List<Vector2Int> previousCells = new List<Vector2Int>();
    
    public bool CanPlaceHere(Vector3 testPosition)
    {
        if (gridSystem == null) return false;

        foreach (Transform cube in transform)
        {
            // Child küpün world pozisyonunu test pozisyonuna göre hesapla
            Vector3 localOffset = cube.localPosition;
            Vector3 worldPos = testPosition + localOffset;

            int x = Mathf.RoundToInt(worldPos.x / gridSystem.cellSize);
            int y = Mathf.RoundToInt(worldPos.z / gridSystem.cellSize);
            
            if (!gridSystem.IsInsideGrid(x, y))
                return false;
            if (gridSystem.IsCellOccupied(x, y))
                return false;
        }

        return true;
    }

    // Tüm child küplerin grid içinde olup olmadığını kontrol et
    public bool AreAllChildrenInsideGrid()
    {
        if (gridSystem == null) return false;

        foreach (Transform cube in transform)
        {
            Vector3 pos = cube.position;
            int x = Mathf.RoundToInt(pos.x / gridSystem.cellSize);
            int y = Mathf.RoundToInt(pos.z / gridSystem.cellSize);

            if (!gridSystem.IsInsideGrid(x, y))
                return false;
        }
        return true;
    }

    public void OnMove(Vector3 newPos)
    {
        if (CanPlaceHere(newPos))
        {
            transform.position = newPos;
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
        foreach (Transform cube in transform)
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
}