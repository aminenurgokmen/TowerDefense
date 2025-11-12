using UnityEngine;

public class BlockDragHandler : MonoBehaviour
{
    public GridSystem gridSystem;
    public Camera mainCamera;

    private bool isDragging = false;
    private TetrisObject activeTetris;
    private Vector3 targetPosition;
    private Plane groundPlane;
    public Material sMaterial;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        // Y=0 seviyesinde bir zemin düzlemi oluştur
        groundPlane = new Plane(Vector3.up, Vector3.zero);
    }

    void Update()
    {
        var activeObj = BlockController.instance != null ? BlockController.instance.CurrentBlock : null;
        if (activeObj == null)
        {
            isDragging = false;
            return;
        }


        activeTetris = activeObj.GetComponent<TetrisObject>();
        if (activeTetris == null)
        {
            isDragging = false;
            return;
        }

        HandleDrag();
    }

    void HandleDrag()
    {
        if (activeTetris == null)
            return;

        var tetrisScript = activeTetris.GetComponent<TetrisObject>();
        if (tetrisScript != null && tetrisScript.locked)
            return;
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        // Tıklama başladı
        if (Input.GetMouseButtonDown(0))
        {
            // Sadece ActiveBlock'a tıklandığında sürüklemeyi başlat
            if (Physics.Raycast(ray, out RaycastHit hit, 200f))
            {
                Transform root = hit.collider.transform.root;
                if (root.name == "ActiveBlock")
                {
                    isDragging = true;
                    activeTetris.PlaceOnGrid();
                }
            }
        }

        // Mouse bırakıldı
        if (Input.GetMouseButtonUp(0))
        {
            if (isDragging && activeTetris != null)
            {
                activeTetris.PlaceOnGrid();
            }
            isDragging = false;
        }

        // Sürükleme aktif
        if (isDragging && activeTetris != null)
        {
            // Plane intersection kullanarak mouse pozisyonunu al
            if (groundPlane.Raycast(ray, out float enter))
            {
                Vector3 hitPoint = ray.GetPoint(enter);

                // Hit noktasını grid koordinatına çevir
                int x = Mathf.RoundToInt(hitPoint.x / gridSystem.cellSize);
                int y = Mathf.RoundToInt(hitPoint.z / gridSystem.cellSize);

                // Tüm child küplerin sınırlarını hesapla
                int minX = int.MaxValue, maxX = int.MinValue;
                int minY = int.MaxValue, maxY = int.MinValue;

                foreach (Transform cube in activeTetris.transform)
                {
                    Vector3 cubeLocalPos = cube.localPosition;
                    int cubeOffsetX = Mathf.RoundToInt(cubeLocalPos.x / gridSystem.cellSize);
                    int cubeOffsetY = Mathf.RoundToInt(cubeLocalPos.z / gridSystem.cellSize);

                    minX = Mathf.Min(minX, cubeOffsetX);
                    maxX = Mathf.Max(maxX, cubeOffsetX);
                    minY = Mathf.Min(minY, cubeOffsetY);
                    maxY = Mathf.Max(maxY, cubeOffsetY);
                }

                // Parent pozisyonunu clamp et (tüm child'lar içerde kalsın)
                x = Mathf.Clamp(x, -minX, gridSystem.width - 1 - maxX);
                y = Mathf.Clamp(y, -minY, gridSystem.height - 1 - maxY);

                // Target pozisyonu hesapla
                targetPosition = gridSystem.GetWorldPosition(x, y);
                targetPosition.y = 0.5f;

                // Smooth hareket
                activeTetris.transform.position = Vector3.Lerp(
                    activeTetris.transform.position,
                    targetPosition,
                    Time.deltaTime * 25f
                );
                gridSystem.HighlightRange(x, y, activeTetris.attackRange, sMaterial);
            }
        }
        else
        {
            // Mouse bırakıldığında tüm highlight'ı temizle
            gridSystem.ClearHighlights();
        }
    }
}