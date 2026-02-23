using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class CamController : MonoBehaviour
{
    public static CamController instance;
    public float _dragSpeed = 1f;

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
    
    // ShaderGridMovement.cs gibi diğer scriptlerin okuduğu delta değişkeni geri eklendi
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
        if (!canMove) 
        {
            delta = Vector3.zero; // Hareket yoksa delta'yı sıfırla
            return;
        }

        delta = Vector3.zero; // Her frame başında sıfırla, sürükleme varsa aşağıda dolacak

        // --- MOBİL DOKUNMATİK SÜRÜKLEME ---
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            
            // UI üzerine dokunulursa hareketi engelle
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId)) 
                return;

            if (touch.phase == TouchPhase.Moved)
            {
                // Mobildeki kayma miktarını delta'ya ata
                delta = new Vector3(touch.deltaPosition.x, touch.deltaPosition.y, 0f);
                MoveCamera(-delta.x, -delta.y, _dragSpeed * 0.5f);
            }
        }
        // --- PC FARE SÜRÜKLEME ---
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                // UI üzerine tıklanırsa hareketi engelle
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) 
                    return;
                
                isDragging = true;
                lastMousePos = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0)) isDragging = false;

            if (isDragging && Input.GetMouseButton(0))
            {
                // Farenin kayma miktarını delta'ya ata
                delta = Input.mousePosition - lastMousePos;
                MoveCamera(-delta.x, -delta.y, _dragSpeed);
                lastMousePos = Input.mousePosition;
            }
        }
    }

    private void MoveCamera(float deltaX, float deltaZ, float speed)
    {
        Vector3 camRight = transform.right;
        Vector3 camForward = transform.forward;

        // Y eksenini sıfırlayarak kameranın yere girmesini engelliyoruz
        camRight.y = 0; 
        camForward.y = 0;
        camRight.Normalize(); 
        camForward.Normalize();

        Vector3 move = (deltaX * camRight + deltaZ * camForward) * speed * Time.deltaTime;
        Vector3 newPos = transform.position + move;
        
        // Harita sınırları (Clamp)
        newPos.x = Mathf.Clamp(newPos.x, minX, maxX);
        newPos.z = Mathf.Clamp(newPos.z, minZ, maxZ);
        transform.position = newPos;
    }
    
    void HandleZoom()
    {
        if (cam == null) return;

        // --- MOBİL PINCH (ÇİMDİK) ZOOM ---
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
        // --- PC SCROLL ZOOM ---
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

    public void Shake() 
    { 
        if (!isShaking) 
            shakeCoroutine = StartCoroutine(ShakeCoroutine()); 
    }

    // BaseScript.cs'nin aradığı fonksiyon eklendi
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
            
            // Shake sırasında mevcut pozisyonu koruyarak titret
            transform.position = originalPos + new Vector3(x, 0f, z);
            
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPos;
        isShaking = false; 
    }
}
