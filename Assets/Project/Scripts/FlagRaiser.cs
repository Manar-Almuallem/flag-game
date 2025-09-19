using UnityEngine;
using System.Collections;

public class FlagRaiser : MonoBehaviour
{
    [Header("Refs")]
    public Transform flag;          // Plane أو مجسم العلم
    public Transform loweredPoint;  // نقطة البداية (أسفل)
    public Transform raisedPoint;   // نقطة النهاية (أعلى)

    [Header("Anim")]
    public float duration = 1.5f;
    public AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1);

    public void Raise()
    {
        if (!flag || !loweredPoint || !raisedPoint) return;
        StopAllCoroutines();
        StartCoroutine(RaiseRoutine());
    }

    IEnumerator RaiseRoutine()
    {
        Vector3 a = loweredPoint.position;
        Vector3 b = raisedPoint.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            flag.position = Vector3.Lerp(a, b, ease.Evaluate(t));
            yield return null;
        }
        flag.position = b;
    }
}
