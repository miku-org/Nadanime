using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private InputActionAsset inputActions;
    private InputActionMap playerActionMap;
    private Rigidbody rb;
    private Vector2 walkVector;
    private float walkSpeed = 5f;
    private float jumpForce = 20f;
    private float gravityMultiplier = 5f;
    private bool isGrounded = true;
    private bool isDashing = false;
    private float dashSpeed = 20f;
    private float dashDuration = 0.2f;
    private float dashCooldown = 2f;
    private bool canDash = true;

    //public AudioClip walk_sfx;
    //private AudioSource audio_source;

    void Awake()
    {
        playerActionMap = inputActions.FindActionMap("Player");
        rb = GetComponent<Rigidbody>();
        //audio_source = GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        walkVector = playerActionMap.FindAction("Move").ReadValue<Vector2>();

        if (playerActionMap.FindAction("Jump").WasPressedThisFrame()
            && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            SoundEffects.PlayJump();
        }

        if (playerActionMap.FindAction("Dash").WasPressedThisFrame()
            && !isDashing && isGrounded && canDash)
        {
            StartCoroutine(Dash());
            SoundEffects.PlayDash();
        }
    }

    void FixedUpdate()
    {
        if (rb.linearVelocity.y != 0)
        {
            rb.AddForce(
                Physics.gravity * (gravityMultiplier - 1f),
                ForceMode.Acceleration
            );
        }

        if (isDashing)
            return;

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 walkDirection =
            cameraForward * walkVector.y +
            cameraRight * walkVector.x;

        walkDirection = Vector3.ClampMagnitude(walkDirection, 1f);

        Vector3 movement = walkDirection * walkSpeed;

        rb.linearVelocity = new Vector3(
            movement.x,
            rb.linearVelocity.y,
            movement.z
        );
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private System.Collections.IEnumerator Dash()
    {
        isDashing = true;
        canDash = false;

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 dashDirection =
            cameraForward * walkVector.y +
            cameraRight * walkVector.x;

        if (dashDirection == Vector3.zero)
            dashDirection = cameraForward;

        dashDirection.Normalize();

        float dashTimer = 0f;

        while (dashTimer < dashDuration)
        {
            rb.linearVelocity = new Vector3(
                dashDirection.x * dashSpeed,
                rb.linearVelocity.y,
                dashDirection.z * dashSpeed
            );

            dashTimer += Time.fixedDeltaTime;

            yield return new WaitForFixedUpdate();
        }

        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);

        canDash = true;
    }

    private void OnEnable()
    {
        playerActionMap?.Enable();
    }

    private void OnDisable()
    {
        playerActionMap?.Disable();
    }
}