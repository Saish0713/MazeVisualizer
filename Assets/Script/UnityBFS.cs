using System.Collections.Generic;
using UnityEngine;

public class UnityBFS : MonoBehaviour
{
    public MazeLoader loader;

    int floors, rows, cols;
    int[,,] maze;

    int[] dr = { -1, 1, 0, 0, 0, 0 };
    int[] dc = { 0, 0, -1, 1, 0, 0 };
    int[] dd = { 0, 0, 0, 0, -1, 1 };

    public List<Vector3> FindPath()
    {
        if (!loader.loaded)
        {
            Debug.LogError("UnityBFS: MazeLoader not ready!");
            return null;
        }

        maze = loader.mazeGrid;

        floors = maze.GetLength(0);
        rows = maze.GetLength(1);
        cols = maze.GetLength(2);

        Debug.Log("Unity BFS started...");

        Vector3Int start = FindValue(2);
        Vector3Int exit = FindValue(3);

        if (start == new Vector3Int(-1, -1, -1))
        {
            Debug.LogError("Start not found!");
            return null;
        }

        if (exit == new Vector3Int(-1, -1, -1))
        {
            Debug.LogError("Exit not found!");
            return null;
        }

        Queue<Vector3Int> q = new Queue<Vector3Int>();
        bool[,,] visited = new bool[floors, rows, cols];
        Dictionary<Vector3Int, Vector3Int> parent =
            new Dictionary<Vector3Int, Vector3Int>();

        q.Enqueue(start);
        visited[start.x, start.y, start.z] = true;

        while (q.Count > 0)
        {
            Vector3Int cur = q.Dequeue();

            if (cur == exit)
            {
                return ReconstructPath(parent, start, exit);
            }

            for (int i = 0; i < 6; i++)
            {
                int nd = cur.x + dd[i];
                int nr = cur.y + dr[i];
                int nc = cur.z + dc[i];

                if (!IsInside(nd, nr, nc)) continue;
                if (maze[nd, nr, nc] == 1) continue;
                if (visited[nd, nr, nc]) continue;

                visited[nd, nr, nc] = true;

                Vector3Int next = new Vector3Int(nd, nr, nc);
                parent[next] = cur;
                q.Enqueue(next);
            }
        }

        Debug.LogError("No path found!");
        return null;
    }

    bool IsInside(int d, int r, int c)
    {
        return d >= 0 && d < floors &&
               r >= 0 && r < rows &&
               c >= 0 && c < cols;
    }

    Vector3Int FindValue(int value)
    {
        for (int d = 0; d < floors; d++)
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (maze[d, r, c] == value)
                        return new Vector3Int(d, r, c);

        return new Vector3Int(-1, -1, -1);
    }

    List<Vector3> ReconstructPath(
        Dictionary<Vector3Int, Vector3Int> parent,
        Vector3Int start,
        Vector3Int exit)
    {
        List<Vector3> path = new List<Vector3>();
        Vector3Int cur = exit;

        while (cur != start)
        {
            Vector3 worldPos = new Vector3(cur.z, cur.x * 5 + 1.0f, -cur.y);
            path.Add(worldPos);

            cur = parent[cur];
        }

        Vector3 startPos = new Vector3(start.z, start.x * 5 + 1f, -start.y);
        path.Add(startPos);

        path.Reverse();

        Debug.Log("Unity BFS found path: " + path.Count + " nodes");
        return path;
    }
}
