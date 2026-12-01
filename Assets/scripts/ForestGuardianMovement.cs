
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class ForestGuardianMovement : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    [Header("Magic Attack")]
    [SerializeField] private ParticleSystem guardianMagicAttack;

    [Header("Health")]
    [SerializeField] private int maximumHealth = 5;
    [SerializeField] private float damageCooldown = 1f;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip landingSound;
    [SerializeField] private AudioClip hurtSound;

    private bool wasGrounded;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField, Min(1)] private int maximumJumps = 2;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.1f;

    [Header("Fall Detection")]
    [SerializeField] private float fallLimit = -15f;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction attackAction;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    private bool jumpRequested;
    private int jumpsRemaining = 1;
    private bool isDead;
    private int currentHealth;
    private float nextDamageTime;

    public bool IsDead => isDead;
    public int CurrentHealth => currentHealth;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maximumHealth;

        if (inputActions == null)
        {
            Debug.LogError("Assign ForestGuardianActions!");
            enabled = false;
            return;
        }

        InputActionMap playerActions =
            inputActions.FindActionMap("Player", true);

        jumpAction = playerActions.FindAction("Jump", true);
        moveAction = playerActions.FindAction("Move", true);
        attackAction = playerActions.FindAction("Attack", true);
    }

    private void OnEnable()
    {
        jumpAction?.Enable();
        moveAction?.Enable();
        attackAction?.Enable();
    }

    private void OnDisable()
    {
        jumpAction?.Disable();
        moveAction?.Disable();
        attackAction?.Disable();

        jumpRequested = false;
    }

    private void Update()
    {
        if (!isDead && transform.position.y < fallLimit)
        {
            FallDeath();
            return;
        }

        horizontalInput = isDead ? 0f : moveAction.ReadValue<float>();

        bool isOnGround = isGrounded();

        if (!isDead && isOnGround && !wasGrounded)
        {
            audioSource.PlayOneShot(landingSound);
        }

        wasGrounded = isOnGround;

        if (!isDead && attackAction.WasPressedThisFrame())
        {
            if (guardianMagicAttack != null)
            {
                var shape = guardianMagicAttack.shape;

                if (spriteRenderer.flipX)
                {
                    shape.rotation = new Vector3(0f, -90f, 0f);

                    guardianMagicAttack.transform.localRotation =
                        Quaternion.Euler(0f, 0f, 26f);

                    guardianMagicAttack.transform.localPosition =
                        new Vector3(-3.84f, 0.68f, 0f);
                }
                else
                {
                    shape.rotation = new Vector3(0f, 90f, 0f);

                    guardianMagicAttack.transform.localRotation =
                        Quaternion.Euler(0f, 0f, -26f);

                    guardianMagicAttack.transform.localPosition =
                        new Vector3(3.84f, 0.68f, 0f);
                }

                guardianMagicAttack.Play();
            }
        }

        if (!isDead && jumpAction.WasPressedThisFrame())
        {
            Debug.Log("Space detected!");
            Debug.Log("Jumps remaining: " + jumpsRemaining);
            Debug.Log("Grounded: " + isGrounded());

            jumpRequested = true;
        }

        bool isFalling =
            !isDead && !isOnGround &&
            body.linearVelocity.y < -0.1f;

        animator.SetFloat("speed", Mathf.Abs(horizontalInput));
        animator.SetBool("isGrounded", isOnGround);
        animator.SetBool("isFalling", isFalling);
        animator.SetBool("isDead", isDead);

        if (!isDead && Mathf.Abs(horizontalInput) > 0.05f)
        {
            spriteRenderer.flipX = horizontalInput < 0f;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0 || Time.time < nextDamageTime)
        {
            return;
        }

        nextDamageTime = Time.time + damageCooldown;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        audioSource.PlayOneShot(hurtSound);

        StartCoroutine(HitFlash());

        if (currentHealth <= 0)
        {
            isDead = true;
            horizontalInput = 0f;
            jumpRequested = false;

            body.linearVelocity = Vector2.zero;

            animator.SetBool("isFalling", false);
            animator.SetBool("isDead", true);
        }

        Debug.Log(currentHealth);
    }

    private void FallDeath()
    {
        currentHealth = 0;
        isDead = true;
        horizontalInput = 0f;
        jumpRequested = false;

        body.linearVelocity = Vector2.zero;

        animator.SetBool("isFalling", false);
        animator.SetBool("isDead", true);

        Debug.Log("Guardian fell into the void!");
    }

    public void Revive()
    {
        currentHealth = maximumHealth;
        isDead = false;
        jumpsRemaining = 1;
        nextDamageTime = 0f;

        horizontalInput = 0f;
        jumpRequested = false;

        spriteRenderer.color = Color.white;

        animator.SetBool("isDead", false);
        animator.SetBool("isFalling", false);
        animator.SetBool("isGrounded", true);
        animator.SetFloat("speed", 0f);

        animator.Play("Idle", 0, 0f);
        animator.Update(0f);
    }

    private IEnumerator HitFlash()
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSecondsRealtime(0.15f);

        spriteRenderer.color = Color.white;
    }

    private void FixedUpdate()
    {
        if (isGrounded())
        {
            jumpsRemaining = maximumJumps;
        }
        else if (jumpsRemaining >= maximumJumps)
        {
            jumpsRemaining = maximumJumps - 1;
        }

        float movement = isDead ? 0f : horizontalInput * moveSpeed;

        body.linearVelocity =
            new Vector2(movement, body.linearVelocity.y);

        if (jumpRequested)
        {
            if (!isDead && jumpsRemaining > 0)
            {
                body.linearVelocity =
                    new Vector2(body.linearVelocity.x, jumpForce);

                jumpsRemaining--;

                audioSource.PlayOneShot(jumpSound);
            }

            jumpRequested = false;
        }
    }

    private bool isGrounded()
    {
        if (groundCheck == null)
        {
            return false;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            groundCheck.position, groundCheckRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Ground") &&
                !hit.isTrigger &&
                hit.attachedRigidbody != body)
            {
                MovingPlatform platform =
                    hit.GetComponentInParent<MovingPlatform>();

                float groundVelocityY = platform != null
                    ? platform.PlatformVelocity.y
                    : 0f;

                float relativeVelocityY =
                    body.linearVelocity.y - groundVelocityY;

                if (relativeVelocityY <= 0.5f)
                {
                    return true;
                }
            }
        }

        return false;
    }

}
