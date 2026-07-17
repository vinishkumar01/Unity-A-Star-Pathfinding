using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

//This is the base class for all the Enemy, and this inherits from two interfaces and all the stats and configs will be modified here

public class Enemy : MonoBehaviour
{
    public Rigidbody2D RB { get; set; }
    private Vector3 _startingPos;


    public bool isFacingRight { get; set; } = true;

    #region State Machine Variables

    // We are using this variable to grab the instance of these classes they are not monobehaviour so the instance isnt created automatically
    public EnemyStateMachine stateMachine { get; set; }
    public EnemyState IdleState { get; set; }
    public EnemyState chaseState { get; set; }

    #endregion

    private void OnEnable()
    {
        EnemyOnEnable();
    }

    
    public virtual void EnemyOnEnable()
    {

        if (stateMachine != null && IdleState != null)
        {
            //Debug.Log("Initializing state machine...");
            stateMachine.initialize(IdleState);
        }
        else
        {
            Debug.LogError("StateMachine or idleState is null in Awake");
        }
    }

    private void Awake()
    {
        //Here we are setting up the instances for those classes
        stateMachine = new EnemyStateMachine();

        RB = GetComponent<Rigidbody2D>();

        IdleState = new Chaser_Idle_State(this, stateMachine);
        chaseState = new Chaser_Chase_State(this, stateMachine);
    }

    public virtual void EnemyOnStart()
    {

    }

    private void Start()
    {
        EnemyOnStart();
    }

    public void Update()
    {
        if(stateMachine.currentEnemyState != null)
            stateMachine.currentEnemyState.FrameUpdate();
    }

    public void FixedUpdate()
    {
        if (stateMachine.currentEnemyState != null)
            stateMachine.currentEnemyState.PhysicsUpdate();
    }

    public void LateUpdate()
    {
        if(stateMachine.currentEnemyState != null)
            stateMachine.currentEnemyState.LateFrameUpdate();
    }


    #region Movement Functions And Flipping 
    public virtual void MoveEnemy(Vector2 velocity)
    {
        RB.velocity = velocity;
        //CheckForLeftorRightFacing(velocity);
    }

    public void CheckForLeftorRightFacing(Vector2 direction)
    {
        if(direction.x > 0 && !isFacingRight)
        {
            isFacingRight = true;
        }
        else if(direction.x < 0 && isFacingRight)
        {
           isFacingRight= false;
        }

        Flip();
    }

    private void Flip()
    {
        Vector3 targetScale = isFacingRight ? _startingPos : new Vector3(-_startingPos.x, _startingPos.y, _startingPos.z);
        transform.localScale = targetScale;
    }

    #endregion


    public bool IsPlayerActive()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        return player != null && player.activeInHierarchy;
    }



    private void OnGUI()
    {
        GUI.Label(new Rect(1000, 10, 300, 100), $"Current State: {stateMachine.currentEnemyState?.GetType().Name}");
    }
}
