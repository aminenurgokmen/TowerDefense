using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private List<TetrisData> tetrisDatas = new List<TetrisData>();
    public static UIManager instance;
    private int currentSelectedID = -1;

    void Awake()
    {
        instance = this;
    }

    public void Start()
    {
        foreach (var data in tetrisDatas)
        {
            if (data.button != null)
            {
                int capturedID = data.tetrisID;
                data.button.onClick.AddListener(() => OnCardClicked(capturedID));
            }
        }
    }

    private void OnCardClicked(int tetrisID)
    {
        currentSelectedID = tetrisID;
        var prefab = GameManager.instance.GetTetrisPrefabByID(tetrisID);

        if (prefab != null)
        {
            BlockController.instance.SpawnSpecificBlock(prefab.gameObject);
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

    public int GetCurrentSelectedID()
    {
        return currentSelectedID;
    }

    [Serializable]
    public class TetrisData
    {
        public int tetrisID;
        public Button button;
        public Image icon;
    }
}
