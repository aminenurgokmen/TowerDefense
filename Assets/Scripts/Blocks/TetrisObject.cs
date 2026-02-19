using UnityEngine;
using System.Collections.Generic;
using System.Collections;
//using UnityEditor.Animations;

public class TetrisObject : MonoBehaviour
{
    public float heightOffset = 0.5f;
    public bool locked = false;
    public int tetrisID;
    public Material cantPlaceMaterial, dragMaterial, ownedMaterial;

    private List<Vector2Int> previousCells = new List<Vector2Int>();
    public Sprite icon;
    public UIManager.TetrisData linkedCard;
    public float rotateSpeed = 10f;
    private bool rotating = false;
    private Quaternion targetRotation;
    float currentAngle = 0f;

    public void Start()
    {
        SetColor(dragMaterial);
    }

    void Update()
    {
        if (rotating)
        {
            transform.GetChild(0).rotation = Quaternion.Lerp(
                transform.GetChild(0).rotation,
                targetRotation,
                rotateSpeed * Time.deltaTime * 2
            );

            if (Quaternion.Angle(transform.GetChild(0).rotation, targetRotation) < 0.1f)
            {
                transform.GetChild(0).rotation = targetRotation;
                rotating = false;

                PathManager.instance.RecalculateTemporaryPaths(this);
                IsCurrentPositionValid();
            }
        }

        // 🆕 D tuşu ile demolish (sadece lock edilmemişse)
        if (Input.GetKeyDown(KeyCode.D) && !locked)
        {
            DemolishTetris();
        }
    }
    // 🆕 Dışarıdan çağrılabilir validation metodu
    public bool IsCurrentPositionValid()
    {
        if (locked) return true;

        ShaderGridMovement mover = ShaderGridMovement.instance;
        if (mover == null) return false;

        int gridWidth = mover.gridWidth;
        int gridHeight = mover.gridHeight;
        float cellSize = mover.cellSize;

        List<Vector2Int> tempCells = new List<Vector2Int>();
        Transform cubesParent = transform.GetChild(0);

        // Grid kontrolü
        foreach (Transform cube in cubesParent)
        {
            Vector3 wp = cube.position;
            int x = Mathf.RoundToInt(wp.x / cellSize);
            int y = Mathf.RoundToInt(wp.z / cellSize);

            if (x < 0 || y < 0 || x >= gridWidth || y >= gridHeight)
            {
                SetColor(cantPlaceMaterial);
                return false;
            }

            tempCells.Add(new Vector2Int(x, y));

            if (mover.occupied[x, y])
            {
                SetColor(cantPlaceMaterial);
                return false;
            }
        }

        // Path kontrolü
        if (!CanAllSpawnsReachBase(mover, tempCells))
        {
            SetColor(cantPlaceMaterial);
            return false;
        }

        // Her şey OK - drag material'e dön
        SetColor(dragMaterial);
        return true;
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
                StartCoroutine(FlashRed());
                return;
            }

            previousCells.Add(new Vector2Int(x, y));
        }

        foreach (var cell in previousCells)
        {
            if (mover.occupied[cell.x, cell.y])
            {
                Debug.Log(cell.x + " " + cell.y + " konumu zaten dolu! Lock iptal.");
                StartCoroutine(FlashRed());
                return;
            }
        }

        if (!CanAllSpawnsReachBase(mover, previousCells))
        {
            Debug.Log("⛔ Bu tetris yerleştirilirse bir veya daha fazla spawn base'e ulaşamaz! Lock iptal.");
            StartCoroutine(FlashRed());
            return;
        }

        locked = true;
        UIManager.instance.OnTetrisLocked();
        SetColor(ownedMaterial);
        SetLayer(gameObject, 0);

        if (transform.childCount > 1)
            transform.GetChild(1).gameObject.SetActive(false);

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
    public void RotateTetris()
    {
        if (locked || rotating) return;

        currentAngle += 90f;
        if (currentAngle >= 360f) currentAngle -= 360f;

        targetRotation = Quaternion.Euler(0, currentAngle, 0);
        rotating = true;
    }

    public void DemolishTetris()
    {
        if (locked)
        {
            Debug.Log("❌ Lock edilmiş tetrisler demolish edilemez!");
            return;
        }

        // ✅ Kartı geri aktif et
        if (linkedCard != null)
        {
            linkedCard.button.interactable = true;
            linkedCard.button.gameObject.SetActive(true);
            Debug.Log($"♻️ Kart tekrar aktif edildi! (Tetris ID: {tetrisID})");
            linkedCard = null;
        }
        else if (UIManager.instance != null)
        {
            // Fallback: linkedCard yoksa manuel aktif et
            UIManager.instance.ReactivateCard(tetrisID);
        }

        // ✅ BlockController'dan temizle
        if (BlockController.instance != null && BlockController.instance.CurrentBlock == gameObject)
        {
            BlockController.instance.currentBlock = null;
        }

        // ✅ ShaderGridMovement'dan temizle
        if (ShaderGridMovement.instance != null && ShaderGridMovement.instance.activeTetris == this)
        {
            ShaderGridMovement.instance.activeTetris = null;
        }

        // 🆕 Path'leri yeniden hesapla - tetris kaldırıldığı için line'lar eski haline dönsün
        if (PathManager.instance != null)
        {
            PathManager.instance.RecalculateAllPaths();
        }
         UIManager.instance.LowerCard(UIManager.instance.lastSelectedIcon);

        Debug.Log($"🗑️ Tetris (ID: {tetrisID}) demolish edildi ve path'ler güncellendi!");

        // ✅ Objeyi yok et
        Destroy(gameObject);
    }
    private bool CanAllSpawnsReachBase(ShaderGridMovement mover, List<Vector2Int> cellsToBlock)
    {
        bool[,] tempGrid = new bool[mover.gridWidth, mover.gridHeight];
        System.Array.Copy(mover.occupied, tempGrid, mover.occupied.Length);

        foreach (var cell in cellsToBlock)
        {
            tempGrid[cell.x, cell.y] = true;
        }

        PathManager pm = PathManager.instance;
        if (pm == null || pm.spawns == null || pm.spawns.Count == 0)
        {
            Debug.LogWarning("PathManager veya spawn'lar bulunamadı!");
            return true;
        }

        foreach (var spawn in pm.spawns)
        {
            var path = GridPathfinding.FindPath(tempGrid, spawn.cell, pm.goalCell, null);

            if (path == null || path.Count == 0)
            {
                Debug.Log($"⚠️ Spawn {spawn.sphere.name} base'e ulaşamıyor!");
                return false;
            }
        }

        return true;
    }


    private IEnumerator FlashRed()
    {
        GetComponent<Animator>().SetTrigger("cantplace");
        int blinkCount = 2;
        float totalDuration = .3f;
        float singleBlinkTime = totalDuration / (blinkCount * 2f);

        for (int b = 0; b < blinkCount; b++)
        {
            SetColor(dragMaterial);
            yield return new WaitForSeconds(singleBlinkTime);
            SetColor(cantPlaceMaterial);
            yield return new WaitForSeconds(singleBlinkTime);
        }

    }

    void SetColor(Material mat)
    {
        Transform cubesParent = transform.GetChild(0);
        foreach (Transform cube in cubesParent)
            cube.GetChild(0).GetComponent<MeshRenderer>().material = mat;
    }

    void SetLayer(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayer(child.gameObject, layer);
    }
}