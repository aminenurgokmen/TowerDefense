using UnityEngine;
using UnityEngine.EventSystems;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private bool useEdgeScrolling = false;
    [SerializeField] private bool useDragPan = false;
    [SerializeField] private Camera cam;
    
    private bool dragPanMoveActive;
    private Vector2 lastMousePosition;
    private Vector2 lastTouchPosition;
    
    private void Update()
    {
        HandleCameraMovement();

        if(useEdgeScrolling)
        {
            HandleCameraMovementEdgeScrolling();
        }

        if(useDragPan)
        {
            HandleCameraMovementDragPan();
        }
        
        HandleCameraRotation();
        HandleCameraZoom();
    }

    private void HandleCameraMovement()
    {
        Vector3 inputDir = new Vector3(0, 0, 0);

        if(Input.GetKey(KeyCode.W)) inputDir.z = +1f;
        if(Input.GetKey(KeyCode.S)) inputDir.z = -1f;
        if(Input.GetKey(KeyCode.A)) inputDir.x = -1f;
        if(Input.GetKey(KeyCode.D)) inputDir.x = +1f;

        Vector3 moveDir = transform.forward * inputDir.z + transform.right * inputDir.x;
        float moveSpeed = 50f;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }

    private void HandleCameraMovementEdgeScrolling()
    {
        Vector3 inputDir = new Vector3(0, 0, 0);

        int edgeScrollSize = 20;

        if(Input.mousePosition.x < edgeScrollSize)
        {
            inputDir.x = -1f;
        }

        if(Input.mousePosition.y < edgeScrollSize)
        {
            inputDir.z = -1f;
        }

        if(Input.mousePosition.x > Screen.width - edgeScrollSize)
        {
            inputDir.x = +1f;
        }

        if(Input.mousePosition.y > Screen.height - edgeScrollSize)
        {
            inputDir.z = +1f;
        }   
        
        Vector3 moveDir = transform.forward * inputDir.z + transform.right * inputDir.x;
        float moveSpeed = 50f;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }

    private void HandleCameraMovementDragPan()
    {
        Vector3 inputDir = new Vector3(0, 0, 0);
        
        if (Input.touchCount == 1) // Tek parmakla sürükleme
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                // ✅ Sadece touch BAŞLARKEN UI kontrolü yap
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                {
                    dragPanMoveActive = false;
                    return;
                }
                
                dragPanMoveActive = true;
                lastTouchPosition = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                dragPanMoveActive = false;
            }

            // ✅ Drag devam ederken UI kontrolü YOK
            if (dragPanMoveActive && touch.phase == TouchPhase.Moved)
            {
                Vector2 touchDelta = touch.position - lastTouchPosition;

                float dragPanSpeed = 0.1f; // Mobil için daha düşük hız
                inputDir.x = touchDelta.x * dragPanSpeed;
                inputDir.z = touchDelta.y * dragPanSpeed;

                lastTouchPosition = touch.position;
            }
        }

        Vector3 moveDir = transform.forward * inputDir.z + transform.right * inputDir.x;
        float moveSpeed = 50f;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }

    private void HandleCameraRotation()
    {
        float rotateDir = 0f;

        if (Input.touchCount == 2) // İki parmakla döndürme
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            Vector2 prevDir = (touch0.position - touch0.deltaPosition) - (touch1.position - touch1.deltaPosition);
            Vector2 currDir = touch0.position - touch1.position;

            float angle = Vector2.SignedAngle(prevDir, currDir);
            rotateDir = angle;
        }

        float rotateSpeed = 0.5f;
        transform.eulerAngles += new Vector3(0, rotateDir * rotateSpeed, 0); // Mobile Input
    }

    private void HandleCameraZoom()
    {
        if (Input.touchCount == 2) // İki parmakla yakınlaştırma/uzaklaştırma
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            Vector2 touch0PrevPos = touch0.position - touch0.deltaPosition;
            Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;

            float prevTouchDeltaMag = (touch0PrevPos - touch1PrevPos).magnitude;
            float touchDeltaMag = (touch0.position - touch1.position).magnitude;

            float zoomAmount = prevTouchDeltaMag - touchDeltaMag;

            if (Mathf.Abs(zoomAmount) > 0.01f)
            {
                cam.fieldOfView += zoomAmount * 0.1f; // Mobil için daha düşük zoom hızı
                cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, 20f, 80f); // Minimum ve maksimum FOV
            }
        }
    }
}