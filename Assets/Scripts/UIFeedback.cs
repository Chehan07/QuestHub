using UnityEngine;
using System.Collections;

public class UIFeedback : MonoBehaviour
{
    public static UIFeedback instance;
    public RectTransform canvasTransform;
    public float punchScale = 1.05f;
    public float punchDuration = 0.12f;

    void Awake()
    {
        instance = this;
        canvasTransform.localScale = Vector3.one;
    }

    public void Punch()
    {
        StopAllCoroutines();
        StartCoroutine(PunchRoutine());
    }

    IEnumerator PunchRoutine()
    {
        canvasTransform.localScale = Vector3.one * punchScale;
        yield return new WaitForSeconds(punchDuration);
        canvasTransform.localScale = Vector3.one;
    }
}
