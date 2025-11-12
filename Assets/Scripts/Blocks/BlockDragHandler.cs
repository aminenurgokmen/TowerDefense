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

        if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(ray, out RaycastHit hit, 200f, 1 << 6))
            {
                isDragging = true;

                //Drag anında kaldırılmadan önceki tetris objelerin bulunduğu cell'ler truedan false olur
                activeTetris.ClearPreviousCells();
            }
        }

        //Yerleştirilebilirse place butonu aktif, yerlestirilemezse disabled olcak
        if (Input.GetMouseButtonUp(0))
        {
            if (isDragging && activeTetris != null)
            {
                bool placed = activeTetris.PlaceOnGrid();

                if (!placed)
                {
                    Debug.Log("Geçersiz alan");
                    UIManager.instance.SetPlaceButtonInteractable(false);

                    // activeTetris.transform.position = lastValidPosition;
                }
                else
                {
                    Debug.Log("Geçerli alan");
                    UIManager.instance.SetPlaceButtonInteractable(true);
                }
            }
            isDragging = false;
        }


        // Sürükleme aktif
        if (isDragging && activeTetris != null)
        {
            // Mouse pozisyonunu al
            if (groundPlane.Raycast(ray, out float enter))
            {
                Vector3 hitPoint = ray.GetPoint(enter);

                int x = Mathf.RoundToInt(hitPoint.x / gridSystem.cellSize);
                int y = Mathf.RoundToInt(hitPoint.z / gridSystem.cellSize);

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

                x = Mathf.Clamp(x, -minX, gridSystem.width - 1 - maxX);
                y = Mathf.Clamp(y, -minY, gridSystem.height - 1 - maxY);

                targetPosition = gridSystem.GetWorldPosition(x, y);
                targetPosition.y = 0.5f;

                activeTetris.transform.position = Vector3.Lerp(
                    activeTetris.transform.position,
                    targetPosition,
                    Time.deltaTime * 25f
                );
                bool canPlace = activeTetris.CanPlaceHere();

                // Drag Anında Yerlestirilebiliyorsa ve yerlestirilemiyorsa diye 2 farklı highlight rengi sec(TetrisObjectindeki PlaceOnGrid() fonksiyonundan farkı anlık olarak drag anında güncellenmesidir)
                Material matToUse = canPlace 
                    ? gridSystem.validHighlightMaterial 
                    : gridSystem.invalidHighlightMaterial;

                gridSystem.HighlightRange(x, y, activeTetris.attackRange, matToUse);

                //Drag anında anlık olarak yerleştirilemeyen alana girilince buton disabled olması icin
                if (UIManager.instance != null)
                    UIManager.instance.SetPlaceButtonInteractable(canPlace);
            }
        }
        else
        {
            gridSystem.ClearHighlights();
        }
    }
}