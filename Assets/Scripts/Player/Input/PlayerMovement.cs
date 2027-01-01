using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float runSpeed;
    [SerializeField] private float walkSpeed;
    [SerializeField] private float crounchSpeed;
    [Header("Jump")] 
    [SerializeField] private float jumpHeight;
    [Header("Reference")]
    [SerializeField] private Rigidbody rb;
    
    private Vector2 moveInput;
    private float currentSpeed;
    private bool isGrounded;
    private bool isRunning;
    private bool isWalking;
    private bool isCrounched;

    private void awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    
    public void OnCrouch(InputValue value)
    {
        isCrounched = value.isPressed;
    }
    
    public void OnSprint(InputValue value)
    {
        isRunning = value.isPressed;
    }

    private void HandleMovement()
    {
        currentSpeed = walkSpeed;
        
        if (isCrounched)
        {
            currentSpeed = crounchSpeed;
        }
        else if (isRunning)
        {
            currentSpeed = runSpeed;
        }
        
        
        
        rb.linearVelocity = new Vector3(moveInput.x * currentSpeed , 0 , moveInput.y * currentSpeed);
    }
}
