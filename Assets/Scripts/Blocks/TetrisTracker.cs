using System.Collections.Generic;
using UnityEngine;

public class TetrisTracker : MonoBehaviour
{
    public static TetrisTracker instance;
    private Dictionary<Vector2Int, bool> tetrisCells = new Dictionary<Vector2Int, bool>();
    private Dictionary<Vector2Int, TetrisObject> cellToTetris = new Dictionary<Vector2Int, TetrisObject>();
    private List<TetrisObject> lockedTetrisList = new List<TetrisObject>();

    void Awake()
    {
        instance = this;
    }
    public void RegisterLockedTetris(TetrisObject tetris, List<Vector2Int> cells)
    {
        if (!lockedTetrisList.Contains(tetris))
        {
            lockedTetrisList.Add(tetris);
        }
        foreach (var cell in cells)
        {
            tetrisCells[cell] = true;
            cellToTetris[cell] = tetris;
        }

        Debug.Log($"✅ Tetris registered: {cells.Count} cells tracked");
    }
    public void UnregisterTetris(TetrisObject tetris, List<Vector2Int> cells)
    {
        lockedTetrisList.Remove(tetris);

        foreach (var cell in cells)
        {
            tetrisCells.Remove(cell);
            cellToTetris.Remove(cell);
        }
    }
    public bool IsTetrisCell(int x, int y)
    {
        return tetrisCells.ContainsKey(new Vector2Int(x, y));
    }

    public TetrisObject GetTetrisByCell(int x, int y)
    {
        cellToTetris.TryGetValue(new Vector2Int(x, y), out var tetris);
        return tetris;
    }

    public List<TetrisObject> GetLockedTetrisList()
    {
        return lockedTetrisList;
    }

    public void ClearAll()
    {
        tetrisCells.Clear();
        cellToTetris.Clear();
        lockedTetrisList.Clear();
    }
}