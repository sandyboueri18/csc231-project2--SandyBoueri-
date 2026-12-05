using UnityEngine;

public class CursedFlameDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnTriggerStay2D(Collider2D other)
    {
        Debug.Log("Flame touched: " + other.name);

        ForestGuardianMovement player = other.GetComponentInParent<ForestGuardianMovement>();

        if (player != null)
        {
            Debug.Log("Player detected by flame!");

            player.TakeDamage(damage);
        }
    }
}