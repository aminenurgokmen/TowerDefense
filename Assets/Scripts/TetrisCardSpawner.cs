using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TetrisCardSpawner : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image cardImage;

    public int tetrisID;
    public Action onBeforeSpawn;  // tutorial, lift/lower — spawn öncesi
    public Action onAfterSpawn;   // linkedCard — spawn sonrası

    // UIManager tarafından çağrılır
    public void Initialize(int id, Sprite sprite)
    {
        tetrisID = id;
        if (cardImage != null)
            cardImage.sprite = sprite;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (EnemyWaveManager.instance != null && EnemyWaveManager.instance.waveRunning) return;

        onBeforeSpawn?.Invoke();
        SpawnBlock();
        onAfterSpawn?.Invoke();
    }

    private void SpawnBlock()
    {
        Debug.Log("Spawn edilen ID: " + tetrisID);
        BlockController.instance.SpawnSpecificBlockByID(tetrisID);

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }


   
}