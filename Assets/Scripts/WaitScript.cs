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
        //2 saniye sonra kaydedilen levele (yoksa Level 0) geçiş yapar
        timer += Time.deltaTime;
        if (timer >= 2f)
        {
            int savedLevel = PlayerPrefs.GetInt("SavedLevel", 0);
            if (savedLevel > 0 && savedLevel < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
                UnityEngine.SceneManagement.SceneManager.LoadScene(savedLevel);
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene("Level 0");
        }
    }
}
