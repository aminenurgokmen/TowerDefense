using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<GameObject> tetrisPrefabs;
    public List<GameObject> turretPrefabs;
    public Material cantPlaceMaterial;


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

    public GameObject GetTurretPrefabByID(int id)
    {
        if (id < 0 || id >= turretPrefabs.Count)
        {
            Debug.LogWarning($"Geçersiz Turret ID: {id}");
            return null;
        }

        return turretPrefabs[id];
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
