using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TurretCardSpawner : MonoBehaviour, IPointerDownHandler
{
    public int turretID;
    public int turretCost;
    public Action onBeforeSpawn;

    public void Initialize(int id, int cost)
    {
        turretID = id;
        turretCost = cost;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (EnemyWaveManager.instance != null && EnemyWaveManager.instance.waveRunning) return;
        if (MoneyManager.instance.money < turretCost) return;

        var prefab = GameManager.instance.GetTurretPrefabByID(turretID);
        if (prefab == null) return;

        onBeforeSpawn?.Invoke();
        TurretController.instance.SpawnTurretAtMouse(prefab);
    }
}
