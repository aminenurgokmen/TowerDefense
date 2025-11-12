using UnityEngine;

public class UIManager : MonoBehaviour
{
   public void AddBlock()
    {
        BlockController.instance.SpawnBlockAtCenter();
    }
}
