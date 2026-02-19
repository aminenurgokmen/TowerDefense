using UnityEngine;
using System.Collections.Generic;

public class TurretObject : MonoBehaviour
{
    public float heightOffset = 0.5f;
    public bool locked = false;
    public Material ghostMaterial;
    private LineRenderer rangeIndicator;
    private Turrets turretScript;
    public int turretID;
    public int cost;
    
    // ✅ Her renderer'ın orijinal material'ını sakla
    private Dictionary<Renderer, Material> originalMaterials = new Dictionary<Renderer, Material>();

    void Start()
    {
        // ✅ Önce orijinal material'ları kaydet
        SaveOriginalMaterials();
        
        // Sonra ghost material'a çevir
        SetColor(ghostMaterial);
        SetLayer(gameObject, 6); // Drag için Layer 6
        
        // Range indicator'ı al veya oluştur
        turretScript = GetComponent<Turrets>();
        if (turretScript != null && turretScript.rangeIndicator != null)
        {
            rangeIndicator = turretScript.rangeIndicator;
            rangeIndicator.enabled = true; // Başlangıçta göster
        }
    }
    
    // ✅ Tüm renderer'ların orijinal material'larını kaydet
    void SaveOriginalMaterials()
    {
        originalMaterials.Clear();
        
        // Kendi renderer'ı
        var rend = GetComponent<Renderer>();
        if (rend != null)
            originalMaterials[rend] = rend.material;
        
        // Child renderer'lar
        foreach (Transform child in transform)
        {
            var childRend = child.GetComponent<Renderer>();
            if (childRend != null)
                originalMaterials[childRend] = childRend.material;
        }
    }
    
    // ✅ Orijinal material'lara geri dön
    void RestoreOriginalMaterials()
    {
        foreach (var kvp in originalMaterials)
        {
            if (kvp.Key != null) // Renderer hala varsa
            {
                kvp.Key.material = kvp.Value; // Orijinal material'ı geri yükle
            }
        }
    }

    void Update()
    {
        // A tuşu ile place
        if (Input.GetKeyDown(KeyCode.A) && !locked)
        {
            LockOnGrid();
        }

        // D tuşu ile demolish (sadece lock edilmemişse)
        if (Input.GetKeyDown(KeyCode.D) && !locked)
        {
            DemolishTurret();
        }
    }

    public void DemolishTurret()
    {
        if (locked)
        {
            Debug.Log("❌ Lock edilmiş turretler demolish edilemez!");
            return;
        }

        // Kartı geri aktif et
        if (UIManager.instance != null)
        {
            UIManager.instance.ReactivateTurretCard(turretID);
        }

        // TurretController'dan temizle
        if (TurretController.instance != null && TurretController.instance.currentTurret == gameObject)
        {
            TurretController.instance.ClearActiveTurret();
        }

        // ShaderGridMovement'dan temizle
        if (ShaderGridMovement.instance != null)
        {
            ShaderGridMovement.instance.SetActiveTurret(null);
        }

        // Kamera hareketini aktif et
        if (CamController.instance != null)
        {
            CamController.instance.canMove = true;
        }

        Debug.Log($"🗑️ Turret (ID: {turretID}) demolish edildi!");

        // Objeyi yok et
        Destroy(gameObject);
    }

    public void LockOnGrid()
    {
        if (MoneyManager.instance.money <= 0 || MoneyManager.instance.money < cost) return;
        if (locked) return;

        ShaderGridMovement mover = ShaderGridMovement.instance;
        float cellSize = mover.cellSize;

        // Pozisyonu snap et
        Vector3 p = transform.position;
        int x = Mathf.RoundToInt(p.x / cellSize);
        int y = Mathf.RoundToInt(p.z / cellSize);

        // Grid sınırları kontrolü
        if (x < 0 || y < 0 || x >= mover.gridWidth || y >= mover.gridHeight)
        {
            Debug.Log("❌ Taret grid dışında! Lock iptal.");
            return;
        }

        // ✅ SADECE occupied olan yerlere (tetris bloklarına) yerleştirilebilir
        if (!mover.occupied[x, y])
        {
            Debug.Log($"❌ {x},{y} boş! Sadece tetris bloklarının üstüne yerleştirebilirsin.");
            return;
        }

        // 🆕 OBSTACLE KONTROLÜ - Eğer bu hücre obstacle tarafından doldurulmuşsa yerleştirme
        if (IsObstacleCell(x, y))
        {
            Debug.Log($"❌ {x},{y} bir obstacle! Sadece lock edilmiş tetris bloklarına yerleştirebilirsin.");
            return;
        }

        // ❌ Zaten taret varsa yerleştirme
        if (mover.hasTurret != null && mover.hasTurret[x, y])
        {
            Debug.Log($"❌ {x},{y} zaten bir taret var!");
            return;
        }

        // ❌ Tetris başına maksimum 2 taret
        TetrisObject ownerTetris = TetrisTracker.instance?.GetTetrisByCell(x, y);
        if (ownerTetris != null && GetTurretCountForTetris(ownerTetris) >= 2)
        {
            Debug.Log($"❌ Bu tetriste zaten 2 taret var! Daha fazla konamaz.");
            return;
        }

        // Y pozisyonunu yükselt (bloğun üstünde durması için)
        Vector3 snapped = new Vector3(x * cellSize, heightOffset, y * cellSize);
        transform.position = snapped;

        // Lock işlemi
        locked = true;
        UIManager.instance.OnTurretLocked();
        
        // ✅ Orijinal material'lara geri dön (visualMaterial yerine)
        RestoreOriginalMaterials();
        
        SetLayer(gameObject, 0);

        // Taret grid'ini güncelle
        if (mover.hasTurret == null)
        {
            mover.hasTurret = new bool[mover.gridWidth, mover.gridHeight];
        }
        mover.hasTurret[x, y] = true;

        // 🆕 2. taret yerleşti mi? Boş bloklarda lockedobj'i aktif et
        if (ownerTetris != null && GetTurretCountForTetris(ownerTetris) >= 2)
        {
            ActivateLockIndicatorsOnEmptyBlocks(ownerTetris);
        }

        Debug.Log($"✅ Taret {x},{y} konumuna yerleştirildi.");
        
        if (transform.childCount > 1)
            transform.GetChild(2).gameObject.SetActive(false);

        // 🆕 Kartı tekrar aktif et
        if (UIManager.instance != null)
        {
            UIManager.instance.ReactivateTurretCard(turretID);
        }

        // Active turret'i temizle
        if (TurretController.instance != null)
        {
            TurretController.instance.ClearActiveTurret();
        }

        if (CamController.instance != null)
        {
            CamController.instance.canMove = true;
        }

        MoneyManager.instance.money -= cost;
        MoneyManager.instance.UpdateUI();
    }

