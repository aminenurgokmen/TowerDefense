using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<GameObject> tetrisPrefabs;
    public Material selectEffectMaterial, gridMaterial;
    public GameObject plane;

    private void Awake()
    {
        instance = this;
    }

    public GameObject GetTetrisPrefabByID(int id)
    {
        if (id < 0 || id >= tetrisPrefabs.Count)
        {
            Debug.LogWarning($"Geçersiz Tetris ID: {id}");
            return null;
        }

        return tetrisPrefabs[id];
    }

  
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Break();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

    }
}
