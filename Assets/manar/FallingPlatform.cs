using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    public float fallDelay = 2f;   // Time before platform falls
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // platform stays still at start
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Invoke("DropPlatform", fallDelay);
        }
    }

    void DropPlatform()
    {
        rb.isKinematic = false; // physics takes over  platform falls
    }
}
