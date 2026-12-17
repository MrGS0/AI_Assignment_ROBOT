using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class GridPathFinder
{
    public static List<Vector2Int> FindPathBFS(EnemyController controller, Vector2Int start, Vector2Int goal)
    {
        Queue<Vector2Int> tilesToCheck = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        tilesToCheck.Enqueue(start);
        cameFrom[start] = start;

        while (tilesToCheck.Count > 0)
        {
            Vector2Int current = tilesToCheck.Dequeue();
        if (current == goal) break;

        foreach (Vector2Int next in controller.GetNeighbors(current))
        {
            if (cameFrom.ContainsKey(next)) continue;

            cameFrom[next] = current;
            tilesToCheck.Enqueue(next);
        }
    }

        return BuildPath(cameFrom, start, goal);
    }

    static List<Vector2Int> BuildPath(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int start, Vector2Int goal)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        if (!cameFrom.ContainsKey(goal)) return path;

        for (Vector2Int tile = goal; tile != start; tile = cameFrom[tile]) path.Add(tile);

        path.Reverse();
        return path;
    }
}