using UnityEngine;
using UnityEngine.UI;

public class AutoRegisterPlaceButton : MonoBehaviour
{
    void Awake()
    {
        var btn = GetComponent<Button>();
        if (btn != null && UIManager.instance != null)
        {
            UIManager.instance.RegisterPlaceButton(btn);
            Debug.Log("Place Buton bulundu");
        }
        else
        {
            Debug.LogWarning("Place Button calısmıyor");
        }
    }
}
