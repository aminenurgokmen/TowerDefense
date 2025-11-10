using UnityEngine;

public class BlockDragHandler : MonoBehaviour
{
    public GridSystem gridSystem;
    public Camera mainCamera;
    private bool isDragging = false;

    private TetrisObject activeTetris;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void Update()
    {
        var activeObj = GameObject.Find("ActiveBlock");
        if (activeObj == null) return;

        // Her frame’de referansı güncelle
        activeTetris = activeObj.GetComponent<TetrisObject>();
        if (activeTetris == null) return;


        HandleDragInput();
    }

    void HandleDragInput()
    {
        Vector3 pointerPos = Input.mousePosition;
        Ray ray = mainCamera.ScreenPointToRay(pointerPos);

        if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                Transform root = hit.collider.transform.root;
                if (root.name == "ActiveBlock")
                {
                    isDragging = true;
                     activeTetris.PlaceOnGrid(); // önceki occupied hücreleri resetleyecek
            activeTetris.PlaceOnGrid(); // bir kez daha çağırarak temizliği garantile
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (isDragging && activeTetris != null)
                activeTetris.PlaceOnGrid();
            isDragging = false;
        }
        if (isDragging && Physics.Raycast(ray, out RaycastHit dragHit, 100f))
        {
            int x = Mathf.RoundToInt(dragHit.point.x / gridSystem.cellSize);
            int y = Mathf.RoundToInt(dragHit.point.z / gridSystem.cellSize);

            if (gridSystem.IsInsideGrid(x, y))
            {
                Vector3 snappedPos = gridSystem.GetWorldPosition(x, y);
                snappedPos.y = 0.5f;
                activeTetris.OnMove(snappedPos);
            }
        }
    }
}
