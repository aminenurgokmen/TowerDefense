using UnityEngine;
using System.Collections.Generic;

public class TetrisObject : MonoBehaviour
{
    public float heightOffset = 0.5f;
    public bool locked = false;
    public int tetrisID;
    public Material ghostMaterial;
    public Material visualMaterial;
    private List<Vector2Int> previousCells = new List<Vector2Int>();

    public void Start()
    {
        SetColor(ghostMaterial);
    }
    public void LockOnGrid()
    {
        if (locked) return;

        ShaderGridMovement mover = ShaderGridMovement.instance;
        int gridWidth = mover.gridWidth;
        int gridHeight = mover.gridHeight;
        float cellSize = mover.cellSize;

        // -----------------------------
        // 1) Parent pozisyonunu snap et
        // -----------------------------
        Vector3 p = transform.position;
        int px = Mathf.RoundToInt(p.x / cellSize);
        int py = Mathf.RoundToInt(p.z / cellSize);

        Vector3 snapped = new Vector3(px * cellSize, p.y, py * cellSize);
        transform.position = snapped;

        // -----------------------------
        // 2) Child hücrelerini hesapla
        // -----------------------------
        previousCells.Clear();
        Transform cubesParent = transform.GetChild(0);
        // hiç buraya girmez bile gridmath de bu sınırları hesaplıyo zaten
        foreach (Transform cube in cubesParent)
        {
            Vector3 wp = cube.position;

            int x = Mathf.RoundToInt(wp.x / cellSize);
            int y = Mathf.RoundToInt(wp.z / cellSize);

            if (x < 0 || y < 0 || x >= gridWidth || y >= gridHeight)
            {
                Debug.Log("❌ Grid dışına taşmış cube var! Lock iptal.");
                return;
            }

            previousCells.Add(new Vector2Int(x, y));
        }

        // -----------------------------
        // 3) Occupied kontrolü 
        // -----------------------------
        foreach (var cell in previousCells)
        {
            if (mover.occupied[cell.x, cell.y])
            {
                Debug.Log(cell.x + "" + "" + cell.y + " konumu zaten dolu! Lock iptal.");

                return;
            }
        }
        // -----------------------------
        // 4) Lock işlemini uygula
        // -----------------------------
        locked = true;
        SetColor(visualMaterial);
        SetLayer(gameObject, 0);

        if (transform.childCount > 1)
            transform.GetChild(1).gameObject.SetActive(false);

        UIManager.instance?.RemoveCardByID(tetrisID);

        // -----------------------------
        // 5) Occupied yaz
        // -----------------------------
        foreach (var cell in previousCells)
        {
            mover.occupied[cell.x, cell.y] = true;
            Debug.Log("✅ " + cell.x + "" + "" + cell.y + " konumu artık dolu.");
        }
        PathManager.instance.RecalculateAllPaths();

    }

    void SetColor(Material mat)
    {
        foreach (Transform cube in transform.GetChild(0))
        {
            var rend = cube.GetComponent<Renderer>();
            if (rend != null)
                rend.material = mat;
        }
    }
    void SetLayer(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayer(child.gameObject, layer);
    }
}