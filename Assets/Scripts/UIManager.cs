using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private List<TetrisData> tetrisDatas = new List<TetrisData>();
    [SerializeField] private List<TurretData> turretDatas = new List<TurretData>();
    public static UIManager instance;
    private int currentSelectedID = -1;
    private Button lastSelectedButton = null;
    public GameObject tetrisCardPrefab;

    void Awake()
    {
        instance = this;
    }

    public void Start()
    {
        foreach (var data in turretDatas)
        {
            var prefab = GameManager.instance.GetTurretPrefabByID(data.turretID);
            TurretObject turret = prefab.GetComponent<TurretObject>();
            data.costValue = turret.cost; // prefab → UI
            data.costText.text = data.costValue.ToString();
        }

        foreach (var data in tetrisDatas)
        {
            if (data.button != null)
            {
                int capturedID = data.tetrisID;
                data.button.onClick.AddListener(() => OnCardClicked(capturedID));
            }
        }
        foreach (var data in turretDatas)
        {
            if (data.button != null)
            {
                int capturedID = data.turretID;
                data.button.onClick.AddListener(() => OnTowerCardClicked(capturedID));
            }
        }
    }

    private void OnCardClicked(int tetrisID)
    {
        // 🔒 Eğer bu karta daha önce basıldıysa tekrar çalışmasın
        var data = tetrisDatas.Find(d => d.tetrisID == tetrisID);
        if (data == null || !data.button.interactable)
            return;

        // 🔄 Eğer zaten sahnede bir block varsa, sil
        if (BlockController.instance.CurrentBlock != null && !BlockController.instance.CurrentBlock.GetComponent<TetrisObject>().locked)
        {
            Destroy(BlockController.instance.CurrentBlock);
        }

        // ♻️ Eğer daha önce bir karta basılmışsa, onu tekrar aktif et
        if (lastSelectedButton != null)
        {
            lastSelectedButton.interactable = true;
        }

        // ✅ Yeni block oluştur
        currentSelectedID = tetrisID;
        var prefab = GameManager.instance.GetTetrisPrefabByID(tetrisID);

        if (prefab != null)
        {
            BlockController.instance.SpawnSpecificBlock(prefab.gameObject);
            if (BlockController.instance.CurrentBlock != null)
            {
                BlockController.instance.CurrentBlock.GetComponent<TetrisObject>().linkedCard = data;
            }

            // 🔒 Bu karta tekrar basılamasın
            data.button.interactable = false;

            // 🔄 Bu kartı "son seçilen" olarak kaydet
            lastSelectedButton = data.button;
        }
    }
    public void OnTowerCardClicked(int turretID)
    {
        var data = turretDatas.Find(d => d.turretID == turretID);
        if (data == null || !data.button.interactable)
            return;

        if (TurretController.instance.CurrentTurret != null && !TurretController.instance.CurrentTurret.GetComponent<TurretObject>().locked)
        {
            Destroy(TurretController.instance.CurrentTurret);
        }

        if (lastSelectedButton != null)
        {
            lastSelectedButton.interactable = true;
        }

        currentSelectedID = turretID;
        var prefab = GameManager.instance.GetTurretPrefabByID(turretID);

        if (prefab != null)
        {
            TurretController.instance.SpawnTurret(prefab.gameObject);

            data.button.interactable = false;

            lastSelectedButton = data.button;
        }
    }

    public void RemoveTurretCardByID(int turretID)
    {
        var card = turretDatas.Find(d => d.turretID == turretID);
        if (card != null && card.button != null)
        {
            card.button.gameObject.SetActive(false);
        }
    }

    public void ReactivateCard(int tetrisID)
    {
        var card = tetrisDatas.Find(d => d.tetrisID == tetrisID);
        if (card != null)
        {
            card.button.interactable = true;
            card.button.gameObject.SetActive(true);
        }
    }
    public void ReactivateTurretCard(int turretID)
    {
        var card = turretDatas.Find(d => d.turretID == turretID);
        if (card != null)
        {
            card.button.interactable = true;
            card.button.gameObject.SetActive(true);
        }
    }
    public void StartAttack()
    {
        EnemyWaveManager.instance.StartNextWave();
    }
    public void DrawNewTetrisCard()
    {
        // 1) RANDOM bir ID seç
        int randomID = UnityEngine.Random.Range(0, GameManager.instance.tetrisPrefabs.Count);

        // 2) Prefab datası bul
        var selectedPrefab = GameManager.instance.GetTetrisPrefabByID(randomID);
        var tetrisObj = selectedPrefab.GetComponent<TetrisObject>();
        int id = tetrisObj.tetrisID;

        // 3) UI kart prefab'ını instantiate et
        GameObject newObj = Instantiate(tetrisCardPrefab, tetrisDatas[0].button.transform.parent);

        // 4) Elemanlarını al
        Button btn = newObj.GetComponent<Button>();
        Image icon = newObj.transform.GetChild(0).GetComponent<Image>();

        // 5) Yeni TetrisData oluştur
        TetrisData newData = new TetrisData
        {
            tetrisID = id,
            button = btn,
            icon = icon
        };

        // 6) Ikonu set et
        newData.icon.sprite = tetrisObj.icon;

        // 7) Buton event bağla
        btn.onClick.AddListener(() => OnCardClicked(id));

        // 8) Listeye ekle
        tetrisDatas.Add(newData);

        // 9) Butonu aktif yap
        btn.gameObject.SetActive(true);
        btn.interactable = true;

        Debug.Log($"🟩 Yeni kart üretildi! ID: {id}");
    }

    [Serializable]
    public class TetrisData
    {
        public int tetrisID;
        public Button button;
        public Image icon;
    }
    [Serializable]
    public class TurretData
    {
        public int turretID;
        public Button button;
        public Image icon;
        public TMP_Text costText;
        public int costValue;
    }


}
