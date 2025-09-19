using UnityEngine;
using UnityEngine.InputSystem;

public class MyMovement : MonoBehaviour
{
    public Rigidbody RB;
    public float speed = 5f;
    public float jumpForce = 5f;

    private Vector2 move;
    private bool jump;

    void FixedUpdate()
    {
        // Only change X and Z for movement
        Vector3 playermove = new Vector3(move.x, 0, move.y);

        // Preserve current Y velocity (gravity, jump)
        Vector3 velocity = playermove * speed;
        velocity.y = RB.linearVelocity.y;
        RB.linearVelocity = velocity;

        // Jump
        if (jump)
        {
            RB.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jump = false;
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && Mathf.Abs(RB.linearVelocity.y) < 0.01f)
        {
            jump = true;
        }
    }
}