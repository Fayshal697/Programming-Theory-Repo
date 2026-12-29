using UnityEngine;

public class SprinterCharacter : RunnerCharacter
{
    [SerializeField] private float fallMultiplier = 2.5f; // Jatuh lebih cepat agar lincah

    public override void Jump()
    {
        if (isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    protected override void Update()
    {
        base.Update();
        // Bikin lompatan terasa "snappy" tidak melayang
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
    }
}