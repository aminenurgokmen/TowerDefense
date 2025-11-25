using UnityEngine;
public class BlockController : MonoBehaviour
{
    public static BlockController instance;
    public GameObject currentBlock;
    public Transform tetrisSpawnPoint;

    private void Awake()
    {
        instance = this;
    }

    public void SpawnSpecificBlock(GameObject prefab)
    {
        // 🔥 Eğer sahnede turret varsa onu da sil
        if (TurretController.instance != null && TurretController.instance.CurrentTurret != null)
        {
            TurretObject turret = TurretController.instance.CurrentTurret.GetComponent<TurretObject>();
            if (turret != null && !turret.locked)
            {
                Destroy(TurretController.instance.CurrentTurret);
                TurretController.instance.ClearActiveTurret();
            }
        }

        if (currentBlock != null)
        {
            TetrisObject last = currentBlock.GetComponent<TetrisObject>();
            if (!last.locked)
                Destroy(currentBlock);
        }

        Vector3 spawnPos = tetrisSpawnPoint != null ? tetrisSpawnPoint.position : Vector3.zero;
        currentBlock = Instantiate(prefab, spawnPos, Quaternion.identity);

        TetrisObject tetris = currentBlock.GetComponent<TetrisObject>();

        if (ShaderGridMovement.instance != null)
            ShaderGridMovement.instance.SetActiveTetris(tetris);
    }

    public GameObject CurrentBlock => currentBlock;
}