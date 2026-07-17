using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : PlayerState
{

    [Header("Player Dash")]
    private float _dashTimeLeft;
    public float _lastDash = -100f;
    private float _defaultGravity;

    public PlayerDashState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {

    }

    public override void EnterState()
    {
        base.EnterState();

        if (Time.time < (_lastDash + _player.dashCoolDown))
        {
            //if the cooldown isnt finished -> go back to grounded/ air state

            //if/else if/ if ternary operator
            //first it checks if the player is grounded if no -> then changes to player jump state, if yes(grounded) -> then it comes to check the middle condition check if button pressed for movement if yes -> state changes to Move or else changes to idle state

            _playerStateMachine.ChangeState(_player._isGrounded ? (Mathf.Abs(_player.MovementInputXDirection) > 0.01f ? _player._playerMoveState : _player._playerIdleState) : _player._playerJumpState);
            return;
        }

        _player._isDashing = true;
        _dashTimeLeft = _player.dashTime;
        _lastDash = Time.time;

        _defaultGravity = _player.RB.gravityScale;

        //Setting the gravity to 0 so that when dashing to stay in air
        _player.RB.gravityScale = 0;
        _player.RB.velocity = new Vector2(_player.RB.velocity.x, 0f);

        Dash();

        _player._dust.Play();
    }

    public override void ExitState()
    {
        base.ExitState();

        _player._isDashing = false;
        _player.RB.gravityScale = _defaultGravity;

        _player._dust.Play();
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        if (!_player._isDashing)
            return;

        _dashTimeLeft -= Time.deltaTime;

        var v = _player.RB.velocity;
        _player.RB.velocity = new Vector2(v.x, 0f);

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

    private void Dash()
    {
        float XMove = _player.MovementInputXDirection;

        //If the player is not moving and pressed the Dash button we will make the player to dash on the direction its facing
        if (Mathf.Abs(XMove) < 0.01f)
        {
            if(_player.IsFacingRight)
            {
                XMove = 1f;
            }
            else if(!_player.IsFacingRight)
            {
                XMove = -1f;
            }
        }

        _player.RB.velocity = new Vector2(XMove * _player.dashSpeed, 0);
    }

    private void StateTransitions()
    {
        if (_dashTimeLeft <= 0f)
        {
            //Decide where to transist after dash
            if (!_player._isGrounded)
            {
                _playerStateMachine.ChangeState(_player._playerJumpState);
            }

            else if (Mathf.Abs(_player.MovementInputXDirection) > 0.01f)
            {
                _playerStateMachine.ChangeState(_player._playerMoveState);
            }
            else
            {
                _playerStateMachine.ChangeState(_player._playerIdleState);
            }
        }

    }
}
