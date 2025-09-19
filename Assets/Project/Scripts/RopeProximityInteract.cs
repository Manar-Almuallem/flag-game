using UnityEngine;
using System.Collections;

public class RopeProximityInteract : MonoBehaviour
{
    [Header("Setup")]
    public string ropeId = "Green";          // Green / White / Gold / Red / Blue
    public PuzzleManager_Final puzzleManager;
    public Transform ropeVisual;             // Transform الحبل (الأب)
    public GameObject hintUI;                // نص "Press E" (اختياري)

    [Header("Pull Feedback")]
    public float pullDistance = 0.25f;
    public float pullSpeed = 6f;

    private bool playerInRange = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (hintUI) hintUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (hintUI) hintUI.SetActive(false);
        }
    }

    void Update()
    {
        if (!playerInRange) return;
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (puzzleManager != null) puzzleManager.OnRopePulled(ropeId);
            if (ropeVisual != null) { StopAllCoroutines(); StartCoroutine(PullFeedback()); }
        }
    }

    IEnumerator PullFeedback()
    {
        Vector3 a = ropeVisual.position;
        Vector3 b = a + Vector3.down * pullDistance;
        float t = 0f;
        while (t < 1f) { t += Time.deltaTime * pullSpeed; ropeVisual.position = Vector3.Lerp(a, b, t); yield return null; }
        t = 0f;
        while (t < 1f) { t += Time.deltaTime * pullSpeed; ropeVisual.position = Vector3.Lerp(b, a, t); yield return null; }
    }
}
