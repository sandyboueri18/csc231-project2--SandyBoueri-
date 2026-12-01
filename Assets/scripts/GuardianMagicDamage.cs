
using UnityEngine;
using System.Collections.Generic;

public class GuardianMagicDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float batHitCooldown = 0.8f;

    private Dictionary<CaveBatAI, float> nextHitTimes =
        new Dictionary<CaveBatAI, float>();

    private void OnParticleCollision(GameObject other)
    {
        MushroomHealth mushroom =
            other.GetComponentInParent<MushroomHealth>();

        if (mushroom != null)
        {
            mushroom.TakeDamage(damage);
        }

        CaveBatAI bat =
            other.GetComponentInParent<CaveBatAI>();

        if (bat != null)
        {
            if (nextHitTimes.TryGetValue(bat, out float nextHitTime))
            {
                if (Time.time < nextHitTime)
                {
                    return;
                }
            }

            nextHitTimes[bat] = Time.time + batHitCooldown;

            bat.TakeDamage(damage);
        }
    }
}
