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
    [HideInInspector] public Vector3 delta;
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

            Vector3 newPos = transform.position + move;
            newPos.x = Mathf.Clamp(newPos.x, minX, maxX);
            newPos.z = Mathf.Clamp(newPos.z, minZ, maxZ);
            transform.position = newPos;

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

    public void Shake()
    {
        if (!isShaking)
            shakeCoroutine = StartCoroutine(ShakeCoroutine());
    }

    public void StopShake()
    {
        if (isShaking && shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
            isShaking = false;
        }
    }

    private IEnumerator ShakeCoroutine()
    {
        isShaking = true;
        Vector3 originalPos = transform.position;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float z = Random.Range(-1f, 1f) * shakeMagnitude;
            transform.position = originalPos + new Vector3(x, 0f, z);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPos;
        isShaking = false;
    }
}