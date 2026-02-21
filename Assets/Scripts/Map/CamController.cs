using System.Collections;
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

    [Header("Boundary Settings")]
    public float minX = 7f;
    public float maxX = 20f;
    public float minZ = 7f;
    public float maxZ = 20f;

    [Header("Shake Settings")]
    public float shakeDuration = 0.2f;
    private float shakeMagnitude = 0.05f;

    private Camera cam;
    private bool isDragging = false;
    public bool canMove = true;
    [HideInInspector] public Vector3 lastMousePos;
    private bool isShaking = false;
    private Coroutine shakeCoroutine;
    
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

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId)) return;

            if (touch.phase == TouchPhase.Moved)
            {
                MoveCamera(-touch.deltaPosition.x, -touch.deltaPosition.y, dragSpeed * 0.5f);
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
                isDragging = true;
                lastMousePos = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0)) isDragging = false;

            if (isDragging && Input.GetMouseButton(0))
            {
                Vector3 delta = Input.mousePosition - lastMousePos;
                MoveCamera(-delta.x, -delta.y, dragSpeed);
                lastMousePos = Input.mousePosition;
            }
        }
    }

    private void MoveCamera(float deltaX, float deltaZ, float speed)
    {
        Vector3 camRight = transform.right;
        Vector3 camForward = transform.forward;
        camRight.y = 0; camForward.y = 0;
        camRight.Normalize(); camForward.Normalize();

        Vector3 move = (deltaX * camRight + deltaZ * camForward) * speed * Time.deltaTime;
        Vector3 newPos = transform.position + move;
        
        newPos.x = Mathf.Clamp(newPos.x, minX, maxX);
        newPos.z = Mathf.Clamp(newPos.z, minZ, maxZ);
        transform.position = newPos;
    }
    
    void HandleZoom()
    {
        if (cam == null) return;

        if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);
            Vector2 t0Prev = t0.position - t0.deltaPosition;
            Vector2 t1Prev = t1.position - t1.deltaPosition;
            float prevMag = (t0Prev - t1Prev).magnitude;
            float currMag = (t0.position - t1.position).magnitude;
            float zoomDiff = prevMag - currMag;

            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize + zoomDiff * 0.01f * zoomSpeed, minSize, maxSize);
        }
        else
        {
            float scrollInput = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scrollInput) > 0.01f)
            {
                cam.orthographicSize -= scrollInput * zoomSpeed;
                cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minSize, maxSize);
            }
        }
    }
    public void Shake() { if (!isShaking) shakeCoroutine = StartCoroutine(ShakeCoroutine()); }
    private IEnumerator ShakeCoroutine() {isShaking = true; yield return null; isShaking = false; }
}