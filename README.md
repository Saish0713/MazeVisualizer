# MazeVisualizer

A Unity 6 project that finds a shortest route through a maze using breadth-first search (BFS). An agent walks the computed path while a separate animation replays the order in which the sample maze was explored.

![Computed path across the sample maze. Teal marks the start, orange marks the exit, and blue traces the shortest path.](docs/route.svg)

**Sample maze** · 51 × 51 cells · 484 moves · 485 path nodes · 963 cells dequeued through the exit. The diagram above reconstructs the path from the supplied grid. The counts describe this example only.

## Run in the Unity Editor

1. Clone this repository with `git clone https://github.com/Saish0713/MazeVisualizer.git`.
2. In Unity Hub, add the cloned folder containing `Assets`, `Packages` and `ProjectSettings`. Open it with Unity **6000.0.37f1** and allow package import to finish.
3. Open [SampleScene](Assets/Scenes/SampleScene.unity) and press **Play**. The demo starts automatically. Check the Console for the path length.
4. To change the playback speed, adjust **Move Speed** on the agent or **Explore Delay** on BFSRenderer in the Inspector.

## How it works

- [MazeLoader](Assets/Script/MazeLoader.cs) reads [maze.txt](Assets/Resources/maze.txt), builds a grid and places the wall and floor prefabs.
- [UnityBFS](Assets/Script/UnityBFS.cs) enqueues the starting cell and marks each neighbor visited when it enters the queue. A parent dictionary records the first predecessor of each cell. When the exit leaves the queue, the solver follows the parent chain back to the start and reverses the sequence.
- [AIWalker](Assets/Script/AIWalker.cs) waits for the grid, requests a path and moves the agent between world coordinates. It stops if no route exists.
- [BFSEffect](Assets/Script/BFSEffect.cs) plays back [visited.txt](Assets/Resources/visited.txt) independently of the live solver. This file records the sample traversal in floor, row, column order.

Each move costs one step. The queue processes cells in increasing distance from the start, so the first route found to the exit is a shortest one. For a grid with R rows and C columns, time and auxiliary space are both O(R × C).

## Trying a different maze

Use a rectangular grid with a `FLOOR 0` header and one digit per cell. Use `0` for open space, `1` for a wall, `2` for the start and `3` for the exit. Include exactly one start and one exit. Moves on this floor are up, down, left and right.

If you edit the maze, disable BFSRenderer or replace the recorded traversal to match. The solver recomputes the agent's route on Play. The exploration file stays fixed.

## Scope and authorship

Saish Atwadkar wrote the BFS implementation from scratch for Project-Based Learning 1 at Manipal University Jaipur. The Unity scene integration, loader and animation code were developed with AI assistance.

This version targets a single floor in the Unity Editor. The loader counts rows across floors, so multi-floor inputs are unsupported. Large maps also incur the cost of a separate Unity object per cell. A useful next step would be to drive playback directly from the solver's queue.
