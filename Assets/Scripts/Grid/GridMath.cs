using UnityEngine;


public static class GridMath
{
    public static void ClampToGrid(TetrisObject t, ref int x, ref int y, int width, int height, float cellSize)
    {
        int minX = int.MaxValue;
        int maxX = int.MinValue;
        int minY = int.MaxValue;
        int maxY = int.MinValue;


        foreach (Transform cube in t.transform.GetChild(0))
        {
            int ox = Mathf.RoundToInt(cube.localPosition.x / cellSize);
            int oy = Mathf.RoundToInt(cube.localPosition.z / cellSize);


            minX = Mathf.Min(minX, ox);
            maxX = Mathf.Max(maxX, ox);
            minY = Mathf.Min(minY, oy);
            maxY = Mathf.Max(maxY, oy);
        }


        x = Mathf.Clamp(x, -minX, width - 1 - maxX);
        y = Mathf.Clamp(y, -minY, height - 1 - maxY);
    }
}