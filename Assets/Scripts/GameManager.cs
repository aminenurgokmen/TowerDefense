using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<GameObject> tetrisPrefabs;
    public List<Sprite> tetrisCardImages; // Inspector'dan atanacak - tetrisPrefabs ile aynı sırada
    public List<GameObject> turretPrefabs;
    public ParticleSystem test;

    [Header("Wave UI")]
    public TextMeshProUGUI waveText;
    public int currentWave = 1;
    public int totalWaves = 5;



    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        UpdateWaveText();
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

    public Sprite GetTetrisCardImageByID(int id)
    {
        if (id < 0 || id >= tetrisCardImages.Count)
        {
            Debug.LogWarning($"Geçersiz Tetris Card Image ID: {id}");
            return null;
        }

        return tetrisCardImages[id];
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void UpdateWaveText()
    {
        if (waveText != null)
        {
            waveText.text = $"WAVE {currentWave}/{totalWaves}";
        }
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
            RestartGame();
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
        test.Play();
            
        }
    }
}
