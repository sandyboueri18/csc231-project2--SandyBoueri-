
using UnityEngine;
using System.Collections.Generic;

public class GuardianMagicDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float batHitCooldown = 0.8f;
    [SerializeField] private float rootHitCooldown = 0.8f;
    [SerializeField] private float bossHitCooldown = 0.8f;

    private Dictionary<CaveBatAI, float> nextHitTimes =
        new Dictionary<CaveBatAI, float>();

    private Dictionary<CorruptedRootGuardianAI, float> rootHitTimes =
        new Dictionary<CorruptedRootGuardianAI, float>();

    private Dictionary<CorruptedGuardianBossAI, float> bossHitTimes =
        new Dictionary<CorruptedGuardianBossAI, float>();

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

        CorruptedGuardianBossAI boss =
            other.GetComponentInParent<CorruptedGuardianBossAI>();

        if (boss != null)
        {
            if (bossHitTimes.TryGetValue(boss, out float nextBossHitTime))
            {
                if (Time.time < nextBossHitTime)
                {
                    return;
                }
            }

            bossHitTimes[boss] = Time.time + bossHitCooldown;
            boss.TakeDamage(damage);

            Debug.Log("PLAYER MAGIC HIT THE FINAL BOSS!");
        }
    }
}
