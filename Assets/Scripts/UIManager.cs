using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private List<TetrisData> tetrisDatas = new List<TetrisData>();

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
        var prefab = GameManager.instance.GetTetrisPrefabByID(tetrisID);

        if (prefab != null)
        {
            BlockController.instance.SpawnSpecificBlock(prefab.gameObject);
        }
    }

    [Serializable]
    public class TetrisData
    {
        public int tetrisID;
        public Button button;
        public Image icon;
    }
}
