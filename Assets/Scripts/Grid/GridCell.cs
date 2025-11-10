using UnityEngine;

public class GridCellData
{
    public int x;
    public int y;
    public bool isOccupied;

    public GridCellData(int x, int y)
    {
        this.x = x;
        this.y = y;
        isOccupied = false;
    }
}
