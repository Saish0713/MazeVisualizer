using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AIWalker : MonoBehaviour
{
    public UnityBFS bfs;
    public float moveSpeed = 3f;

    List<Vector3> path;

    void Start()
    {
        StartCoroutine(StartWhenReady());
    }

    IEnumerator StartWhenReady()
    {
        // Wait until maze is loaded
        while (!bfs.loader.loaded)
            yield return null;

        Debug.Log("AIWalker: Maze ready → Running BFS...");

        path = bfs.FindPath();

        if (path == null)
        {
            Debug.LogError("AIWalker: BFS returned NO PATH!");
            yield break;
        }

        Debug.Log("AIWalker: Starting movement...");
        StartCoroutine(Walk());
    }

    IEnumerator Walk()
    {
        foreach (Vector3 target in path)
        {
            while (Vector3.Distance(transform.position, target) > 0.05f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    target,
                    moveSpeed * Time.deltaTime
                );
                yield return null;
            }

            yield return new WaitForSeconds(0.02f);
        }
    }
}