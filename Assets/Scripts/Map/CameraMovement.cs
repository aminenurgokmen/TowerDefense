using UnityEngine;
using UnityEngine.EventSystems;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private bool useEdgeScrolling = false;
    [SerializeField] private bool useDragPan = true;
    [SerializeField] private Camera cam;
    
    private bool dragPanMoveActive;
    private Vector2 lastInputPosition;
    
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

        MoveCameraPlane(inputDir, 50f);
    }

    private void HandleCameraMovementEdgeScrolling()
    {
        Vector3 inputDir = new Vector3(0, 0, 0);
        int edgeScrollSize = 20;

        if(Input.mousePosition.x < edgeScrollSize) inputDir.x = -1f;
        if(Input.mousePosition.y < edgeScrollSize) inputDir.z = -1f;
        if(Input.mousePosition.x > Screen.width - edgeScrollSize) inputDir.x = +1f;
        if(Input.mousePosition.y > Screen.height - edgeScrollSize) inputDir.z = +1f;   
        
        MoveCameraPlane(inputDir, 50f);
    }

    private void HandleCameraMovementDragPan()
    {
        Vector3 inputDir = new Vector3(0, 0, 0);
        
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                {
                    dragPanMoveActive = false;
                    return;
                }
                
                dragPanMoveActive = true;
                lastInputPosition = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                dragPanMoveActive = false;
            }

            if (dragPanMoveActive && touch.phase == TouchPhase.Moved)
            {
                Vector2 touchDelta = touch.position - lastInputPosition;
                inputDir.x = -touchDelta.x * 0.1f;
                inputDir.z = -touchDelta.y * 0.1f;
                lastInputPosition = touch.position;
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    dragPanMoveActive = false;
                    return;
                }
                
                dragPanMoveActive = true;
                lastInputPosition = Input.mousePosition;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                dragPanMoveActive = false;
            }

            if (dragPanMoveActive && Input.GetMouseButton(0))
            {
                Vector2 mouseDelta = (Vector2)Input.mousePosition - lastInputPosition;
                inputDir.x = -mouseDelta.x * 0.1f;
                inputDir.z = -mouseDelta.y * 0.1f;
                lastInputPosition = Input.mousePosition;
            }
        }

        if (inputDir != Vector3.zero)
        {
            MoveCameraPlane(inputDir, 50f);
        }
    }

    private void MoveCameraPlane(Vector3 inputDir, float moveSpeed)
    {
        Vector3 camForward = transform.forward;
        Vector3 camRight = transform.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * inputDir.z + camRight * inputDir.x;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }

    private void HandleCameraRotation()
    {
        float rotateDir = 0f;

        if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            Vector2 prevDir = (touch0.position - touch0.deltaPosition) - (touch1.position - touch1.deltaPosition);
            Vector2 currDir = touch0.position - touch1.position;

            rotateDir = Vector2.SignedAngle(prevDir, currDir);
        }

        if (Mathf.Abs(rotateDir) > 0.01f)
        {
            float rotateSpeed = 0.5f;
            transform.eulerAngles += new Vector3(0, rotateDir * rotateSpeed, 0);
        }
    }

    private void HandleCameraZoom()
    {
        float zoomAmount = 0f;

        if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            Vector2 touch0PrevPos = touch0.position - touch0.deltaPosition;
            Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;

            float prevTouchDeltaMag = (touch0PrevPos - touch1PrevPos).magnitude;
            float touchDeltaMag = (touch0.position - touch1.position).magnitude;

            zoomAmount = prevTouchDeltaMag - touchDeltaMag;
        }
        else
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.01f)
            {
                zoomAmount = -scroll * 100f; 
            }
        }

        if (Mathf.Abs(zoomAmount) > 0.01f)
        {
            cam.fieldOfView += zoomAmount * 0.1f;
            cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, 20f, 80f);
        }
    }
}