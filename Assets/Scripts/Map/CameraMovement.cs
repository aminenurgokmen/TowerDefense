using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    //[SerializeField]
    //private Camera Cam;
    //private Vector3 dragOrigin;

    [SerializeField] private bool useEdgeScrolling = false;
    [SerializeField] private bool useDragPan = false;
    [SerializeField] private Camera cam;
    

    private bool dragPanMoveActive;
    private Vector2 lastMousePosition;
    private Vector2 lastTouchPosition;
    private void Update()
    {
        //CameraPan();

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

        /*if(Input.GetMouseButtonDown(1))
        {
            dragPanMoveActive = true;
            lastMousePosition = Input.mousePosition;
        }
        if(Input.GetMouseButtonUp(1))
        {
            dragPanMoveActive = false;
        }

        if(dragPanMoveActive)
        {
            Vector2 mouseMovementDelta = (Vector2)Input.mousePosition - lastMousePosition;
            
            float dragPanSpeed = 2f;
            inputDir.x = mouseMovementDelta.x * dragPanSpeed;
            inputDir.z = mouseMovementDelta.y * dragPanSpeed;

            lastMousePosition = Input.mousePosition;
        }*/    
        
        if (Input.touchCount == 1) // Tek parmakla sürükleme
    {
        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            dragPanMoveActive = true;
            lastTouchPosition = touch.position;
        }
        else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            dragPanMoveActive = false;
        }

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
        /*if(Input.GetKey(KeyCode.Q)) rotateDir = -1f;
        if(Input.GetKey(KeyCode.E)) rotateDir = +1f; */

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
        //transform.eulerAngles += new Vector3(0, rotateDir * rotateSpeed * Time.deltaTime, 0); PC Input
         transform.eulerAngles += new Vector3(0, rotateDir * rotateSpeed, 0); // Mobile Input
    }

    private void HandleCameraZoom()
    {
        /*float zoomAmount = Input.GetAxis("Mouse ScrollWheel");
    if (Mathf.Abs(zoomAmount) > 0.01f)
    {
        cam.fieldOfView -= zoomAmount * 20f; // Zoom hızı
        cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, 20f, 80f); // Minimum ve maksimum FOV
    }*/     //OLD CODE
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
    
    /*private void CameraPan()
    {
        //save position of mouse in world space when drag starts (first time clicked)
        if (Input.GetMouseButtonDown(0))
        {
            dragOrigin = Cam.ScreenToWorldPoint(Input.mousePosition);
        }
       
       //calculate distance between drag origin and new position if it is still held down
       if(Input.GetMouseButton(0))
        {
            Vector3 difference = dragOrigin - Cam.ScreenToWorldPoint(Input.mousePosition);

            print("Origin" + dragOrigin + "NewPosition" + Cam.ScreenToWorldPoint(Input.mousePosition) + " =difference " + difference);
            //move the camera by that distance
            Cam.transform.position += difference;
        }
    }
    */

  
}
