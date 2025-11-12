using UnityEngine;

public class LookAtTheCamController : MonoBehaviour
{
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
    }

    void LateUpdate()
    {
        if (mainCam == null) return;
        transform.LookAt(transform.position + mainCam.transform.forward);
    }
}
