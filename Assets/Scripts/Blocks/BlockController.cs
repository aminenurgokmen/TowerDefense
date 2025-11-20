using UnityEngine;
public class BlockController : MonoBehaviour
{
    public static BlockController instance;
    public GameObject currentBlock;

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

        Vector3 spawnPos = new Vector3(3, 0.5f, 3);
        currentBlock = Instantiate(prefab, spawnPos, Quaternion.identity);

        TetrisObject tetris = currentBlock.GetComponent<TetrisObject>();

        if (ShaderGridMovement.instance != null)
            ShaderGridMovement.instance.SetActiveTetris(tetris);
    }

    public GameObject CurrentBlock => currentBlock;
}