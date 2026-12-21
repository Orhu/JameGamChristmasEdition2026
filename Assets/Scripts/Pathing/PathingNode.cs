using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathingNode : MonoBehaviour
{
    #region VARIABLES

    private PathingRoomGraph room;
    private List<PathingNode> connectedNodes;
    
    #endregion

    #region FUNCTIONS

    public bool IsConnected(PathingNode node)
    {
        return connectedNodes.Contains(node);
    }

    public void SetRoom (PathingRoomGraph room) => this.room = room;

    public void AddConnection(PathingNode node)
    {
        if (connectedNodes.Contains(node)) { return; }
        connectedNodes.Add(node);
    }

    public void ResetConnectionsList()
    {
        connectedNodes.Clear();
    }

    public float FindAbsoluteDistanceToNode(PathingNode target)
    {
        Vector2 distanceVector = target.transform.position - this.transform.position;
        return distanceVector.magnitude;
    }

    public List<PathingNode> GetConnections() => connectedNodes;
    public PathingRoomGraph GetRoom() => room;

    #endregion

    #region GIZMOS

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 1f, 0f, 0.75f);

        Gizmos.DrawSphere(this.transform.position, 0.5f);

        if (connectedNodes == null) { return; }

        foreach(PathingNode node in connectedNodes)
        {
            if (node == null) { continue; }
            Gizmos.DrawRay(this.transform.position, (node.transform.position-this.transform.position));
        }
    }

    #endregion
}
