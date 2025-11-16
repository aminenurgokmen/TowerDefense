using System.Collections.Generic;
using UnityEngine;

public class TetrisObject : MonoBehaviour
{
    public int tetrisID;
    public GridSystem gridSystem;
    private List<Vector2Int> previousCells = new List<Vector2Int>();
    public Material visualMaterial;
    public Material ghostMaterial;
    public bool locked = false;
    public GameObject selectEffect;
    public Material circle;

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
        // 🔥 Önce parent pozisyonunu tam sayıya yuvarla
        Vector3 p = transform.position;

        int px = Mathf.RoundToInt(p.x / gridSystem.cellSize);
        int py = Mathf.RoundToInt(p.z / gridSystem.cellSize);

        Vector3 snapped = gridSystem.GetWorldPosition(px, py);
        snapped.y = p.y;
        transform.position = snapped;

        // 🔹 Child cube'lara göre hücre hesapla
        previousCells.Clear();

        foreach (Transform cube in transform.GetChild(0))
        {
            Vector3 pos = cube.position; // artık tam world pozisyonu
            int x = Mathf.RoundToInt(pos.x / gridSystem.cellSize);
            int y = Mathf.RoundToInt(pos.z / gridSystem.cellSize);

            if (gridSystem.IsInsideGrid(x, y))
                previousCells.Add(new Vector2Int(x, y));
        }

        // 🔹 Doluluk kontrolü
        foreach (var cell in previousCells)
        {
            if (gridSystem.IsCellOccupied(cell.x, cell.y))
            {
                Debug.Log("❌ Bu hücreler dolu, lock yapılamaz!");
                return;
            }
        }

        // 🔥 Artık doldurabiliriz
        foreach (var cell in previousCells)
            gridSystem.SetCellOccupied(cell.x, cell.y, true);

        // 🔹 Render değişimleri
        SetColor(visualMaterial);
        locked = true;

        SetLayer(gameObject, 0);

        transform.GetChild(1).gameObject.SetActive(false);

        UIManager.instance?.RemoveCardByID(tetrisID);
    }

    //Child ve parent objelerin layerını 0 yapıp active olmayan blokların layerını defaulta çekmek için
    void SetLayer(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayer(child.gameObject, layer);
    }
}
