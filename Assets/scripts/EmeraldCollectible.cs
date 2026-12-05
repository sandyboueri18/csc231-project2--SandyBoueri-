using UnityEngine;

public class EmeraldCollectible : MonoBehaviour
{
    public Animator portalAnimator;
    public CrystalCounter crystalCounter;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip collectSound;

    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem pickupParticles;

    [Header("Crystal Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Portal Settings")]
    [SerializeField] private bool requiresBossDefeat = false;

    private int collectedCrystals = 0;

    public bool AllCrystalsCollected
    {
        get
        {
            return spawnPoints.Length > 0 &&
                   collectedCrystals >= spawnPoints.Length;
        }
    }

    private void Start()
    {
        if (spawnPoints.Length > 0)
        {
            transform.position = spawnPoints[0].position;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (AllCrystalsCollected)
        {
            return;
        }

        if (other.GetComponent<ForestGuardianMovement>() != null)
        {
            collectedCrystals++;

            crystalCounter.CollectCrystal();
            audioSource.PlayOneShot(collectSound);

            if (pickupParticles != null)
            {
                pickupParticles.transform.position = transform.position;
                pickupParticles.Emit(25);
            }

            Debug.Log("Crystal Collected: " + collectedCrystals);

            if (AllCrystalsCollected)
            {
                if (!requiresBossDefeat && portalAnimator != null)
                {
                    portalAnimator.SetBool("isActivated", true);

                    Debug.Log("Portal Activated!");
                }

                Debug.Log("All Crystals Collected!");

                gameObject.SetActive(false);
            }
            else
            {
                MoveCrystal();
            }
        }
    }

    private void MoveCrystal()
    {
        transform.position =
            spawnPoints[collectedCrystals].position;

        Debug.Log("Crystal moved to: " +
            spawnPoints[collectedCrystals].name);
    }
}