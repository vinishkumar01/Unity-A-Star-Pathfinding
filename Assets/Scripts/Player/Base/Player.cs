using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    #region Player Attributes - Part = I

    public int MaxHealth { get; set; }
    [field: SerializeField] public int CurrentHealth { get; set; }

    //dust effect
    public ParticleSystem _dust;

    public Rigidbody2D RB { get; set; }
    public bool IsFacingRight = true;

    [Header("Surrounding Check")]
    public bool _isGrounded;
    [SerializeField]private Transform _groundCheck;
    [SerializeField] private LayerMask _groundLayer;

    [Header("Facing Direction")]
    private Vector3 _defaultLocalScaleValue;

    [Header("Gravity Configs")]
    [SerializeField] private float _gravityStrength; //Downwards force (gravity) needed for the desired jumpHeight and jumpTimeToApex.
    public float _gravityScale; //Strength of the player's gravity as a multiplier of gravity (set in ProjectSettings/Physics2D).

    [Header("Jump configs")]
    public float _jumpForce;
    public bool _isJumping;

    [Header("Mario Jump Effect")]
    public float _jumpTimeCounter;

    [Header("Coyote Time")]
    public float _coyoteTimeCounter;

    [Header("Jump Buffer")]
    public float _jumpBufferTimeCounter;

    [Header("Double Jump")]
    public bool _doubleJump;

    [Header("Dash Configs")]
    public bool _isDashing;

    #endregion

    #region player Attributes - Part = II

    [Header("Surrounding and Rope Check")]
    public float groundCheckRadius = 0.5f;

    [Header("Gravity Configs")]
    public float fallGravityMult = 1.5f; //Multiplier to the player's gravityScale when falling.
    public float maxFallSpeed = 25f; //Maximum fall speed (terminal velocity) of the player when falling. clamping it
    public float fastFallGravityMult = 2f; //Larger multiplier to the player's gravityScale when they are falling and a downwards input is pressed.
                                           //Seen in games such as Celeste, lets the player fall extra fast if they wish.
    public float maxFastFallSpeed = 30f; //Maximum fall speed(terminal velocity) of the player when performing a faster fall. 

    [Header("Jump configs")]
    public float jumpHeight = 3f;
    public float jumpTimeToApex = 0.2f;

    [Header("Mario Jump Effect")]
    public float jumpTime = 0.25f;

    [Header("Coyote Time")]
    public float coyoteTime = 0.5f;

    [Header("Jump Buffer")]
    public float jumpBufferTime = 0.5f;

    //Player Move State Variables
    [Header("Movement Configs")]
    public float movementSpeed = 16f;
    public float accelerationTimeAirBorne = 0.2f;
    public float accelerationTimeGround = 0.1f;

    //Player Jump State Variables
    [Header("Double Jump")]
    public float doubleJumpForce = 25f;

    [Header("Move in Air")]
    public float airMovementSpeed = 16f;
    public float accelerationTimeAir = 0.15f;
    public float ropeSwingForceInJump = 8f;

    //Player Dash State variables
    [Header("Player Dash")]
    public float dashTime = 0.2f;
    public float dashSpeed = 50f;
    public float dashCoolDown = 2.5f;

    #endregion

    #region State Machine Variables

    public PlayerStateMachine _playerStateMachine { get; set; }

    public PlayerIdleState _playerIdleState { get; set; }
    public PlayerMoveState _playerMoveState { get; set; }
    public PlayerJumpState _playerJumpState { get; set; }
    public PlayerDashState _playerDashState { get; set; }

    #endregion


    private void Awake()
    {

        _playerStateMachine = new PlayerStateMachine();

        _playerIdleState = new PlayerIdleState(this, _playerStateMachine);
        _playerMoveState = new PlayerMoveState(this, _playerStateMachine);
        _playerJumpState = new PlayerJumpState(this, _playerStateMachine);
        _playerDashState = new PlayerDashState(this, _playerStateMachine);
    }

    private void Start()
    {
        RB = GetComponent<Rigidbody2D>();

        //Initializing the default state for the player
        _playerStateMachine.Initialize(_playerIdleState);

        _defaultLocalScaleValue = transform.localScale;
    }


    #region Inputs for Players

    public float MovementInputXDirection =>  UserInputs.instance.moveInputs.x;

    public float MovementInputYDirection => UserInputs.instance.moveInputs.y;

    public bool JumpPressed => UserInputs.instance._playerInputs.Player.Jump.WasPressedThisFrame();
    public bool JumpHeld => UserInputs.instance._playerInputs.Player.Jump.IsPressed();
    public bool JumpReleased => UserInputs.instance._playerInputs.Player.Jump.WasReleasedThisFrame();
    public bool DashPressed => UserInputs.instance._playerInputs.Player.Dash.WasPressedThisFrame();

    #endregion

    private void Update()
    {

        //Check for Ground Detection
        CheckGround();

        JumpCounters();

        if (UserInputs.instance != null)
        {
            PlayerFacing();
        }

        _playerStateMachine._currentPlayerState.FrameUpdate();
    }

    private void FixedUpdate()
    {
        GravityConfigs();

        _playerStateMachine._currentPlayerState.PhysicsUpdate();
    }

    private void LateUpdate()
    {
        _playerStateMachine._currentPlayerState.LateFrameUpdate();
    }

    #region Player gravity configs

    private void GravityConfigs()
    {
        //Calculating the gravity Strength using the below formula
        //Physics2D.gravity is been set to -30, jump height = 3, jumpTimeToApex = 0.2;
        _gravityStrength = -(2 * jumpHeight) / (jumpTimeToApex * jumpTimeToApex);

        //calculate the rigidBody's gravity Scale (i.e. gravity strength relative to Unity's gravity value)
        _gravityScale = _gravityStrength / Physics2D.gravity.y;

        //Calculate the jumpForce using the formula (InitialJumpVelocity = gravity * timeToJumpApex)
        _jumpForce = Mathf.Abs(_gravityStrength) * jumpTimeToApex;

        //Apply Force vertically when Falling
        if (RB.velocity.y < 0 && MovementInputYDirection < 0) 
        {
            //Much higher gravity pull if holding down
            SetGravityScale( _gravityScale * fastFallGravityMult);
            //lets Cap the maximum fast fall speed, so when falling over large distance we dont accelerate to insane speed
            RB.velocity = new Vector2(RB.velocity.x, Mathf.Max(RB.velocity.y, -maxFastFallSpeed));
        }
        else if(RB.velocity.y < 0)
        {
            //Higher gravity if falling 
            SetGravityScale(_gravityScale * fallGravityMult);

            //lets cap the maximum fall speed, so when falling over larger distance we dont accelerate to insanly
            RB.velocity = new Vector2(RB.velocity.x, Mathf.Max(RB.velocity.y, -maxFallSpeed));
        }
        else
        {
            SetGravityScale(_gravityScale);
        }
    }

    private void SetGravityScale(float Scale)
    {
        RB.gravityScale = Scale;
    }

    #endregion

   
    #region Player Facing Direction configs

    private void PlayerFacing()
    {
       if(MovementInputXDirection > 0)
       {
            IsFacingRight = true;
       }
       else if(MovementInputXDirection < 0)
       {
            IsFacingRight = false;
       }

        Vector3 targetScale = IsFacingRight ? _defaultLocalScaleValue : new Vector3(-_defaultLocalScaleValue.x, _defaultLocalScaleValue.y, _defaultLocalScaleValue.z);

        transform.localScale = targetScale;

        Vector3 currentTransformScale = transform.localScale;

        if(RB.velocity.x == 0)
        {
            transform.localScale = currentTransformScale;
        }

    }

    #endregion

    #region Player Jump Counters

    private void JumpCounters()
    {
        if(_isGrounded)
        {
            _coyoteTimeCounter = coyoteTime;

            //Double Jump
            _doubleJump = true;
        }
        else
        {
            _coyoteTimeCounter -= Time.deltaTime;
        }

        if (JumpPressed)
        {
            _jumpBufferTimeCounter = jumpBufferTime;   
        }
        else
        {
            _jumpBufferTimeCounter -= Time.deltaTime;
        }

        if(_isGrounded)
        {
            _jumpTimeCounter = jumpTime;
        }
    }

    #endregion

    #region Check Ground

    private void CheckGround()
    {
        _isGrounded = Physics2D.OverlapCircle(_groundCheck.transform.position, groundCheckRadius, _groundLayer);
    }

    #endregion

    #region Debugging
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(_groundCheck.position, groundCheckRadius);
    }

    #endregion

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    #region OnGUI - Prints the Player State in the screen
    private void OnGUI()
    {
        GUI.Label(new Rect(650, 10, 500, 300), $"Current State: {_playerStateMachine._currentPlayerState?.GetType().Name}");
    }
    #endregion
}
