using UnityEngine;

public class Player : MonoBehaviour
{
    public float jumpForce = 5f;
    public float moveSpeed = 2.5f;
    public float minZ = -2.5f;
    public float maxZ = 2.5f;
    private Rigidbody rb;
    private GameManager gameManager;
    private AudioSource jumpAudioSource;
    private AudioSource hitAudioSource;
    private Animator animator;
    private ParticleSystem jumpParticles;
    private Vector2 touchStartPos;
    private float swipeThreshold = 50f;
    private bool isSwiping;
    private float moveInput;
    private bool shouldJump;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        jumpAudioSource = GetComponent<AudioSource>();
        hitAudioSource = GetComponents<AudioSource>()[1];
        animator = GetComponent<Animator>();
        jumpParticles = GetComponentInChildren<ParticleSystem>();
        gameManager = FindObjectOfType<GameManager>();
        isGrounded = true;

        // Включаем анимацию бега
        if (animator != null)
        {
            animator.SetBool("IsRunning", true);
        }
    }

    void FixedUpdate()
    {
        if (gameManager == null || gameManager.GetIsGameOver())
        {
            moveInput = 0f;
            if (animator != null)
            {
                animator.SetBool("IsRunning", false);
            }
            return;
        }

        // Управление через клавиатуру
        moveInput = Input.GetAxis("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Debug.Log("Space pressed and player is grounded! Should jump.");
            shouldJump = true;
        }

        // Управление через сенсорный экран
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                touchStartPos = touch.position;
                isSwiping = true;
            }
            else if (touch.phase == TouchPhase.Moved && isSwiping)
            {
                Vector2 swipeDelta = touch.position - touchStartPos;
                if (Mathf.Abs(swipeDelta.x) > swipeThreshold)
                {
                    moveInput = swipeDelta.x > 0 ? 1f : -1f;
                }
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                Vector2 swipeDelta = touch.position - touchStartPos;
                if (Mathf.Abs(swipeDelta.x) < swipeThreshold && Mathf.Abs(swipeDelta.y) < swipeThreshold && isGrounded)
                {
                    Debug.Log("Tap detected and player is grounded! Should jump.");
                    shouldJump = true;
                }
                isSwiping = false;
            }
        }

        // Движение влево/вправо
        Vector3 newPosition = rb.position + Vector3.forward * moveInput * moveSpeed * Time.fixedDeltaTime;
        newPosition.z = Mathf.Clamp(newPosition.z, minZ, maxZ);
        rb.MovePosition(newPosition);

        // Прыжок
        if (shouldJump)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpAudioSource.Play();
            if (jumpParticles != null) jumpParticles.Play();
            Handheld.Vibrate();
            if (animator != null)
            {
                animator.SetTrigger("JumpTrigger");
            }
            shouldJump = false;
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Collision with Ground detected! Setting isGrounded to true.");
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Left the ground! Setting isGrounded to false.");
            isGrounded = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Collided with: {other.gameObject.name}, Tag: {other.gameObject.tag}");
        if (other.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over!");
            hitAudioSource.Play();
            Handheld.Vibrate();
            if (animator != null) animator.enabled = false;
            if (gameManager != null) gameManager.GameOver();
        }
    }
}