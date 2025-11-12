using UnityEngine;

public class BlockController : MonoBehaviour
{
    public static BlockController instance;
    public GridSystem gridSystem;
    public GameObject tetrisObjectPrefab;

    private GameObject currentBlock;

    void Awake()
    {
        instance = this;
    }

    public void SpawnBlockAtCenter()
    {
        if (gridSystem == null || tetrisObjectPrefab == null)
        {
            return;
        }
        int centerX = gridSystem.width / 2;
        int centerY = gridSystem.height / 2;

        Vector3 spawnPos = gridSystem.GetWorldPosition(centerX, centerY);
        spawnPos.y = 1f;

        // Eğer daha önce bir blok varsa önce onu sil
        if (currentBlock != null) Destroy(currentBlock);

        currentBlock = Instantiate(tetrisObjectPrefab, spawnPos, Quaternion.identity);
        currentBlock.name = "ActiveBlock";
        var tetris = currentBlock.GetComponent<TetrisObject>();
        if (tetris != null)
            tetris.gridSystem = gridSystem;
    }
}
