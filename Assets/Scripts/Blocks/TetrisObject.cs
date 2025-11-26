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
    public Sprite icon;
    public UIManager.TetrisData linkedCard;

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

        Vector3 p = transform.position;
        int px = Mathf.RoundToInt(p.x / cellSize);
        int py = Mathf.RoundToInt(p.z / cellSize);

        Vector3 snapped = new Vector3(px * cellSize, p.y, py * cellSize);
        transform.position = snapped;

        previousCells.Clear();
        Transform cubesParent = transform.GetChild(0);
        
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

        foreach (var cell in previousCells)
        {
            if (mover.occupied[cell.x, cell.y])
            {
                Debug.Log(cell.x + " " + cell.y + " konumu zaten dolu! Lock iptal.");
                return;
            }
        }
        
        // 🆕 PATH KONTROLÜ - Bu tetris yerleştirilirse tüm spawn'lar base'e ulaşabilir mi?
        if (!CanAllSpawnsReachBase(mover, previousCells))
        {
            Debug.Log("⛔ Bu tetris yerleştirilirse bir veya daha fazla spawn base'e ulaşamaz! Lock iptal.");
            
            // 🎨 Görsel feedback (opsiyonel - kırmızı yanıp sönme gibi)
            StartCoroutine(FlashRed());
            
            return;
        }
        
        locked = true;
        SetColor(visualMaterial);
        SetLayer(gameObject, 0);

        if (transform.childCount > 1)
            transform.GetChild(1).gameObject.SetActive(false);

        // ✅ REFERANSA GÖRE SİL
        if (linkedCard != null)
        {
            UIManager.instance.RemoveTetrisCard(linkedCard);
            linkedCard = null;
        }

        foreach (var cell in previousCells)
        {
            mover.occupied[cell.x, cell.y] = true;
            Debug.Log("✅ " + cell.x + " " + cell.y + " konumu artık dolu.");
        }
        
        // 🆕 TetrisTracker'a kaydet (OPTIMIZASYON)
        if (TetrisTracker.instance != null)
        {
            TetrisTracker.instance.RegisterLockedTetris(this, previousCells);
        }

        if (CamController.instance != null)
        {
            CamController.instance.canMove = true;
        }
        
        PathManager.instance.RecalculateAllPaths();
    }

    // 🆕 Tüm spawn'ların base'e ulaşıp ulaşamayacağını kontrol et
    private bool CanAllSpawnsReachBase(ShaderGridMovement mover, List<Vector2Int> cellsToBlock)
    {
        // Geçici grid oluştur (bu tetris yerleşmiş gibi)
        bool[,] tempGrid = new bool[mover.gridWidth, mover.gridHeight];
        System.Array.Copy(mover.occupied, tempGrid, mover.occupied.Length);
        
        // Bu tetrisin dolduracağı hücreleri işaretle
        foreach (var cell in cellsToBlock)
        {
            tempGrid[cell.x, cell.y] = true;
        }
        
        PathManager pm = PathManager.instance;
        if (pm == null || pm.spawns == null || pm.spawns.Count == 0)
        {
            Debug.LogWarning("PathManager veya spawn'lar bulunamadı!");
            return true; // Güvenli tarafta ol, yerleştirmeye izin ver
        }
        
        // Her spawn için path kontrol et
        foreach (var spawn in pm.spawns)
        {
            var path = GridPathfinding.FindPath(tempGrid, spawn.cell, pm.goalCell, null);
            
            // Eğer herhangi bir spawn base'e ulaşamazsa False döndür
            if (path == null || path.Count == 0)
            {
                Debug.Log($"⚠️ Spawn {spawn.sphere.name} base'e ulaşamıyor!");
                return false;
            }
        }
        
        // Tüm spawn'lar base'e ulaşabiliyorsa True döndür
        return true;
    }

    // 🎨 Kırmızı yanıp sönme efekti (opsiyonel)
    private System.Collections.IEnumerator FlashRed()
    {
        Material originalMat = ghostMaterial;
        Material redMat = new Material(ghostMaterial);
        redMat.color = Color.red;
        
        for (int i = 0; i < 3; i++)
        {
            SetColor(redMat);
            yield return new WaitForSeconds(0.1f);
            SetColor(originalMat);
            yield return new WaitForSeconds(0.1f);
        }
    }

    void SetColor(Material mat)
    {
        foreach (Transform cube in transform.GetChild(0))
        {
            var rend = cube.GetComponent<MeshRenderer>();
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