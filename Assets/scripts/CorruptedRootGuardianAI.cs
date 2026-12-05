using UnityEngine;

public class CorruptedRootGuardianAI : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float groundCheckDistance = 0.5f;
    [SerializeField] private float wallCheckDistance = 0.3f;
    [SerializeField] private float flipCooldown = 0.3f;


    [Header("Health and Damage")]
    [SerializeField] private int maximumHealth = 3;
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float deathDuration = 1f;

    private Rigidbody2D body;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float nextFlipTime = 0f;
    private int currentHealth;
    private int direction = 1;
    private bool isDead = false;

    private Vector3 groundCheckPosition;
    private Vector3 wallCheckPosition;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maximumHealth;

        groundCheckPosition = groundCheck.localPosition;
        wallCheckPosition = wallCheck.localPosition;
    }

    private void FixedUpdate()
    {
        if (isDead)
        {
            return;
        }

       
        bool groundAhead = HasGround( groundCheck.position, Vector2.down, groundCheckDistance );

        bool wallAhead = HasGround( wallCheck.position,Vector2.right * direction, wallCheckDistance );
        Debug.Log("Ground Ahead: " + groundAhead + " | Wall Ahead: " + wallAhead);
        if ((!groundAhead || wallAhead) && Time.time >= nextFlipTime)
        {
            Flip();

            nextFlipTime = Time.time + flipCooldown;
        }

        body.linearVelocity = new Vector2(direction * moveSpeed, body.linearVelocity.y );
        animator.SetBool("isWalking", true);
    }

    private bool HasGround(Vector2 origin, Vector2 rayDirection, float distance)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll( origin, rayDirection,distance);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.CompareTag("Ground") && !hit.collider.isTrigger&& hit.collider.attachedRigidbody != body)
            {
                return true;
            }
        }

        return false;
    }

    private void Flip()
    {
        direction *= -1;

        spriteRenderer.flipX = direction < 0;

        groundCheck.localPosition = new Vector3( Mathf.Abs(groundCheckPosition.x) * direction, groundCheckPosition.y, groundCheckPosition.z );

        wallCheck.localPosition = new Vector3( Mathf.Abs(wallCheckPosition.x) * direction, wallCheckPosition.y,  wallCheckPosition.z );
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("isHit");
        }
    }

    private void Die()
    {
        
        isDead = true;

        body.linearVelocity = Vector2.zero;
        body.gravityScale = 0f;

        animator.SetBool("isWalking", false);
        animator.ResetTrigger("isHit");
        animator.SetBool("isDead", true);

        GetComponent<Collider2D>().enabled = false;

        animator.Play("Root_Death", 0, 0f);

        Destroy(gameObject, deathDuration);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        DamagePlayer(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        DamagePlayer(collision);
    }

    private void DamagePlayer(Collision2D collision)
    {
        if (isDead)
        {
            return;
        }

        ForestGuardianMovement player =
            collision.gameObject
            .GetComponent<ForestGuardianMovement>();

        if (player != null)
        {
            player.TakeDamage(contactDamage);
        }
    }
}