using System;
using UnityEngine;

//Attached to player
//Handles physics to move player up, down, left. right and diagonal movement.

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D player_rb;
    private Vector2 moveInput;
    private Vector2 moveVelocity;
    [SerializeField]
    private float movementSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player_rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        movePlayerLateral();
    }

    private void FixedUpdate()
    {
        //apply the physics to the player
        player_rb.linearVelocity = moveVelocity;
    }

    private void movePlayerLateral()
    {
        //if A/D/->/<- are pressed move the player accordingly
        //"Horizontal" is defined in the basic Unity input system. This can be found in the
        //Project Settings
        //The line below will either return:
        //0 - no button pressed
        //1 - right arrow or d pressed
        //-1 - left arrow or a pressed

        //determine if the player pressed a button that should move their character
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(moveX, moveY).normalized;
        moveVelocity = moveInput * movementSpeed;
    }
}
