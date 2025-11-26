using UnityEngine;
using UnityEngine.EventSystems;

public class CamController : MonoBehaviour
{
    public static CamController instance;
    public float dragSpeed = 0.25f;
    
    [Header("Zoom Settings")]
    public float zoomSpeed = 2f;
    public float minSize = 3f;
    public float maxSize = 15f;
    
    private Camera cam;
    private bool isDragging = false;
    public bool canMove = true;
    [HideInInspector] public Vector3 lastMousePos;
    [HideInInspector] public Vector3 delta;
    
    void Awake()
    {
        instance = this;
        cam = GetComponent<Camera>();
    }
    
    void Update()
    {
        HandleDrag();
        HandleZoom();
    }
    
    void HandleDrag()
    {
        if (!canMove) return;

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            
            isDragging = true;
            lastMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            canMove = true;
        }

        if (isDragging)
        {
            delta = Input.mousePosition - lastMousePos;

            Vector3 camRight = transform.right;
            Vector3 camForward = transform.forward;

            camRight.y = 0;
            camForward.y = 0;

            camRight.Normalize();
            camForward.Normalize();

            Vector3 move = (-delta.x * camRight + -delta.y * camForward) * dragSpeed;

            transform.position += move;

            lastMousePos = Input.mousePosition;
        }
    }
    
    void HandleZoom()
    {
        if (cam == null) return;
        //Mobile çıkmadan değiştir
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        
        if (Mathf.Abs(scrollInput) > 0.01f)
        {
            cam.orthographicSize -= scrollInput * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minSize, maxSize);
        }
    }
}