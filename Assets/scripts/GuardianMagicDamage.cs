using UnityEngine;
using System.Collections.Generic;

public class GuardianMagicDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float batHitCooldown = 0.8f;
    [SerializeField] private float rootHitCooldown = 0.8f;

    private Dictionary<CaveBatAI, float> nextHitTimes =
        new Dictionary<CaveBatAI, float>();

    private Dictionary<CorruptedRootGuardianAI, float> rootHitTimes =
        new Dictionary<CorruptedRootGuardianAI, float>();

    private void OnParticleCollision(GameObject other)
    {
        // Level 1: Poisonous mushrooms
        MushroomHealth mushroom =
            other.GetComponentInParent<MushroomHealth>();

        if (mushroom != null)
        {
            mushroom.TakeDamage(damage);
        }

        // Level 2: Cave bats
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

        // Level 3: Corrupted Root Guardians
        CorruptedRootGuardianAI root =
            other.GetComponentInParent<CorruptedRootGuardianAI>();

        if (root != null)
        {
            if (rootHitTimes.TryGetValue(root, out float nextRootHitTime))
            {
                if (Time.time < nextRootHitTime)
                {
                    return;
                }
            }

            rootHitTimes[root] = Time.time + rootHitCooldown;

            root.TakeDamage(damage);
        }
    }
}