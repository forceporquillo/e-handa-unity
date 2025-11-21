using UnityEngine;
using System.Collections;

public class FloodScaleController : MonoBehaviour
{
    [Header("Flood Object")]
    public Transform floodObject;

    [Header("Slow Flood Settings")]
    public float slowTargetY = 9.24f;
    public float slowDuration = 60f; // 1 minute

    [Header("Fast Flood Settings")]
    public float fastTargetY = 7.35f;
    public float fastDuration = 3f; // 3 seconds

    private Coroutine currentRoutine = null;

    // -----------------------------
    // 1) NPC dialog finished → Start slow rise
    // -----------------------------
    public void StartSlowFlood()
    {
        // Start slow only if no fast rise is happening
        if (currentRoutine == null)
        {
            currentRoutine = StartCoroutine(ScaleFlood(slowTargetY, slowDuration, false));
        }
    }

    // -----------------------------
    // 2) Teleport → quick rise to 7.35 then continue slow flood
    // -----------------------------
    public void StartFastFlood()
    {
        // Stop slow flood if it is running
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        // Start fast rise, then resume slow after
        currentRoutine = StartCoroutine(ScaleFlood(fastTargetY, fastDuration, true));
    }

    // -----------------------------
    // Combined flood scaling logic
    // -----------------------------
    private IEnumerator ScaleFlood(float targetY, float duration, bool continueSlowAfter)
    {
        Vector3 start = floodObject.localScale;
        Vector3 end = new Vector3(start.x, targetY, start.z);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            floodObject.localScale = Vector3.Lerp(start, end, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        floodObject.localScale = end;

        // After fast flood → resume slow flood
        if (continueSlowAfter)
        {
            // Continue slow flood ONLY if not already at max
            if (floodObject.localScale.y < slowTargetY)
            {
                yield return new WaitForSeconds(0.2f); // tiny delay for smoothness
                currentRoutine = StartCoroutine(
                    ScaleFlood(slowTargetY, slowDuration, false)
                );
                yield break;
            }
        }

        currentRoutine = null;
    }
}
