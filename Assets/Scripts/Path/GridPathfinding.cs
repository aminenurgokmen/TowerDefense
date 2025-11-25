using System.Collections.Generic;
using UnityEngine;

public static class GridPathfinding
{
    // 8-yönlü A* pathfinding + Path Merge Optimization

    public static List<Vector2Int> FindPath(bool[,] occupied, Vector2Int start, Vector2Int goal, HashSet<Vector2Int> sharedPath = null)
    {
        int width = occupied.GetLength(0);
        int height = occupied.GetLength(1);

        List<Vector2Int> open = new List<Vector2Int>();
        HashSet<Vector2Int> closed = new HashSet<Vector2Int>();

        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        Dictionary<Vector2Int, float> gScore = new Dictionary<Vector2Int, float>();
        Dictionary<Vector2Int, float> fScore = new Dictionary<Vector2Int, float>();

        open.Add(start);
        gScore[start] = 0f;
        fScore[start] = Heuristic(start, goal);

        while (open.Count > 0)
        {
            Vector2Int current = open[0];
            for (int i = 1; i < open.Count; i++)
            {
                Vector2Int c = open[i];
                if (fScore.ContainsKey(c) && fScore[c] < fScore[current])
                    current = c;
            }

            if (current == goal)
                return BuildPath(cameFrom, current);

            open.Remove(current);
            closed.Add(current);

            foreach (var nb in GetNeighborsWithCosts(current, width, height))
            {
                Vector2Int pos = nb.pos;
                float cost = nb.cost;

                if (occupied[pos.x, pos.y]) continue;

                int dx = pos.x - current.x;
                int dy = pos.y - current.y;

                if (dx != 0 && dy != 0)
                {
                    bool block1 = occupied[current.x + dx, current.y];
                    bool block2 = occupied[current.x, current.y + dy];

                    if (block1 || block2)
                        continue;
                }

                if (closed.Contains(pos)) continue;

                float tentativeG = gScore[current] + cost;

                if (sharedPath != null && sharedPath.Contains(pos))
                {
                    tentativeG -= 0.3f;
                }

                if (!open.Contains(pos))
                {
                    open.Add(pos);
                }
                else if (tentativeG >= gScore.GetValueOrDefault(pos, Mathf.Infinity))
                {
                    continue;
                }

                cameFrom[pos] = current;
                gScore[pos] = tentativeG;
                fScore[pos] = tentativeG + Heuristic(pos, goal);
            }
        }

        return null;
    }

    private static float Heuristic(Vector2Int a, Vector2Int b)
    {
        float dx = Mathf.Abs(a.x - b.x);
        float dy = Mathf.Abs(a.y - b.y);
        return (dx + dy) + (1.4f - 2f) * Mathf.Min(dx, dy);
    }

    private static List<Vector2Int> BuildPath(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int current)
    {
        List<Vector2Int> total = new List<Vector2Int>();
        total.Add(current);

        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            total.Add(current);
        }

        total.Reverse();
        return total;
    }

    private static IEnumerable<NeighborData> GetNeighborsWithCosts(Vector2Int cell, int width, int height)
    {
        Vector2Int[] dirs = new Vector2Int[]
        {
            new Vector2Int(0, 1),
            new Vector2Int(1, 0),
            new Vector2Int(0, -1),
            new Vector2Int(-1, 0),

            new Vector2Int(1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, -1),
            new Vector2Int(-1, 1)
        };

        foreach (var d in dirs)
        {
            int nx = cell.x + d.x;
            int ny = cell.y + d.y;

            if (nx < 0 || ny < 0 || nx >= width || ny >= height)
                continue;

            float cost = (d.x != 0 && d.y != 0) ? 1.4f : 1f;
            yield return new NeighborData(new Vector2Int(nx, ny), cost);
        }
    }

    public struct NeighborData
    {
        public Vector2Int pos;
        public float cost;

        public NeighborData(Vector2Int p, float c)
        {
            pos = p;
            cost = c;
        }
    }
}