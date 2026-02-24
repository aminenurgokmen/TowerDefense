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
        int currentIndex = SceneManager.GetActiveScene().buildIndex;

        // Sadece ilk sahneden başlanıyorsa, kaldığı levele yönlendir
        if (currentIndex == 0)
        {
            int savedLevel = PlayerPrefs.GetInt("SavedLevel", 0);
            if (savedLevel > 0 && savedLevel < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(savedLevel);
                return;
            }
        }

        // Bulunduğumuz leveli kaydet
        PlayerPrefs.SetInt("SavedLevel", currentIndex);

        UpdateWaveText();
    }

public List<TetrisCardData> tetrisCards;

public void AssignRandomCard(TetrisCardSpawner card)
{
    int randomIndex = Random.Range(0, tetrisCards.Count);

    TetrisCardData data = tetrisCards[randomIndex];

    card.Initialize(randomIndex, data.sprite);
}
  public GameObject GetTetrisPrefabByID(int id)
{
    if (tetrisCards == null || id < 0 || id >= tetrisCards.Count)
    {
        Debug.LogWarning($"Geçersiz TetrisCard ID: {id}, tetrisCards.Count: {tetrisCards?.Count ?? 0}");
        return null;
    }
    return tetrisCards[id].prefab;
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

     [System.Serializable]
    public class TetrisCardData
    {
        public Sprite sprite;
        public GameObject prefab;
    }
}