    // 🆕 Tetris üzerindeki taret sayısını say
    private int GetTurretCountForTetris(TetrisObject tetris)
    {
        ShaderGridMovement mover = ShaderGridMovement.instance;
        if (mover == null || mover.hasTurret == null) return 0;

        Transform cubesParent = tetris.transform.GetChild(0);
        float cellSize = mover.cellSize;
        int count = 0;

        foreach (Transform block in cubesParent)
        {
            int bx = Mathf.RoundToInt(block.position.x / cellSize);
            int bz = Mathf.RoundToInt(block.position.z / cellSize);
            if (bx >= 0 && bz >= 0 && bx < mover.gridWidth && bz < mover.gridHeight)
            {
                if (mover.hasTurret[bx, bz])
                    count++;
            }
        }
        return count;
    }

    // 🆕 Taret olmayan bloklarda lockedobj child'ını aktif et
    private void ActivateLockIndicatorsOnEmptyBlocks(TetrisObject tetris)
    {
        ShaderGridMovement mover = ShaderGridMovement.instance;
        if (mover == null || mover.hasTurret == null) return;

        Transform cubesParent = tetris.transform.GetChild(0);
        float cellSize = mover.cellSize;

        foreach (Transform block in cubesParent)
        {
            int bx = Mathf.RoundToInt(block.position.x / cellSize);
            int bz = Mathf.RoundToInt(block.position.z / cellSize);
            if (bx >= 0 && bz >= 0 && bx < mover.gridWidth && bz < mover.gridHeight)
            {
                if (!mover.hasTurret[bx, bz])
                {
                    block.transform.GetChild(0).gameObject.SetActive(true);

                    if (block.TryGetComponent<Collider>(out var col))
                        col.enabled = false;
                }
            }
        }
    }

    // 🆕 Bu hücrenin obstacle tarafından mı yoksa tetris tarafından mı doldurulduğunu kontrol et
    private bool IsObstacleCell(int x, int y)
    {
        ShaderGridMovement mover = ShaderGridMovement.instance;
        
        // Eğer TetrisTracker varsa ondan al (en hızlı)
        if (TetrisTracker.instance != null)
        {
            return !TetrisTracker.instance.IsTetrisCell(x, y);
        }
        
        // Fallback: Manuel kontrol
        float cellSize = mover.cellSize;
        Vector3 worldPos = new Vector3(x * cellSize, 0.5f, y * cellSize);
        
        // Raycast ile kontrol et (FindObjectsOfType'dan çok daha hızlı)
        Collider[] hits = Physics.OverlapBox(worldPos, Vector3.one * cellSize * 0.4f);
        
        foreach (Collider hit in hits)
        {
            TetrisObject tetris = hit.GetComponentInParent<TetrisObject>();
            if (tetris != null && tetris.locked)
            {
                return false; // Bu hücre tetris tarafından doldurulmuş
            }
        }
        
        // Hiçbir locked tetris bu hücreyi doldurmamış ama occupied=true ise, obstacle'dır
        return true;
    }

    void SetColor(Material mat)
    {
        var rend = GetComponent<Renderer>();
        if (rend != null)
            rend.material = mat;

        foreach (Transform child in transform)
        {
            var childRend = child.GetComponent<Renderer>();
            if (childRend != null)
                childRend.material = mat;
        }
    }

    void SetLayer(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayer(child.gameObject, layer);
    }
}