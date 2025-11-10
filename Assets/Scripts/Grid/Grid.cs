using UnityEngine;

public class Grid : MonoBehaviour
{
    [HideInInspector] public int x;
    [HideInInspector] public int y;
    [HideInInspector] public GridSystem gridSystem;
    public bool occupied; 
    public void SetOccupied(bool state)
    {
        occupied = state;
    }

    private void Update()
    {
        if (gridSystem != null)
            occupied = gridSystem.IsCellOccupied(x, y);
    }
}
