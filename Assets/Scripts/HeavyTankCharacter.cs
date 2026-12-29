using UnityEngine;

public class HeavyTankCharacter : RunnerCharacter
{   
    private bool hasShield = true;

    protected override void Start()
    {
        base.Start();
        jumpForce = 5.5f; // Lebih berat
    }

    public override void Jump()
    {
        if (isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    protected override void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") && hasShield)
        {
            hasShield = false;
            Destroy(collision.gameObject); // Hancurkan rintangan pertama
            return;
        }
        base.OnCollisionEnter(collision);
    }
}