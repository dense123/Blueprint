using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;// Unity's InputSystem. 

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    [SerializeField] Transform camera;

    private Vector3 input;

    public float moveSpeed;
    public float sprintSpeed;

    private Vector2 _moveDirection;

    //InputSystem action reference.
    public InputActionReference move; 
    public InputActionReference fire;
    public InputActionReference jump;
    public InputActionReference sprint;

    //jump variables
    public bool isGrounded;
    bool isPreviousGrounded;
    bool isJumping;
    public float jumpForce = 15f;
    public float fallMultiplier = 4f;
    public float baseGravityScale = 2f;

    private bool canMove = true;
    public bool CanMove // Get set method for can move boolean
    {  
        get { return canMove; }
        set { canMove = value; }
    }


    private void OnEnable()
    {
        fire.action.started += Fire;
    }

    private void OnDisable()
    {
        fire.action.started -= Fire;
    }

    private void Start()
    {
        isPreviousGrounded = isGrounded;
        if (rb == null)
            rb = GetComponent<Rigidbody>();
        if (camera == null)
            camera = Camera.main.transform;
    }

    //Just a test for button input
    private void Fire(InputAction.CallbackContext obj)
    {
        //Debug.Log("Fired");
    }

    private void OnTriggerStay(Collider collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Block"))
        {
            isGrounded = true;
            isJumping = false;
        }
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.gameObject.CompareTag("Ground") || other.gameObject.CompareTag("Block"))
    //    {
    //        isGrounded = true;
    //    }
    //}
private void OnTriggerExit(Collider other)
{
    if (other.gameObject.CompareTag("Ground") || other.gameObject.CompareTag("Block"))
    {
        isGrounded = false;
    }
}
private void FixedUpdate()
    {
        // In blueprint mode, or dead
        if (canMove == true)
        {
            if (isJumping)
            {
                if (isGrounded)
                {
                    rb.AddForce(Vector3.up * jumpForce * Time.fixedDeltaTime, ForceMode.Impulse);
                    isGrounded = false;
                }
            }

            if (rb.velocity.y < 0)
            {
                //Apply extra gravity when falling
                rb.velocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
            }
            else if (rb.velocity.y > 0 && !jump.action.IsPressed())
            {
                //BASE GRAVITY: Applied during normal ascent
                rb.AddForce(Vector3.up * Physics.gravity.y * (baseGravityScale - 1), ForceMode.Acceleration);
            }
        }

    }

    public void jumpjump(InputAction.CallbackContext obj)
    {
        if (obj.performed)
        {
            isJumping = true;
        }
    }

    void Sprint()
    {
         transform.position += sprintSpeed * input * Time.deltaTime;

    }

    private void Update()
    {
        
        if (isGrounded != isPreviousGrounded)
        {
            isPreviousGrounded = isGrounded;
        }
        if (canMove == true)
        {
            _moveDirection = move.action.ReadValue<Vector2>();
            if (AudioManager.instance != null)
            {
                if (_moveDirection != Vector2.zero)
                    AudioManager.instance.PlaySound("Footsteps");
                else
                    AudioManager.instance.StopSound("Footsteps");
            }
            else
                Debug.LogWarning("Audio Script/GameObject not found!!");

                float forwardMovement = _moveDirection.y;
            float rightMovement = _moveDirection.x;
            // Move based on where camera is facing
            Vector3 movement = (forwardMovement * camera.forward + rightMovement * camera.right) * Time.deltaTime;
            movement.y = 0f;
            input = movement.normalized;
            if (sprint.action.IsPressed())
            {
                Sprint();
            }
            else
            {
                transform.position += moveSpeed * input * Time.deltaTime;
            }

        }
    }
}
