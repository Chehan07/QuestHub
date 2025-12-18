using UnityEngine;
using System.Collections;

public class UIFeedback : MonoBehaviour
{
    public static UIFeedback instance;

    public RectTransform canvasTransform;
    public float punchScale = 1.05f;
    public float punchDuration = 0.15f;

    private Vector3 originalScale;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (canvasTransform == null)
            canvasTransform = GetComponent<RectTransform>();

        originalScale = canvasTransform.localScale;
    }

    public void Punch()
    {
        StopAllCoroutines();
        StartCoroutine(PunchRoutine());
    }

    IEnumerator PunchRoutine()
    {
        canvasTransform.localScale = originalScale * punchScale;
        yield return new WaitForSeconds(punchDuration);
        canvasTransform.localScale = originalScale;
    }
}
