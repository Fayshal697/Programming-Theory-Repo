using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    [SerializeField] private float speed = 10f;

    void Update()
    {
        if (GameController.Instance.IsGameOver) return;

        // Gerak ke kiri (sumbu -X)
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        // Hapus jika sudah melewati batas kiri kamera
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}