using UnityEngine;

public class Grid : MonoBehaviour
{
    [HideInInspector] public int x;
    [HideInInspector] public int y;
    [HideInInspector] public GridSystem gridSystem;
    public bool occupied;
    public bool isObstacle = false;
    private Renderer rend;
    private Color baseColor;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        if (rend != null)
            baseColor = rend.material.color;
    }

    public void SetOccupied(bool state)
    {
        occupied = state;
    }

    // 🔹 Hücreyi parlat
    public void Highlight(Material material)
    {
        if (rend != null)
            rend.material = material;
    }

    // 🔹 Normal hale getir
    public void ResetHighlight()
    {
        if (rend != null)
            rend.material.color = baseColor;
    }

    public void SetAsObstacle()
    {
        isObstacle = true;
        occupied = true;
    }
}
