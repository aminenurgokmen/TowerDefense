using System.Collections.Generic;
using UnityEngine;

public class TetrisTracker : MonoBehaviour
{
    public static TetrisTracker instance;
    private Dictionary<Vector2Int, bool> tetrisCells = new Dictionary<Vector2Int, bool>();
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
        }

        Debug.Log($"✅ Tetris registered: {cells.Count} cells tracked");
    }
    public void UnregisterTetris(TetrisObject tetris, List<Vector2Int> cells)
    {
        lockedTetrisList.Remove(tetris);

        foreach (var cell in cells)
        {
            tetrisCells.Remove(cell);
        }
    }
    public bool IsTetrisCell(int x, int y)
    {
        return tetrisCells.ContainsKey(new Vector2Int(x, y));
    }
    public List<TetrisObject> GetLockedTetrisList()
    {
        return lockedTetrisList;
    }

    public void ClearAll()
    {
        tetrisCells.Clear();
        lockedTetrisList.Clear();
    }
}