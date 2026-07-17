using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : PlayerState
{
    [Header("Move in Air")]
    private float VelocityXSmoothing;


    private bool _jumpWasExecuted = false; // Track if the jump was performed
    private bool _hasDoubleJumped = false;

    private float _groundExitLockTime = 0.1f;

    public PlayerJumpState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {

    }

    public override void EnterState()
    {
        base.EnterState();

        _jumpWasExecuted = false;

        _groundExitLockTime = 0.1f;

        //We are calling the first jump dust here from the ground
        _player._dust.Play();
    }

    public override void ExitState()
    {
        base.ExitState();
        _jumpWasExecuted = false;
        _player._dust.Stop();
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        _groundExitLockTime -= Time.deltaTime;

            Jump();
            MovePlayerInAir();

        StateTransitions();
    }

    public override void LateFrameUpdate()
    {
        base.LateFrameUpdate();
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    private void Jump()
    {
        //Ground / coyote jump
        if (_player._jumpBufferTimeCounter > 0f && _player._coyoteTimeCounter > 0f && !_jumpWasExecuted)
        {
            _player._isJumping = true;
            _jumpWasExecuted = true;

            _player._jumpTimeCounter = _player.jumpTime;
            _player.RB.velocity = new Vector2(_player.RB.velocity.x, _player._jumpForce);

            //reset the jump Buffer Counter 
            _player._jumpBufferTimeCounter = 0f;

            //Debug.Log("Ground jump executed");
        }

        //DoubleJump Configs checking if the player is grounded, if yes then we make the doubleJumped flag to false.
        if(_player._isGrounded)
        {
            _hasDoubleJumped = false;
        }

        //Double Jump - We got to trigger only once in mid air
        else if (_player._jumpBufferTimeCounter > 0f && !_player._isGrounded && _player._doubleJump && !_hasDoubleJumped )
        {
            _player._isJumping = true;
            _player._jumpTimeCounter = _player.jumpTime;

            _player.RB.velocity = new Vector2(_player.RB.velocity.x, _player.doubleJumpForce);


            //Second Dust VFX mid air
            _player._dust.Play();

            //Flag hasDoubleJumped
            _hasDoubleJumped = true;

            //reset the jump Buffer Counter 
            _player._jumpBufferTimeCounter = 0f;
        }

        //Jump button been held/ Mario jump style (Variable height jump)
        if (_player.JumpHeld && _player._isJumping && _player._jumpTimeCounter > 0f && _player.RB.velocity.y > 0f)
        {
            _player.RB.velocity = new Vector2(_player.RB.velocity.x, _player._jumpForce);
            _player._jumpTimeCounter -= Time.deltaTime;
        }
        else if(_player._isJumping && _player._jumpTimeCounter <= 0f)
        {
            _player._isJumping = false;
        }

        //Jump button was Released
        if (_player.JumpReleased)
        {
            _player._isJumping = false;
        }
    }

    private void MovePlayerInAir()
    {
        float TargetVelocityX = _player.airMovementSpeed * _player.MovementInputXDirection;

        _player.RB.velocity = new Vector2(Mathf.SmoothDamp(_player.RB.velocity.x, TargetVelocityX, ref VelocityXSmoothing, _player.accelerationTimeAir), _player.RB.velocity.y);
    }

    private void StateTransitions()
    {
        //Transist to Dash
        if (_player.DashPressed)
        {
            _playerStateMachine.ChangeState(_player._playerDashState);
            return;
        }

        if (_groundExitLockTime <= 0f && _player._isGrounded)
        {
            if (Mathf.Abs(_player.MovementInputXDirection) > 0.01f)
            {
                _playerStateMachine.ChangeState(_player._playerMoveState);
            }
            else if (Mathf.Abs(_player.MovementInputXDirection) <= 0f)
            {
                _playerStateMachine.ChangeState(_player._playerIdleState);
            }
        }
    }
}
