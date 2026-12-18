using UnityEngine;
using System.IO;

public class MazeLoader : MonoBehaviour
{
    public GameObject wallPrefab;
    public GameObject floorPrefab;

    public int[,,] mazeGrid;
    public bool loaded = false;

    void Start()
    {
        LoadMaze();
    }

    void LoadMaze()
    {
        string path = Application.dataPath + "/Resources/maze.txt";
        string[] lines = File.ReadAllLines(path);

        int fCount = 0;
        foreach (string line in lines)
            if (line.StartsWith("FLOOR")) fCount++;

        int floors = fCount;
        int rows = 0;
        int cols = lines[1].Length;

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]) || lines[i].StartsWith("FLOOR"))
                continue;
            rows++;
        }

        mazeGrid = new int[floors, rows, cols];

        int d = -1;
        int r = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            if (line.StartsWith("FLOOR"))
            {
                d++;
                r = 0;
                continue;
            }

            if (string.IsNullOrWhiteSpace(line))
                continue;

            for (int c = 0; c < line.Length; c++)
            {
                int cell = line[c] - '0';
                mazeGrid[d, r, c] = cell;

                Vector3 pos = new Vector3(c, d * 5, -r);

                if (cell == 1)
                    Instantiate(wallPrefab, pos, Quaternion.identity);
                else
                    Instantiate(floorPrefab, pos, Quaternion.identity);
            }

            r++;
        }

        loaded = true;
        Debug.Log("Maze loaded into grid successfully!");
    }
}
