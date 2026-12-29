using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class RunnerCharacter : MonoBehaviour
{
    [SerializeField] protected float jumpForce = 10f;

    protected Rigidbody rb;
    protected bool isGrounded = true;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Kunci rotasi & gerakan X/Z agar tidak terdorong rintangan
        rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
    }

    protected virtual void Update()
    {
        if (GameController.Instance.IsGameOver) return;

        // Input lompat (Spasi, Panah Atas, W, atau Klik Kiri/Tap)
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            Jump();
        }
    }

    // Polymorphism: Setiap karakter punya gaya lompat berbeda
    public abstract void Jump();

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            GameController.Instance.TriggerGameOver();
        }
    }
}