
using UnityEngine;
using System.Collections;

public class CorruptedGuardianBossAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Boss Health")]
    [SerializeField] private int maximumHealth = 20;
    private int currentHealth;
    private bool isDead = false;

    [Header("Movement")]
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private float phaseTwoSpeed = 3f;
    [SerializeField] private float stoppingDistance = 3f;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckDistance = 1.5f;
    private Vector3 groundCheckPosition;

    [Header("Ground Slam Attack")]
    [SerializeField] private Transform groundSlamPoint;
    [SerializeField] private float attackRange = 4.5f;
    [SerializeField] private float attackRadius = 2f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float impactDelay = 0.8f;
    [SerializeField] private float attackCooldown = 3f;

    private bool isAttacking = false;
    private float nextAttackTime = 0f;

    [Header("Boss Phases")]
    private bool phaseTwo = false;

    private int direction = 1;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (groundCheck != null)
        {
            groundCheckPosition = groundCheck.localPosition;
        }

        currentHealth = maximumHealth;

        if (player == null)
        {
            ForestGuardianMovement guardian =
                FindAnyObjectByType<ForestGuardianMovement>();

            if (guardian != null)
            {
                player = guardian.transform;
            }
        }
    }

    private void FixedUpdate()
    {
        if (isDead || player == null)
        {
            StopMovement();
            return;
        }

        if (isAttacking)
        {
            StopMovement();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > detectionRange)
        {
            StopMovement();
            return;
        }

        FacePlayer();

        if (distance <= attackRange &&
            Time.time >= nextAttackTime)
        {
            StartCoroutine(GroundSlam());
            return;
        }

        if (distance <= stoppingDistance)
        {
            StopMovement();
            return;
        }

        if (!HasGroundAhead())
        {
            StopMovement();
            return;
        }

        float speed = phaseTwo ? phaseTwoSpeed : movementSpeed;

        body.linearVelocity = new Vector2(
            direction * speed,
            body.linearVelocity.y
        );

        animator.SetBool("isWalking", true);
    }

    private void StopMovement()
    {
        body.linearVelocity = new Vector2(
            0f,
            body.linearVelocity.y
        );

        animator.SetBool("isWalking", false);
    }

    private void FacePlayer()
    {
        direction = player.position.x >= transform.position.x ? 1 : -1;

        spriteRenderer.flipX = direction < 0;

        if (groundCheck != null)
        {
            groundCheck.localPosition = new Vector3(
                Mathf.Abs(groundCheckPosition.x) * direction,
                groundCheckPosition.y,
                groundCheckPosition.z
            );
        }

        if (groundSlamPoint != null)
        {
            Vector3 position = groundSlamPoint.localPosition;

            groundSlamPoint.localPosition = new Vector3(
                Mathf.Abs(position.x) * direction,
                position.y,
                position.z
            );
        }
    }

    private IEnumerator GroundSlam()
    {
        isAttacking = true;

        StopMovement();

        animator.SetTrigger("groundSlam");

        Debug.Log("THE CORRUPTED GUARDIAN IS PREPARING A GROUND SLAM!");

        yield return new WaitForSeconds(impactDelay);

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            groundSlamPoint.position,
            attackRadius
        );

        foreach (Collider2D hit in hits)
        {
            ForestGuardianMovement guardian =
                hit.GetComponentInParent<ForestGuardianMovement>();

            if (guardian != null)
            {
                guardian.TakeDamage(attackDamage);

                Debug.Log("GROUND SLAM HIT THE GUARDIAN!");
            }
        }

        yield return new WaitForSeconds(0.4f);

        isAttacking = false;

        nextAttackTime = Time.time + attackCooldown;
    }

    private bool HasGroundAhead()
    {
        if (groundCheck == null)
        {
            return false;
        }

        RaycastHit2D[] hits = Physics2D.RaycastAll(
            groundCheck.position,
            Vector2.down,
            groundCheckDistance
        );

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.CompareTag("Ground") &&
                !hit.collider.isTrigger &&
                hit.collider.attachedRigidbody != body)
            {
                return true;
            }
        }

        return false;
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        Debug.Log("Boss Health: " + currentHealth + " / " + maximumHealth);

        if (!phaseTwo && currentHealth <= maximumHealth / 2)
        {
            EnterPhaseTwo();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("isHit");
        }
    }

    private void EnterPhaseTwo()
    {
        phaseTwo = true;

        Debug.Log("THE CORRUPTED GUARDIAN ENTERED PHASE TWO!");

        phaseTwoSpeed = 3f;
        attackCooldown = 2f;
    }

    private void Die()
    {
        isDead = true;
        StopAllCoroutines();

        body.linearVelocity = Vector2.zero;
        body.gravityScale = 0f;

        animator.SetBool("isWalking", false);
        animator.SetBool("isDead", true);

        GetComponent<Collider2D>().enabled = false;

        Debug.Log("THE CORRUPTED GUARDIAN HAS BEEN DEFEATED!");
    }

    public bool IsDead()
    {
        return isDead;
    }

    public bool IsPhaseTwo()
    {
        return phaseTwo;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundSlamPoint != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(
                groundSlamPoint.position,
                attackRadius
            );
        }
    }
}
