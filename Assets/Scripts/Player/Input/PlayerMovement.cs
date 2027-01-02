using System;
using System.Timers;
using Unity.Cinemachine;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;

public class PlayerMovement : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float runSpeed;
    [SerializeField] private float walkSpeed;
    [SerializeField] private float crounchSpeed;
    [Header("Jump")] 
    [SerializeField] private float jumpHeight;
    [Header("Reference")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private CinemachineCamera mainCamera;
    [Header("Debugger")]
    [SerializeField] private float currentSpeed;
    [SerializeField] private bool isGrounded;
    [SerializeField] private bool isRunning;
    [SerializeField] private bool isWalking;
    [SerializeField] private bool isCrounched; 
    
    private Vector2 moveInput;
    private Vector3 forward;
    private Vector3 right;
    [FormerlySerializedAs("playerPostion")] [SerializeField] private GameObject playerPosition;
    [SerializeField] private float groundedHeight;
    [SerializeField] private LayerMask floorMask;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void FixedUpdate()
    {
        HandleMovement();
        Vector3 boxSize = new Vector3(0.2f, groundedHeight, 0.2f);
        isGrounded = Physics.CheckBox(playerPosition.transform.position, boxSize, new quaternion(0,0,0,0) ,  floorMask);
    }
    
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        tryJump();
        Debug.Log("tryJump");
    }

    private void tryJump()
    {
        if (isGrounded)
        {
            controller.Move(Vector3.up * jumpHeight);
        }
    }

    public void OnCrouch(InputValue value)
    {
        if (value.isPressed)
        {
            startCrouching();
        }
        else
        {
            stopCrouching();
        }
        
    }
    private void startCrouching()
    {
        isCrounched = true;
    }

    private void stopCrouching()
    {
        isCrounched = false;
    }

    public void OnSprint(InputValue value)
    {
        if (value.isPressed)
        {
            isRunning = true;
        }
        else
        {
            isRunning = false;
        }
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

        Vector3 camForward = mainCamera.transform.forward;
        Vector3 camRight = mainCamera.transform.right;
        
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();
        
        Vector3 moveDirection = (camForward * moveInput.y) + (camRight * moveInput.x);
        
        Vector3 targetVelocity = moveDirection * currentSpeed;
        
        controller.Move(targetVelocity * Time.deltaTime);
    }
}
