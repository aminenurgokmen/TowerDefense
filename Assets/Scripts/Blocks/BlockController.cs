using UnityEngine;

public class BlockController : MonoBehaviour
{
    public static BlockController instance;
    public GameObject currentBlock;

    private void Awake()
    {
        instance = this;
    }

    public void SpawnSpecificBlockByID(int id)
    {
        GameObject prefab = GameManager.instance.GetTetrisPrefabByID(id);

        if (prefab == null)
            return;

        // Eğer turret varsa ve kilitli değilse sil
        if (TurretController.instance != null && TurretController.instance.CurrentTurret != null)
        {
            TurretObject turret = TurretController.instance.CurrentTurret.GetComponent<TurretObject>();
            if (turret != null && !turret.locked)
            {
                Destroy(TurretController.instance.CurrentTurret);
                TurretController.instance.ClearActiveTurret();
            }
        }

        // Eğer eski block varsa ve kilitli değilse sil
        if (currentBlock != null)
        {
            TetrisObject last = currentBlock.GetComponent<TetrisObject>();
            if (!last.locked)
                Destroy(currentBlock);
        }

        // 🔥 Mouse altındaki grid pozisyonunu hesapla
        Camera cam = ShaderGridMovement.instance.mainCamera;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, Vector3.zero);

        if (!plane.Raycast(ray, out float enter))
            return;

        Vector3 hitPoint = ray.GetPoint(enter);

        float cellSize = ShaderGridMovement.instance.cellSize;

        int x = Mathf.RoundToInt(hitPoint.x / cellSize);
        int y = Mathf.RoundToInt(hitPoint.z / cellSize);

        Vector3 spawnPos = new Vector3(
            x * cellSize,
            0f,
            y * cellSize
        );

        currentBlock = Instantiate(prefab, spawnPos, Quaternion.identity);

        TetrisObject tetris = currentBlock.GetComponent<TetrisObject>();
        tetris.tetrisID = id; // 🔥 ID set et

        if (ShaderGridMovement.instance != null)
        {
            ShaderGridMovement.instance.SetActiveTetris(tetris);
            ShaderGridMovement.instance.ForceStartDrag();
        }
    }

    public GameObject CurrentBlock => currentBlock;
}