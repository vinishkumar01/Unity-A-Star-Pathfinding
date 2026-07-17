using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Camera_Bind : MonoBehaviour
{
    [SerializeField] private Transform _player;

    private void Update()
    {
        transform.position = new Vector3(_player.transform.position.x , _player.transform.position.y + 4f, transform.position.z);
    }


}
