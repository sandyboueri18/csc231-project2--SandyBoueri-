using UnityEngine;
using System.Collections;

public class DisappearingPlatform : MonoBehaviour
{
    [Header("Platform Settings")]
    public float warningTime = 1f;
    public float disappearTime = 2f;
    public float flashInterval = 0.1f;

    private SpriteRenderer spriteRenderer;
    private Collider2D platformCollider;
    private bool isDisappearing = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        platformCollider = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<ForestGuardianMovement>() != null
            && !isDisappearing)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    StartCoroutine(DisappearPlatform());
                    break;
                }
            }
        }
    }

    private IEnumerator DisappearPlatform()
    {
        isDisappearing = true;

        float elapsedTime = 0f;

        // Flash before disappearing
        while (elapsedTime < warningTime)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(flashInterval);

            elapsedTime += flashInterval;
        }

        // Make the platform disappear
        spriteRenderer.enabled = false;
        platformCollider.enabled = false;

        yield return new WaitForSeconds(disappearTime);

        // Restore the platform
        spriteRenderer.enabled = true;
        platformCollider.enabled = true;

        isDisappearing = false;
    }
}
