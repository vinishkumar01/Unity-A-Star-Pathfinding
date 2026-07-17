using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using System.Linq;


public class UserInputs : MonoBehaviour
{
    public static UserInputs instance;

    //This represents the value that the playerControls that pass in (Example: when we press A in keyborad here it passes it as -1 in X)
    [HideInInspector] public Vector2 moveInputs;
    [HideInInspector] public PlayerInputsScheme _playerInputs;

    private void Awake()
    {
        instance = this;

        _playerInputs = new PlayerInputsScheme();

        _playerInputs.Player.Move.performed += ctx =>
        {
            moveInputs = ctx.ReadValue<Vector2>();
        };
    }

    private void OnEnable()
    {
        _playerInputs.Enable();
    }

   

    private void OnDisable()
    {
        if(_playerInputs != null)
        {
            _playerInputs.Disable();
        }
    }
}
