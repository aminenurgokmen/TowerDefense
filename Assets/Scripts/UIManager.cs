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
            data.costText.text =data.costValue.ToString();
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
    public void RemoveCardByID(int tetrisID)
    {
        var card = tetrisDatas.Find(d => d.tetrisID == tetrisID);
        if (card != null && card.button != null)
        {
            card.button.gameObject.SetActive(false);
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
    public void StartAttack()
    {
        EnemyWaveManager.instance.StartNextWave();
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
