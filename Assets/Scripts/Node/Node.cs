using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node : MonoBehaviour
{
    #region A* Variables for the calculation

    public float gScore; // represents the actual movement cost from the start node to the current node.
    public float hScore; // this is heuristic like the educated guess of the remaining distance from the current node to the final goal

    public float FScore() // this gives the final score from summing up the current node f = g + h. So what happens in the algorithm is that it looks all the neighboring nodes, calculates the fScore for each and always picks the lowest score to move next
    {
        return gScore + hScore;
    }

    #endregion

    #region Node Connections

    public enum ConnectionType
    {
        walkable,
        jump,
        fall
    }

    public Node cameFrom;
    public ConnectionType connectionType;

    public class NodeConnection
    {
        public Node targetNode;
        public ConnectionType type;

        public NodeConnection(Node node, ConnectionType connectiontype)
        {
            targetNode = node;
            type = connectiontype;
        }
    }

    public List<NodeConnection> connectionsList = new List<NodeConnection>();

    #endregion
}
