using UnityEngine;

public class TurretController : MonoBehaviour
{
    public static TurretController instance;
    public GameObject currentTurret;
    public Transform turretSpawnPoint;

    void Awake()
    {
        instance = this;
    }

    public void SpawnTurret(GameObject prefab)
    {
        // 🔥 Eğer sahnede tetris varsa onu da sil
        if (BlockController.instance != null && BlockController.instance.CurrentBlock != null)
        {
            TetrisObject tetris = BlockController.instance.CurrentBlock.GetComponent<TetrisObject>();
            if (tetris != null && !tetris.locked)
            {
                int id = tetris.tetrisID;          // Hangi kart olduğunu al
                Destroy(BlockController.instance.CurrentBlock);
                UIManager.instance.ReactivateCard(id);   // UI kartını tekrar aktif et
            }
        }

        // Eğer mevcut bir turret varsa ve locked değilse, onu sil
        if (currentTurret != null)
        {
            TurretObject lastTurret = currentTurret.GetComponent<TurretObject>();
            if (lastTurret != null && !lastTurret.locked)
                Destroy(currentTurret);
        }

        // Yeni turret oluştur
        Vector3 spawnPos = turretSpawnPoint != null ? turretSpawnPoint.position : Vector3.zero;
        currentTurret = Instantiate(prefab, spawnPos, Quaternion.Euler(0,-90,0));

        TurretObject turretObj = currentTurret.GetComponent<TurretObject>();

        // ShaderGridMovement'e active turret olarak ata
        if (ShaderGridMovement.instance != null)
        {
            ShaderGridMovement.instance.SetActiveTurret(turretObj);
        }
    }

    public void SpawnTurretAtMouse(GameObject prefab)
    {
        // Sahnede kilitlenmemiş tetris varsa sil
        if (BlockController.instance != null && BlockController.instance.CurrentBlock != null)
        {
            TetrisObject tetris = BlockController.instance.CurrentBlock.GetComponent<TetrisObject>();
            if (tetris != null && !tetris.locked)
            {
                int id = tetris.tetrisID;
                Destroy(BlockController.instance.CurrentBlock);
                UIManager.instance.ReactivateCard(id);
            }
        }

        // Sahnede kilitlenmemiş turret varsa sil
        if (currentTurret != null)
        {
            TurretObject lastTurret = currentTurret.GetComponent<TurretObject>();
            if (lastTurret != null && !lastTurret.locked)
                Destroy(currentTurret);
        }

        // Mouse pozisyonunu grid'e snap'le
        Camera cam = ShaderGridMovement.instance.mainCamera;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, Vector3.zero);

        Vector3 spawnPos = turretSpawnPoint != null ? turretSpawnPoint.position : Vector3.zero;
        if (plane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            float cellSize = ShaderGridMovement.instance.cellSize;
            int x = Mathf.RoundToInt(hitPoint.x / cellSize);
            int y = Mathf.RoundToInt(hitPoint.z / cellSize);
            TurretObject prefabTurret = prefab.GetComponent<TurretObject>();
            float heightOffset = prefabTurret != null ? prefabTurret.heightOffset : 0.5f;
            spawnPos = new Vector3(x * cellSize, heightOffset, y * cellSize);
        }

        currentTurret = Instantiate(prefab, spawnPos, Quaternion.Euler(0, -90, 0));
        TurretObject turretObj = currentTurret.GetComponent<TurretObject>();

        if (ShaderGridMovement.instance != null)
        {
            ShaderGridMovement.instance.SetActiveTurret(turretObj);
            ShaderGridMovement.instance.ForceStartDrag();
        }
    }

    public void ClearActiveTurret()
    {
        currentTurret = null;
        
        if (ShaderGridMovement.instance != null)
        {
            ShaderGridMovement.instance.SetActiveTurret(null);
        }
    }

    public GameObject CurrentTurret => currentTurret;
}