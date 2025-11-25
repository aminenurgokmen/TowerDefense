using UnityEngine;

public class CamController : MonoBehaviour
{
    public static CamController instance;
    public float dragSpeed = 0.25f;

    private bool isDragging = false;
    public bool canMove = true;
    [HideInInspector] public Vector3 lastMousePos;
    [HideInInspector] public Vector3 delta;
    void Awake()
    {
        instance = this;
    }
    void Update()
    {
        if (!canMove) return;

        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging)
        {
            delta = Input.mousePosition - lastMousePos;

            // Kameranın sağ ve ileri vektörlerini al
            Vector3 camRight = transform.right;
            Vector3 camForward = transform.forward;

            // Y bileşenlerini sıfırla → düz zeminde hareket için
            camRight.y = 0;
            camForward.y = 0;

            camRight.Normalize();
            camForward.Normalize();

            // Mouse X → kamera sağ/sol
            // Mouse Y → kamera ileri/geri
            Vector3 move = (-delta.x * camRight + -delta.y * camForward) * dragSpeed;

            transform.position += move;

            lastMousePos = Input.mousePosition;
        }
    }
}
