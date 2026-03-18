using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float normalForwardSpeed = 8f;
    [SerializeField] private float boostForwardSpeed = 14f;
    [SerializeField] private float maxBoostDuration = 3f;
    [SerializeField] private float horizontalSpeed = 6f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float minX = -2.5f;
    [SerializeField] private float maxX = 2.5f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Respawn")]
    [SerializeField] private Transform startPoint;
    [SerializeField] private float fallYLimit = -3f;

    private Rigidbody rb;
    private float horizontalInput;
    private bool isGrounded;
    private bool isFinished;

    private bool isBoosting;
    private float boostTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (isFinished)
        {
            return;
        }

        ReadHorizontalInput();
        CheckGround();
        HandleJump();
        HandleBoost();
        CheckFall();
    }

    private void FixedUpdate()
    {
        if (isFinished)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        float currentForwardSpeed = isBoosting ? boostForwardSpeed : normalForwardSpeed;

        Vector3 velocity = rb.linearVelocity;
        velocity.z = currentForwardSpeed;
        velocity.x = horizontalInput * horizontalSpeed;
        rb.linearVelocity = velocity;

        ClampPlayerPosition();
    }

    private void ReadHorizontalInput()
    {
        horizontalInput = 0f;

        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            horizontalInput = -1f;
        }

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            horizontalInput = 1f;
        }
    }

    private void HandleJump()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            Jump();
        }
    }

    private void HandleBoost()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && !isBoosting)
        {
            isBoosting = true;
            boostTimer = maxBoostDuration;
        }

        if (!isBoosting)
        {
            return;
        }

        boostTimer -= Time.deltaTime;

        if (boostTimer <= 0f)
        {
            isBoosting = false;
            boostTimer = 0f;
        }
    }

    private void Jump()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;
        rb.linearVelocity = velocity;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void CheckGround()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundLayer);
    }

    private void ClampPlayerPosition()
    {
        Vector3 position = rb.position;
        position.x = Mathf.Clamp(position.x, minX, maxX);
        rb.position = position;
    }

    private void CheckFall()
    {
        if (transform.position.y < fallYLimit)
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        if (startPoint == null)
        {
            return;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        isBoosting = false;
        boostTimer = 0f;

        transform.position = startPoint.position;
    }

    public void Finish()
    {
        isFinished = true;
        isBoosting = false;
        boostTimer = 0f;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Respawn();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }
}