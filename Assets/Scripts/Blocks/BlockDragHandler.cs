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
    void FixedUpdate()
    {
       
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
            if (Physics.Raycast(ray, out RaycastHit hit, 200f, 1 << 6))
            {

                isDragging = true;
                //    activeTetris.PlaceOnGrid();
                //activeTetris.selectEffect.SetActive(true);
                // activeTetris.circle.SetVector("_ActorPosition", new Vector3(activeTetris.transform.position.x, 0f, activeTetris.transform.position.z));
               


            }
        }
   //  if (Input.GetMouseButton(0))
   //  {
   //      if (Physics.Raycast(ray, out RaycastHit hit, 200f, 1 << 6))
   //      {

   //          isDragging = true;
   //          //    activeTetris.PlaceOnGrid();
   //          //activeTetris.selectEffect.SetActive(true);

   //      }
   //  }

        // Mouse bırakıldı
        if (Input.GetMouseButtonUp(0))
        {
            //  if (isDragging && activeTetris != null)
            //  {
            //      activeTetris.PlaceOnGrid();
            //  }
            isDragging = false;
            // activeTetris.selectEffect.SetActive(false);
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

                // Tüm child küplerin sınırlarını hesapla (sadece gerçek küpler Child(0)'da)
                Transform cubesParent = activeTetris.transform.GetChild(0);

                int minX = int.MaxValue, maxX = int.MinValue;
                int minY = int.MaxValue, maxY = int.MinValue;

                foreach (Transform cube in cubesParent)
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
                targetPosition.y = 1f;

                // Smooth hareket
                activeTetris.transform.position = Vector3.Lerp(
                    activeTetris.transform.position,
                    targetPosition,
                    Time.fixedDeltaTime * 25f
                );
                 GameManager.instance.selectEffectMaterial.SetVector("_ActorPosition", new Vector3(activeTetris.transform.position.x, 0f, activeTetris.transform.position.z));
                //activeTetris.selectEffect.SetActive(true);
            }
            else
            {
                //  activeTetris.selectEffect.SetActive(false);
            }
        }
    }
}

