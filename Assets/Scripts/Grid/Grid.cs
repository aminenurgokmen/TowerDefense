using UnityEngine;

public class Grid : MonoBehaviour
{
    [HideInInspector] public int x;
    [HideInInspector] public int y;
    [HideInInspector] public GridSystem gridSystem;
    public bool occupied;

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
}

