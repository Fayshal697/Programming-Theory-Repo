using UnityEngine;

public class JumperCharacter : RunnerCharacter
{
    private int jumpCount = 0;
    private readonly int maxJumps = 2;

    public override void Jump()
    {
        if (isGrounded || jumpCount < maxJumps)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * (jumpForce * 1.1f), ForceMode.Impulse);
            isGrounded = false;
            jumpCount++;
        }
    }

    protected override void OnCollisionEnter(Collision collision)
    {
        base.OnCollisionEnter(collision);
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0;
        }
    }
}