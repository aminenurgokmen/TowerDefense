using System.Collections.Generic;
using UnityEngine;

public static class GridPathfinding
{
    // 8-yönlü A* pathfinding

    public static List<Vector2Int> FindPath(bool[,] occupied, Vector2Int start, Vector2Int goal)
    {
        int width = occupied.GetLength(0);
        int height = occupied.GetLength(1);

        // open list
        List<Vector2Int> open = new List<Vector2Int>();
        HashSet<Vector2Int> closed = new HashSet<Vector2Int>();

        // maps
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        Dictionary<Vector2Int, float> gScore = new Dictionary<Vector2Int, float>();
        Dictionary<Vector2Int, float> fScore = new Dictionary<Vector2Int, float>();

        open.Add(start);
        gScore[start] = 0f;
        fScore[start] = Heuristic(start, goal);

        while (open.Count > 0)
        {
            // en düşük fScore'lu node bulunur
            Vector2Int current = open[0];
            for (int i = 1; i < open.Count; i++)
            {
                Vector2Int c = open[i];
                if (fScore.ContainsKey(c) && fScore[c] < fScore[current])
                    current = c;
            }

            // hedef bulundu
            if (current == goal)
                return BuildPath(cameFrom, current);

            open.Remove(current);
            closed.Add(current);

            foreach (var nb in GetNeighborsWithCosts(current, width, height))
            {
                Vector2Int pos = nb.pos;
                float cost = nb.cost;

                if (pos.x > current.x)
                {
                    // Bu hücreyi işlenmiş kabul edip, bu branch'i kapatıyoruz
                    closed.Add(pos);
                    continue;
                }
                // Hücre doluysa geçme
                if (occupied[pos.x, pos.y]) continue;

                // ---- 🔥 Diagonal geçiş kontrolü (corner cutting fix) ----
                int dx = pos.x - current.x;
                int dy = pos.y - current.y;

                if (dx != 0 && dy != 0) // diagonal ise
                {
                    // sağ-sol dik komşular blokluysa diyagonal geçme
                    bool block1 = occupied[current.x + dx, current.y];
                    bool block2 = occupied[current.x, current.y + dy];

                    if (block1 || block2)
                        continue; // diyagonal geçiş yasak
                }

                // Closed list kontrolü
                if (closed.Contains(pos)) continue;

                float tentativeG = gScore[current] + cost;

                if (!open.Contains(pos))
                {
                    open.Add(pos);
                }
                else if (tentativeG >= gScore.GetValueOrDefault(pos, Mathf.Infinity))
                {
                    continue;
                }

                // Daha iyi yol bulundu
                cameFrom[pos] = current;
                gScore[pos] = tentativeG;
                fScore[pos] = tentativeG + Heuristic(pos, goal);
            }
        }

        return null; // yol bulunamadı
    }

    // foreach (var nb in GetNeighborsWithCosts(current, width, height))
    //         {
    //             Vector2Int pos = nb.pos;
    //             float cost = nb.cost;

    //             if (occupied[pos.x, pos.y]) continue; // bloklu hücre
    //             if (closed.Contains(pos)) continue;

    //             float tentativeG = gScore[current] + cost;

    //             if (!open.Contains(pos))
    //             {
    //                 open.Add(pos);
    //             }
    //             else if (tentativeG >= gScore.GetValueOrDefault(pos, Mathf.Infinity))
    //             {
    //                 continue;
    //             }
    
    //             cameFrom[pos] = current;
    //             gScore[pos] = tentativeG;
    //             fScore[pos] = tentativeG + Heuristic(pos, goal);
    //         }

    // Manhattan kullanılabilir ama diagonal olduğu için octile heuristic daha iyi
    private static float Heuristic(Vector2Int a, Vector2Int b)
    {
        float dx = Mathf.Abs(a.x - b.x);
        float dy = Mathf.Abs(a.y - b.y);
        return (dx + dy) + (1.4f - 2f) * Mathf.Min(dx, dy); // octile heuristic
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

    // 8 yönlü komşular + cost
    private static IEnumerable<NeighborData> GetNeighborsWithCosts(Vector2Int cell, int width, int height)
    {
        Vector2Int[] dirs = new Vector2Int[]
        {
            new Vector2Int(0, 1),    // up
            new Vector2Int(1, 0),    // right
            new Vector2Int(0, -1),   // down
            new Vector2Int(-1, 0),   // left

            new Vector2Int(1, 1),    // diagonal up-right
            new Vector2Int(1, -1),   // diagonal down-right
            new Vector2Int(-1, -1),  // diagonal down-left
            new Vector2Int(-1, 1)    // diagonal up-left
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