using UnityEngine;

public class BlockController : MonoBehaviour
{
    public static BlockController instance;
    public GridSystem gridSystem;
    private GameObject currentBlock;
    private int currentBlockID = -1;

    void Awake()
    {
        instance = this;
    }

    public void SpawnSpecificBlock(GameObject prefab)
    {
        if (gridSystem == null || prefab == null)
        {
            Debug.LogWarning("Grid veya Prefab eksik!");
            return;
        }

        int centerX = gridSystem.width / 2;
        int centerY = gridSystem.height / 2;

        Vector3 spawnPos = gridSystem.GetWorldPosition(centerX, centerY);
        spawnPos.y = 0.5f;

        //  if (currentBlock != null) Destroy(currentBlock);

        currentBlock = Instantiate(prefab, spawnPos, Quaternion.identity);
        currentBlock.name = "ActiveBlock";

        var tetris = currentBlock.GetComponent<TetrisObject>();
        if (tetris != null)
        {
            tetris.gridSystem = gridSystem;
            currentBlockID = UIManager.instance.GetCurrentSelectedID();
            tetris.tetrisID = currentBlockID; // 👈 Bloğa ID atadık
        }
    }

    public GameObject CurrentBlock => currentBlock;

}
