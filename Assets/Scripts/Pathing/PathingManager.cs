using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathingManager : MonoBehaviour
{
    #region SINGLETON PATTERN

    public static PathingManager Instance {get; private set;}

    #endregion
    // Holds the room graphs
    // Holds the graph of connections between rooms

    [SerializeField] private List<PathingRoomGraph> rooms;

    #region STATIC FUNCTIONS

    public static List<PathingNode> GetPath(PathingNode start, PathingNode end)
    {
        return AStar(start, end);
    }

    #endregion

    #region PATHING FUNCTIONS

    private static List<PathingNode> AStar(PathingNode start, PathingNode end)
    {
        PriorityQueue<PathingNode, float> openSet = new PriorityQueue<PathingNode, float>();
        Dictionary<PathingNode, PathingNode> cameFrom = new Dictionary<PathingNode, PathingNode>();
        Dictionary<PathingNode, float> gScore = new Dictionary<PathingNode, float> { [start] = 0 };

        openSet.Enqueue(start, Vector2.Distance(start.transform.position, end.transform.position));

        while (openSet.Count != 0)
        {
            PathingNode current = openSet.Dequeue();
            if (current == end)
            {
                return ReconstructPath(cameFrom, current);
            }

            foreach (PathingNode node in current.GetConnections())
            {

                float tentativeGScore = gScore[current] + Vector2.Distance(current.transform.position, node.transform.position);

                if (!gScore.TryGetValue(node, out float nodeGScore) || tentativeGScore < nodeGScore)
                {
                    cameFrom[node] = current;
                    gScore[node] = tentativeGScore;
                    float fScore = tentativeGScore + Vector2.Distance(node.transform.position, end.transform.position);
                    openSet.Enqueue(node, fScore);
                }
            }
        }

        return null;
    }

    private static List<PathingNode> ReconstructPath(Dictionary<PathingNode, PathingNode> cameFrom, PathingNode current)
    {
        List<PathingNode> totalPath = new List<PathingNode>();

        while (current != null)
        {
            totalPath.Add(current);
            current = cameFrom[current];
        }
        
        totalPath.Reverse(); // slightly inefficient but it is what it is.
        return totalPath;
    }

    #endregion

    #region UNITY FUNCTIONS

    public void Awake()
    {
        if (Instance != null)
        {
            Destroy(this.gameObject);
        }

        Instance = this;

        RunBuildNodeConnections();
    }

    #endregion

    #region TOOLS

    [ContextMenu("Build Node Connections")]
    public void RunBuildNodeConnections()
    {
        foreach(PathingRoomGraph room in rooms)
        {
            Debug.Log($"Building Node Connections for {room.gameObject.name}...");
            room.BuildNodeConnections();
            Debug.Log("Node Connections Built.");
        }
    }

    #endregion
}
