using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AStarManager : MonoBehaviour
{
    public List<Node> AllNodesList;
    public List<Node> AllEdgeNodesList;

    public static AStarManager instance;

    private void Awake()
    {
        instance = this;

        if (AllNodesList == null) AllNodesList = new List<Node>();
        if (AllEdgeNodesList == null) AllEdgeNodesList = new List<Node>();
    }

    #region Store the Nodes in the list

    private void OnEnable()
    {
        CollectAllNodesAndStoreInList();

        Debug.Log($"All Nodes in the scene: {AllNodesList.Count}, All EdgeNodes in the scene: {AllEdgeNodesList.Count}");
    }

    private void OnDisable()
    {
        AllEdgeNodesList.Clear();
        AllNodesList.Clear ();
    }

    public void CollectAllNodesAndStoreInList()
    {
        if (GenerateNodes.Instance == null) return;

        //Add all the nodes and also the edge nodes in the AllNodesList
        if(GenerateNodes.Instance.nodeList != null)
        {
            AllNodesList.AddRange(GenerateNodes.Instance.nodeList);
        }
        if(GenerateNodes.Instance.edgeNodesList != null)
        {
            foreach(var n in GenerateNodes.Instance.edgeNodesList)
            {
                if(!AllNodesList.Contains(n))
                {
                    AllNodesList.Add(n);
                }
            }
        }

        //Store the EdgeNodes alone
        if(GenerateNodes.Instance.edgeNodesList != null)
        {
            AllEdgeNodesList.AddRange(GenerateNodes.Instance.edgeNodesList);
        }
    }

    #endregion

    public List<Node> GeneratePath(Node StartNode, Node GoalNode)
    {
        if (StartNode == null || GoalNode == null) return new List<Node>();

        //Reset all the values so that when the new node search starts all the old value can erased
        foreach(var node in AllNodesList)
        {
            node.cameFrom = null;
            node.gScore = float.MaxValue;
            node.hScore = 0;
        }

        if(StartNode == GoalNode)
        {
            return new List<Node> { StartNode };
        }

        //Initialize the Start Node
        StartNode.gScore = 0;

        StartNode.hScore = Vector2.Distance(StartNode.transform.position, GoalNode.transform.position);

        //here we create a openSet to store the nodes
        List<Node> openSet = new List<Node> { StartNode };

        while(openSet.Count > 0)
        {
            int lowestFScore = default;

            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].FScore() < openSet[lowestFScore].FScore())
                {
                    lowestFScore = i;
                }
            }

            Node currentNode = openSet[lowestFScore];
            openSet.Remove(currentNode);

            if(currentNode == GoalNode)
            {
                List<Node> path = new List<Node>();
                Node temp = currentNode;

                while(temp != null)
                {
                    path.Add(temp);

                    if(temp == StartNode)
                    {
                        break;
                    }
                    temp = temp.cameFrom;
                }

                path.Reverse();
                return path;
            }

            foreach (Node.NodeConnection connection in currentNode.connectionsList)
            {
                Node connectedNode = connection.targetNode;

                float heldGScore = currentNode.gScore + Vector2.Distance(currentNode.transform.position, connectedNode.transform.position);

                if(heldGScore < connectedNode.gScore)
                {
                    connectedNode.cameFrom = currentNode;
                    connectedNode.gScore = heldGScore;
                    connectedNode.hScore = Vector2.Distance(connectedNode.transform.position, GoalNode.transform.position);

                    if(!openSet.Contains(connectedNode))
                    {
                        openSet.Add(connectedNode);
                    }
                }
            }

        }

        return null;
    }
}
