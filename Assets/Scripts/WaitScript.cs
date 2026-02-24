using UnityEngine;

public class WaitScript : MonoBehaviour
{
    float timer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        //2 saniye sonra Level0 sahnesine geçiş yapar
        timer += Time.deltaTime;
        if (timer >= 2f)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Level 0");
        }
    }
}
