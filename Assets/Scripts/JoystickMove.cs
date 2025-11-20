using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoystickMove : MonoBehaviour
{

    public Joystick movementJoystick;
    public float playerSpeed;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        float x = movementJoystick.Direction.x;
        float y = movementJoystick.Direction.y;

        if (y > 0)
            y = 0;

        //if (movementJoystick.Direction.y != 0)
        //{
        //    rb.linearVelocity = new Vector2(movementJoystick.Direction.x * playerSpeed, movementJoystick.Direction.y * playerSpeed);
        //}
        //else
        //{
        //    rb.linearVelocity = Vector2.zero;
        //}

        rb.linearVelocity = new Vector2(x * playerSpeed, y * playerSpeed);
    }

}