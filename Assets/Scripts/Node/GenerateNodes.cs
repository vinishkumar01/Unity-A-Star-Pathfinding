using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GenerateNodes : MonoBehaviour
{
    public static GenerateNodes Instance;

    [Header("References of the TileMaps and the Nodes")]
    private Tilemap _platformTileMap;
    [SerializeField] private LayerMask _platformLayer;
    
    [SerializeField] Node _nodePrefab;

    [SerializeField] private bool ToggleDrawGizmos;

    [Header("Node types")]
    [SerializeField] public List<Node> nodeList;
    [SerializeField] public List<Node> edgeNodesList;

    [Header("Connection Types")]
    [SerializeField] private float _maxJumpHeight = 6.0f;
    [SerializeField] private float _maxJumpDistance = 5.0f;
    [SerializeField] private float _maxFallHeight = 10.0f;
    [SerializeField] private float _maxFallDistance = 7.0f;

    [Header("Node types count")]
    int walkableNodeCount = 0;
    int rightEdgeNodeCount = 0;
    int leftEdgeNodeCount = 0;

    private void Awake()
    {
        Instance = this;

        //TileMap Reference
        _platformTileMap = GetComponent<Tilemap>();

        //Generate Node once the game starts
        PlaceNodesThroughTheTileMap();
    }

    #region Instantiate the Nodes and at the end of the method we will be calling the connect methods

    private void PlaceNodesThroughTheTileMap()
    {
        // We are looping through all the cells in the tilemap using aabb.
        //BoundsInt is nothing but the values are stored as integer.
        BoundsInt bounds = _platformTileMap.cellBounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int currentCellPos = new Vector3Int(x, y, 0);

                //We are checking if the cell is present 
                if(_platformTileMap.HasTile(currentCellPos))
                {
                    Vector3Int aboveCell = new Vector3Int(x, y + 1, 0); 
                    
                    // we are checking is there a cell above the current cell if not we are gonna spawn the node there.
                    if(!_platformTileMap.HasTile(aboveCell))
                    {
                        Vector3 worldPos = _platformTileMap.GetCellCenterWorld(aboveCell);

                        Node node = PoolManager.SpawnObject(_nodePrefab, worldPos, Quaternion.identity, PoolManager.PoolType.Nodes);
                        node.name = "WalkableNode " + "_ " + walkableNodeCount.ToString();
                        walkableNodeCount++;

                        //Add to the node list
                        nodeList.Add(node);


                        //Check for right and left cell 
                        Vector3Int rightCell = new Vector3Int(x + 1, y, 0);
                        Vector3Int leftCell = new Vector3Int(x - 1, y, 0);

                        //Right Edge Nodes
                        if (!_platformTileMap.HasTile(rightCell))
                        {
                            Vector3 worldPosForRightNode = _platformTileMap.GetCellCenterWorld(aboveCell) + new Vector3(1f, 0, 0);

                            Node rightNode = PoolManager.SpawnObject(_nodePrefab, worldPosForRightNode, Quaternion.identity, PoolManager.PoolType.Nodes);
                            rightNode.name = "RightEdgeNode" + " _ " + rightEdgeNodeCount.ToString();
                            rightEdgeNodeCount++;
                            edgeNodesList.Add(rightNode);
                        }

                        //Left Edge Nodes
                        if (!_platformTileMap.HasTile(leftCell))
                        {
                            Vector3 worldPosForLeftNode = _platformTileMap.GetCellCenterWorld(aboveCell) + new Vector3(-1f, 0, 0);

                            Node leftNode = PoolManager.SpawnObject(_nodePrefab, worldPosForLeftNode, Quaternion.identity, PoolManager.PoolType.Nodes);
                            leftNode.name = "LeftEdgeNode" + " _ " + leftEdgeNodeCount.ToString();
                            leftEdgeNodeCount++;
                            edgeNodesList.Add(leftNode);
                        }
                    }
                }
            }
        }

        //Calling the node connection method after placing all the node
        CreateWalkableConnection();
        ConnectAllEdgeNodes();

    }

    #endregion

    #region creating Connections to all the walkable nodes and to edge Nodes

    private void CreateWalkableConnection()
    {
        for (int i = 0; i < nodeList.Count; i++)
        {
            Node nodeA = nodeList[i];

            for(int j = i + 1; j < nodeList.Count; j++)
            {
                if (j == i) continue;

                Node nodeB = nodeList[j];

                //Get the position of the nodes
                Vector3 nodeAPosition = nodeA.transform.position;
                Vector3 nodeBPosition = nodeB.transform.position;

                //Get the horizontal and vertical distance from both nodes
                float horizontalDistance = Mathf.Abs(nodeAPosition.x - nodeBPosition.x);
                float verticalDistance = Mathf.Abs(nodeBPosition.y - nodeAPosition.y);

                //Now we connect the nodes as walkable by checking the condition as if the distance is lesser thatn 1.0 / 0.1(vertical)
                if(horizontalDistance <= 1.0f && verticalDistance < 0.1f)
                {
                    nodeA.connectionsList.Add(new Node.NodeConnection(nodeB, Node.ConnectionType.walkable));
                    nodeB.connectionsList.Add(new Node.NodeConnection(nodeA, Node.ConnectionType.walkable));
                }   
            }
        }

        //Here we are connecting the walkable nodes to edge Node
        foreach(Node WalkNode in nodeList)
        {
            foreach(Node edgeNode in edgeNodesList)
            {
                ConnectWalkNodeToEdgeNode(edgeNode, WalkNode);
            }
        }

        ToggleDrawGizmos = true;
    }

    private void ConnectWalkNodeToEdgeNode(Node EdgeNode, Node WalkableNode)
    {
        Vector3 WalkableNodePosition = WalkableNode.transform.position;
        Vector3 EdgeNodePosition = EdgeNode.transform.position;

        float horizontalDistance = Mathf.Abs(WalkableNodePosition.x - EdgeNodePosition.x);
        float verticalDistance = Mathf.Abs(EdgeNodePosition.y - WalkableNodePosition.y);

        if(horizontalDistance <= 1.0f && verticalDistance < 0.1f)
        {
            WalkableNode.connectionsList.Add(new Node.NodeConnection(EdgeNode, Node.ConnectionType.walkable));
            EdgeNode.connectionsList.Add(new Node.NodeConnection(WalkableNode, Node.ConnectionType.walkable));
        }
    }

    #endregion

    #region creating Connections to all the edge nodes and to the neighbouring edge Nodes

    private void ConnectAllEdgeNodes()
    {

        for (int edgeNodes = 0; edgeNodes < edgeNodesList.Count; edgeNodes++)
        {
            //List for the ref ConnectionCandidate
            List<(Node node, float distance, Node.ConnectionType connectionType)> ConnectionCandidate = new();

            for (int neighbouringEdgeNodes = edgeNodes + 1; neighbouringEdgeNodes < edgeNodesList.Count; neighbouringEdgeNodes++)
            {
                //Check if both the nodes are same. If yes we skip
                if (neighbouringEdgeNodes == edgeNodes) continue;

                TryAddConnectionCandidate(edgeNodesList[edgeNodes], edgeNodesList[neighbouringEdgeNodes], ConnectionCandidate);
            }

            for (int walkableNodes = 0; walkableNodes < nodeList.Count; walkableNodes++)
            {
                if (walkableNodes == edgeNodes) continue;

                TryAddConnectionCandidate(edgeNodesList[edgeNodes], nodeList[walkableNodes], ConnectionCandidate);
            }

            //Now we compare both nodes a and b by the distance like ascending order
            ConnectionCandidate.Sort((a, b) => a.distance.CompareTo(b.distance));

            /* ------------
            This is what happening in the sorting in case confused
            int CompareCandidatesDistance((Node node, float distance, Node.ConnectionType connectionType) a, (Node node, float distance, Node.ConnectionType connectionType) b)
            {
                return a.distance.CompareTo(b.distance);
            }

            its just we are using lambda exp for the sorting so that we dont have to create a method just to compare the distance
            ------------- */

            // Now we are taking only upto 3 candidates 
            int maxConnection = Mathf.Min(ConnectionCandidate.Count, 1);

            for (int i = 0; i < maxConnection; i++)
            {
                // Get the node and the type
                Node ConnectionCandidateNode = ConnectionCandidate[i].node;
                Node.ConnectionType connectionType = ConnectionCandidate[i].connectionType;

                if (edgeNodesList[edgeNodes].connectionsList.Exists(c => c.targetNode == ConnectionCandidateNode)) continue;

                edgeNodesList[edgeNodes].connectionsList.Add(new Node.NodeConnection(ConnectionCandidateNode, connectionType));
                ConnectionCandidateNode.connectionsList.Add(new Node.NodeConnection(edgeNodesList[edgeNodes], connectionType));
            }
        }

        ToggleDrawGizmos = true;
    }

    void TryAddConnectionCandidate(Node from, Node to, List<(Node node, float distance, Node.ConnectionType connectionType)> ConnectionCandidate)
    {

        float horizontalDistance = Mathf.Abs(from.transform.position.x - to.transform.position.x);
        float verticalDistance = Mathf.Abs(to.transform.position.y - from.transform.position.y);

        //get the distance of from Node - to Node
        float distance = Vector2.Distance(from.transform.position, to.transform.position);

        //Check if the neighbouring node is reachable by jump or fall
        bool canJump = (verticalDistance > 0 || verticalDistance < 0) && verticalDistance <= _maxJumpHeight && distance <= _maxJumpDistance;
        bool willFall = (verticalDistance > 0 || verticalDistance < 0) && verticalDistance <= _maxFallHeight && distance <= _maxFallDistance;

        //checking if both the condition doesnt satisfy then we are stoping here
        if (!canJump && !willFall) return;

        //here we are casting a line which checks if any specified layer comes between the line then we are exiting this method
        if (Physics2D.Linecast(from.transform.position, to.transform.position, _platformLayer)) return;

        ConnectionCandidate.Add((to, distance, canJump ? Node.ConnectionType.jump : Node.ConnectionType.fall));
    }

    #endregion


    #region Gizmos for the node Connection
    private void DrawNodeConnections(Node node)
    {
        foreach(var connection in node.connectionsList)
        {
            switch(connection.type)
            {
                case Node.ConnectionType.walkable:
                    Gizmos.color = Color.white;
                    break;
                case Node.ConnectionType.jump:
                    Gizmos.color = Color.green;
                    break;
                case Node.ConnectionType.fall:
                    Gizmos.color = Color.red;
                    break;
            }

            Gizmos.DrawLine(node.transform.position, connection.targetNode.transform.position);
        }
    }

    private void OnDrawGizmos()
    {
        if(ToggleDrawGizmos)
        {

            // Draws Line for Walkable node connections
            foreach(Node node in nodeList)
            {
                DrawNodeConnections(node);
            }

            foreach(Node node in edgeNodesList)
            {
                DrawNodeConnections(node);
            }

            //Draw a sphere for the edge Nodes to make a better visiblity
            foreach(Node node in edgeNodesList)
            {
                Gizmos.color = Color.white;
                Gizmos.DrawWireSphere(node.transform.position, 0.25f);
            }
        }
    }

    #endregion
}
