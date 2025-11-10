using UnityEngine;

public class BlockDragHandler : MonoBehaviour
{
    [Header("Bağımlılıklar")]
    public GridSystem gridSystem;
    public Camera mainCamera;

    private GameObject activeBlock;
    private bool isDragging = false;
    private Vector2Int currentCell = new Vector2Int(-1, -1);

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void Update()
    {
        activeBlock = GameObject.Find("ActiveBlock");
        if (activeBlock == null) return;

        

        HandleDragInput();
    }

    void HandleDragInput()
    {
        // Mouse veya dokunma konumunu al
        Vector3 pointerPos = Input.mousePosition;
        Ray ray = mainCamera.ScreenPointToRay(pointerPos);

        if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                Transform root = hit.collider.transform.root;
                if (root.name == "ActiveBlock")
                    isDragging = true;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging && Physics.Raycast(ray, out RaycastHit dragHit, 100f))
        {
            // Griddeki noktayı hesapla
            Vector3 worldPos = dragHit.point;
            int x = Mathf.RoundToInt(worldPos.x / gridSystem.cellSize);
            int y = Mathf.RoundToInt(worldPos.z / gridSystem.cellSize);

            if (gridSystem.IsInsideGrid(x, y))
            {
                if (currentCell.x != x || currentCell.y != y)
                {
                    if (currentCell.x >= 0 && currentCell.y >= 0)
                        gridSystem.SetCellOccupied(currentCell.x, currentCell.y, false);

                    gridSystem.SetCellOccupied(x, y, true);
                    currentCell = new Vector2Int(x, y);
                }

                Vector3 snappedPos = gridSystem.GetWorldPosition(x, y);
                snappedPos.y = 0.5f;
                activeBlock.transform.position = snappedPos;
            }
        }
    }
}
