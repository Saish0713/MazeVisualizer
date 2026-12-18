using UnityEngine;
using System.IO;
using System.Collections;

public class BFSEffect : MonoBehaviour
{
    public GameObject explorePrefab;   // blue cube
    public float exploreDelay = 0.05f; // speed of BFS animation

    void Start()
    {
        StartCoroutine(PlayExploreAnimation());
    }

    IEnumerator PlayExploreAnimation()
    {
        string[] lines = File.ReadAllLines(Application.dataPath + "/Resources/visited.txt");

        for (int i = 1; i < lines.Length; i++)
        {
            string[] p = lines[i].Split(' ');
            int d = int.Parse(p[0]);
            int r = int.Parse(p[1]);
            int c = int.Parse(p[2]);

            Vector3 pos = new Vector3(c, d * 5 + 0.5f, -r);
            Instantiate(explorePrefab, pos, Quaternion.identity);

            yield return new WaitForSeconds(exploreDelay);
        }
    }
}
