using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class TimedTile : MonoBehaviour
{
    [Header("Timing")]
    public float fallDelay = 5f;
    public float warnLead = 0.8f;

    [Header("Visuals (Optional)")]
    public Material normalMat;
    public Material warnMat;

    // المكوّنات
    private Rigidbody rb;
    private BoxCollider standCollider;   // الصلب للوقوف
    private BoxCollider triggerCollider; // للمس اللاعب
    private Renderer rend;
    private bool started = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // لا تسقط من نفسها

        // نضمن وجود كوليدر صلب + كوليدر ترقّر (Trigger)
        // الأول (standCollider) = المكوّن الأصلي
        standCollider = GetComponent<BoxCollider>();
        standCollider.isTrigger = false;

        // نصنع كوليدر ثاني كـ Trigger لو ما كان موجود
        BoxCollider[] cols = GetComponents<BoxCollider>();
        if (cols.Length == 1)
        {
            triggerCollider = gameObject.AddComponent<BoxCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.center = standCollider.center + new Vector3(0, 0.05f, 0);
            triggerCollider.size = standCollider.size + new Vector3(0.02f, 0.1f, 0.02f);
        }
        else
        {
            // الثاني يعتبر التريغر
            triggerCollider = cols[1];
            triggerCollider.isTrigger = true;
        }

        rend = GetComponent<Renderer>();
        if (normalMat != null) rend.sharedMaterial = normalMat;
    }

    void OnTriggerEnter(Collider other)
    {
        if (started) return;
        if (!other.CompareTag("Player")) return;

        started = true;
        StartCoroutine(FallSequence());
    }

    IEnumerator FallSequence()
    {
        // انتظار حتى وقت التحذير
        float preWarn = Mathf.Max(0f, fallDelay - warnLead);
        if (preWarn > 0f) yield return new WaitForSeconds(preWarn);

        // بدّل الخامة للتحذير إن وُجدت
        if (warnMat != null && rend != null) rend.sharedMaterial = warnMat;

        // انتظر الباقي
        if (warnLead > 0f) yield return new WaitForSeconds(warnLead);

        // عطّل الوقوف وأسقط البلاطة
        standCollider.enabled = false;
        rb.isKinematic = false;  // تطيح
    }
}