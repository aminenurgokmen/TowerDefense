using UnityEngine;

public class BlockController : MonoBehaviour
{
    public GridSystem gridSystem;
   public GameObject tetrisObjectPrefab; 

    private GameObject currentBlock;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            SpawnBlockAtCenter();
        }
    }

    void SpawnBlockAtCenter()
    {
        if (gridSystem == null || tetrisObjectPrefab  == null)
        {
            return;
        }
        int centerX = gridSystem.width / 2;
        int centerY = gridSystem.height / 2;

        Vector3 spawnPos = gridSystem.GetWorldPosition(centerX, centerY);
        spawnPos.y = 0.5f;

        // Eğer daha önce bir blok varsa önce onu sil
        if (currentBlock != null) Destroy(currentBlock);

        currentBlock = Instantiate(tetrisObjectPrefab , spawnPos, Quaternion.identity);
        currentBlock.name = "ActiveBlock";
        var tetris = currentBlock.GetComponent<TetrisObject>();
        if (tetris != null)
            tetris.gridSystem = gridSystem;
    }
}
