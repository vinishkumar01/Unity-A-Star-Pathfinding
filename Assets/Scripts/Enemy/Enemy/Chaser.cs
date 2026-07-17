using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This is a derived class from Enemy 
public class Chaser : Enemy
{

    [Header("References")]
    //Lets Store the initialize currentNode and create a list for path
    [SerializeField] private Node _currentNode;
    [SerializeField] private Transform _player;
    private Collider2D NPCcollider;
    private SpriteRenderer _spriteRenderer;

    [Header("Movement / Pathing")]
    [SerializeField] private List<Node> _path = new List<Node>();
    [SerializeField] private float _pathCheckInterval = 0.5f;

    [SerializeField] private int _movespeed = 2;

    public Coroutine _pathUpdaterHandler;

    [SerializeField] private bool _toggleDebugLog;

    public override void EnemyOnEnable()
    {
        base.EnemyOnEnable();

        _spriteRenderer = GetComponent<SpriteRenderer>();

        _spriteRenderer.color = Random.ColorHSV(0f, 1f, 3f, 0.5f, 1f, 2f, 0.6f,1f);

        //Getting the Current Node of the NPC
        _currentNode = GetNearestNode(transform.position);
        //PathUpdation
        pathUpdating();
    }

    public override void EnemyOnStart()
    {
        base.EnemyOnStart();

        //Getting all the required Components
        NPCcollider = GetComponent<Collider2D>();

        //Assign the Player To the Chaser to track
        if (_player == null)
        {
            GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
            _player = playerGO?.GetComponent<Transform>();
            if (_player == null)
            {
                Debug.LogWarning("Player not found");
            }
        }
    }

    public void pathUpdating()
    {
        _pathUpdaterHandler = StartCoroutine(PathUpdater());
    }

    public void FollowPlayer()
    {

        if (_path == null || _path.Count == 0)
        {
            RB.velocity = new Vector2(0f, RB.velocity.y);
            return;
        }

        Node targetNode = _path[0];

        float Xdirection = Mathf.Sign(targetNode.transform.position.x - transform.position.x);

        //-------------Horizontal Movement--------------
        if (Mathf.Approximately(Xdirection, 0f))
        {
            RB.velocity = new Vector2(0f, RB.velocity.y);
        }
        else
        {
            RB.velocity = new Vector2(Xdirection * _movespeed, RB.velocity.y);
        }

        //---Vertical Movement---
        float Ydirection = Mathf.Sign(targetNode.transform.position.y - transform.position.y);

        if (Mathf.Approximately(Ydirection, 0f))
        {
            RB.velocity = new Vector2(RB.velocity.x, 0);
        }
        else
        {
            RB.velocity = new Vector2(RB.velocity.x, Ydirection * _movespeed);
        }

        //Check if the position of the object reaches the target Node position,
        //once reached we remove that node from the path list and the object moves to the next node.
        if (Vector2.Distance(transform.position, targetNode.transform.position) < 0.4f) 
        {
            //Consume Node 
            _currentNode = targetNode;
            _path.RemoveAt(0);
        }
    }

    IEnumerator PathUpdater()
    {
        var wait = new WaitForSeconds(_pathCheckInterval);

        while (true)
        {
            if(_player == null)
            {
                yield return null;
                continue;
            }

            if(_player != null)
            {
                if(_toggleDebugLog) Debug.Log("We have the player");

                Node playerNode = GetNearestNode(_player.position);

                if (playerNode != null)
                {
                    if (_toggleDebugLog) Debug.Log($"PlayerPosition: {_player.position} | Nearest node: {playerNode.name} at {playerNode.transform.position}");
                }

                if (_currentNode != null && playerNode != null)
                {
                    //Debug.Log(currentNode+"_-_"+playerNode);
                    var newPath = AStarManager.instance.GeneratePath(_currentNode, playerNode);
                    if (_toggleDebugLog) Debug.Log($"new Path: {newPath.Count}");
                    if (newPath != null && newPath.Count > 0)
                    {
                        _path.Clear();
                        _path.AddRange(newPath);
                        if (_toggleDebugLog) Debug.Log($"PathUpdater: Rebuilt path to predicted node ({_path.Count})");
                    }
                }
            }
            
            yield return wait;
        }
    }


    Node GetNearestNode(Vector3 pos)
    {
        Node nearestNode = null;

        float shortest = float.MaxValue;

        foreach (var node in AStarManager.instance.AllNodesList)
        {
            float distance = (pos - node.transform.position).sqrMagnitude;

            if (distance < shortest)
            {
                shortest = distance;
                nearestNode = node;
            }
        }

        if (_toggleDebugLog) Debug.Log("Got the Nearest Node:", nearestNode);

        return nearestNode;
    }

    Node GetNearestEdgeNode(Vector3 Pos)
    {
        Node nearestEdgeNode = null;

        float shortest = float.MaxValue;
        foreach (var node in AStarManager.instance.AllEdgeNodesList)
        {
            float distance = (Pos - node.transform.position).sqrMagnitude;

            if (distance < shortest)
            {
                shortest = distance;
                nearestEdgeNode = node;
            }
        }

        if (_toggleDebugLog) Debug.Log("Got the Nearest Edge Node:", nearestEdgeNode);

        return nearestEdgeNode;
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.black;
        Vector3 prev = transform.position;

        foreach (var n in _path)
        {
            Gizmos.DrawLine(prev, n.transform.position);
            prev = n.transform.position;
        }

        if (_path != null && _path.Count > 0)
        {
            Node targetNode = _path[0];
            Vector3 targetPos = targetNode.transform.position;

            float horiThreshold = Mathf.Max(NPCcollider.bounds.extents.x * 1.0f, 1.5f);
            float vertiThreshold = Mathf.Max(NPCcollider.bounds.extents.y * 1.2f, 1.5f);

            Vector3 size = new Vector3(horiThreshold * 2f, vertiThreshold * 2f, 0.1f);

            if (Mathf.Abs(transform.position.x - targetPos.x) <= horiThreshold &&
                Mathf.Abs(transform.position.y - targetPos.y) <= vertiThreshold)
            {
                Gizmos.color = Color.yellow; // inside threshold
            }
            else
            {
                Gizmos.color = Color.green; // outside
            }
            Gizmos.DrawWireCube(targetPos, size);
        }
    }
}
