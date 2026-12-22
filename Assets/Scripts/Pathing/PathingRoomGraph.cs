using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class PathingRoomGraph : MonoBehaviour
{
    [System.Serializable]
    public struct PathingGraphEdge
    {
        public PathingNode first;
        public PathingNode second;

        public bool IsValid()
        {
            return (first != null && second != null);
        }
    }

    #region VARIABLES

    [SerializeField] private List<PathingNode> nodes;
    [SerializeField] private List<PathingGraphEdge> edges;
    [SerializeField] private Dictionary<PathingRoomGraph, PathingGraphEdge> roomConnections;

    #endregion
    
    #region FUNCTIONS

    private bool HasNode(PathingNode node)
    {
        return nodes.Contains(node);
    }

    private bool HasEdge(PathingNode a, PathingNode b)
    {
        
        return a.IsConnected(b);
    }

    #endregion

    #region TOOLS

    public void BuildNodeConnections()
    {
        foreach (PathingNode node in nodes)
        {
            if (node != null)
            {
                node.SetRoom(this);
                node.ResetConnectionsList();
            }
        }

        foreach (PathingGraphEdge edge in edges)
        {
            if (edge.IsValid())
            {
                edge.first.AddConnection(edge.second);
                edge.second.AddConnection(edge.first);
            }
        }

        foreach (PathingGraphEdge outOfRoomEdge in roomConnections.Values)
        {
            if (outOfRoomEdge.IsValid())
            {
                outOfRoomEdge.first.AddConnection(outOfRoomEdge.second);
                outOfRoomEdge.second.AddConnection(outOfRoomEdge.first);
            }
        }
    }

    [ContextMenu("Build Node Connections")]
    public void RunBuildNodeConnections()
    {
        Debug.Log($"Building Node Connections for {this.gameObject.name}...");
        BuildNodeConnections();
        Debug.Log("Node Connections Built.");
    }

    #endregion

    #region GIZMOS

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 0.655f, 0.82f, 0.75f);

        if (edges != null)
        {
            foreach(PathingGraphEdge edge in edges)
            {
                if (!edge.IsValid()) { continue; }
                Gizmos.DrawRay(edge.first.transform.position, (edge.second.transform.position-edge.first.transform.position));
            }
        }

        // Inter-room edges
        Gizmos.color = new Color(0.5804f, 0f, 0.8275f, 0.75f);

        if (roomConnections != null)
        {
            foreach(PathingGraphEdge edge in roomConnections.Values)
            {
                if (!edge.IsValid()) { continue; }
                Gizmos.DrawRay(edge.first.transform.position, (edge.second.transform.position-edge.first.transform.position));
            }
        }
    }

    #endregion
}

