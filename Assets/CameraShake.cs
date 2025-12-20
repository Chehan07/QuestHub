using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake instance;

    Vector3 originalPos;

    void Awake()
    {
        instance = this;
        originalPos = transform.localPosition;
    }

    public void Shake(float intensity = 0.15f, float duration = 0.15f)
    {
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine(intensity, duration));
    }

    IEnumerator ShakeRoutine(float intensity, float duration)
    {
        float time = 0f;

        while (time < duration)
        {
            transform.localPosition = originalPos + (Vector3)Random.insideUnitCircle * intensity;
            time += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
    }
}
