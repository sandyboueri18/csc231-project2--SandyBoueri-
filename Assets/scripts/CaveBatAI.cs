
using UnityEngine;

public class CaveBatAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public float patrolDistance = 3f;
    public float floatHeight = 0.4f;
    public float floatSpeed = 2f;

    [Header("Health and Damage")]
    public int maximumHealth = 2;
    public int contactDamage = 1;
    public float deathDuration = 0.6f;

    private Rigidbody2D body;
    private Animator animator;
    private Collider2D batCollider;

    private Vector2 startPosition;
    private float direction = 1f;
    private float elapsedTime = 0f;

    private int currentHealth;
    private bool isDead;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        batCollider = GetComponent<Collider2D>();

        startPosition = body.position;
        currentHealth = maximumHealth;
    }

    void FixedUpdate()
    {
        if (isDead)
        {
            return;
        }

        elapsedTime += Time.fixedDeltaTime;

        float nextX = body.position.x +
            direction * moveSpeed * Time.fixedDeltaTime;

        if (nextX >= startPosition.x + patrolDistance)
        {
            nextX = startPosition.x + patrolDistance;
            direction = -1f;
        }
        else if (nextX <= startPosition.x - patrolDistance)
        {
            nextX = startPosition.x - patrolDistance;
            direction = 1f;
        }

        float nextY = startPosition.y +
            Mathf.Sin(elapsedTime * floatSpeed) * floatHeight;

        body.MovePosition(new Vector2(nextX, nextY));
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isDead)
        {
            return;
        }

        ForestGuardianMovement guardian =
            other.GetComponentInParent<ForestGuardianMovement>();

        if (guardian != null && !guardian.IsDead)
        {
            guardian.TakeDamage(contactDamage);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);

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

        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.enabled = false;
        }

        animator.ResetTrigger("isHit");
        animator.SetBool("isDead", true);

        Destroy(gameObject, deathDuration);
    }

}
