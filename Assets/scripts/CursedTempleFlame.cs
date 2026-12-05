using UnityEngine;
using System.Collections;

public class CursedTempleFlame : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject flame;
    [SerializeField] private GameObject warningSparks;

    [Header("Timing")]
    [SerializeField] private float inactiveTime = 2f;
    [SerializeField] private float warningTime = 0.5f;
    [SerializeField] private float activeTime = 2f;
    [SerializeField] private float startDelay = 0f;

    private void Start()
    {
        flame.SetActive(false);
        warningSparks.SetActive(false);

        StartCoroutine(FlameCycle());
    }

    private IEnumerator FlameCycle()
    {
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            // Phase 1: Safe
            flame.SetActive(false);
            warningSparks.SetActive(false);

            yield return new WaitForSeconds(inactiveTime);

            // Phase 2: Warning
            warningSparks.SetActive(true);

            yield return new WaitForSeconds(warningTime);

            // Phase 3: Active
            warningSparks.SetActive(false);
            flame.SetActive(true);

            yield return new WaitForSeconds(activeTime);
        }
    }
}