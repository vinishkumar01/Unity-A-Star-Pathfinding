using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTestScript : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 10f;
    private float smoothxVelocity;
    private float smoothTime = 0.1f;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        float xMovement = Input.GetAxis("Horizontal");

        float playerTargetVelocity = xMovement * playerSpeed;

        //Applying Smooth damp so that the movement feels natural
        rb.velocity = new Vector2(Mathf.SmoothDamp(rb.velocity.x, playerTargetVelocity,ref smoothxVelocity, smoothTime), rb.velocity.y);

        if(Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = new Vector2(rb.velocity.x, 10f);
        }
    }
}
