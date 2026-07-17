using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveState : PlayerState
{
    [Header("Movement Configs")]
    private float VelocityXSmoothing;

    public PlayerMoveState(Player player, PlayerStateMachine playerStateMachine) : base(player, playerStateMachine)
    {

    }

    public override void EnterState()
    {
        base.EnterState();

        if (_player._isGrounded)
        {
            _player._dust.Play();
        }
    }

    public override void ExitState()
    {
        base.ExitState();


        _player._dust.Stop();
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        //Dust Effect
        if(_player._isGrounded)
        {
            _player._dust.Play();
        }

        MovePlayer();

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

    private void MovePlayer()
    {
        float TargetVelocityX = _player.movementSpeed * _player.MovementInputXDirection;

        _player.RB.velocity = new Vector2(Mathf.SmoothDamp(_player.RB.velocity.x, TargetVelocityX, ref VelocityXSmoothing, (_player._isGrounded) ? _player.accelerationTimeGround : _player.accelerationTimeAirBorne), _player.RB.velocity.y);
    }

    

    private void StateTransitions()
    {
        //Transit to idle
        if (Mathf.Abs(_player.MovementInputXDirection) <= 0.01f)
        {
            _playerStateMachine.ChangeState(_player._playerIdleState);
        }

        //Transit to Jump
        if (_player.JumpPressed)
        {
            _playerStateMachine.ChangeState(_player._playerJumpState);
        }

        //Transist to Dash
        if (_player.DashPressed)
        {
            _playerStateMachine.ChangeState(_player._playerDashState);
        }
    }
}
