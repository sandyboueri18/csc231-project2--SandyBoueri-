
using UnityEngine;
using System.Collections;

public class EnchantedPortal : MonoBehaviour
{
    public Animator portalAnimator;
    public LevelCompleteManager levelCompleteManager;

    [SerializeField] private float completionDelay = 0f;

    private bool isCompleting = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCompleting)
        {
            return;
        }

        if (other.GetComponent<ForestGuardianMovement>() != null)
        {
            if (portalAnimator.GetBool("isActivated"))
            {
                isCompleting = true;

                StartCoroutine(CompleteLevel());
            }
        }
    }

    private IEnumerator CompleteLevel()
    {
        yield return new WaitForSeconds(completionDelay);

        Debug.Log("LEVEL COMPLETE!");

        levelCompleteManager.ShowLevelComplete();
    }
}
