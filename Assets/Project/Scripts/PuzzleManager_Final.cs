using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class PuzzleManager_Final : MonoBehaviour
{
    [Header("Correct Order (ropeId)")]
    public List<string> correctOrder = new() { "Green", "White", "Gold" };

    [Header("Events")]
    public UnityEvent onSolved;   // اربطه برفع العلم + إظهار الفوز
    public UnityEvent onWrong;    // اختياري: صوت خطأ / فلاش

    private readonly List<string> currentInput = new();

    public void OnRopePulled(string ropeId)
    {
        currentInput.Add(ropeId);

        // فحص تدريجي
        for (int i = 0; i < currentInput.Count; i++)
        {
            if (i >= correctOrder.Count || currentInput[i] != correctOrder[i])
            {
                currentInput.Clear();
                onWrong?.Invoke();
                return;
            }
        }

        // نجاح كامل
        if (currentInput.Count == correctOrder.Count)
        {
            onSolved?.Invoke();
            enabled = false; // قفل اللغز
        }
    }
}
