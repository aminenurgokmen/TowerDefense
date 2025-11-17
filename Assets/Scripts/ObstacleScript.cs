using UnityEngine;

public class ObstacleScript : MonoBehaviour
{
    void Start()
    {
        RegisterToGrid();
    }

    public void RegisterToGrid()
    {
        ShaderGridMovement mover = ShaderGridMovement.instance;
        float cellSize = mover.cellSize;
        int width = mover.gridWidth;
        int height = mover.gridHeight;

        Transform cubesParent = transform.GetChild(0);

        foreach (Transform cube in cubesParent)
        {
            Vector3 wp = cube.position;
            int x = Mathf.RoundToInt(wp.x / cellSize);
            int y = Mathf.RoundToInt(wp.z / cellSize);

            if (x >= 0 && x < width && y >= 0 && y < height)
            {
                mover.occupied[x, y] = true;
            //    Debug.Log($"🟫 Obstacle filled cell: ({x}, {y})");
            }
            else
            {
                Debug.LogWarning("Obstacle grid dışına taşmış!");
            }
        }
    }
}
