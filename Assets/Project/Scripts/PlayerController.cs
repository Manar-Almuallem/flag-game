using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 4.0f;
    public float jumpHeight = 2.0f;
    public float gravity = -9.81f;

    private CharacterController cc;
    private Vector3 velocity;
    private bool isGrounded;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        // أرض؟
        isGrounded = cc.isGrounded;
        if (isGrounded && velocity.y < 0) velocity.y = -0.5f;

        // حركة بسيطة (محاور عالمية)
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(h, 0, v);
        if (move.magnitude > 1f) move.Normalize();

        cc.Move(move * moveSpeed * Time.deltaTime);

        // قفز
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // جاذبية
        velocity.y += gravity * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);

        // اختبار: لو طاح كثير، أعد المشهد
        if (transform.position.y < -5f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
