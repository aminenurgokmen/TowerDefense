using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    //[SerializeField]
    //private Camera Cam;
    //private Vector3 dragOrigin;

    [SerializeField] private bool useEdgeScrolling = false;
    [SerializeField] private bool useDragPan = false;

    private bool dragPanMoveActive;
    private Vector2 lastMousePosition;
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

        if(Input.GetMouseButtonDown(1))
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
        }

        Vector3 moveDir = transform.forward * inputDir.z + transform.right * inputDir.x;
        float moveSpeed = 50f;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }

    private void HandleCameraRotation()
    {
        float rotateDir = 0f;
        if(Input.GetKey(KeyCode.Q)) rotateDir = -1f;
        if(Input.GetKey(KeyCode.E)) rotateDir = +1f;

        float rotateSpeed = 100f;
        transform.eulerAngles += new Vector3(0, rotateDir * rotateSpeed * Time.deltaTime, 0);
    }

    private void HandleCameraZoom()
    {
        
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
